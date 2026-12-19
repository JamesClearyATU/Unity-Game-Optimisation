using UnityEngine;
using UnityEngine.Pool;

// Drops market goods (barrels, vases, crates) from the sky around this object.
// Each item lands, sits for a few seconds, then disappears.
// Put this on an empty GameObject in the market, and drag some prefabs
// from the Medieval Props Pack into "Item Prefabs".
public class MarketSpawner : MonoBehaviour
{
    public GameObject fallingObjectsParent;
    public GameObject[] itemPrefabs;      // the props to drop
    public float itemsPerSecond = 40f;    // how many items appear each second
    public float spawnRadius = 30f;       // how far from this object they can appear
    public float dropHeight = 15f;        // how high above the ground they start
    public float itemLifetime = 5f;       // seconds before an item disappears

    float timer;                          // counts up to the next item


    ObjectPool<GameObject> itemPool;
    public ObjectPool<GameObject> Pool => itemPool;

    public int itemAmount => (itemPool != null) ? itemPool.CountActive : 0;
    public int itemLanded = 0;


    private void Awake()
    {
        // Introduce ObjectPool, which SetUp objects and handle Gets and Releases
        itemPool = new ObjectPool<GameObject> (
            createFunc: () =>
            {
                GameObject prefab = itemPrefabs[Random.Range(0, itemPrefabs.Length)];
                GameObject item = Instantiate(prefab);
                PoolObject poolObj = GetComponent<PoolObject>();
                if (poolObj == null) poolObj = item.AddComponent<PoolObject>();
                if (item.GetComponent<Rigidbody>() == null) item.AddComponent<Rigidbody>();
                poolObj.spawner = this;
                foreach (Renderer rend in item.GetComponentsInChildren<Renderer>(true))
                {
                    rend.gameObject.layer = LayerMask.NameToLayer("FallingProps");
                }
                

                return item;

            },
            actionOnGet: b => b.SetActive(true),
            actionOnRelease: b => b.SetActive(false),
            actionOnDestroy: b => Destroy(b),
            collectionCheck: true,
            defaultCapacity: 1000,
            maxSize: 2000);
    }


    void Update()
    {
        if (itemPrefabs == null || itemPrefabs.Length == 0) return;

        timer += Time.deltaTime;
        float timeBetweenItems = 1f / itemsPerSecond;

        // Spawn as many items as are due this frame
        while (timer >= timeBetweenItems)
        {
            timer -= timeBetweenItems;

            GameObject item = itemPool.Get();
            Vector2 offset = Random.insideUnitCircle * spawnRadius;
            Vector3 position = transform.position + new Vector3(offset.x, dropHeight, offset.y);
            item.transform.SetPositionAndRotation(position, Random.rotation);

        }
    }
}
