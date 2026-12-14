using UnityEngine;

namespace JumongLegend.Combat
{
    /// <summary>Faction-aware lightweight arrow projectile for the mobile combat prototype.</summary>
    public sealed class ArrowProjectile : MonoBehaviour
    {
        private CombatantIdentity owner;
        private Vector3 velocity;
        private float damage;
        private float lifetime;
        private float radius;

        public void Initialize(CombatantIdentity source, Vector3 direction, float speed,
            float hitDamage, float lifeSeconds, float collisionRadius)
        {
            owner = source;
            velocity = direction.normalized * speed;
            damage = hitDamage;
            lifetime = lifeSeconds;
            radius = collisionRadius;
            UpdateArrowOrientation();
        }

        private void Update()
        {
            float step = Time.deltaTime;
            Vector3 displacement = velocity * step;
            float distance = displacement.magnitude;
            if (distance > 0f)
            {
                RaycastHit[] hits = Physics.SphereCastAll(transform.position, radius,
                    displacement.normalized, distance, Physics.DefaultRaycastLayers,
                    QueryTriggerInteraction.Ignore);
                System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
                foreach (RaycastHit hit in hits)
                {
                    if (hit.collider == null) continue;
                    CombatantIdentity target = hit.collider.GetComponentInParent<CombatantIdentity>();
                    if (target == owner) continue;
                    if (target != null && owner != null && owner.IsHostileTo(target))
                    {
                        CharacterHealth targetHealth = target.GetComponent<CharacterHealth>();
                        if (targetHealth != null) targetHealth.TakeDamage(damage);
                    }
                    Destroy(gameObject);
                    return;
                }
                transform.position += displacement;
            }

            lifetime -= step;
            if (lifetime <= 0f) Destroy(gameObject);
        }

        private void UpdateArrowOrientation()
        {
            if (velocity.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.LookRotation(velocity, Vector3.up)
                    * Quaternion.Euler(90f, 0f, 0f);
        }
    }
}