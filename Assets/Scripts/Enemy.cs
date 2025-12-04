using Unity.VisualScripting;
using UnityEngine;
using System.Collections;

public class Enemy : Characters
{
    [Header("Player Reference")]
    [SerializeField] private Transform player;

    [SerializeField] private Player myplayer;

    [SerializeField]
    private BulletManager manager;

    [SerializeField] private float fireRate = 0.2f;

    public AudioClip BulletHit;
    public AudioClip ExplosionSound;

    [SerializeField] private GameObject ExplosionEffect;
    private bool hasExploded = false;


    [Header("Blood Effect")]
    [SerializeField] private GameObject bloodEffectPrefab;

    private float shootTimer = 0f;

    protected override void Awake()
    {
        base.Awake();
    }

    protected override void Die()
    {
        if (hasExploded) return;
        hasExploded = true;

        base.Die();
        sound.PlaySound(ExplosionSound);

        if (ExplosionEffect != null)
        {
            GameObject explosion = Instantiate(ExplosionEffect, transform.position, Quaternion.identity);
            Destroy(explosion, 1f);
        }

        StartCoroutine(CameraShake(0.5f, 1f));
    }

    IEnumerator CameraShake(float duration, float strength)
    {
        Transform cam = Camera.main.transform;
        Vector3 originalPos = cam.localPosition;
        float timer = 0f;

        while (timer < duration)
        {
            float x = Random.Range(-1f, 1f) * strength;
            float y = Random.Range(-1f, 1f) * strength;

            cam.localPosition = originalPos + new Vector3(x, y, 0);

            timer += Time.deltaTime;

            yield return null;
        }

        cam.localPosition = originalPos;
    }

    void Update()
    {
        if (Characters.GameOver) return;

        if (!myplayer.isDead)
        {
            ShootAtPlayer();
        }
        RotateTowardPlayer();
    }

    void ShootAtPlayer()
    {
        shootTimer += Time.deltaTime;

        if (shootTimer >= fireRate)
        {
            GameObject laser = LaserPool.Instance.GetLaser();

            laser.transform.position = shootPoint.position;

            Vector3 dir = (player.transform.position - shootPoint.position).normalized;

            laser.transform.forward = dir;

            shootTimer = 0f;
        }
    }

    void RotateTowardPlayer()
    {
        if (player == null) return;

        Vector3 direction = player.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                6f * Time.deltaTime
            );
        }
    }

    void OnTriggerEnter(Collider target)
    {
        if (target.CompareTag("PlayerBullet"))
        {
            if (bloodEffectPrefab != null)
            {
                Vector3 hitPos = target.ClosestPoint(transform.position);
                Instantiate(bloodEffectPrefab, hitPos, Quaternion.identity);
                bloodEffectPrefab.transform.SetParent(BloodManager.transform);
            }

            TakeDamage(1);
            sound.PlaySound(BulletHit);
            manager.ReturnBullet(target.gameObject);
        }
    }
}