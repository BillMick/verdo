using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.InputSystem;

public class DirectMeshDeformer : MonoBehaviour
{
    public GlassDeformerV1 deformer; // Ton script de mesh
    
    [Header("Input Actions")]
    public InputActionProperty leftGripAction;
    public InputActionProperty rightGripAction;

    [Header("Hand References")]
    public Transform leftHand;
    public Transform rightHand;

    [Header("Settings")]
    public float sensitivity = 3.0f;
    public float interactionRadius = 0.5f;

    void Update()
    {
        CheckHand(leftHand, leftGripAction);
        CheckHand(rightHand, rightGripAction);
        
    }

    void CheckHand(Transform hand, InputActionProperty gripAction)
    {
        // 1. Lire la pression du bouton Grip (0 à 1)
        float gripValue = gripAction.action.ReadValue<float>();

        if (gripValue > 0.1f) // Si on serre le poing
        {
            // 2. Position locale de la main par rapport au centre du verre
            Vector3 localHandPos = transform.InverseTransformPoint(hand.position);
            
            // 3. Calculer la distance horizontale (rayon)
            float distanceToCenter = new Vector2(localHandPos.x, localHandPos.z).magnitude;

            // 4. Identifier la zone verticale (0 = bas, 1 = haut)
            float minY = deformer.GetComponent<MeshFilter>().mesh.bounds.min.y;
            float maxY = deformer.GetComponent<MeshFilter>().mesh.bounds.max.y;
            float normalizedY = (localHandPos.y - minY) / (maxY - minY);
            Debug.Log("debugging1");
	    Debug.Log(distanceToCenter);

            // 5. Appliquer la déformation si on est à portée
            // if (Mathf.Abs(localHandPos.x) < interactionRadius && Mathf.Abs(localHandPos.z) < interactionRadius)
            if (distanceToCenter > 0.05f && interactionRadius > distanceToCenter)
            {
            	Debug.Log("debugging");
            	Debug.Log(distanceToCenter);
                ApplyScale(normalizedY, distanceToCenter * sensitivity);
            }
        }
    }

    void ApplyScale(float y, float scale)
    {
        // On bride les valeurs pour éviter les bugs visuels
        float clampedScale = Mathf.Clamp(scale, 0.2f, 4.0f);

        if (y > 0.7f) deformer.topScale = clampedScale;
        else if (y > 0.3f) deformer.middleScale = clampedScale;
        else deformer.bottomScale = clampedScale;
    }
}
