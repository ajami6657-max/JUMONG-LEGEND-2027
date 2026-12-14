using UnityEngine;

namespace JumongLegend.Combat
{
    public sealed class SwordCombat : MonoBehaviour
    {
        [SerializeField] private Transform hitOrigin;
        [SerializeField] private float hitRadius = 1.25f;
        [SerializeField] private float damage = 35f;
        [SerializeField] private float cooldown = 0.8f;
        [SerializeField] private LayerMask hitMask = ~0;

        private float nextAttackTime;

        public bool Attack()
        {
            if (Time.time < nextAttackTime || hitOrigin == null)
                return false;

            nextAttackTime = Time.time + cooldown;
            Collider[] hits = Physics.OverlapSphere(hitOrigin.position, hitRadius, hitMask);

            foreach (Collider hit in hits)
            {
                if (hit.transform.root == transform.root)
                    continue;

                IDamageable target = hit.GetComponentInParent<IDamageable>();
                if (target != null)
                    target.TakeDamage(damage);
            }

            return true;
        }

        private void OnDrawGizmosSelected()
        {
            if (hitOrigin == null) return;
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(hitOrigin.position, hitRadius);
        }
    }
}
