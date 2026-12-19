using UnityEngine;
using System.Collections.Generic;

// Makes a prop glow warmer when the camera is close to it, like a shopkeeper's
// stall lighting up as you walk past. MarketSetup adds this to props automatically.
public class PropHighlight : MonoBehaviour
{
    public float highlightRange = 15f;                  // how close the camera has to be
    public Color nearColour = new Color(1f, 0.85f, 0.6f);
    public Color farColour = Color.white;
    public GameObject cam;
    public Renderer rend;
    public string status;                               // a description, shown in the Inspector

    Material original;
    static Dictionary<Material, Material> highlights = new Dictionary<Material, Material>();

    void Awake()
    {
        cam = GameObject.FindWithTag("MainCamera");
        rend = GetComponent<Renderer>();

        if (cam == null || rend == null || rend.sharedMaterial == null)
        {
            enabled = false;
            return;
        }

        original = rend.sharedMaterial;

        if (!highlights.ContainsKey(original))
        {
            highlights[original] = new Material(original);
            highlights[original].color = nearColour;
        }
    }

    void Update()
    {
        // How far away is the camera?
        float distance = Vector3.Distance(transform.position, cam.transform.position);

        // Change the colour depending on distance
        Material mat = distance < highlightRange ? highlights[original] : original;

        if (rend.sharedMaterial != mat)
        {
            rend.sharedMaterial = mat;
        }

        // Update the description
        status = "Prop " + name + " is " + distance.ToString("F1") + " m from the camera";
    }
}