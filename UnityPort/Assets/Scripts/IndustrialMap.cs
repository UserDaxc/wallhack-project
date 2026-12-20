using UnityEngine;

public class IndustrialMap : MonoBehaviour
{
    public Material concrete;
    public Material steel;
    public Material containerRed;
    public Material containerBlue;
    public Material hazard;

    void Start()
    {
        Build();
    }

    Material MakeMaterial(Color color, float shine)
    {
        Material m = new Material(Shader.Find("Diffuse"));
        m.color = color;
        m.SetFloat("_Shininess", shine);
        return m;
    }

    void Build()
    {
        concrete = MakeMaterial(new Color(0.43f, 0.46f, 0.45f), 0.08f);
        steel = MakeMaterial(new Color(0.19f, 0.23f, 0.25f), 0.45f);
        containerRed = MakeMaterial(new Color(0.55f, 0.20f, 0.12f), 0.22f);
        containerBlue = MakeMaterial(new Color(0.12f, 0.29f, 0.37f), 0.25f);
        hazard = MakeMaterial(new Color(0.82f, 0.61f, 0.12f), 0.12f);

        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
        floor.name = "Industrial concrete floor";
        floor.transform.position = Vector3.zero;
        floor.transform.localScale = new Vector3(6f, 1f, 6f);
        floor.GetComponent<Renderer>().material = concrete;

        AddBox("North perimeter", new Vector3(0, 2, -25), new Vector3(50, 4, 1), concrete);
        AddBox("South perimeter", new Vector3(0, 2, 25), new Vector3(50, 4, 1), concrete);
        AddBox("West perimeter", new Vector3(-25, 2, 0), new Vector3(1, 4, 50), concrete);
        AddBox("East perimeter", new Vector3(25, 2, 0), new Vector3(1, 4, 50), concrete);

        AddBox("Warehouse west wall", new Vector3(-2, 3, -19), new Vector3(1, 6, 12), concrete);
        AddBox("Warehouse east wall", new Vector3(12, 3, -19), new Vector3(1, 6, 12), concrete);
        AddBox("Warehouse roof", new Vector3(5, 6, -19), new Vector3(16, .6f, 12), steel);
        AddBox("Warehouse loading sill", new Vector3(5, .35f, -13), new Vector3(16, .7f, 1.2f), concrete);

        for (float y = .8f; y < 5.8f; y += .22f)
            AddBox("Roll-up shutter rib", new Vector3(5, y, -24.25f), new Vector3(13, .055f, .12f), steel);

        MakeContainer(-16, -9, 9, containerRed);
        MakeContainer(16, -9, 9, containerBlue);
        MakeContainer(-16, 10, 9, containerBlue);
        MakeContainer(16, 10, 9, containerRed);

        AddBox("Central concrete cover", new Vector3(0, 1.15f, 0), new Vector3(5.5f, 2.3f, 5.5f), concrete);
        AddBox("Low cover west", new Vector3(-5, .65f, 7), new Vector3(3.4f, 1.3f, 1.8f), concrete);
        AddBox("Low cover east", new Vector3(5, .65f, -7), new Vector3(3.4f, 1.3f, 1.8f), concrete);
        AddBox("South cover", new Vector3(0, .55f, 16), new Vector3(5, 1.1f, 2.2f), steel);
        AddBox("Southwest crate", new Vector3(-10, .6f, 17), new Vector3(3.2f, 1.2f, 2), containerRed);
        AddBox("Southeast crate", new Vector3(10, .6f, 17), new Vector3(3.2f, 1.2f, 2), containerBlue);

        AddBox("West side cover", new Vector3(-21, .9f, 0), new Vector3(2.2f, 1.8f, 5), concrete);
        AddBox("East side cover", new Vector3(21, .9f, 0), new Vector3(2.2f, 1.8f, 5), concrete);
        AddBox("Northwest cover", new Vector3(-8, .7f, -12), new Vector3(3, 1.4f, 1.8f), concrete);
        AddBox("Southeast cover 2", new Vector3(8, .7f, 12), new Vector3(3, 1.4f, 1.8f), concrete);

        for (int i = 0; i < 8; i++)
        {
            GameObject stripe = AddBox("Hazard stripe", new Vector3(-8 + i * .38f, .025f, 13), new Vector3(.18f, .025f, 1.5f), hazard);
            stripe.transform.Rotate(0, 20, 0);
        }

        for (int xIndex = -1; xIndex <= 1; xIndex += 2)
        {
            for (int zIndex = -1; zIndex <= 1; zIndex += 2)
            {
                float x = xIndex * 22;
                float z = zIndex * 20;
                AddBox("Lamp post", new Vector3(x, 3.8f, z), new Vector3(.18f, 7.6f, .18f), steel);
                AddBox("Lamp head", new Vector3(x, 7.7f, z), new Vector3(.9f, .18f, .55f), steel);
                GameObject lightObject = new GameObject("Warm industrial light");
                Light light = lightObject.AddComponent<Light>();
                light.type = LightType.Point;
                light.color = new Color(1f, .82f, .58f);
                light.range = 17;
                light.intensity = 1.1f;
                lightObject.transform.position = new Vector3(x, 7.35f, z);
            }
        }

        for (int x = -12; x <= 12; x += 24)
            for (int z = -2; z <= 3; z += 5)
            {
                AddBox("Warning bollard", new Vector3(x, .75f, z), new Vector3(.22f, 1.5f, .22f), containerRed);
                AddBox("Bollard cap", new Vector3(x, 1.48f, z), new Vector3(.28f, .08f, .28f), steel);
            }

        RenderSettings.ambientLight = new Color(.42f, .44f, .47f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(.42f, .45f, .48f);
        RenderSettings.fogDensity = .006f;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
    }

    void MakeContainer(float x, float z, float width, Material material)
    {
        AddBox("Shipping container", new Vector3(x, 1.35f, z), new Vector3(width, 2.7f, 3.2f), material);
        for (float px = -width / 2f + .3f; px < width / 2f; px += .48f)
        {
            AddBox("Container rib", new Vector3(x + px, 1.35f, z + 1.62f), new Vector3(.055f, 2.5f, .07f), steel);
            AddBox("Container rib", new Vector3(x + px, 1.35f, z - 1.62f), new Vector3(.055f, 2.5f, .07f), steel);
        }
    }

    GameObject AddBox(string objectName, Vector3 position, Vector3 size, Material material)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.name = objectName;
        obj.transform.position = position;
        obj.transform.localScale = size;
        obj.GetComponent<Renderer>().material = material;
        obj.isStatic = true;
        return obj;
    }
}