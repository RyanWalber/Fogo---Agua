using UnityEngine;

#if UNITY_EDITOR
using UnityEditor.SceneManagement;
#endif

/// <summary>
/// Builds a small, self-contained campfire demonstration in the sample scene.
/// The Visual Effect Graph remains the main VFX asset; these particle systems
/// add supporting flame detail, smoke and embers using the supplied flipbooks.
/// </summary>
[ExecuteAlways]
[DisallowMultipleComponent]
public sealed class CampfireSceneSetup : MonoBehaviour
{
    [Header("Flipbook textures")]
    public Texture2D flameTexture;
    public Texture2D smallFlameTexture;
    public Texture2D smokeTexture;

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
        fireLight.intensity = Mathf.Lerp(1.75f, 2.55f, flicker);
        fireLight.range = Mathf.Lerp(4.2f, 5.1f, 1f - flicker);
    }

    private void EnsureScene()
    {
        Transform existing = transform.Find("Campfire_Environment_v2");
        if (existing != null)
        {
            fireLight = existing.GetComponentInChildren<Light>();
            return;
        }

        // Rebuild the first generated version so old opaque particle materials
        // and oversized smoke particles are not left in the scene.
        Transform previous = transform.Find("Campfire_Environment");
        if (previous != null)
        {
            if (Application.isPlaying)
                Destroy(previous.gameObject);
            else
                DestroyImmediate(previous.gameObject);
        }

        flickerSeed = Random.Range(0f, 100f);
        GameObject environment = new GameObject("Campfire_Environment_v2");
        environment.transform.SetParent(transform, false);

        ConfigureSceneLighting();
        ConfigureCamera();
        DisableTemplateCube();
        PositionVfxGraph();

        BuildGround(environment.transform);
        BuildFirewood(environment.transform);
        BuildStones(environment.transform);
        BuildFlames(environment.transform);
        BuildSmoke(environment.transform);
        BuildEmbers(environment.transform);
        BuildFireLight(environment.transform);

#if UNITY_EDITOR
        if (!Application.isPlaying && gameObject.scene.IsValid())
            EditorSceneManager.MarkSceneDirty(gameObject.scene);
#endif
    }

    private static void ConfigureSceneLighting()
    {
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.075f, 0.085f, 0.12f);
        RenderSettings.ambientIntensity = 0.8f;

        Light sun = Object.FindAnyObjectByType<Light>();
        if (sun != null && sun.type == LightType.Directional)
        {
            sun.color = new Color(0.58f, 0.65f, 0.82f);
            sun.intensity = 0.28f;
            sun.transform.rotation = Quaternion.Euler(38f, -28f, 0f);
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
        camera.transform.position = new Vector3(0f, 2.45f, -6.1f);
        camera.transform.rotation = Quaternion.LookRotation(target - camera.transform.position);
        camera.fieldOfView = 40f;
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
        graphObject.transform.localScale = Vector3.one * 0.72f;
    }

    private static Material CreateLitMaterial(string name, Color color, float metallic = 0f)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null)
            shader = Shader.Find("Standard");

        Material material = new Material(shader);
        material.name = name;

        if (material.HasProperty("_BaseColor"))
            material.SetColor("_BaseColor", color);
        if (material.HasProperty("_Color"))
            material.SetColor("_Color", color);
        if (material.HasProperty("_Metallic"))
            material.SetFloat("_Metallic", metallic);
        if (material.HasProperty("_Smoothness"))
            material.SetFloat("_Smoothness", 0.24f);

        return material;
    }

    private static Material CreateParticleMaterial(string name, Texture2D texture)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (shader == null)
            shader = Shader.Find("Particles/Standard Unlit");
        if (shader == null)
            shader = Shader.Find("Universal Render Pipeline/Unlit");

        if (shader == null)
        {
            Debug.LogError("No compatible particle shader was found for " + name + ".");
            return null;
        }

        Material material = new Material(shader);
        material.name = name;

        if (texture != null)
        {
            material.mainTexture = texture;
            if (material.HasProperty("_BaseMap"))
                material.SetTexture("_BaseMap", texture);
            if (material.HasProperty("_MainTex"))
                material.SetTexture("_MainTex", texture);
        }

        if (material.HasProperty("_BaseColor"))
            material.SetColor("_BaseColor", Color.white);
        if (material.HasProperty("_Color"))
            material.SetColor("_Color", Color.white);

        // Flipbook textures contain an alpha channel. The particle shader must
        // use transparent alpha blending or the unused atlas pixels render black.
        if (material.HasProperty("_Surface"))
            material.SetFloat("_Surface", 1f);
        if (material.HasProperty("_Blend"))
            material.SetFloat("_Blend", 0f); // Alpha
        if (material.HasProperty("_AlphaClip"))
            material.SetFloat("_AlphaClip", 0f);
        if (material.HasProperty("_SrcBlend"))
            material.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
        if (material.HasProperty("_DstBlend"))
            material.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        if (material.HasProperty("_SrcBlendAlpha"))
            material.SetFloat("_SrcBlendAlpha", (float)UnityEngine.Rendering.BlendMode.One);
        if (material.HasProperty("_DstBlendAlpha"))
            material.SetFloat("_DstBlendAlpha", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        if (material.HasProperty("_ZWrite"))
            material.SetFloat("_ZWrite", 0f);
        if (material.HasProperty("_Mode"))
            material.SetFloat("_Mode", 2f);

        material.DisableKeyword("_ALPHATEST_ON");
        material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        material.DisableKeyword("_ALPHAMODULATE_ON");
        material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        material.EnableKeyword("_ALPHABLEND_ON");
        material.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;

        return material;
    }

    private static GameObject CreatePrimitive(string name, PrimitiveType type, Transform parent,
        Vector3 position, Vector3 scale, Quaternion rotation, Material material)
    {
        GameObject item = GameObject.CreatePrimitive(type);
        item.name = name;
        item.transform.SetParent(parent, false);
        item.transform.localPosition = position;
        item.transform.localRotation = rotation;
        item.transform.localScale = scale;

        Collider collider = item.GetComponent<Collider>();
        if (collider != null)
        {
            if (Application.isPlaying)
                Object.Destroy(collider);
            else
                Object.DestroyImmediate(collider);
        }

        Renderer renderer = item.GetComponent<Renderer>();
        if (renderer != null)
            renderer.sharedMaterial = material;

        return item;
    }

    private static void BuildGround(Transform parent)
    {
        Material ground = CreateLitMaterial("Campfire Ground", new Color(0.055f, 0.065f, 0.07f));
        CreatePrimitive("Ground", PrimitiveType.Plane, parent,
            new Vector3(0f, -0.08f, 0f), new Vector3(2.5f, 1f, 2.5f),
            Quaternion.identity, ground);

        Material ash = CreateLitMaterial("Fire Pit Ash", new Color(0.09f, 0.075f, 0.06f));
        CreatePrimitive("Ash Bed", PrimitiveType.Cylinder, parent,
            new Vector3(0f, -0.015f, 0f), new Vector3(0.78f, 0.035f, 0.78f),
            Quaternion.identity, ash);
    }

    private static void BuildFirewood(Transform parent)
    {
        Material wood = CreateLitMaterial("Firewood", new Color(0.19f, 0.085f, 0.035f));
        Material cutWood = CreateLitMaterial("Cut Wood", new Color(0.34f, 0.17f, 0.075f));

        CreateLog(parent, wood, cutWood, -24f, new Vector3(0f, 0.12f, 0f));
        CreateLog(parent, wood, cutWood, 24f, new Vector3(0f, 0.19f, 0.02f));
        CreateLog(parent, wood, cutWood, 88f, new Vector3(0f, 0.25f, 0f));
    }

    private static void CreateLog(Transform parent, Material wood, Material cutWood,
        float angle, Vector3 position)
    {
        Vector3 direction = new Vector3(Mathf.Cos(angle * Mathf.Deg2Rad), 0f,
            Mathf.Sin(angle * Mathf.Deg2Rad));
        Quaternion rotation = Quaternion.LookRotation(direction) * Quaternion.Euler(90f, 0f, 0f);

        GameObject log = CreatePrimitive("Firewood Log", PrimitiveType.Cylinder, parent,
            position, new Vector3(0.14f, 0.72f, 0.14f), rotation, wood);

        CreatePrimitive("Log End", PrimitiveType.Cylinder, log.transform,
            new Vector3(0f, 0.49f, 0f), new Vector3(1.01f, 0.035f, 1.01f),
            Quaternion.identity, cutWood);
    }

    private static void BuildStones(Transform parent)
    {
        Material stone = CreateLitMaterial("Fire Pit Stones", new Color(0.16f, 0.17f, 0.18f), 0.08f);
        for (int i = 0; i < 9; i++)
        {
            float angle = i * Mathf.PI * 2f / 9f;
            Vector3 position = new Vector3(Mathf.Cos(angle) * 0.64f, 0.045f,
                Mathf.Sin(angle) * 0.64f);
            Vector3 scale = new Vector3(0.17f, 0.11f, 0.14f);
            scale *= 0.85f + (i % 3) * 0.12f;
            CreatePrimitive("Fire Pit Stone", PrimitiveType.Sphere, parent,
                position, scale, Quaternion.Euler(i * 13f, i * 29f, i * 7f), stone);
        }
    }

    private void BuildFlames(Transform parent)
    {
        // A compact central flame layer with a softer, smaller inner layer.
        CreateFlipbookParticles("Main Flames", parent, flameTexture, 16, 4,
            10f, new Vector2(1.2f, 1.8f), new Vector2(0.48f, 0.72f),
            new Color(1f, 0.78f, 0.22f, 0.96f), 0.09f, 12f, 0.10f, 0.055f, 0.58f);

        CreateFlipbookParticles("Inner Flames", parent, smallFlameTexture, 16, 4,
            8f, new Vector2(0.95f, 1.5f), new Vector2(0.30f, 0.48f),
            new Color(1f, 0.42f, 0.055f, 0.92f), 0.065f, 9f, 0.075f, 0.04f, 0.42f);
    }

    private void BuildSmoke(Transform parent)
    {
        // Smoke is deliberately sparse, narrow and pale: it should drift,
        // not form a tower of large square cards above the flames.
        CreateFlipbookParticles("Smoke", parent, smokeTexture, 8, 8,
            0.9f, new Vector2(2.6f, 3.5f), new Vector2(0.22f, 0.36f),
            new Color(0.58f, 0.61f, 0.66f, 0.28f), 0.075f, 11f, 0.075f, 0.035f, 0.15f,
            true);
    }

    private static void BuildEmbers(Transform parent)
    {
        GameObject go = new GameObject("Floating Embers");
        go.transform.SetParent(parent, false);
        go.transform.localPosition = new Vector3(0f, 0.22f, 0f);

        ParticleSystem ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.loop = true;
        main.playOnAwake = true;
        main.duration = 5f;
        main.maxParticles = 70;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.45f, 1.35f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.7f, 1.9f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.018f, 0.045f);
        main.startColor = new ParticleSystem.MinMaxGradient(
            new Color(1f, 0.55f, 0.08f, 1f), new Color(1f, 0.9f, 0.35f, 1f));
        main.gravityModifier = 0.22f;

        var emission = ps.emission;
        emission.rateOverTime = 8f;

        var shape = ps.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 22f;
        shape.radius = 0.2f;
        shape.radiusThickness = 0.25f;

        var noise = ps.noise;
        noise.enabled = true;
        noise.strength = 0.18f;
        noise.frequency = 0.55f;

        var renderer = ps.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        renderer.material = CreateParticleMaterial("Ember Material", null);
        renderer.sortingFudge = 1f;
    }

    private static void CreateFlipbookParticles(string name, Transform parent, Texture2D texture,
        int columns, int rows, float rate, Vector2 lifetime, Vector2 size, Color tint,
        float coneRadius, float coneAngle, float noiseStrength, float lateralSpeed,
        float upwardSpeed, bool isSmoke = false)
    {
        if (texture == null)
            return;

        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = new Vector3(0f, isSmoke ? 0.62f : 0.16f, 0f);

        ParticleSystem ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.loop = true;
        main.playOnAwake = true;
        main.duration = 5f;
        main.maxParticles = isSmoke ? 16 : 80;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.startLifetime = new ParticleSystem.MinMaxCurve(lifetime.x, lifetime.y);
        main.startSpeed = new ParticleSystem.MinMaxCurve(isSmoke ? 0.08f : 0.18f,
            isSmoke ? 0.22f : 0.55f);
        main.startSize = new ParticleSystem.MinMaxCurve(size.x, size.y);
        main.startColor = tint;
        main.gravityModifier = 0f;

        var emission = ps.emission;
        emission.rateOverTime = rate;

        var shape = ps.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = coneAngle;
        shape.radius = coneRadius;
        shape.radiusThickness = isSmoke ? 0.02f : 0.10f;

        var velocity = ps.velocityOverLifetime;
        velocity.enabled = true;
        velocity.space = ParticleSystemSimulationSpace.Local;
        velocity.x = new ParticleSystem.MinMaxCurve(-lateralSpeed, lateralSpeed);
        velocity.y = new ParticleSystem.MinMaxCurve(upwardSpeed * 0.65f, upwardSpeed);
        velocity.z = new ParticleSystem.MinMaxCurve(-lateralSpeed, lateralSpeed);

        var noise = ps.noise;
        noise.enabled = true;
        noise.strength = noiseStrength;
        noise.frequency = isSmoke ? 0.22f : 0.62f;
        noise.scrollSpeed = 0.22f;
        noise.damping = true;

        var sizeOverLife = ps.sizeOverLifetime;
        sizeOverLife.enabled = true;
        sizeOverLife.size = new ParticleSystem.MinMaxCurve(1f,
            new AnimationCurve(
                new Keyframe(0f, isSmoke ? 0.45f : 0.55f),
                new Keyframe(0.35f, isSmoke ? 0.85f : 1f),
                new Keyframe(1f, isSmoke ? 1.25f : 0.08f)));

        var colorOverLife = ps.colorOverLifetime;
        colorOverLife.enabled = true;
        Gradient gradient = new Gradient();
        if (isSmoke)
        {
            gradient.SetKeys(
                new[] {
                    new GradientColorKey(new Color(0.62f, 0.65f, 0.69f), 0f),
                    new GradientColorKey(new Color(0.38f, 0.41f, 0.45f), 1f)
                },
                new[] {
                    new GradientAlphaKey(0f, 0f),
                    new GradientAlphaKey(0.22f, 0.2f),
                    new GradientAlphaKey(0.14f, 0.72f),
                    new GradientAlphaKey(0f, 1f)
                });
        }
        else
        {
            gradient.SetKeys(
                new[] {
                    new GradientColorKey(new Color(1f, 0.92f, 0.28f), 0f),
                    new GradientColorKey(new Color(1f, 0.35f, 0.025f), 0.72f),
                    new GradientColorKey(new Color(0.45f, 0.055f, 0.01f), 1f)
                },
                new[] {
                    new GradientAlphaKey(0f, 0f),
                    new GradientAlphaKey(1f, 0.12f),
                    new GradientAlphaKey(0.85f, 0.72f),
                    new GradientAlphaKey(0f, 1f)
                });
        }
        colorOverLife.color = new ParticleSystem.MinMaxGradient(gradient);

        var sheet = ps.textureSheetAnimation;
        sheet.enabled = true;
        sheet.mode = ParticleSystemAnimationMode.Grid;
        sheet.animation = ParticleSystemAnimationType.WholeSheet;
        sheet.numTilesX = columns;
        sheet.numTilesY = rows;
        sheet.frameOverTime = new ParticleSystem.MinMaxCurve(1f,
            AnimationCurve.Linear(0f, 0f, 1f, 1f));
        sheet.cycleCount = 1;

        ParticleSystemRenderer renderer = ps.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        renderer.alignment = ParticleSystemRenderSpace.View;
        renderer.material = CreateParticleMaterial(name + " Material", texture);
        renderer.sortingFudge = isSmoke ? -0.5f : 0.5f;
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
        fireLight.range = 4.7f;
        fireLight.shadows = LightShadows.None;
    }
}
