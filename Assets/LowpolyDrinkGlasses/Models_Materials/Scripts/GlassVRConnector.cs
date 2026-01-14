using UnityEngine;

public class GlassVRConnector : MonoBehaviour
{
    public GlassDeformer deformer;
    public Transform topRing, midRing, botRing;
    
    [Header("Réglages de sensibilité")]
    public float multiplier = 1.0f; 

    void Update()
    {
        // On mesure la distance entre le centre (0,0,0 local) et l'anneau
        // On utilise seulement X et Z pour le calcul de distance

        float minScale = 0.2f;
        float maxScale = 3.0f;

        deformer.topScale = Mathf.Clamp(GetDistance(topRing) * multiplier, minScale, maxScale);
        deformer.middleScale = Mathf.Clamp(GetDistance(midRing) * multiplier, minScale, maxScale);
        deformer.bottomScale = Mathf.Clamp(GetDistance(botRing) * multiplier, minScale, maxScale);
    }

    float GetDistance(Transform ring)
    {
        Vector3 flatPos = new Vector3(ring.localPosition.x, 0, ring.localPosition.z);
        return flatPos.magnitude;
    }
}