using UnityEngine;

public class PoubelleScript : MonoBehaviour
{
    // Cette fonction se lance automatiquement quand quelque chose entre dans la zone
    private void OnTriggerEnter(Collider other)
    {
        // On vérifie si l'objet qui entre a bien l'étiquette "Verre"
        if (other.CompareTag("Verre"))
        {
            // On détruit l'objet (le verre)
            Destroy(other.gameObject);
            
            // (Optionnel) Ici on pourra ajouter un bruit de verre cassé plus tard !
            Debug.Log("Verre détruit !");
        }
    }
}