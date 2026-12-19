using UnityEngine;
using System.Collections.Generic;

// Gives every prop under this object its own slightly different colour tint,
// so the market doesn't look too uniform, and adds PropHighlight to some of them.
// Put this on a Ground object.
public class MarketSetup : MonoBehaviour
{
    [Range(0f, 0.3f)] public float tintVariation = 0.08f;  // how different each prop's colour can be
    public int highlightCount = 400;                        // how many props get PropHighlight

    Dictionary<Material, Material[]> materials = new Dictionary<Material, Material[]>();

    void Start()
    {
        Renderer[] renderers = GetComponentsInChildren<Renderer>();
        int added = 0;

        foreach (Renderer rend in renderers)
        {
            // Skip the ground
            if (rend.gameObject == gameObject) continue;
            // Give each material on this renderer its own colour tint
            Material[] mats = rend.sharedMaterials;

            for (int i = 0; i < mats.Length; i++)
            {
                Material mat = mats[i];
                if (mat == null) continue;

                if (!materials.ContainsKey(mat))
                {
                    materials[mat] = new Material[5];

                    for (int j = 0; j < 5; j++)
                    {
                        float v = 1f - Random.Range(0f, tintVariation);
                        materials[mat][j] = new Material(mat);
                        materials[mat][j].color = new Color(v, v * Random.Range(0.97f, 1f), v * Random.Range(0.94f, 1f));
                    }
                }

                mats[i] = materials[mat][Random.Range(0, 5)];
            }

            rend.sharedMaterials = mats;

            // Add the highlight effect to the first few props
            if (added < highlightCount)
            {
                rend.gameObject.AddComponent<PropHighlight>();
                added++;
            }
        }
    }

    void OnDestroy()
    {
        foreach (Material[] mats in materials.Values)
        {
            foreach (Material mat in mats)
            {
                Destroy(mat);
            }
        }
    }
}