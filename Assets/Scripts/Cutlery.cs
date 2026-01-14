using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CutleryHitSound : MonoBehaviour
{
    public AudioSource audioSource;
    public string glassTag = "Glass";
    public float minImpactForce = 0.5f;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag(glassTag))
        {
            if (collision.relativeVelocity.magnitude > minImpactForce)
            {
                audioSource.Play();
            }
        }
    }
}

