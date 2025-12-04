using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletManager : MonoBehaviour
{
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private int poolLength = 20;
    [SerializeField] private Transform bulletParent;

    private Queue<GameObject> bulletQueue = new Queue<GameObject>();

    void Awake()
    {
        for (int i = 0; i < poolLength; i++)
        {
            GameObject bullet = Instantiate(bulletPrefab, bulletParent);
            bullet.SetActive(false);
            bulletQueue.Enqueue(bullet);
        }
    }

    public void ReleaseBullet(Vector3 position, Quaternion rotation)
    {
        if (bulletQueue.Count == 0) return;

        GameObject bullet = bulletQueue.Dequeue();
        bullet.SetActive(true);
        bullet.transform.position = position;
        bullet.transform.rotation = rotation;

        // Return bullet after 1.5 seconds automatically
        StartCoroutine(ReturnAfterTime(bullet, 1.5f));
    }

    public void ReturnBullet(GameObject bullet)
    {
        bullet.SetActive(false);
        bulletQueue.Enqueue(bullet);
    }

    private IEnumerator ReturnAfterTime(GameObject bullet, float time)
    {
        yield return new WaitForSeconds(time);
        ReturnBullet(bullet);
    }
}
