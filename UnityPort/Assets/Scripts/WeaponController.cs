using UnityEngine;

public class WeaponController : MonoBehaviour
{
    public Camera aimCamera;
    public float damage = 25f;
    public float fireRate = .12f;
    public float range = 120f;
    public int magazineSize = 30;
    public int ammo = 30;
    public int reserveAmmo = 90;
    public float reloadTime = 1.7f;

    private float nextFire;
    private bool reloading;

    void Start()
    {
        if (aimCamera == null) aimCamera = GetComponentInChildren<Camera>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
            StartCoroutine(Reload());

        if (Input.GetMouseButton(0) && !reloading && Time.time >= nextFire)
            Fire();
    }

    void Fire()
    {
        if (ammo <= 0) return;
        ammo--;
        nextFire = Time.time + fireRate;

        RaycastHit hit;
        if (Physics.Raycast(aimCamera.transform.position, aimCamera.transform.forward, out hit, range))
        {
            BotAI bot = hit.collider.GetComponentInParent<BotAI>();
            if (bot != null)
                bot.TakeDamage(damage, hit.point);
        }
    }

    System.Collections.IEnumerator Reload()
    {
        if (reloading || ammo >= magazineSize || reserveAmmo <= 0) yield break;
        reloading = true;
        yield return new WaitForSeconds(reloadTime);
        int needed = magazineSize - ammo;
        int loaded = Mathf.Min(needed, reserveAmmo);
        ammo += loaded;
        reserveAmmo -= loaded;
        reloading = false;
    }

    public void SetUnlimitedAmmo(bool enabled)
    {
        if (enabled) reserveAmmo = 999999;
    }
}