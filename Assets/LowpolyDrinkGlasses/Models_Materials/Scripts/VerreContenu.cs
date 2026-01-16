using UnityEngine;

public class VerreContenu : MonoBehaviour
{
    [Header("Réglages")]
    public int niveauMax = 5;
    public int niveauActuel = 0;
    
    [Header("Références")]
    public Transform liquideVisuel; // Glisser l'objet Cylindre ici
    public Vector3 tailleVide = new Vector3(0.9f, 0, 0.9f); // Taille quand vide (Y=0)
    public Vector3 taillePleine = new Vector3(0.9f, 0.8f, 0.9f); // Taille quand plein

    void Start()
    {
        MettreAJourVisuel();
    }

    // Cette fonction sera appelée par la bouteille
    public void AjouterLiquide()
    {
        if (niveauActuel < niveauMax)
        {
            niveauActuel++;
            MettreAJourVisuel();
            Debug.Log("Niveau ajouté ! Actuel : " + niveauActuel);
            
            // Ici, vous pourrez ajouter le son de remplissage plus tard
        }
    }

    void MettreAJourVisuel()
    {
        // Calcul du pourcentage de remplissage (0 à 1)
        float pourcentage = (float)niveauActuel / (float)niveauMax;
        
        // On interpole entre la taille vide et la taille pleine
        // Lerp permet de passer doucement d'une taille à l'autre
        liquideVisuel.localScale = Vector3.Lerp(tailleVide, taillePleine, pourcentage);
        
        // On active ou désactive le cylindre si le verre est vide
        liquideVisuel.gameObject.SetActive(niveauActuel > 0);
    }
}
