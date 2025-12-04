using UnityEngine;


public class Bullet : MonoBehaviour
{
    private BulletManager manager;
    private LaserPool pool;
    private float speed = 20f;
    private float lifetime = 1.5f;
    private float timer;

    [SerializeField]
    private Player player;

    void Awake()
    {
        manager = FindAnyObjectByType<BulletManager>();
    }

    void OnEnable()
    {
        timer = 0f;
    }

    void Update()
    {
        transform.Translate(Vector3.up * speed * Time.deltaTime);

        timer += Time.deltaTime;
        if (timer >= lifetime)
        {
            manager.ReturnBullet(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Laser"))
        {
            pool.ReturnLaser(other.gameObject);
            manager.ReturnBullet(gameObject);
        }
    }
}
