using UnityEngine;

namespace JumongLegend.Combat
{
    [RequireComponent(typeof(CombatantIdentity), typeof(CharacterHealth))]
    public sealed class PlayerBowCombat : MonoBehaviour
    {
        [SerializeField] private Camera aimCamera;
        [SerializeField] private Transform firePoint;
        [SerializeField] private float arrowSpeed = 32f;
        [SerializeField] private float arrowDamage = 30f;
        [SerializeField] private float fireCooldown = 0.75f;
        [SerializeField] private float arrowLifetime = 3.5f;
        [SerializeField] private float collisionRadius = 0.08f;
        private CombatantIdentity identity;
        private CharacterHealth health;
        private float nextFireTime;

        private void Awake()
        {
            identity = GetComponent<CombatantIdentity>();
            health = GetComponent<CharacterHealth>();
            if (aimCamera == null) aimCamera = Camera.main;
        }

        public void SetAimCamera(Camera camera) { aimCamera = camera; }

        public void FireArrow()
        {
            if (health.IsDead || Time.time < nextFireTime) return;
            if (aimCamera == null) aimCamera = Camera.main;
            if (aimCamera == null) return;
            nextFireTime = Time.time + fireCooldown;

            Vector3 origin = firePoint != null
                ? firePoint.position
                : transform.position + Vector3.up * 1.35f + transform.forward * 0.45f;
            Ray aimRay = aimCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            Vector3 direction = aimRay.direction;
            if (Physics.Raycast(aimRay, out RaycastHit aimHit, 80f,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                direction = (aimHit.point - origin).normalized;

            GameObject arrow = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            arrow.name = "Arrow_Projectile";
            arrow.transform.position = origin;
            arrow.transform.localScale = new Vector3(0.045f, 0.42f, 0.045f);
            arrow.transform.rotation = Quaternion.LookRotation(direction) * Quaternion.Euler(90f, 0f, 0f);
            Collider visualCollider = arrow.GetComponent<Collider>();
            if (visualCollider != null) Destroy(visualCollider);
            Renderer renderer = arrow.GetComponent<Renderer>();
            if (renderer != null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
                if (shader != null)
                {
                    Material material = new Material(shader);
                    material.color = new Color(0.48f, 0.31f, 0.16f);
                    renderer.material = material;
                }
            }
            ArrowProjectile projectile = arrow.AddComponent<ArrowProjectile>();
            projectile.Initialize(identity, direction, arrowSpeed, arrowDamage, arrowLifetime, collisionRadius);
        }
    }
}