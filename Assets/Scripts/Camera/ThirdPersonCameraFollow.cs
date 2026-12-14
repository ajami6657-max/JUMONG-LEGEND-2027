using UnityEngine;

namespace JumongLegend.CameraSystem
{
    public sealed class ThirdPersonCameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0f, 3.2f, -5.5f);
        [SerializeField] private float positionSmooth = 10f;
        [SerializeField] private float lookHeight = 1.5f;
        [SerializeField] private float rotationSmooth = 12f;

        public void SetTarget(Transform newTarget) => target = newTarget;

        private void LateUpdate()
        {
            if (target == null) return;

            Vector3 desiredPosition = target.TransformPoint(offset);
            transform.position = Vector3.Lerp(
                transform.position, desiredPosition, positionSmooth * Time.deltaTime);

            Vector3 lookPoint = target.position + Vector3.up * lookHeight;
            Quaternion desiredRotation = Quaternion.LookRotation(
                lookPoint - transform.position, Vector3.up);
            transform.rotation = Quaternion.Slerp(
                transform.rotation, desiredRotation, rotationSmooth * Time.deltaTime);
        }
    }
}
