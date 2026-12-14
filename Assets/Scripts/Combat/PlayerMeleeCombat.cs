using UnityEngine;

namespace JumongLegend.Combat
{
    [RequireComponent(typeof(CombatantIdentity), typeof(CharacterHealth))]
    public sealed class PlayerMeleeCombat : MonoBehaviour
    {
        [SerializeField] private float lightDamage = 22f;
        [SerializeField] private float heavyDamage = 42f;
        [SerializeField] private float attackRadius = 2.2f;
        [SerializeField] private float attackCooldown = 0.45f;
        [SerializeField] private float heavyCooldown = 1.1f;
        [SerializeField] private float dodgeDistance = 3.2f;
        [SerializeField] private float dodgeDuration = 0.22f;
        private CombatantIdentity identity;
        private CharacterHealth health;
        private float nextAttackTime;
        private float dodgeEndTime;
        private float nextDodgeTime;
        private Vector3 dodgeDirection;
        private bool guarding;
        private CharacterController controller;

        private void Awake()
        {
            identity = GetComponent<CombatantIdentity>();
            health = GetComponent<CharacterHealth>();
            controller = GetComponent<CharacterController>();
        }

        private void Update()
        {
            if (health.IsDead) return;
            if (Time.time < dodgeEndTime && controller != null)
                controller.Move(dodgeDirection * (dodgeDistance / Mathf.Max(0.05f, dodgeDuration)) * Time.deltaTime);
        }

        public void LightAttack() { Attack(lightDamage, attackCooldown, 2.0f); }
        public void HeavyAttack() { Attack(heavyDamage, heavyCooldown, 2.4f); }

        private void Attack(float damage, float cooldown, float reach)
        {
            if (health.IsDead || Time.time < nextAttackTime || Time.time < dodgeEndTime) return;
            nextAttackTime = Time.time + cooldown;
            Vector3 center = transform.position + Vector3.up * 1.0f + transform.forward * (reach * 0.55f);
            Collider[] hits = Physics.OverlapSphere(center, attackRadius);
            foreach (Collider hit in hits)
            {
                if (hit == null || hit.transform == transform || hit.transform.IsChildOf(transform)) continue;
                CombatantIdentity enemy = hit.GetComponentInParent<CombatantIdentity>();
                if (enemy == null || !identity.IsHostileTo(enemy)) continue;
                CharacterHealth enemyHealth = enemy.GetComponent<CharacterHealth>();
                if (enemyHealth != null && !enemyHealth.IsDead)
                    enemyHealth.TakeDamage(damage);
            }
        }

        public void SetGuarding(bool value)
        {
            guarding = value;
            if (health != null) health.SetGuarding(guarding);
        }

        public void Dodge()
        {
            if (health.IsDead || Time.time < nextDodgeTime || controller == null) return;
            Vector3 direction = transform.forward;
            dodgeDirection = direction.normalized;
            dodgeEndTime = Time.time + dodgeDuration;
            nextDodgeTime = Time.time + 1.0f;
            SetGuarding(false);
        }

        private void OnDisable()
        {
            if (health != null) health.SetGuarding(false);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Vector3 center = transform.position + Vector3.up + transform.forward * 1.1f;
            Gizmos.DrawWireSphere(center, attackRadius);
        }
    }
}