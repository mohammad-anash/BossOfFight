using UnityEngine;

public class Player : Characters
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5.5f;
    private Vector3 movement;


    [SerializeField] private float coolTimer = 0.08f;
    private float timer = 0f;

    public AudioClip LaserHit;

    [Header("Blood Effect")]
    [SerializeField] private GameObject bloodEffectPrefab;

    private BulletManager bulletManager;
    private LaserPool pool;

    public bool isDead = false;


    protected override void Awake()
    {
        base.Awake();
        bulletManager = FindAnyObjectByType<BulletManager>();
        pool = GameObject.FindGameObjectWithTag("LaserPool").GetComponent<LaserPool>();
    }

    void Update()
    {
        if (Characters.GameOver) return;

        timer += Time.deltaTime;
        HandleMovement();

        if (!isDead)
        {
            HandleShooting();
        }
    }

    void HandleMovement()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");

        movement = new Vector3(moveX, 0f, moveZ).normalized;

        bool isMoving = moveX != 0 || moveZ != 0;
        anim.SetBool("IsRun", isMoving);
    }

    void FixedUpdate()
    {
        rb.linearVelocity = movement * moveSpeed;
    }

    void HandleShooting()
    {
        if (Input.GetKey(KeyCode.K) && timer >= coolTimer)
        {
            timer = 0f;
            anim.SetBool("IsShoot", true);

            if (bulletManager != null && shootPoint != null)
            {
                bulletManager.ReleaseBullet(
                    shootPoint.position,
                    Quaternion.Euler(90f, 0f, 0f)
                );
            }
        }

        if (Input.GetKeyUp(KeyCode.K))
        {
            anim.SetBool("IsShoot", false);
        }
    }

    void OnTriggerEnter(Collider target)
    {
        if (target.CompareTag("Laser"))
        {
            if (bloodEffectPrefab != null)
            {
                Vector3 hitPos = target.ClosestPoint(transform.position);
                Instantiate(bloodEffectPrefab, hitPos, Quaternion.identity);
                bloodEffectPrefab.transform.SetParent(BloodManager.transform);
            }


            TakeDamage(10);
            pool.ReturnLaser(target.gameObject);

            if (sound != null && LaserHit != null)
                sound.PlaySound(LaserHit);
        }
    }


    protected override void Die()
    {
        isDead = true;
        base.Die();
    }
}
