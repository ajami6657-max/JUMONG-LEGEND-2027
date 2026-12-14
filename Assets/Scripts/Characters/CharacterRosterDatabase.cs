using System;
using UnityEngine;

namespace JumongLegend.Characters
{
    [Serializable]
    public sealed class CharacterCatalogEntry
    {
        public string id;
        public string name_fa;
        public string name_ko;
        public string actor;
        public string faction;
        public string role;
        public string gameplay;
        public string[] relationships;
        public string relationship_fa;
    }

    [Serializable]
    public sealed class CharacterRelationshipGroup
    {
        public string id;
        public string name_fa;
        public string[] members;
        public string gameplay;
        public string description_fa;
    }

    [Serializable]
    public sealed class CharacterCatalogData
    {
        public int schemaVersion;
        public string game;
        public string sourceSeries;
        public string licensePolicy;
        public CharacterCatalogEntry[] characters;
        public CharacterRelationshipGroup[] relationship_groups;
    }

    /// <summary>
    /// Loads the character catalogue from a TextAsset assigned in the Inspector.
    /// This reads metadata only; it does not create character models or imply likeness rights.
    /// </summary>
    public sealed class CharacterRosterDatabase : MonoBehaviour
    {
        [SerializeField] private TextAsset characterCatalogJson;
        [SerializeField] private bool logLoadedRoster = true;

        public CharacterCatalogData Data { get; private set; }

        private void Awake()
        {
            Data = Load(characterCatalogJson);
            if (logLoadedRoster && Data != null)
                Debug.Log($"Character catalogue loaded: {Data.characters.Length} entries.");
        }

        public static CharacterCatalogData Load(TextAsset jsonAsset)
        {
            if (jsonAsset == null)
            {
                Debug.LogError("Character catalogue JSON is not assigned.");
                return null;
            }

            try
            {
                CharacterCatalogData data = JsonUtility.FromJson<CharacterCatalogData>(jsonAsset.text);
                if (data == null || data.characters == null)
                {
                    Debug.LogError("Character catalogue JSON is empty or invalid.");
                    return null;
                }

                return data;
            }
            catch (Exception exception)
            {
                Debug.LogError("Could not load character catalogue: " + exception.Message);
                return null;
            }
        }

        public CharacterCatalogEntry FindCharacter(string characterId)
        {
            if (Data == null || Data.characters == null || string.IsNullOrEmpty(characterId))
                return null;

            foreach (CharacterCatalogEntry character in Data.characters)
            {
                if (character != null && character.id == characterId)
                    return character;
            }

            return null;
        }

        public CharacterRelationshipGroup FindGroup(string groupId)
        {
            if (Data == null || Data.relationship_groups == null || string.IsNullOrEmpty(groupId))
                return null;

            foreach (CharacterRelationshipGroup group in Data.relationship_groups)
            {
                if (group != null && group.id == groupId)
                    return group;
            }

            return null;
        }

        public CharacterCatalogEntry[] GetGroupMembers(string groupId)
        {
            CharacterRelationshipGroup group = FindGroup(groupId);
            if (group == null || group.members == null)
                return Array.Empty<CharacterCatalogEntry>();

            CharacterCatalogEntry[] result = new CharacterCatalogEntry[group.members.Length];
            for (int i = 0; i < group.members.Length; i++)
                result[i] = FindCharacter(group.members[i]);

            return result;
        }
    }
}
