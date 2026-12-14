using UnityEngine;

namespace JumongLegend.Combat
{
    public sealed class ArrowProjectile : MonoBehaviour
    {
        [SerializeField] private float speed = 32f;
        [SerializeField] private float lifetime = 6f;
        [SerializeField] private float damage = 25f;

        private Vector3 direction;

        public void Launch(Vector3 worldDirection)
        {
            direction = worldDirection.normalized;
            if (direction.sqrMagnitude < 0.001f)
                direction = transform.forward;
            transform.rotation = Quaternion.LookRotation(direction, Vector3.up);
            Destroy(gameObject, lifetime);
        }

        private void Update()
        {
            Vector3 step = direction * speed * Time.deltaTime;
            if (Physics.Raycast(transform.position, direction, out RaycastHit hit, step.magnitude + 0.1f))
            {
                // Targets may implement IDamageable; no dependency on a specific enemy class.
                var target = hit.collider.GetComponentInParent<IDamageable>();
                if (target != null)
                    target.TakeDamage(damage);
                Destroy(gameObject);
                return;
            }

            transform.position += step;
        }
    }

    public interface IDamageable
    {
        void TakeDamage(float amount);
    }
}
