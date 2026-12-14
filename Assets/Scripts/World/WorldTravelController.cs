using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace JumongLegend.World
{
    [Serializable]
    public class WorldTravelRoute
    {
        public string id;
        public string fromLocationId;
        public string toLocationId;
        public string travelMode;
        public int travelMinutes;
        public string unlockFlag;
    }

    [Serializable]
    public class WorldTravelRouteCollection
    {
        public WorldTravelRoute[] routes;
    }

    public class WorldTravelController : MonoBehaviour
    {
        [Header("Data")]
        [SerializeField] private TextAsset routesJson;
        [SerializeField] private string startingLocationId = "buyeo_palace";
        [SerializeField] private bool persistAcrossScenes = true;

        [Header("Events")]
        public UnityEvent<string> onTravelStarted;
        public UnityEvent<string> onTravelCompleted;

        private readonly HashSet<string> unlockedLocations = new HashSet<string>();
        private readonly HashSet<string> completedUnlockFlags = new HashSet<string>();
        private WorldTravelRouteCollection routeCollection;

        public string CurrentLocationId { get; private set; }

        private void Awake()
        {
            if (persistAcrossScenes)
                DontDestroyOnLoad(gameObject);

            CurrentLocationId = startingLocationId;
            unlockedLocations.Add(startingLocationId);

            if (routesJson == null)
            {
                Debug.LogWarning("Routes JSON is not assigned. Travel is disabled.");
                return;
            }

            routeCollection = JsonUtility.FromJson<WorldTravelRouteCollection>(routesJson.text);
        }

        public void CompleteUnlockFlag(string flag)
        {
            if (!string.IsNullOrEmpty(flag))
                completedUnlockFlags.Add(flag);
        }

        public bool IsLocationUnlocked(string locationId)
        {
            return unlockedLocations.Contains(locationId);
        }

        public bool CanTravel(string destinationId)
        {
            if (routeCollection == null || routeCollection.routes == null)
                return false;

            foreach (WorldTravelRoute route in routeCollection.routes)
            {
                if (route == null || route.fromLocationId != CurrentLocationId ||
                    route.toLocationId != destinationId)
                    continue;

                return string.IsNullOrEmpty(route.unlockFlag) ||
                       completedUnlockFlags.Contains(route.unlockFlag);
            }

            return false;
        }

        public bool TryTravel(string destinationId)
        {
            if (!CanTravel(destinationId))
            {
                Debug.Log("Destination is not reachable or its route is locked: " + destinationId);
                return false;
            }

            onTravelStarted?.Invoke(destinationId);
            CurrentLocationId = destinationId;
            unlockedLocations.Add(destinationId);
            onTravelCompleted?.Invoke(destinationId);
            return true;
        }
    }
}
