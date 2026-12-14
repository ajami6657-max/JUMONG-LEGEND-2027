using System;
using UnityEngine;

namespace JumongLegend.World
{
    [Serializable]
    public class WorldLocation
    {
        public string id;
        public string name;
        public string type;
    }

    [Serializable]
    public class WorldRegion
    {
        public string id;
        public string name;
        public string unlock;
        public WorldLocation[] locations;
    }

    [Serializable]
    public class WorldMapData
    {
        public int schema_version;
        public string project;
        public string note;
        public WorldRegion[] regions;
    }

    public static class WorldMapDatabase
    {
        public static WorldMapData Load(TextAsset jsonAsset)
        {
            if (jsonAsset == null)
            {
                Debug.LogError("World map JSON is not assigned.");
                return null;
            }

            try
            {
                WorldMapData data = JsonUtility.FromJson<WorldMapData>(jsonAsset.text);
                if (data == null || data.regions == null)
                {
                    Debug.LogError("World map JSON is empty or invalid.");
                    return null;
                }

                return data;
            }
            catch (Exception exception)
            {
                Debug.LogError("Could not load world map: " + exception.Message);
                return null;
            }
        }

        public static WorldLocation FindLocation(WorldMapData data, string locationId)
        {
            if (data == null || data.regions == null || string.IsNullOrEmpty(locationId))
                return null;

            foreach (WorldRegion region in data.regions)
            {
                if (region == null || region.locations == null)
                    continue;

                foreach (WorldLocation location in region.locations)
                {
                    if (location != null && location.id == locationId)
                        return location;
                }
            }

            return null;
        }
    }
}
