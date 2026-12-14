using UnityEngine;
namespace JumongLegend.Combat
{
    public sealed class CombatantIdentity : MonoBehaviour
    {
        [SerializeField] private string faction = "neutral";
        public string Faction => faction;
        public void SetFaction(string value) { faction = string.IsNullOrEmpty(value) ? "neutral" : value; }
        public bool IsHostileTo(CombatantIdentity other)
        {
            return other != null && other != this && faction != "neutral" &&
                   other.faction != "neutral" && faction != other.faction;
        }
    }
}