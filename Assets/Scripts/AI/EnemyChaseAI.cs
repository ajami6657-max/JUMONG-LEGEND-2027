using UnityEngine;
using UnityEngine.AI;
using JumongLegend.Combat;

namespace JumongLegend.AI
{
    [RequireComponent(typeof(NavMeshAgent))]
    public sealed class EnemyChaseAI : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private float detectionRange = 12f;
        [SerializeField] private float attackRange = 1.8f;
        [SerializeField] private float attackDamage = 10f;
        [SerializeField] private float attackCooldown = 1.4f;

        private NavMeshAgent agent;
        private float nextAttackTime;
        private IDamageable targetHealth;

        private void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
        }

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
            targetHealth = target != null
                ? target.GetComponentInParent<IDamageable>()
                : null;
        }

        private void Update()
        {
            if (target == null || agent == null || !agent.isOnNavMesh)
                return;

            float distance = Vector3.Distance(transform.position, target.position);
            if (distance > detectionRange)
            {
                agent.isStopped = true;
                return;
            }

            if (distance > attackRange)
            {
                agent.isStopped = false;
                agent.SetDestination(target.position);
                return;
            }

            agent.isStopped = true;
            Vector3 flatDirection = target.position - transform.position;
            flatDirection.y = 0f;
            if (flatDirection.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    Quaternion.LookRotation(flatDirection),
                    8f * Time.deltaTime);

            if (Time.time >= nextAttackTime)
            {
                nextAttackTime = Time.time + attackCooldown;
                targetHealth?.TakeDamage(attackDamage);
            }
        }
    }
}
