using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GlassSpawner : MonoBehaviour
{
    public GameObject glassPrefab;
    public Transform spawnPoint;

    // Call this in the button event
    public void SpawnGlass()
    {
        if (glassPrefab != null && spawnPoint != null)
        {
            Instantiate(glassPrefab, spawnPoint.position, spawnPoint.rotation);
        }
        else
        {
            Debug.LogWarning("GlassPrefab or SpawnPoint not assigned");
        }
    }
}

