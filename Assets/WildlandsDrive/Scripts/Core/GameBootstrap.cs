using UnityEngine;

[DisallowMultipleComponent]
public class GameBootstrap : MonoBehaviour
{
    [Header("Optional audio")]
    [Tooltip("A recorded engine loop. Leave empty to use the built-in synthetic placeholder sound.")]
    public AudioClip engineClip;

    [Header("World")]
    public int forestTreeCount = 220;

    private void Start()
    {
        BuildGame();
    }

    private void BuildGame()
    {
        if (FindObjectOfType<CarController>() != null) return;

        GameObject worldObject = new GameObject("Wildland World");
        MountainWorldBuilder world = worldObject.AddComponent<MountainWorldBuilder>();
        world.treeCount = forestTreeCount;
        world.Build();

        CreateSun();
        CarController car = CreateCar(world);
        Camera gameCamera = CreateCamera(car.transform);

        CarCamera cameraRig = gameCamera.GetComponent<CarCamera>();
        CarInput input = car.gameObject.AddComponent<CarInput>();
        input.Initialize(car, cameraRig);

        EngineAudio engineAudio = car.gameObject.AddComponent<EngineAudio>();
        engineAudio.Initialize(car, engineClip);

        DrivingHUD hud = gameCamera.gameObject.AddComponent<DrivingHUD>();
        hud.Initialize(car);
    }

    private void CreateSun()
    {
        GameObject sunObject = new GameObject("Sun Light");
        Light sun = sunObject.AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 1.1f;
        sun.shadows = LightShadows.Soft;

        DayNightCycle cycle = sunObject.AddComponent<DayNightCycle>();
        cycle.Initialize(sun);

        RenderSettings.ambientMode =
            UnityEngine.Rendering.AmbientMode.Flat;

        RenderSettings.ambientLight =
            new Color(0.48f, 0.52f, 0.58f);
    }

    private CarController CreateCar(MountainWorldBuilder world)
    {
        float startX = -world.worldSize * 0.35f;
        float startZ = world.GetRoadZ(startX);
        float groundY = world.GetHeight(startX, startZ);

        GameObject carObject =
            new GameObject("Player Car - Prototype");

        carObject.transform.position =
            new Vector3(startX, groundY + 0.35f, startZ);

        carObject.transform.rotation =
            Quaternion.LookRotation(Vector3.right, Vector3.up);

        Rigidbody body = carObject.AddComponent<Rigidbody>();
        body.mass = 1450f;
        body.drag = 0.03f;
        body.angularDrag = 0.5f;

        BoxCollider bodyCollider =
            carObject.AddComponent<BoxCollider>();

        bodyCollider.center = new Vector3(0f, 0.9f, 0f);
        bodyCollider.size = new Vector3(1.9f, 0.75f, 4.1f);

        Material bodyMaterial =
            CreateMaterial(new Color(0.92f, 0.28f, 0.07f));

        Material glassMaterial =
            CreateMaterial(new Color(0.08f, 0.14f, 0.19f));

        Material tyreMaterial =
            CreateMaterial(new Color(0.025f, 0.025f, 0.03f));

        CreateVisualBox(
            carObject.transform,
            "Car Body",
            new Vector3(0f, 0.92f, 0f),
            new Vector3(1.9f, 0.62f, 4.1f),
            bodyMaterial
        );

        CreateVisualBox(
            carObject.transform,
            "Cabin",
            new Vector3(0f, 1.48f, -0.25f),
            new Vector3(1.55f, 0.62f, 1.9f),
            glassMaterial
        );

        Vector3[] wheelPositions =
        {
            new Vector3(-0.92f, 0.43f, 1.35f),
            new Vector3( 0.92f, 0.43f, 1.35f),
            new Vector3(-0.92f, 0.43f,-1.35f),
            new Vector3( 0.92f, 0.43f,-1.35f)
        };

        WheelCollider[] wheelColliders =
            new WheelCollider[4];

        Transform[] wheelVisuals =
            new Transform[4];

        for (int i = 0; i < 4; i++)
        {
            GameObject wheelObject =
                new GameObject("Wheel Collider " + (i + 1));

            wheelObject.transform.SetParent(
                carObject.transform,
                false
            );

            wheelObject.transform.localPosition =
                wheelPositions[i];

            WheelCollider wheel =
                wheelObject.AddComponent<WheelCollider>();

            wheel.radius = 0.43f;
            wheel.suspensionDistance = 0.25f;
            wheel.mass = 25f;
            wheel.wheelDampingRate = 1.2f;

            JointSpring spring = wheel.suspensionSpring;
            spring.spring = 35000f;
            spring.damper = 4500f;
            spring.targetPosition = 0.5f;
            wheel.suspensionSpring = spring;

            wheelColliders[i] = wheel;

            GameObject visual =
                GameObject.CreatePrimitive(PrimitiveType.Cylinder);

            visual.name = "Wheel Visual " + (i + 1);

            visual.transform.SetParent(
                carObject.transform,
                false
            );

            visual.transform.localScale =
                new Vector3(0.32f, 0.43f, 0.43f);

            visual.transform.localRotation =
                Quaternion.Euler(0f, 0f, 90f);

            visual.GetComponent<Renderer>().sharedMaterial =
                tyreMaterial;

            Collider visualCollider =
                visual.GetComponent<Collider>();

            if (visualCollider != null)
                Destroy(visualCollider);

            wheelVisuals[i] = visual.transform;
        }

        CarController controller =
            carObject.AddComponent<CarController>();

        controller.Initialize(wheelColliders, wheelVisuals);

        return controller;
    }

    private Camera CreateCamera(Transform target)
    {
        Camera camera = Camera.main;

        if (camera == null)
        {
            GameObject cameraObject =
                new GameObject("Main Camera");

            cameraObject.tag = "MainCamera";

            camera = cameraObject.AddComponent<Camera>();
            cameraObject.AddComponent<AudioListener>();
        }
        else if (camera.GetComponent<AudioListener>() == null)
        {
            camera.gameObject.AddComponent<AudioListener>();
        }

        camera.transform.position =
            target.position + new Vector3(0f, 4f, -8f);

        CarCamera rig = camera.GetComponent<CarCamera>();

        if (rig == null)
            rig = camera.gameObject.AddComponent<CarCamera>();

        rig.Initialize(target);

        return camera;
    }

    private static void CreateVisualBox(
        Transform parent,
        string objectName,
        Vector3 localPosition,
        Vector3 localScale,
        Material material)
    {
        GameObject box =
            GameObject.CreatePrimitive(PrimitiveType.Cube);

        box.name = objectName;

        box.transform.SetParent(parent, false);
        box.transform.localPosition = localPosition;
        box.transform.localScale = localScale;

        box.GetComponent<Renderer>().sharedMaterial = material;

        Collider collider = box.GetComponent<Collider>();

        if (collider != null)
            Destroy(collider);
    }

    private static Material CreateMaterial(Color color)
    {
        Shader shader =
            Shader.Find("Universal Render Pipeline/Lit");

        if (shader == null)
            shader = Shader.Find("Standard");

        if (shader == null)
            shader = Shader.Find("Unlit/Color");

        Material material = new Material(shader);
        material.color = color;

        return material;
    }
}