using UnityEngine;

public class GameBootstrap : MonoBehaviour
{
    public int botCount = 6;
    public bool createPlayer = true;

    void Start()
    {
        if (FindObjectOfType<IndustrialMap>() == null)
            gameObject.AddComponent<IndustrialMap>();

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null && createPlayer)
            player = CreatePlayer();

        if (player != null)
        {
            WeaponController weapon = player.GetComponent<WeaponController>();
            if (weapon == null) weapon = player.AddComponent<WeaponController>();
            weapon.aimCamera = player.GetComponentInChildren<Camera>();
        }

        for (int i = 0; i < botCount; i++)
        {
            Vector3 spawn = new Vector3(Random.Range(-18f, 18f), 1f, Random.Range(-18f, 18f));
            if (Mathf.Abs(spawn.x) < 5f && Mathf.Abs(spawn.z) < 5f) spawn.x += 9f;
            CreateBot(spawn);
        }

        if (FindObjectOfType<Light>() == null)
        {
            GameObject sun = new GameObject("Directional sunlight");
            Light light = sun.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.15f;
            sun.transform.rotation = Quaternion.Euler(48f, -32f, 0);
        }
    }

    GameObject CreatePlayer()
    {
        GameObject player = new GameObject("Player");
        player.tag = "Player";
        player.transform.position = new Vector3(0, .05f, 22f);
        CharacterController cc = player.AddComponent<CharacterController>();
        cc.height = 1.8f;
        cc.radius = .35f;
        cc.center = new Vector3(0, .9f, 0);
        player.AddComponent<PlayerController>();
        return player;
    }

    void CreateBot(Vector3 position)
    {
        GameObject bot = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        bot.name = "Enemy Bot";
        bot.transform.position = position;
        bot.transform.localScale = new Vector3(.85f, 1f, .85f);
        Renderer botRenderer = bot.GetComponent<Renderer>();
        botRenderer.material = new Material(Shader.Find("Diffuse"));
        botRenderer.material.color = new Color(.65f, .18f, .22f);
        bot.AddComponent<BotAI>();
    }

    void OnGUI()
    {
        PlayerController player = FindObjectOfType<PlayerController>();
        if (player == null) return;
        GUI.color = Color.white;
        GUI.Label(new Rect(20, 18, 220, 30), "WALLHACK PROJECT  |  UNITY");
        GUI.Label(new Rect(20, Screen.height - 55, 180, 30), "HP: " + Mathf.CeilToInt(player.health));
        WeaponController weapon = player.GetComponent<WeaponController>();
        if (weapon != null)
            GUI.Label(new Rect(Screen.width - 180, Screen.height - 55, 160, 30), "AMMO: " + weapon.ammo + " / " + weapon.reserveAmmo);
        GUI.Label(new Rect(Screen.width / 2 - 8, Screen.height / 2 - 12, 30, 30), "+");
    }
}