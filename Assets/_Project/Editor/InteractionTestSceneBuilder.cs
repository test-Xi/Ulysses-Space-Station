using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.SceneManagement;

public static class InteractionTestSceneBuilder
{
    private const string SceneFolder = "Assets/_Project/Scenes";
    private const string ScenePath = SceneFolder + "/Interaction_TestScene.unity";
    private const string MaterialFolder = "Assets/_Project/Materials/InteractionTest";
    private const string VisualProfilePath = MaterialFolder + "/InteractionTest_VisualOverrides.asset";
    private static readonly Vector3 PlayerStartPosition = new Vector3(0f, 0.05f, -9f);
    private static Material textBackdropMaterial;

    private sealed class MaterialPalette
    {
        public Material ground;
        public Material panel;
        public Material power;
        public Material alarmRed;
        public Material alarmBlue;
        public Material alarmYellow;
        public Material alarmGreen;
        public Material keypad;
        public Material doorLocked;
        public Material escapeZone;
        public Material textBackdrop;
    }

    private sealed class PowerSetup
    {
        public PowerSequencePuzzle puzzle;
        public SwitchController[] switches;
        public TextMesh status;
    }

    private sealed class AlarmSetup
    {
        public AlarmSequencePuzzle puzzle;
        public ButtonController[] buttons;
        public TextMesh status;
    }

    private sealed class PasswordSetup
    {
        public KeypadController keypad;
        public KeypadButton[] buttons;
        public TextMesh status;
    }

    private sealed class EscapeSetup
    {
        public DoorController door;
        public EscapeZoneTrigger zone;
        public TextMesh status;
    }

    [MenuItem("Tools/Space Station/Create Interaction Test Scene")]
    public static void CreateInteractionTestScene()
    {
        if (!ValidateRequiredScripts())
        {
            return;
        }

        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {
            return;
        }

        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) != null &&
            !EditorUtility.DisplayDialog(
                "Interaction Test Scene",
                "Interaction_TestScene already exists. Replace it?",
                "Replace",
                "Cancel"))
        {
            return;
        }

        EnsureFolder("Assets", "_Project");
        EnsureFolder("Assets/_Project", "Scenes");
        EnsureFolder("Assets/_Project", "Materials");
        EnsureFolder("Assets/_Project/Materials", "InteractionTest");

        MaterialPalette palette = CreateMaterials();
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        SceneManager.SetActiveScene(scene);

        CreateVisualOverrides();
        CreateLighting();
        CreateGround(palette);
        CreateManagers();

        PlayerInteractor interactor = CreatePlayer();
        PowerSetup power = CreatePowerPuzzle(palette);
        AlarmSetup alarm = CreateAlarmPuzzle(palette);
        PasswordSetup password = CreatePasswordPuzzle(palette);
        EscapeSetup escape = CreateEscapeArea(palette);
        CreateRuntimeLogger(interactor, power, alarm, password, escape);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, ScenePath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        EditorUtility.DisplayDialog(
            "Interaction Test Scene",
            "Created Interaction_TestScene with the official member 1 and member 2 runtime components. Build Settings were not changed.",
            "OK");
    }

    private static void CreateManagers()
    {
        GameManager gameManager = CreateRootManager<GameManager>("GameManager");
        CreateRootManager<TimerManager>("TimerManager");
        CreateRootManager<ObjectiveManager>("ObjectiveManager");
        CreateRootManager<ResultManager>("ResultManager");

        SerializedObject serializedGameManager = new SerializedObject(gameManager);
        SerializedProperty autoStart = serializedGameManager.FindProperty("startAutomatically");
        if (autoStart != null)
        {
            autoStart.boolValue = true;
            serializedGameManager.ApplyModifiedPropertiesWithoutUndo();
        }
    }

    private static PlayerInteractor CreatePlayer()
    {
        GameObject player = new GameObject("Player");
        player.tag = "Player";
        player.transform.position = PlayerStartPosition;
        player.transform.rotation = Quaternion.identity;

        CharacterController characterController = player.AddComponent<CharacterController>();
        characterController.height = 1.8f;
        characterController.radius = 0.35f;
        characterController.center = new Vector3(0f, 0.9f, 0f);
        characterController.stepOffset = 0.3f;

        KeyboardInteractInput keyboardInput = player.AddComponent<KeyboardInteractInput>();
        keyboardInput.interactKey = KeyCode.E;

        PlayerInteractor interactor = player.AddComponent<PlayerInteractor>();
        interactor.interactDistance = 8f;
        interactor.interactLayers = ~0;

        GameObject cameraObject = new GameObject("PlayerCamera");
        cameraObject.tag = "MainCamera";
        cameraObject.transform.SetParent(player.transform, false);
        cameraObject.transform.localPosition = new Vector3(0f, 1.6f, 0f);
        cameraObject.transform.localRotation = Quaternion.identity;
        cameraObject.transform.localScale = Vector3.one;

        Camera camera = cameraObject.AddComponent<Camera>();
        camera.nearClipPlane = 0.03f;
        camera.farClipPlane = 1000f;
        camera.fieldOfView = 65f;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.015f, 0.025f, 0.045f, 1f);

        HDAdditionalCameraData additionalCameraData = cameraObject.GetComponent<HDAdditionalCameraData>();
        if (additionalCameraData == null)
        {
            additionalCameraData = cameraObject.AddComponent<HDAdditionalCameraData>();
        }

        additionalCameraData.clearColorMode = HDAdditionalCameraData.ClearColorMode.Color;
        additionalCameraData.backgroundColorHDR = camera.backgroundColor;
        cameraObject.AddComponent<AudioListener>();

        interactor.playerCamera = camera;
        interactor.rayOrigin = cameraObject.transform;

        SimpleTestPlayerController controller = player.AddComponent<SimpleTestPlayerController>();
        controller.playerCamera = camera;
        controller.playerInteractor = interactor;
        controller.moveSpeed = 5f;
        controller.mouseSensitivity = 2f;

        return interactor;
    }

    private static PowerSetup CreatePowerPuzzle(MaterialPalette palette)
    {
        GameObject root = new GameObject("PowerPuzzleArea");
        PowerSequencePuzzle puzzle = root.AddComponent<PowerSequencePuzzle>();
        puzzle.puzzleId = GameManager.PowerPuzzle;
        puzzle.correctSequence = new string[] { "A", "C", "B" };

        CreatePanel(
            "PowerPanel",
            new Vector3(-7f, 1.5f, 5f),
            new Vector3(5.8f, 3f, 0.3f),
            palette.panel,
            root.transform);

        CreateWorldText(
            "PowerClue",
            "POWER: A -> C -> B",
            new Vector3(-7f, 3.45f, 4.72f),
            0.09f,
            root.transform);

        TextMesh status = CreateWorldText(
            "PowerStatus",
            "POWER: 0/3",
            new Vector3(-7f, 2.85f, 4.72f),
            0.075f,
            root.transform);

        SwitchController[] switches = new SwitchController[3];
        switches[0] = CreatePowerSwitch("A", new Vector3(-8.5f, 1.35f, 4.72f), puzzle, palette.power, root.transform);
        switches[1] = CreatePowerSwitch("C", new Vector3(-7f, 1.35f, 4.72f), puzzle, palette.power, root.transform);
        switches[2] = CreatePowerSwitch("B", new Vector3(-5.5f, 1.35f, 4.72f), puzzle, palette.power, root.transform);

        PowerSetup setup = new PowerSetup();
        setup.puzzle = puzzle;
        setup.switches = switches;
        setup.status = status;
        return setup;
    }

    private static AlarmSetup CreateAlarmPuzzle(MaterialPalette palette)
    {
        GameObject root = new GameObject("AlarmPuzzleArea");
        AlarmSequencePuzzle puzzle = root.AddComponent<AlarmSequencePuzzle>();
        puzzle.puzzleId = GameManager.AlarmPuzzle;
        puzzle.correctSequence = new string[] { "Red", "Blue", "Yellow", "Green" };

        CreatePanel(
            "AlarmPanel",
            new Vector3(0f, 1.5f, 11f),
            new Vector3(8f, 3f, 0.3f),
            palette.panel,
            root.transform);

        CreateWorldText(
            "AlarmClue",
            "ALARM: Red -> Blue -> Yellow -> Green",
            new Vector3(0f, 3.45f, 10.72f),
            0.065f,
            root.transform);

        TextMesh status = CreateWorldText(
            "AlarmStatus",
            "ALARM: 0/4",
            new Vector3(0f, 2.85f, 10.72f),
            0.075f,
            root.transform);

        ButtonController[] buttons = new ButtonController[4];
        buttons[0] = CreateAlarmButton("Red", new Vector3(-2.7f, 1.35f, 10.72f), puzzle, palette.alarmRed, root.transform);
        buttons[1] = CreateAlarmButton("Blue", new Vector3(-0.9f, 1.35f, 10.72f), puzzle, palette.alarmBlue, root.transform);
        buttons[2] = CreateAlarmButton("Yellow", new Vector3(0.9f, 1.35f, 10.72f), puzzle, palette.alarmYellow, root.transform);
        buttons[3] = CreateAlarmButton("Green", new Vector3(2.7f, 1.35f, 10.72f), puzzle, palette.alarmGreen, root.transform);

        AlarmSetup setup = new AlarmSetup();
        setup.puzzle = puzzle;
        setup.buttons = buttons;
        setup.status = status;
        return setup;
    }

    private static PasswordSetup CreatePasswordPuzzle(MaterialPalette palette)
    {
        GameObject root = new GameObject("PasswordPuzzleArea");
        KeypadController keypad = root.AddComponent<KeypadController>();
        keypad.puzzleId = GameManager.PasswordPuzzle;
        keypad.correctCode = "7426";

        CreatePanel(
            "PasswordPanel",
            new Vector3(7f, 2.15f, 17f),
            new Vector3(4.8f, 4.8f, 0.3f),
            palette.panel,
            root.transform);

        CreateWorldText(
            "PasswordClue",
            "PASSWORD: 7426 then Submit",
            new Vector3(7f, 4.95f, 16.72f),
            0.07f,
            root.transform);

        TextMesh status = CreateWorldText(
            "PasswordStatus",
            "PASSWORD:",
            new Vector3(7f, 4.35f, 16.72f),
            0.075f,
            root.transform);

        TextMesh display = CreateWorldText(
            "KeypadDisplay",
            string.Empty,
            new Vector3(7f, 3.72f, 16.72f),
            0.1f,
            root.transform);
        keypad.displayText = display;

        string[] labels = new string[]
        {
            "1", "2", "3",
            "4", "5", "6",
            "7", "8", "9",
            "Clear", "0", "Submit"
        };

        KeypadButton[] buttons = new KeypadButton[labels.Length];
        for (int i = 0; i < labels.Length; i++)
        {
            int row = i / 3;
            int column = i % 3;
            Vector3 position = new Vector3(
                6.15f + (column * 0.85f),
                3.05f - (row * 0.65f),
                16.72f);

            buttons[i] = CreateKeypadButton(labels[i], position, keypad, palette.keypad, root.transform);
        }

        PasswordSetup setup = new PasswordSetup();
        setup.keypad = keypad;
        setup.buttons = buttons;
        setup.status = status;
        return setup;
    }

    private static EscapeSetup CreateEscapeArea(MaterialPalette palette)
    {
        GameObject doorObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
        doorObject.name = "EscapeDoor";
        doorObject.transform.position = new Vector3(0f, 1.5f, 25f);
        doorObject.transform.localScale = new Vector3(4f, 3f, 0.45f);
        SetMaterial(doorObject, palette.doorLocked);

        DoorController door = doorObject.AddComponent<DoorController>();
        door.requiredPuzzleId = GameManager.PasswordPuzzle;
        door.autoUnlockWhenPuzzleSolved = true;
        door.isLocked = true;
        door.useRotation = false;
        door.openOffset = new Vector3(0f, 4f, 0f);
        door.promptText = "Open escape door";
        door.lockedPromptText = "Escape door locked";
        door.openPromptText = "Open escape door";
        door.closePromptText = "Close escape door";

        CreateWorldText(
            "EscapeClue",
            "ESCAPE: unlock after password",
            new Vector3(0f, 4f, 24.72f),
            0.08f,
            null);

        TextMesh status = CreateWorldText(
            "EscapeStatus",
            "ESCAPE: LOCKED",
            new Vector3(0f, 3.45f, 24.72f),
            0.075f,
            null);

        GameObject zoneObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
        zoneObject.name = "EscapeZone";
        zoneObject.transform.position = new Vector3(0f, 1f, 27.5f);
        zoneObject.transform.localScale = new Vector3(6f, 2f, 3f);
        SetMaterial(zoneObject, palette.escapeZone);

        BoxCollider zoneCollider = zoneObject.GetComponent<BoxCollider>();
        zoneCollider.isTrigger = true;

        Renderer zoneRenderer = zoneObject.GetComponent<Renderer>();
        if (zoneRenderer != null)
        {
            zoneRenderer.enabled = false;
        }

        EscapeZoneTrigger zone = zoneObject.AddComponent<EscapeZoneTrigger>();
        zone.requiredPuzzleId = GameManager.PasswordPuzzle;
        zone.triggerOnEnter = true;
        zone.triggerWhenDoorOpened = true;
        zone.escapeDoor = door;
        zone.requiredInteractorTag = "Player";
        zone.promptText = "Escape";

        EscapeSetup setup = new EscapeSetup();
        setup.door = door;
        setup.zone = zone;
        setup.status = status;
        return setup;
    }

    private static void CreateRuntimeLogger(
        PlayerInteractor interactor,
        PowerSetup power,
        AlarmSetup alarm,
        PasswordSetup password,
        EscapeSetup escape)
    {
        GameObject runtimeObject = new GameObject("InteractionTestRuntime");
        InteractionTestRuntime runtime = runtimeObject.AddComponent<InteractionTestRuntime>();
        runtime.playerInteractor = interactor;
        runtime.powerPuzzle = power.puzzle;
        runtime.alarmPuzzle = alarm.puzzle;
        runtime.keypad = password.keypad;
        runtime.escapeDoor = escape.door;
        runtime.escapeZone = escape.zone;
        runtime.powerSwitches = power.switches;
        runtime.alarmButtons = alarm.buttons;
        runtime.keypadButtons = password.buttons;
        runtime.powerStatus = power.status;
        runtime.alarmStatus = alarm.status;
        runtime.passwordStatus = password.status;
        runtime.escapeStatus = escape.status;
    }

    private static SwitchController CreatePowerSwitch(
        string switchId,
        Vector3 position,
        PowerSequencePuzzle puzzle,
        Material material,
        Transform parent)
    {
        GameObject switchObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
        switchObject.name = "PowerSwitch_" + switchId;
        switchObject.transform.SetParent(parent);
        switchObject.transform.position = position;
        switchObject.transform.localScale = new Vector3(0.8f, 1.1f, 0.4f);
        SetMaterial(switchObject, material);

        SwitchController controller = switchObject.AddComponent<SwitchController>();
        controller.switchId = switchId;
        controller.powerPuzzle = puzzle;
        controller.promptText = "Power switch " + switchId;

        CreateWorldText(
            switchObject.name + "_Label",
            switchId,
            position + new Vector3(0f, 0f, -0.24f),
            0.14f,
            parent);
        return controller;
    }

    private static ButtonController CreateAlarmButton(
        string buttonId,
        Vector3 position,
        AlarmSequencePuzzle puzzle,
        Material material,
        Transform parent)
    {
        GameObject buttonObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
        buttonObject.name = "AlarmButton_" + buttonId;
        buttonObject.transform.SetParent(parent);
        buttonObject.transform.position = position;
        buttonObject.transform.localScale = new Vector3(1.25f, 0.65f, 0.4f);
        SetMaterial(buttonObject, material);

        ButtonController controller = buttonObject.AddComponent<ButtonController>();
        controller.buttonId = buttonId;
        controller.alarmPuzzle = puzzle;
        controller.promptText = "Alarm button " + buttonId;

        CreateWorldText(
            buttonObject.name + "_Label",
            buttonId,
            position + new Vector3(0f, 0f, -0.24f),
            buttonId.Length > 5 ? 0.065f : 0.085f,
            parent);
        return controller;
    }

    private static KeypadButton CreateKeypadButton(
        string label,
        Vector3 position,
        KeypadController keypad,
        Material material,
        Transform parent)
    {
        GameObject buttonObject = GameObject.CreatePrimitive(PrimitiveType.Cube);
        buttonObject.name = "KeypadButton_" + label;
        buttonObject.transform.SetParent(parent);
        buttonObject.transform.position = position;
        buttonObject.transform.localScale = new Vector3(
            label.Length > 1 ? 0.75f : 0.55f,
            0.42f,
            0.3f);
        SetMaterial(buttonObject, material);

        KeypadButton button = buttonObject.AddComponent<KeypadButton>();
        button.keypad = keypad;
        button.promptText = "Keypad " + label;

        if (label == "Clear")
        {
            button.buttonType = KeypadButtonType.Clear;
        }
        else if (label == "Submit")
        {
            button.buttonType = KeypadButtonType.Submit;
        }
        else
        {
            button.buttonType = KeypadButtonType.Digit;
            button.digit = label;
        }

        CreateWorldText(
            buttonObject.name + "_Label",
            label,
            position + new Vector3(0f, 0f, -0.18f),
            label.Length > 1 ? 0.05f : 0.075f,
            parent);
        return button;
    }

    private static void CreatePanel(
        string name,
        Vector3 position,
        Vector3 scale,
        Material material,
        Transform parent)
    {
        GameObject panel = GameObject.CreatePrimitive(PrimitiveType.Cube);
        panel.name = name;
        panel.transform.SetParent(parent);
        panel.transform.position = position;
        panel.transform.localScale = scale;
        SetMaterial(panel, material);
    }

    private static TextMesh CreateWorldText(
        string name,
        string value,
        Vector3 position,
        float characterSize,
        Transform parent)
    {
        GameObject textObject = new GameObject(name);
        if (parent != null)
        {
            textObject.transform.SetParent(parent);
        }

        textObject.transform.position = position;
        FaceTextTowardPlayer(textObject.transform);

        TextMesh text = textObject.AddComponent<TextMesh>();
        text.text = value;
        text.anchor = TextAnchor.MiddleCenter;
        text.alignment = TextAlignment.Center;
        text.characterSize = characterSize;
        text.fontSize = 48;
        text.color = new Color(1f, 0.92f, 0.25f, 1f);

        if (!name.EndsWith("_Label"))
        {
            CreateTextBackdrop(name + "_Backdrop", value, characterSize, textObject.transform, parent);
        }

        return text;
    }

    private static void CreateTextBackdrop(
        string name,
        string value,
        float characterSize,
        Transform textTransform,
        Transform parent)
    {
        GameObject backdrop = GameObject.CreatePrimitive(PrimitiveType.Cube);
        backdrop.name = name;
        if (parent != null)
        {
            backdrop.transform.SetParent(parent);
        }

        backdrop.transform.position = textTransform.position + textTransform.forward * 0.04f;
        backdrop.transform.rotation = textTransform.rotation;

        float width = Mathf.Clamp(value.Length * characterSize * 0.72f + 0.4f, 1.2f, 8f);
        float height = Mathf.Max(characterSize * 2.4f + 0.15f, 0.45f);
        backdrop.transform.localScale = new Vector3(width, height, 0.04f);

        Collider collider = backdrop.GetComponent<Collider>();
        if (collider != null)
        {
            Object.DestroyImmediate(collider);
        }

        SetMaterial(backdrop, textBackdropMaterial);
    }

    private static void FaceTextTowardPlayer(Transform textTransform)
    {
        Vector3 forward = textTransform.position - PlayerStartPosition;
        forward.y = 0f;

        if (forward.sqrMagnitude > 0.001f)
        {
            textTransform.rotation = Quaternion.LookRotation(forward.normalized, Vector3.up);
        }
    }

    private static void CreateGround(MaterialPalette palette)
    {
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ground.name = "TestGround";
        ground.transform.position = new Vector3(0f, -0.1f, 10f);
        ground.transform.localScale = new Vector3(42f, 0.2f, 46f);
        SetMaterial(ground, palette.ground);
    }

    private static void CreateLighting()
    {
        GameObject lightObject = new GameObject("TestDirectionalLight");
        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Directional;
        light.intensity = 0.5f;
        lightObject.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
    }

    private static void CreateVisualOverrides()
    {
        VolumeProfile profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(VisualProfilePath);
        if (profile == null)
        {
            profile = ScriptableObject.CreateInstance<VolumeProfile>();
            profile.name = "InteractionTest_VisualOverrides";
            AssetDatabase.CreateAsset(profile, VisualProfilePath);
        }

        Fog fog = GetOrAddVolumeComponent<Fog>(profile);
        fog.enabled.Override(false);
        fog.enableVolumetricFog.Override(false);

        Exposure exposure = GetOrAddVolumeComponent<Exposure>(profile);
        exposure.mode.Override(ExposureMode.Fixed);
        exposure.fixedExposure.Override(0f);

        VisualEnvironment environment = GetOrAddVolumeComponent<VisualEnvironment>(profile);
        environment.skyType.Override(0);

        EditorUtility.SetDirty(fog);
        EditorUtility.SetDirty(exposure);
        EditorUtility.SetDirty(environment);
        EditorUtility.SetDirty(profile);

        GameObject volumeObject = new GameObject("InteractionTestVisualOverrides");
        Volume volume = volumeObject.AddComponent<Volume>();
        volume.isGlobal = true;
        volume.priority = 1000f;
        volume.weight = 1f;
        volume.sharedProfile = profile;
    }

    private static T GetOrAddVolumeComponent<T>(VolumeProfile profile) where T : VolumeComponent
    {
        T component;
        if (!profile.TryGet<T>(out component))
        {
            component = profile.Add<T>(true);
            AssetDatabase.AddObjectToAsset(component, profile);
        }

        return component;
    }

    private static MaterialPalette CreateMaterials()
    {
        MaterialPalette palette = new MaterialPalette();
        palette.ground = CreateOrUpdateMaterial("InteractionTest_Ground", new Color(0.04f, 0.08f, 0.14f));
        palette.panel = CreateOrUpdateMaterial("InteractionTest_Panel", new Color(0.12f, 0.16f, 0.22f));
        palette.power = CreateOrUpdateMaterial("InteractionTest_Power", new Color(0.1f, 0.45f, 0.9f));
        palette.alarmRed = CreateOrUpdateMaterial("InteractionTest_AlarmRed", new Color(0.9f, 0.08f, 0.08f));
        palette.alarmBlue = CreateOrUpdateMaterial("InteractionTest_AlarmBlue", new Color(0.08f, 0.3f, 0.95f));
        palette.alarmYellow = CreateOrUpdateMaterial("InteractionTest_AlarmYellow", new Color(0.95f, 0.7f, 0.05f));
        palette.alarmGreen = CreateOrUpdateMaterial("InteractionTest_AlarmGreen", new Color(0.08f, 0.75f, 0.25f));
        palette.keypad = CreateOrUpdateMaterial("InteractionTest_Keypad", new Color(0.18f, 0.42f, 0.75f));
        palette.doorLocked = CreateOrUpdateMaterial("InteractionTest_Door", new Color(0.6f, 0.08f, 0.08f));
        palette.escapeZone = CreateOrUpdateMaterial("InteractionTest_EscapeZone", new Color(0.08f, 0.7f, 0.25f));
        palette.textBackdrop = CreateOrUpdateMaterial("InteractionTest_TextBackdrop", new Color(0.008f, 0.012f, 0.025f));
        textBackdropMaterial = palette.textBackdrop;
        return palette;
    }

    private static Material CreateOrUpdateMaterial(string assetName, Color color)
    {
        string path = MaterialFolder + "/" + assetName + ".mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        Shader shader = Shader.Find("HDRP/Unlit") ?? Shader.Find("HDRP/Lit");

        if (shader == null)
        {
            throw new System.InvalidOperationException(
                "Interaction test scene requires the HDRP/Unlit or HDRP/Lit shader.");
        }

        if (material == null)
        {
            material = new Material(shader);
            AssetDatabase.CreateAsset(material, path);
        }
        else
        {
            material.shader = shader;
        }

        if (material.HasProperty("_UnlitColor"))
        {
            material.SetColor("_UnlitColor", color);
        }
        if (material.HasProperty("_BaseColor"))
        {
            material.SetColor("_BaseColor", color);
        }
        if (material.HasProperty("_Color"))
        {
            material.SetColor("_Color", color);
        }

        EditorUtility.SetDirty(material);
        return material;
    }

    private static void SetMaterial(GameObject target, Material material)
    {
        Renderer renderer = target.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.sharedMaterial = material;
        }
    }

    private static T CreateRootManager<T>(string name) where T : Component
    {
        GameObject managerObject = new GameObject(name);
        return managerObject.AddComponent<T>();
    }

    private static bool ValidateRequiredScripts()
    {
        string missing;

        if (ValidateScript("Assets/_Project/Scripts/Core/GameManager.cs", typeof(GameManager), out missing) &&
            ValidateScript("Assets/_Project/Scripts/Core/TimerManager.cs", typeof(TimerManager), out missing) &&
            ValidateScript("Assets/_Project/Scripts/Core/ObjectiveManager.cs", typeof(ObjectiveManager), out missing) &&
            ValidateScript("Assets/_Project/Scripts/Core/ResultManager.cs", typeof(ResultManager), out missing) &&
            ValidateScript("Assets/_Project/Scripts/Interaction/PlayerInteractor.cs", typeof(PlayerInteractor), out missing) &&
            ValidateScript("Assets/_Project/Scripts/Interaction/KeyboardInteractInput.cs", typeof(KeyboardInteractInput), out missing) &&
            ValidateScript("Assets/_Project/Scripts/Interaction/PowerSequencePuzzle.cs", typeof(PowerSequencePuzzle), out missing) &&
            ValidateScript("Assets/_Project/Scripts/Interaction/SwitchController.cs", typeof(SwitchController), out missing) &&
            ValidateScript("Assets/_Project/Scripts/Interaction/AlarmSequencePuzzle.cs", typeof(AlarmSequencePuzzle), out missing) &&
            ValidateScript("Assets/_Project/Scripts/Interaction/ButtonController.cs", typeof(ButtonController), out missing) &&
            ValidateScript("Assets/_Project/Scripts/Interaction/KeypadController.cs", typeof(KeypadController), out missing) &&
            ValidateScript("Assets/_Project/Scripts/Interaction/KeypadButton.cs", typeof(KeypadButton), out missing) &&
            ValidateScript("Assets/_Project/Scripts/Interaction/DoorController.cs", typeof(DoorController), out missing) &&
            ValidateScript("Assets/_Project/Scripts/Interaction/EscapeZoneTrigger.cs", typeof(EscapeZoneTrigger), out missing) &&
            ValidateScript("Assets/_Project/Scripts/InteractionTest/SimpleTestPlayerController.cs", typeof(SimpleTestPlayerController), out missing) &&
            ValidateScript("Assets/_Project/Scripts/InteractionTest/InteractionTestRuntime.cs", typeof(InteractionTestRuntime), out missing))
        {
            return true;
        }

        Debug.LogError("[InteractionTestSceneBuilder] Missing or invalid required script: " + missing);
        EditorUtility.DisplayDialog(
            "Interaction Test Scene",
            "Cannot create the test scene because this script is missing or invalid:\n" + missing,
            "OK");
        return false;
    }

    private static bool ValidateScript(string path, System.Type expectedType, out string missing)
    {
        missing = path;
        MonoScript script = AssetDatabase.LoadAssetAtPath<MonoScript>(path);
        return script != null && script.GetClass() == expectedType;
    }

    private static void EnsureFolder(string parent, string name)
    {
        string path = parent + "/" + name;
        if (!AssetDatabase.IsValidFolder(path))
        {
            AssetDatabase.CreateFolder(parent, name);
        }
    }
}
