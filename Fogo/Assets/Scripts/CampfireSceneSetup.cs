using UnityEngine;

#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

/// <summary>
/// Keeps the campfire demonstration intentionally simple:
/// one VFX Graph flame, one dark ground plane and one warm point light.
/// </summary>
[ExecuteAlways]
[DisallowMultipleComponent]
public sealed class CampfireSceneSetup : MonoBehaviour
{
    private const string EnvironmentName = "Campfire_Minimal";

    private Light fireLight;
    private float flickerSeed;

    private void OnEnable()
    {
        EnsureScene();
    }

    private void Awake()
    {
        EnsureScene();
    }

    private void Update()
    {
        if (!Application.isPlaying || fireLight == null)
            return;

        float flicker = Mathf.PerlinNoise(Time.time * 7.5f, flickerSeed);
        fireLight.intensity = Mathf.Lerp(1.8f, 2.55f, flicker);
        fireLight.range = Mathf.Lerp(3.9f, 4.8f, 1f - flicker);
    }

    private void EnsureScene()
    {
        Transform environment = transform.Find(EnvironmentName);

        if (environment == null)
        {
            // Remove older generated layouts so only the minimal setup remains.
            RemoveGenerated("Campfire_Environment");
            RemoveGenerated("Campfire_Environment_v2");
            RemoveGenerated("Campfire_Environment_v3");

            flickerSeed = Random.Range(0f, 100f);
            GameObject root = new GameObject(EnvironmentName);
            root.transform.SetParent(transform, false);
            environment = root.transform;

            BuildGround(environment);
            BuildFireLight(environment);

#if UNITY_EDITOR
            if (!Application.isPlaying && gameObject.scene.IsValid())
                EditorSceneManager.MarkSceneDirty(gameObject.scene);
#endif
        }
        else
        {
            fireLight = environment.GetComponentInChildren<Light>();
        }

        ConfigureSceneLighting();
        ConfigureCamera();
        DisableTemplateCube();
        PositionVfxGraph();
    }

    private void RemoveGenerated(string objectName)
    {
        Transform oldEnvironment = transform.Find(objectName);
        if (oldEnvironment == null)
            return;

        if (Application.isPlaying)
            Destroy(oldEnvironment.gameObject);
        else
            DestroyImmediate(oldEnvironment.gameObject);
    }

    private static void ConfigureSceneLighting()
    {
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.075f, 0.085f, 0.12f);
        RenderSettings.ambientIntensity = 0.8f;

        Light[] lights = Object.FindObjectsByType<Light>(FindObjectsSortMode.None);
        foreach (Light sceneLight in lights)
        {
            if (sceneLight == null || sceneLight.type != LightType.Directional)
                continue;

            sceneLight.color = new Color(0.58f, 0.65f, 0.82f);
            sceneLight.intensity = 0.28f;
            sceneLight.transform.rotation = Quaternion.Euler(38f, -28f, 0f);
            break;
        }
    }

    private static void ConfigureCamera()
    {
        Camera camera = Camera.main;
        if (camera == null)
            camera = Object.FindAnyObjectByType<Camera>();

        if (camera == null)
            return;

        Vector3 target = new Vector3(0f, 0.72f, 0f);
        camera.transform.position = new Vector3(0f, 2.05f, -4.8f);
        camera.transform.rotation = Quaternion.LookRotation(target - camera.transform.position);
        camera.fieldOfView = 42f;
        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.012f, 0.018f, 0.035f);
    }

    private static void DisableTemplateCube()
    {
        GameObject cube = GameObject.Find("Cube");
        if (cube != null)
            cube.SetActive(false);
    }

    private static void PositionVfxGraph()
    {
        GameObject graphObject = GameObject.Find("New VFX");
        if (graphObject == null)
            return;

        graphObject.transform.position = new Vector3(0f, 0.12f, 0f);
        graphObject.transform.rotation = Quaternion.identity;
        graphObject.transform.localScale = Vector3.one;
    }

    private static void BuildGround(Transform parent)
    {
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.SetParent(parent, false);
        ground.transform.localPosition = new Vector3(0f, -0.08f, 0f);
        ground.transform.localRotation = Quaternion.identity;
        ground.transform.localScale = new Vector3(2.5f, 1f, 2.5f);

        Collider groundCollider = ground.GetComponent<Collider>();
        if (groundCollider != null)
        {
            if (Application.isPlaying)
                Object.Destroy(groundCollider);
            else
                Object.DestroyImmediate(groundCollider);
        }

        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null)
            shader = Shader.Find("Standard");

        if (shader == null)
        {
            Debug.LogError("Could not find a compatible shader for the campfire ground.");
            return;
        }

        Material groundMaterial = new Material(shader);
        groundMaterial.name = "Campfire Ground Material";

        Color groundColor = new Color(0.055f, 0.065f, 0.07f);
        if (groundMaterial.HasProperty("_BaseColor"))
            groundMaterial.SetColor("_BaseColor", groundColor);
        if (groundMaterial.HasProperty("_Color"))
            groundMaterial.SetColor("_Color", groundColor);
        if (groundMaterial.HasProperty("_Smoothness"))
            groundMaterial.SetFloat("_Smoothness", 0.12f);

        Renderer groundRenderer = ground.GetComponent<Renderer>();
        if (groundRenderer != null)
            groundRenderer.sharedMaterial = groundMaterial;
    }

    private void BuildFireLight(Transform parent)
    {
        GameObject lightObject = new GameObject("Fire Glow");
        lightObject.transform.SetParent(parent, false);
        lightObject.transform.localPosition = new Vector3(0f, 0.55f, 0f);

        fireLight = lightObject.AddComponent<Light>();
        fireLight.type = LightType.Point;
        fireLight.color = new Color(1f, 0.39f, 0.09f);
        fireLight.intensity = 2.2f;
        fireLight.range = 4.5f;
        fireLight.shadows = LightShadows.None;
    }
}
