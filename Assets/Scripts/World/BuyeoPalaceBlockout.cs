using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using JumongLegend.Player;
using JumongLegend.Combat;

namespace JumongLegend.World
{
    /// <summary>
    /// Creates a greybox Buyeo palace courtyard at runtime using built-in primitives.
    /// This is a functional blockout, not final art or a historically exact reconstruction.
    /// Attach to an empty GameObject in a test scene.
    /// </summary>
    public sealed class BuyeoPalaceBlockout : MonoBehaviour
    {
        [Header("Blockout")]
        [SerializeField] private bool buildOnStart = true;
        [SerializeField] private bool createPlayer = true;
        [SerializeField] private float courtyardSize = 84f;

        [Header("Runtime references")]
        [SerializeField] private Transform player;
        [SerializeField] private Camera gameplayCamera;

        private Material groundMaterial;
        private Material stoneMaterial;
        private Material woodMaterial;
        private Material roofMaterial;
        private Material accentMaterial;

        private void Start()
        {
            if (buildOnStart)
                Build();
        }

        [ContextMenu("Build Buyeo Palace Blockout")]
        public void Build()
        {
            if (transform.Find("Generated_BuyeoPalace") != null)
            {
                Debug.LogWarning("Buyeo palace blockout already exists under this object.");
                return;
            }

            CreateMaterials();
            Transform root = new GameObject("Generated_BuyeoPalace").transform;
            root.SetParent(transform, false);

            CreateGround(root);
            CreateOuterWalls(root);
            CreateMainHall(root);
            CreateTrainingYard(root);
            CreateMarketStalls(root);
            CreateDecorations(root);
            CreateLighting();

            if (createPlayer)
                CreatePlayerAndCamera(root);

            Debug.Log("Buyeo palace greybox generated. Replace primitives with licensed/original art later.");
        }

        private void CreateMaterials()
        {
            groundMaterial = MakeMaterial(new Color(0.25f, 0.29f, 0.22f));
            stoneMaterial = MakeMaterial(new Color(0.43f, 0.42f, 0.37f));
            woodMaterial = MakeMaterial(new Color(0.25f, 0.13f, 0.075f));
            roofMaterial = MakeMaterial(new Color(0.12f, 0.17f, 0.18f));
            accentMaterial = MakeMaterial(new Color(0.55f, 0.24f, 0.12f));
        }

        private Material MakeMaterial(Color color)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null)
                shader = Shader.Find("Standard");

            if (shader == null)
            {
                shader = Shader.Find("Unlit/Color");
                if (shader == null)
                {
                    Debug.LogError("No supported shader found for palace blockout materials.");
                    return null;
                }
            }

            Material material = new Material(shader);
            material.color = color;
            return material;
        }

        private void CreateGround(Transform root)
        {
            CreatePrimitive(PrimitiveType.Plane, "Courtyard_Ground",
                new Vector3(0f, 0f, 0f), new Vector3(courtyardSize / 10f, 1f, courtyardSize / 10f),
                groundMaterial, root);

            CreatePrimitive(PrimitiveType.Cube, "Central_Stone_Path",
                new Vector3(0f, 0.035f, -12f), new Vector3(8f, 0.08f, 58f),
                stoneMaterial, root);
        }

        private void CreateOuterWalls(Transform root)
        {
            float half = courtyardSize * 0.5f;
            float height = 4.5f;
            CreatePrimitive(PrimitiveType.Cube, "North_Wall",
                new Vector3(0f, height * 0.5f, half), new Vector3(courtyardSize, height, 1.4f),
                stoneMaterial, root);
            CreatePrimitive(PrimitiveType.Cube, "West_Wall",
                new Vector3(-half, height * 0.5f, 0f), new Vector3(1.4f, height, courtyardSize),
                stoneMaterial, root);
            CreatePrimitive(PrimitiveType.Cube, "East_Wall",
                new Vector3(half, height * 0.5f, 0f), new Vector3(1.4f, height, courtyardSize),
                stoneMaterial, root);

            // South wall is split to leave a wide palace gate opening.
            CreatePrimitive(PrimitiveType.Cube, "South_Wall_Left",
                new Vector3(-27f, height * 0.5f, -half), new Vector3(30f, height, 1.4f),
                stoneMaterial, root);
            CreatePrimitive(PrimitiveType.Cube, "South_Wall_Right",
                new Vector3(27f, height * 0.5f, -half), new Vector3(30f, height, 1.4f),
                stoneMaterial, root);

            for (int i = -2; i <= 2; i++)
            {
                CreatePrimitive(PrimitiveType.Cube, "Gate_Pillar_" + i,
                    new Vector3(i * 5.2f, 3f, -half), new Vector3(1.4f, 6f, 1.8f),
                    woodMaterial, root);
            }
        }

        private void CreateMainHall(Transform root)
        {
            Vector3 center = new Vector3(0f, 0f, 22f);
            CreatePrimitive(PrimitiveType.Cube, "Main_Hall_Foundation",
                center + new Vector3(0f, 0.6f, 0f), new Vector3(30f, 1.2f, 18f),
                stoneMaterial, root);
            CreatePrimitive(PrimitiveType.Cube, "Main_Hall_Wood_Base",
                center + new Vector3(0f, 3.1f, 0f), new Vector3(27f, 5f, 15f),
                woodMaterial, root);

            for (int x = -12; x <= 12; x += 8)
            {
                CreatePrimitive(PrimitiveType.Cylinder, "Hall_Front_Pillar_" + x,
                    center + new Vector3(x, 3.8f, -7.8f), new Vector3(0.9f, 4.4f, 0.9f),
                    accentMaterial, root);
                CreatePrimitive(PrimitiveType.Cylinder, "Hall_Back_Pillar_" + x,
                    center + new Vector3(x, 3.8f, 7.8f), new Vector3(0.9f, 4.4f, 0.9f),
                    accentMaterial, root);
            }

            CreatePrimitive(PrimitiveType.Cube, "Hall_Roof_Lower",
                center + new Vector3(0f, 6.4f, 0f), new Vector3(32f, 1.1f, 20f),
                roofMaterial, root);
            CreatePrimitive(PrimitiveType.Cube, "Hall_Roof_Ridge",
                center + new Vector3(0f, 7.5f, 0f), new Vector3(27f, 1.1f, 15f),
                accentMaterial, root);

            CreatePrimitive(PrimitiveType.Cube, "Royal_Dais",
                center + new Vector3(0f, 1.7f, 3.5f), new Vector3(9f, 1.2f, 5f),
                stoneMaterial, root);
            CreatePrimitive(PrimitiveType.Cube, "Throne_Blockout",
                center + new Vector3(0f, 3.5f, 5f), new Vector3(3f, 3.2f, 1.6f),
                accentMaterial, root);
        }

        private void CreateTrainingYard(Transform root)
        {
            CreatePrimitive(PrimitiveType.Cube, "Training_Platform",
                new Vector3(-23f, 0.35f, 5f), new Vector3(22f, 0.7f, 20f),
                stoneMaterial, root);

            for (int i = 0; i < 4; i++)
            {
                float x = -30f + i * 4.5f;
                CreatePrimitive(PrimitiveType.Cylinder, "Archery_Target_Post_" + i,
                    new Vector3(x, 2.2f, 9f), new Vector3(0.35f, 2.2f, 0.35f),
                    woodMaterial, root);
                CreatePrimitive(PrimitiveType.Cylinder, "Archery_Target_" + i,
                    new Vector3(x, 3.1f, 9f), new Vector3(1.3f, 0.12f, 1.3f),
                    accentMaterial, root);
            }
        }

        private void CreateMarketStalls(Transform root)
        {
            for (int i = 0; i < 3; i++)
            {
                Vector3 p = new Vector3(24f, 0f, -18f + i * 10f);
                CreatePrimitive(PrimitiveType.Cube, "Market_Stall_Base_" + i,
                    p + new Vector3(0f, 1.2f, 0f), new Vector3(7f, 2.4f, 5f),
                    woodMaterial, root);
                CreatePrimitive(PrimitiveType.Cube, "Market_Stall_Canopy_" + i,
                    p + new Vector3(0f, 2.8f, 0f), new Vector3(8f, 0.45f, 6f),
                    accentMaterial, root);
            }
        }

        private void CreateDecorations(Transform root)
        {
            for (int i = 0; i < 6; i++)
            {
                float z = -30f + i * 10f;
                CreatePrimitive(PrimitiveType.Cylinder, "Path_Lantern_Base_" + i,
                    new Vector3(-5.5f, 0.8f, z), new Vector3(0.55f, 0.8f, 0.55f),
                    stoneMaterial, root);
                CreatePrimitive(PrimitiveType.Cylinder, "Path_Lantern_Base_Right_" + i,
                    new Vector3(5.5f, 0.8f, z), new Vector3(0.55f, 0.8f, 0.55f),
                    stoneMaterial, root);
            }
        }

        private void CreateLighting()
        {
            GameObject sunObject = new GameObject("Palace_Sun");
            Light sun = sunObject.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.1f;
            sunObject.transform.rotation = Quaternion.Euler(48f, -32f, 0f);

            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.48f, 0.5f, 0.52f);
        }

        private void CreatePlayerAndCamera(Transform root)
        {
            GameObject cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            gameplayCamera = cameraObject.AddComponent<Camera>();
            cameraObject.AddComponent<AudioListener>();
            gameplayCamera.fieldOfView = 65f;
            cameraObject.transform.position = new Vector3(0f, 5f, -9f);

            GameObject hero = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            hero.name = "Hero_Blockout";
            hero.transform.position = new Vector3(0f, 1.2f, -29f);
            hero.transform.localScale = new Vector3(0.8f, 1f, 0.8f);
            Collider capsule = hero.GetComponent<Collider>();
            if (capsule != null)
                Destroy(capsule);

            CharacterController controller = hero.AddComponent<CharacterController>();
            controller.height = 2f;
            controller.radius = 0.42f;
            controller.center = new Vector3(0f, 1f, 0f);
            ThirdPersonMotor motor = hero.AddComponent<ThirdPersonMotor>();
            CombatantIdentity identity = hero.AddComponent<CombatantIdentity>();
            identity.SetFaction("damul_goguryeo");
            hero.AddComponent<CharacterHealth>();
            PlayerMeleeCombat combat = hero.AddComponent<PlayerMeleeCombat>();
            PlayerBowCombat bow = hero.AddComponent<PlayerBowCombat>();
            bow.SetAimCamera(gameplayCamera);
            CreateMobileControls(motor, combat, bow);

            player = hero.transform;
            cameraObject.transform.LookAt(player.position + Vector3.up * 1.4f);
        }


        private void CreateMobileControls(ThirdPersonMotor motor, PlayerMeleeCombat combat, PlayerBowCombat bow)
        {
            if (FindObjectOfType<EventSystem>() == null)
                new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            GameObject canvasObject = new GameObject("MobileControlsCanvas",
                typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 20;

            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.matchWidthOrHeight = 0.5f;

            GameObject baseObject = new GameObject("MoveJoystick",
                typeof(RectTransform), typeof(Image), typeof(MobileJoystick));
            baseObject.transform.SetParent(canvasObject.transform, false);
            RectTransform baseRect = baseObject.GetComponent<RectTransform>();
            baseRect.anchorMin = Vector2.zero;
            baseRect.anchorMax = Vector2.zero;
            baseRect.pivot = new Vector2(0.5f, 0.5f);
            baseRect.anchoredPosition = new Vector2(170f, 175f);
            baseRect.sizeDelta = new Vector2(210f, 210f);
            baseObject.GetComponent<Image>().color = new Color(0.1f, 0.13f, 0.15f, 0.5f);

            GameObject knobObject = new GameObject("JoystickKnob",
                typeof(RectTransform), typeof(Image));
            knobObject.transform.SetParent(baseObject.transform, false);
            RectTransform knobRect = knobObject.GetComponent<RectTransform>();
            knobRect.anchorMin = new Vector2(0.5f, 0.5f);
            knobRect.anchorMax = new Vector2(0.5f, 0.5f);
            knobRect.pivot = new Vector2(0.5f, 0.5f);
            knobRect.sizeDelta = new Vector2(82f, 82f);
            Image knobImage = knobObject.GetComponent<Image>();
            knobImage.color = new Color(0.82f, 0.76f, 0.62f, 0.82f);
            knobImage.raycastTarget = false;

            baseObject.GetComponent<MobileJoystick>().Initialize(motor, knobRect);
            CreateCrosshair(canvasObject.transform);

            CreateActionButton(canvasObject.transform, "ATTACK", new Vector2(-175f, 175f),
                () => combat.LightAttack(), new Color(0.65f, 0.18f, 0.12f, 0.88f));
            CreateActionButton(canvasObject.transform, "HEAVY", new Vector2(-175f, 300f),
                () => combat.HeavyAttack(), new Color(0.45f, 0.12f, 0.10f, 0.9f));
            bool guarding = false;
            CreateActionButton(canvasObject.transform, "GUARD", new Vector2(-315f, 175f),
                () => { guarding = !guarding; combat.SetGuarding(guarding); },
                new Color(0.15f, 0.28f, 0.42f, 0.9f));
            CreateActionButton(canvasObject.transform, "DODGE", new Vector2(-315f, 300f),
                () => combat.Dodge(), new Color(0.18f, 0.36f, 0.22f, 0.9f));
            CreateActionButton(canvasObject.transform, "BOW", new Vector2(-455f, 175f),
                () => bow.FireArrow(), new Color(0.55f, 0.39f, 0.16f, 0.92f));
        }

        private void CreateCrosshair(Transform parent)
        {
            GameObject crosshairObject = new GameObject("Aim_Crosshair",
                typeof(RectTransform), typeof(Text));
            crosshairObject.transform.SetParent(parent, false);
            RectTransform rect = crosshairObject.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(42f, 42f);

            Text mark = crosshairObject.GetComponent<Text>();
            mark.text = "+";
            mark.alignment = TextAnchor.MiddleCenter;
            mark.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            mark.fontSize = 34;
            mark.fontStyle = FontStyle.Bold;
            mark.color = new Color(1f, 0.92f, 0.68f, 0.9f);
            mark.raycastTarget = false;
        }

        private void CreateActionButton(Transform parent, string label, Vector2 anchoredPosition,
            UnityEngine.Events.UnityAction action, Color color)
        {
            GameObject buttonObject = new GameObject(label + "_Button",
                typeof(RectTransform), typeof(Image), typeof(Button));
            buttonObject.transform.SetParent(parent, false);
            RectTransform rect = buttonObject.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(1f, 0f);
            rect.anchorMax = new Vector2(1f, 0f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = new Vector2(116f, 100f);
            Image image = buttonObject.GetComponent<Image>();
            image.color = color;
            Button button = buttonObject.GetComponent<Button>();
            button.onClick.AddListener(action);

            GameObject textObject = new GameObject("Label", typeof(RectTransform), typeof(Text));
            textObject.transform.SetParent(buttonObject.transform, false);
            RectTransform textRect = textObject.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;
            Text text = textObject.GetComponent<Text>();
            text.text = label;
            text.alignment = TextAnchor.MiddleCenter;
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = 20;
            text.fontStyle = FontStyle.Bold;
            text.color = Color.white;
            text.raycastTarget = false;
        }

        private void LateUpdate()
        {
            if (player == null || gameplayCamera == null)
                return;

            Vector3 target = player.position + Vector3.up * 1.5f;
            Vector3 desired = player.position - player.forward * 6.5f + Vector3.up * 3.2f;
            gameplayCamera.transform.position = Vector3.Lerp(
                gameplayCamera.transform.position, desired, 7f * Time.deltaTime);
            gameplayCamera.transform.LookAt(target);
        }

        private GameObject CreatePrimitive(PrimitiveType type, string objectName,
            Vector3 position, Vector3 scale, Material material, Transform parent)
        {
            GameObject item = GameObject.CreatePrimitive(type);
            item.name = objectName;
            item.transform.SetParent(parent, false);
            item.transform.localPosition = position;
            item.transform.localScale = scale;
            Renderer renderer = item.GetComponent<Renderer>();
            if (renderer != null)
                renderer.sharedMaterial = material;
            return item;
        }
    }
}
