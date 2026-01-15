using UnityEngine;

public class DuplicateOnButtonPress : MonoBehaviour
{
    [Header("Object to duplicate")]
    public GameObject sourceObject;

    [Header("Spawn settings")]
    public Vector3 spawnOffset = new Vector3(0.3f, 0f, 0f);

    public void Duplicate()
    {
        if (sourceObject == null)
        {
            Debug.LogWarning("No source object assigned.");
            return;
        }

        Instantiate(
            sourceObject,
            sourceObject.transform.position + spawnOffset,
            sourceObject.transform.rotation
        );
    }
}
