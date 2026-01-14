using UnityEngine;

public class RingConstraint : MonoBehaviour
{
    private float fixedY; // La hauteur initiale à laquelle l'anneau doit rester

    void Start()
    {
        // On mémorise la hauteur de départ (définie dans l'inspecteur)
        fixedY = transform.localPosition.y;
    }

    // LateUpdate s'exécute après que le XR Interaction Toolkit a déplacé l'objet
    void LateUpdate()
    {
        // On force la position locale
        // X et Z restent libres (pour l'écartement), mais Y est verrouillé
        transform.localPosition = new Vector3(
            transform.localPosition.x, 
            fixedY, 
            transform.localPosition.z
        );

        // Optionnel : Forcer l'anneau à rester orienté vers le haut
        transform.localRotation = Quaternion.identity;
    }
}