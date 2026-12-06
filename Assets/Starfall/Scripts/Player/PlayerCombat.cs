using UnityEngine;
using Starfall.Combat;

namespace Starfall.Player
{
    public sealed class PlayerCombat : MonoBehaviour
    {
        [SerializeField] private float range = 60f;
        [SerializeField] private LayerMask hitMask = ~0;
        [SerializeField] private Mission.MissionUI hud;
        [SerializeField] private WeaponLoadout loadout;
        [SerializeField] private PlayerProgression progression;
        [SerializeField] private float meleeRange = 2.2f;
        [SerializeField] private float meleeDamage = 45f;
        [SerializeField] private float meleeCooldown = 0.7f;

        private float nextShotTime;
        private float nextMeleeTime;
        private FollowCamera followCamera;
        private AudioSource audioSource;
        private AudioClip shotClip;

        private void Awake()
        {
            followCamera = FindFirstObjectByType<FollowCamera>();
            loadout = GetComponent<WeaponLoadout>() ?? gameObject.AddComponent<WeaponLoadout>();
            progression = GetComponent<PlayerProgression>() ?? gameObject.AddComponent<PlayerProgression>();
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.spatialBlend = 0f;
            shotClip = MakeTone("Pulse shot", 0.09f, 720f, 140f, 0.2f);
        }

        private void Update()
        {
            if (hud != null)
            {
                hud.SetAiming(followCamera != null && followCamera.IsAiming);
                WeaponLoadout.Weapon active = loadout.ActiveWeapon;
                hud.SetWeapon(active.name, active.ammoInMagazine, active.magazineSize, active.reserveAmmo);
                progression.ConfigureHUD(hud);
            }

            if (Input.GetKeyDown(KeyCode.Alpha1)) SelectWeapon(0);
            if (Input.GetKeyDown(KeyCode.Alpha2)) SelectWeapon(1);
            if (Input.GetKeyDown(KeyCode.R)) loadout.Reload();
            if (Input.GetMouseButton(0) && Time.time >= nextShotTime)
            {
                WeaponLoadout.Weapon weapon = loadout.ActiveWeapon;
                nextShotTime = Time.time + 1f / Mathf.Max(0.1f, weapon.fireRate);
                if (loadout.TryConsumeAmmo()) Fire(weapon.damage);
            }
            if (Input.GetKeyDown(KeyCode.F) && Time.time >= nextMeleeTime)
            {
                nextMeleeTime = Time.time + meleeCooldown;
                Melee();
            }
        }

        private void SelectWeapon(int index)
        {
            if (loadout.SelectedIndex == index) return;
            loadout.ToggleWeapon();
        }

        private void Fire(float baseDamage)
        {
            Camera playerCamera = Camera.main;
            if (playerCamera == null) return;
            audioSource.PlayOneShot(shotClip);
            Ray shot = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            if (Physics.Raycast(shot, out RaycastHit hit, range, hitMask, QueryTriggerInteraction.Ignore))
            {
                EnemyHealth enemy = hit.collider.GetComponentInParent<EnemyHealth>();
                if (enemy != null)
                {
                    float damage = baseDamage * (1f + progression.DamageBonus / 100f);
                    enemy.TakeDamage(damage, EnemyHealth.DamageSource.Projectile);
                    if (hud != null) hud.ShowHitMarker();
                }
            }
        }

        private void Melee()
        {
            Camera playerCamera = Camera.main;
            if (playerCamera == null) return;
            Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            if (Physics.Raycast(ray, out RaycastHit hit, meleeRange, hitMask, QueryTriggerInteraction.Ignore))
            {
                EnemyHealth enemy = hit.collider.GetComponentInParent<EnemyHealth>();
                if (enemy != null)
                {
                    enemy.TakeDamage(meleeDamage, EnemyHealth.DamageSource.Melee);
                    if (hud != null) hud.ShowHitMarker();
                }
            }
        }

        private static AudioClip MakeTone(string name, float duration, float startFrequency, float endFrequency, float volume)
        {
            const int sampleRate = 22050;
            int count = Mathf.CeilToInt(sampleRate * duration);
            float[] samples = new float[count];
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)sampleRate;
                float envelope = 1f - i / (float)count;
                float frequency = Mathf.Lerp(startFrequency, endFrequency, i / (float)count);
                samples[i] = Mathf.Sin(2f * Mathf.PI * frequency * t) * envelope * volume;
            }
            AudioClip clip = AudioClip.Create(name, count, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }
}
