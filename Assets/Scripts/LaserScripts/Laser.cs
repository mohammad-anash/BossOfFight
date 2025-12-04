using UnityEngine;

public class Laser : MonoBehaviour
{
    public float speed = 15f;
    public float lifeTime = 0.5f;
    private float timer = 0f;

    private LaserPool pool;


    private void OnEnable()
    {
        timer = 0f;
    }


    void Awake()
    {
        pool = GameObject.FindGameObjectWithTag("LaserPool").GetComponent<LaserPool>();
    }


    void MoveLaser()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }

    void Update()
    {
        MoveLaser();

        timer += Time.deltaTime;

        if (timer >= lifeTime)
        {
            pool.ReturnLaser(gameObject);
        }
    }


    void OnTriggerEnter(Collider target)
    {
        pool.ReturnLaser(gameObject);
    }
}