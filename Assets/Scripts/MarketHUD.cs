using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TMPro;

// Shows information about the market on screen: how many items are in the
// scene, how many have fallen to the ground, and the time.
// Put this on a Canvas object and drag a TextMeshPro text into "Info Text".
public class MarketHUD : MonoBehaviour
{
    public TMP_Text infoText;
    public bool logToConsole = true;      // also write the info to the Console

    MarketSpawner spawner;

    private void Awake()
    {
        spawner = FindAnyObjectByType<MarketSpawner>();
    }

    void Update()
    {
        if (spawner == null) return;

        // Build the text
        string info = "Market items: " + spawner.itemAmount +
                      "\nOn the ground: " + spawner.itemLanded +
                      "\nTime: " + Time.time.ToString("F1") + " s";

        if (infoText != null) infoText.text = info;
        if (logToConsole) Debug.Log(info);
    }
}
