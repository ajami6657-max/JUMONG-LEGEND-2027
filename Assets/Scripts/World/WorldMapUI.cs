using UnityEngine;
using UnityEngine.UI;

namespace JumongLegend.World
{
    /// <summary>
    /// Builds a lightweight, data-driven destination panel at runtime.
    /// Assign the locations JSON and a WorldTravelController in the Inspector.
    /// </summary>
    public class WorldMapUI : MonoBehaviour
    {
        [Header("Data")]
        [SerializeField] private TextAsset locationsJson;
        [SerializeField] private WorldTravelController travelController;

        [Header("Appearance")]
        [SerializeField] private string panelTitle = "WORLD MAP";
        [SerializeField] private Vector2 panelSize = new Vector2(620f, 900f);

        private Text statusText;
        private RectTransform contentRoot;
        private Font uiFont;

        private void Start()
        {
            if (travelController == null)
                travelController = FindObjectOfType<WorldTravelController>();

            if (travelController == null)
            {
                Debug.LogError("WorldMapUI requires a WorldTravelController.");
                return;
            }

            WorldMapData data = WorldMapDatabase.Load(locationsJson);
            if (data == null)
                return;

            uiFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
            BuildPanel(data);
        }

        private void BuildPanel(WorldMapData data)
        {
            GameObject canvasObject = new GameObject("WorldMapCanvas",
                typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.matchWidthOrHeight = 0.5f;

            GameObject panel = CreateUIObject("MapPanel", canvas.transform);
            RectTransform panelRect = panel.GetComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0.5f, 0.5f);
            panelRect.anchorMax = new Vector2(0.5f, 0.5f);
            panelRect.pivot = new Vector2(0.5f, 0.5f);
            panelRect.sizeDelta = panelSize;
            panelRect.anchoredPosition = Vector2.zero;
            Image panelImage = panel.AddComponent<Image>();
            panelImage.color = new Color(0.055f, 0.075f, 0.09f, 0.96f);

            VerticalLayoutGroup panelLayout = panel.AddComponent<VerticalLayoutGroup>();
            panelLayout.padding = new RectOffset(22, 22, 18, 18);
            panelLayout.spacing = 12f;
            panelLayout.childControlWidth = true;
            panelLayout.childControlHeight = false;
            panelLayout.childForceExpandWidth = true;
            panelLayout.childForceExpandHeight = false;

            Text title = CreateText(panel.transform, panelTitle, 34, TextAnchor.MiddleCenter);
            title.gameObject.AddComponent<LayoutElement>().preferredHeight = 54f;

            statusText = CreateText(panel.transform, "", 23, TextAnchor.MiddleCenter);
            statusText.gameObject.AddComponent<LayoutElement>().preferredHeight = 46f;

            GameObject scrollObject = CreateUIObject("MapScrollView", panel.transform);
            scrollObject.AddComponent<Image>().color = new Color(0.12f, 0.15f, 0.17f, 1f);
            scrollObject.AddComponent<Mask>().showMaskGraphic = false;
            scrollObject.AddComponent<LayoutElement>().flexibleHeight = 1f;

            ScrollRect scroll = scrollObject.AddComponent<ScrollRect>();
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Clamped;

            GameObject content = CreateUIObject("MapContent", scrollObject.transform);
            contentRoot = content.GetComponent<RectTransform>();
            contentRoot.anchorMin = new Vector2(0f, 1f);
            contentRoot.anchorMax = new Vector2(1f, 1f);
            contentRoot.pivot = new Vector2(0.5f, 1f);
            contentRoot.anchoredPosition = Vector2.zero;
            contentRoot.sizeDelta = Vector2.zero;

            VerticalLayoutGroup contentLayout = content.AddComponent<VerticalLayoutGroup>();
            contentLayout.padding = new RectOffset(12, 12, 12, 12);
            contentLayout.spacing = 8f;
            contentLayout.childControlWidth = true;
            contentLayout.childControlHeight = true;
            contentLayout.childForceExpandWidth = true;
            contentLayout.childForceExpandHeight = false;
            ContentSizeFitter fitter = content.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            scroll.content = contentRoot;
            scroll.viewport = scrollObject.GetComponent<RectTransform>();

            foreach (WorldRegion region in data.regions)
            {
                if (region == null || region.locations == null)
                    continue;

                Text heading = CreateText(content.transform, region.name, 25, TextAnchor.MiddleLeft);
                heading.gameObject.AddComponent<LayoutElement>().preferredHeight = 48f;

                foreach (WorldLocation location in region.locations)
                {
                    if (location == null)
                        continue;

                    Button button = CreateLocationButton(content.transform, location);
                    button.interactable = travelController.CanTravel(location.id);
                }
            }

            RefreshStatus();
        }

        private Button CreateLocationButton(Transform parent, WorldLocation location)
        {
            GameObject item = CreateUIObject("Destination_" + location.id, parent);
            Image image = item.AddComponent<Image>();
            image.color = new Color(0.19f, 0.24f, 0.25f, 1f);

            Button button = item.AddComponent<Button>();
            button.targetGraphic = image;
            ColorBlock colors = button.colors;
            colors.highlightedColor = new Color(0.32f, 0.42f, 0.38f, 1f);
            colors.pressedColor = new Color(0.12f, 0.3f, 0.24f, 1f);
            button.colors = colors;

            LayoutElement layout = item.AddComponent<LayoutElement>();
            layout.preferredHeight = 58f;

            Text label = CreateText(item.transform, location.name + "  [" + location.type + "]",
                21, TextAnchor.MiddleLeft);
            RectTransform labelRect = label.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = new Vector2(16f, 4f);
            labelRect.offsetMax = new Vector2(-12f, -4f);

            string destinationId = location.id;
            button.onClick.AddListener(() =>
            {
                if (travelController.TryTravel(destinationId))
                    RefreshButtonsAndStatus();
            });
            return button;
        }

        private void RefreshButtonsAndStatus()
        {
            if (contentRoot == null)
                return;

            foreach (Button button in contentRoot.GetComponentsInChildren<Button>(true))
            {
                string objectName = button.gameObject.name;
                if (objectName.StartsWith("Destination_"))
                    button.interactable = travelController.CanTravel(
                        objectName.Substring("Destination_".Length));
            }
            RefreshStatus();
        }

        private void RefreshStatus()
        {
            if (statusText == null)
                return;

            WorldLocation current = WorldMapDatabase.FindLocation(
                WorldMapDatabase.Load(locationsJson), travelController.CurrentLocationId);
            statusText.text = "Current location: " +
                (current != null ? current.name : travelController.CurrentLocationId);
        }

        private GameObject CreateUIObject(string objectName, Transform parent)
        {
            GameObject item = new GameObject(objectName, typeof(RectTransform));
            item.transform.SetParent(parent, false);
            return item;
        }

        private Text CreateText(Transform parent, string value, int fontSize, TextAnchor alignment)
        {
            GameObject item = CreateUIObject("Text_" + value, parent);
            Text text = item.AddComponent<Text>();
            text.font = uiFont;
            text.text = value;
            text.fontSize = fontSize;
            text.color = Color.white;
            text.alignment = alignment;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            return text;
        }
    }
}
