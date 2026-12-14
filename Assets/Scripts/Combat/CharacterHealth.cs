using System;
using UnityEngine;
namespace JumongLegend.Combat
{
    [DisallowMultipleComponent]
    public sealed class CharacterHealth : MonoBehaviour
    {
        [SerializeField] private float maxHealth = 100f;
        [SerializeField] private bool destroyOnDeath;
        public float MaxHealth => maxHealth;
        public float CurrentHealth { get; private set; }
        public bool IsDead { get; private set; }
        public event Action<CharacterHealth> Died;
        private bool isGuarding;
        public void SetGuarding(bool value) { isGuarding = value; }
        private void Awake() { CurrentHealth = Mathf.Max(1f, maxHealth); }
        public void TakeDamage(float amount)
        {
            if (IsDead || amount <= 0f) return;
            float appliedDamage = isGuarding ? amount * 0.35f : amount;
            CurrentHealth = Mathf.Max(0f, CurrentHealth - appliedDamage);
            if (CurrentHealth > 0f) return;
            IsDead = true;
            Died?.Invoke(this);
            if (destroyOnDeath) { Destroy(gameObject); return; }
            foreach (Collider item in GetComponents<Collider>()) item.enabled = false;
            CharacterController controller = GetComponent<CharacterController>();
            if (controller != null) controller.enabled = false;
            enabled = false;
        }
        public void RestoreFullHealth()
        {
            IsDead = false;
            CurrentHealth = Mathf.Max(1f, maxHealth);
            enabled = true;
            foreach (Collider item in GetComponents<Collider>()) item.enabled = true;
            CharacterController controller = GetComponent<CharacterController>();
            if (controller != null) controller.enabled = true;
        }
    }
}