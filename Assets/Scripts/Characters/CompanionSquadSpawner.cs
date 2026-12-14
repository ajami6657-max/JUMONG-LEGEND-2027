using System.Collections.Generic;
using JumongLegend.Characters;
using JumongLegend.Combat;
using UnityEngine;

namespace JumongLegend.Characters
{
    /// <summary>
    /// Spawns original capsule-based companion placeholders from the character catalogue.
    /// Assign the player transform and CharacterRosterDatabase in the Inspector.
    /// </summary>
    public sealed class CompanionSquadSpawner : MonoBehaviour
    {
        [Header("Required references")]
        [SerializeField] private CharacterRosterDatabase rosterDatabase;
        [SerializeField] private Transform player;

        [Header("Squad")]
        [SerializeField] private string companionGroupId = "jumong_sworn_companions";
        [SerializeField] private bool spawnOnStart = true;
        [SerializeField] private float formationSpacing = 2.2f;

        private readonly List<GameObject> spawnedCompanions = new List<GameObject>();

        public IReadOnlyList<GameObject> SpawnedCompanions => spawnedCompanions;

        private void Start()
        {
            if (spawnOnStart)
                SpawnSquad();
        }

        [ContextMenu("Spawn Companion Squad")]
        public void SpawnSquad()
        {
            if (rosterDatabase == null || player == null)
            {
                Debug.LogError("CompanionSquadSpawner needs a roster database and player Transform.");
                return;
            }

            CharacterCatalogEntry[] members = rosterDatabase.GetGroupMembers(companionGroupId);
            if (members == null || members.Length == 0)
            {
                Debug.LogWarning("No members found for companion group: " + companionGroupId);
                return;
            }

            ClearSquad();
            int companionIndex = 0;

            foreach (CharacterCatalogEntry entry in members)
            {
                if (entry == null || entry.id == "jumong" || entry.gameplay != "companion")
                    continue;

                SpawnCompanion(entry, companionIndex);
                companionIndex++;
            }

            Debug.Log("Spawned companion placeholders: " + spawnedCompanions.Count);
        }

        private void SpawnCompanion(CharacterCatalogEntry entry, int index)
        {
            float side = index % 2 == 0 ? -1f : 1f;
            float row = 1f + (index / 2);
            Vector3 offset = new Vector3(side * formationSpacing, 0f, -row * formationSpacing);
            Vector3 worldPosition = player.TransformPoint(offset);

            GameObject companion = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            companion.name = "Companion_" + entry.id;
            companion.transform.position = worldPosition;
            companion.transform.rotation = player.rotation;

            Collider primitiveCollider = companion.GetComponent<Collider>();
            if (primitiveCollider != null)
                Destroy(primitiveCollider);

            CharacterController controller = companion.AddComponent<CharacterController>();
            controller.height = 1.9f;
            controller.radius = 0.38f;
            controller.center = new Vector3(0f, 0.95f, 0f);

            Renderer renderer = companion.GetComponent<Renderer>();
            if (renderer != null)
            {
                Material material = new Material(Shader.Find("Universal Render Pipeline/Lit") ??
                                                 Shader.Find("Standard"));
                material.color = ColorForIndex(index);
                renderer.material = material;
            }

            CompanionFollowAI follow = companion.AddComponent<CompanionFollowAI>();
            follow.Initialize(player, offset);

            CombatantIdentity identity = companion.AddComponent<CombatantIdentity>();
            identity.SetFaction(entry.faction);
            companion.AddComponent<CharacterHealth>();
            companion.AddComponent<CompanionCombatAI>();

            spawnedCompanions.Add(companion);
        }

        private Color ColorForIndex(int index)
        {
            Color[] palette =
            {
                new Color(0.35f, 0.16f, 0.10f),
                new Color(0.12f, 0.22f, 0.34f),
                new Color(0.32f, 0.28f, 0.12f),
                new Color(0.20f, 0.28f, 0.20f)
            };
            return palette[index % palette.Length];
        }

        public void ClearSquad()
        {
            for (int i = 0; i < spawnedCompanions.Count; i++)
            {
                if (spawnedCompanions[i] != null)
                    Destroy(spawnedCompanions[i]);
            }
            spawnedCompanions.Clear();
        }
    }
}
