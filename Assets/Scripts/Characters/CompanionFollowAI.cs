using UnityEngine;

namespace JumongLegend.Characters
{
    /// <summary>
    /// Lightweight placeholder companion movement. Keeps a companion near its leader
    /// without requiring a NavMesh bake; replace with navigation/animation later.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class CompanionFollowAI : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 3.2f;
        [SerializeField] private float turnSpeed = 540f;
        [SerializeField] private float stopDistance = 1.5f;
        [SerializeField] private float gravity = -18f;

        private Transform leader;
        private Vector3 formationOffset;
        private float verticalVelocity;

        public void Initialize(Transform followTarget, Vector3 localFormationOffset)
        {
            leader = followTarget;
            formationOffset = localFormationOffset;
        }

        private void Update()
        {
            if (leader == null)
                return;

            Vector3 desiredPosition = leader.TransformPoint(formationOffset);
            Vector3 toTarget = desiredPosition - transform.position;
            toTarget.y = 0f;

            Vector3 horizontalMove = Vector3.zero;
            if (toTarget.magnitude > stopDistance)
            {
                Vector3 direction = toTarget.normalized;
                horizontalMove = direction * moveSpeed;

                Quaternion targetRotation = Quaternion.LookRotation(direction, Vector3.up);
                transform.rotation = Quaternion.RotateTowards(
                    transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
            }

            if (GetComponent<CharacterController>().isGrounded && verticalVelocity < 0f)
                verticalVelocity = -1f;
            verticalVelocity += gravity * Time.deltaTime;

            Vector3 velocity = horizontalMove;
            velocity.y = verticalVelocity;
            GetComponent<CharacterController>().Move(velocity * Time.deltaTime);
        }
    }
}
