using UnityEngine;
using UnityEngine.Pool;

public class PoolObject : MonoBehaviour
{
    public MarketSpawner spawner;
    bool landed;
    bool returned;
    float spawnedTime;

    private void Start()
    {
        Debug.Log(spawner.itemLifetime);
        landed = false;
        returned = false;
        spawnedTime = Time.time;
    }

    private void Update()
    {
        if (Time.time - spawnedTime > spawner.itemLifetime)
        {
            ReturnToPool();
        }

    }

    void ReturnToPool()
    {
        spawner.Pool.Release(gameObject);
        if (landed && !returned) spawner.itemLanded--;
        returned = true;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (landed) return;
        landed = true;
        spawner.itemLanded++;
    }
}
