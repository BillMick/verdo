using UnityEngine;

public class VerseurScript : MonoBehaviour
{
    // --- VARIABLES VISIBLES DANS L'INSPECTEUR ---
    [Header("Réglages")]
    public Rigidbody leLiquide;
    public float anglePourVerser = 30f; // Angle sensible (30 degrés)

    // --- VARIABLES INTERNES ---
    private bool aCoule = false;

    void Update()
    {
        // Calcul de l'angle actuel
        float angleActuel = Vector3.Angle(transform.up, Vector3.up);

        // Si l'angle est bon et que ce n'est pas encore tombé
        if (angleActuel > anglePourVerser && aCoule == false)
        {
            Verser(angleActuel);
        }
    }

    void Verser(float angle)
    {
        aCoule = true;
        Debug.Log("CA COULE ! Angle atteint : " + angle);

        if (leLiquide != null)
        {
            // 1. On détache le liquide de la bouteille
            leLiquide.transform.SetParent(null);
            
            // 2. On libère la physique
            leLiquide.isKinematic = false;
            
            // 3. On réveille le moteur physique pour être sûr
            leLiquide.WakeUp();
        }
    }
}