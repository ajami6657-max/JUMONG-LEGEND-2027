using UnityEngine;
using JumongLegend.Characters;
namespace JumongLegend.Combat
{
    [RequireComponent(typeof(CombatantIdentity), typeof(CharacterHealth))]
    public sealed class CompanionCombatAI : MonoBehaviour
    {
        [SerializeField] private float detectionRadius = 11f;
        [SerializeField] private float attackRange = 2f;
        [SerializeField] private float attackDamage = 18f;
        [SerializeField] private float attackCooldown = 1.15f;
        [SerializeField] private float turnSpeed = 600f;
        private CombatantIdentity identity;
        private CharacterHealth ownHealth;
        private CompanionFollowAI followAI;
        private CharacterHealth target;
        private float nextScanTime;
        private float nextAttackTime;
        private void Awake()
        {
            identity = GetComponent<CombatantIdentity>();
            ownHealth = GetComponent<CharacterHealth>();
            followAI = GetComponent<CompanionFollowAI>();
        }
        private void Update()
        {
            if (ownHealth.IsDead) return;
            if (target == null || target.IsDead || Time.time >= nextScanTime)
            {
                target = FindTarget();
                nextScanTime = Time.time + 0.6f;
            }
            bool engaged = target != null;
            if (followAI != null) followAI.enabled = !engaged;
            if (!engaged) return;
            Vector3 direction = target.transform.position - transform.position;
            direction.y = 0f;
            float distance = direction.magnitude;
            if (direction.sqrMagnitude > 0.01f)
            {
                Quaternion desired = Quaternion.LookRotation(direction.normalized);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, desired, turnSpeed * Time.deltaTime);
            }
            if (distance <= attackRange && Time.time >= nextAttackTime)
            {
                target.TakeDamage(attackDamage);
                nextAttackTime = Time.time + attackCooldown;
            }
        }
        private CharacterHealth FindTarget()
        {
            Collider[] hits = Physics.OverlapSphere(transform.position, detectionRadius);
            CharacterHealth best = null;
            float bestDistance = float.MaxValue;
            foreach (Collider hit in hits)
            {
                if (hit == null || hit.transform == transform || hit.transform.IsChildOf(transform)) continue;
                CombatantIdentity other = hit.GetComponentInParent<CombatantIdentity>();
                if (other == null || !identity.IsHostileTo(other)) continue;
                CharacterHealth health = other.GetComponent<CharacterHealth>();
                if (health == null || health.IsDead) continue;
                float distance = (health.transform.position - transform.position).sqrMagnitude;
                if (distance < bestDistance) { bestDistance = distance; best = health; }
            }
            return best;
        }
        private void OnDisable()
        {
            if (followAI != null && ownHealth != null && !ownHealth.IsDead) followAI.enabled = true;
        }
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.2f, 0.15f, 0.25f);
            Gizmos.DrawWireSphere(transform.position, detectionRadius);
        }
    }
}