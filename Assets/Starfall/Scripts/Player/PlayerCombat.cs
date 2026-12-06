using UnityEngine;
using Starfall.Combat;
using Starfall.Mission;

namespace Starfall.Player
{
    public sealed class PlayerCombat : MonoBehaviour
    {
        [SerializeField] private float range = 60f;
        [SerializeField] private float damage = 34f;
        [SerializeField] private float shotsPerSecond = 4f;
        [SerializeField] private LayerMask hitMask = ~0;
        [SerializeField] private MissionUI hud;
        private float nextShotTime;
        private FollowCamera followCamera;
        private AudioSource audioSource;
        private AudioClip shotClip;

        private void Awake()
        {
            followCamera = FindFirstObjectByType<FollowCamera>();
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.spatialBlend = 0f;
            shotClip = MakeTone("Pulse shot", 0.09f, 720f, 140f, 0.2f);
        }

        private void Update()
        {
            if (hud != null) hud.SetAiming(followCamera != null && followCamera.IsAiming);
            if (Input.GetMouseButton(0) && Time.time >= nextShotTime)
            {
                nextShotTime = Time.time + 1f / Mathf.Max(0.1f, shotsPerSecond);
                Fire();
            }
        }

        private void Fire()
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
                    enemy.TakeDamage(damage);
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
