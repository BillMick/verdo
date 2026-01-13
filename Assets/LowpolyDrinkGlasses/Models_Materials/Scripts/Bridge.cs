using UnityEngine;

public class GlassHandleBridge : MonoBehaviour
{
    public GlassDeformer deformer; // Glisse ici l'objet avec le script précédent
    
    public Transform topHandle;
    public Transform midHandle;
    public Transform botHandle;

    [Header("Réglages")]
    public float sensitivity = 2.0f; // Pour ajuster la réactivité

    void Update()
    {
        // On utilise la position locale X de la poignée pour définir le Scale
        // Si la poignée s'éloigne du centre (0), le scale augmente.
        // On utilise .magnitude pour que le mouvement soit circulaire (X et Z)
        
        deformer.topScale = topHandle.localPosition.magnitude * sensitivity;
        deformer.middleScale = midHandle.localPosition.magnitude * sensitivity;
        deformer.bottomScale = botHandle.localPosition.magnitude * sensitivity;

        // Optionnel : Forcer les poignées à rester à leur hauteur respective (Y)
        // pour éviter qu'elles ne montent ou descendent.
        topHandle.localPosition = new Vector3(topHandle.localPosition.x, 0.8f, topHandle.localPosition.z);
        midHandle.localPosition = new Vector3(midHandle.localPosition.x, 0.5f, midHandle.localPosition.z);
        botHandle.localPosition = new Vector3(botHandle.localPosition.x, 0.2f, botHandle.localPosition.z);
    }
}