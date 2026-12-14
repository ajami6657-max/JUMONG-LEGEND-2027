using UnityEngine;

namespace JumongLegend.Combat
{
    public sealed class BowController : MonoBehaviour
    {
        [SerializeField] private Camera aimCamera;
        [SerializeField] private Transform firePoint;
        [SerializeField] private ArrowProjectile arrowPrefab;
        [SerializeField] private float maxAimDistance = 250f;
        [SerializeField] private float fireCooldown = 0.65f;

        private float nextFireTime;

        private void Awake()
        {
            if (aimCamera == null)
                aimCamera = Camera.main;
        }

        public bool Fire()
        {
            if (Time.time < nextFireTime || arrowPrefab == null || firePoint == null)
                return false;

            nextFireTime = Time.time + fireCooldown;
            Vector3 aimPoint = firePoint.position + firePoint.forward * maxAimDistance;

            if (aimCamera != null)
            {
                Ray ray = aimCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
                if (Physics.Raycast(ray, out RaycastHit hit, maxAimDistance))
                    aimPoint = hit.point;
                else
                    aimPoint = ray.origin + ray.direction * maxAimDistance;
            }

            Vector3 direction = (aimPoint - firePoint.position).normalized;
            ArrowProjectile arrow = Instantiate(arrowPrefab, firePoint.position, Quaternion.LookRotation(direction));
            arrow.Launch(direction);
            return true;
        }
    }
}
