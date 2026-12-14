using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace JumongLegend.World
{
    [Serializable]
    public class WorldSceneBinding
    {
        public string locationId;
        public string sceneName;
    }

    /// <summary>
    /// Optional bridge from WorldTravelController events to Unity scenes.
    /// Scene names must be added to Build Settings / Build Profiles.
    /// </summary>
    public sealed class WorldRegionSceneLoader : MonoBehaviour
    {
        [SerializeField] private WorldSceneBinding[] sceneBindings;
        [SerializeField] private bool keepObjectAcrossScenes = true;
        [SerializeField] private bool showLoadingOverlay = true;

        private bool isLoading;
        private Canvas loadingCanvas;

        private void Awake()
        {
            if (keepObjectAcrossScenes)
                DontDestroyOnLoad(gameObject);
        }

        /// <summary>
        /// Connect WorldTravelController.onTravelStarted to this method.
        /// </summary>
        public void LoadDestination(string locationId)
        {
            if (isLoading || string.IsNullOrEmpty(locationId))
                return;

            string sceneName = FindSceneName(locationId);
            if (string.IsNullOrEmpty(sceneName))
            {
                Debug.LogWarning("No scene binding configured for location: " + locationId);
                return;
            }

            if (!Application.CanStreamedLevelBeLoaded(sceneName))
            {
                Debug.LogError("Scene is not included in Build Settings: " + sceneName);
                return;
            }

            StartCoroutine(LoadSceneRoutine(sceneName));
        }

        private string FindSceneName(string locationId)
        {
            if (sceneBindings == null)
                return null;

            foreach (WorldSceneBinding binding in sceneBindings)
            {
                if (binding != null && binding.locationId == locationId)
                    return binding.sceneName;
            }

            return null;
        }

        private IEnumerator LoadSceneRoutine(string sceneName)
        {
            isLoading = true;
            if (showLoadingOverlay)
                CreateLoadingOverlay();

            AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
            if (operation == null)
            {
                Debug.LogError("Unity could not start loading scene: " + sceneName);
                isLoading = false;
                DestroyLoadingOverlay();
                yield break;
            }

            operation.allowSceneActivation = true;
            while (!operation.isDone)
                yield return null;

            DestroyLoadingOverlay();
            isLoading = false;
        }

        private void CreateLoadingOverlay()
        {
            if (loadingCanvas != null)
                return;

            GameObject canvasObject = new GameObject("WorldTravelLoadingOverlay",
                typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            loadingCanvas = canvasObject.GetComponent<Canvas>();
            loadingCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            loadingCanvas.sortingOrder = 32000;
            DontDestroyOnLoad(canvasObject);

            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);

            GameObject background = new GameObject("LoadingBackground", typeof(RectTransform), typeof(Image));
            background.transform.SetParent(canvasObject.transform, false);
            RectTransform rect = background.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            background.GetComponent<Image>().color = new Color(0.025f, 0.035f, 0.04f, 0.96f);

            GameObject labelObject = new GameObject("LoadingLabel", typeof(RectTransform), typeof(Text));
            labelObject.transform.SetParent(background.transform, false);
            RectTransform labelRect = labelObject.GetComponent<RectTransform>();
            labelRect.anchorMin = new Vector2(0.1f, 0.43f);
            labelRect.anchorMax = new Vector2(0.9f, 0.57f);
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;

            Text label = labelObject.GetComponent<Text>();
            label.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            label.text = "LOADING...";
            label.fontSize = 34;
            label.alignment = TextAnchor.MiddleCenter;
            label.color = Color.white;
        }

        private void DestroyLoadingOverlay()
        {
            if (loadingCanvas != null)
            {
                Destroy(loadingCanvas.gameObject);
                loadingCanvas = null;
            }
        }
    }
}
