using UnityEngine;

public class BouteilleVerseuse : MonoBehaviour
{
    [Header("Réglages")]
    public float anglePourVerser = 30f; // Angle min pour déclencher (ex: 30°)
    public float delaiEntreDoses = 1.0f; // Temps en secondes entre chaque "1/5"
    public Transform pointDeVerse; // Le 'BecVerseur' créé juste avant

    private float timer = 0f;

    void Update()
    {
        // 1. Calculer l'angle d'inclinaison par rapport à la verticale (World Up)
        float angleActuel = Vector3.Angle(Vector3.up, transform.up);

        // Note : Selon comment votre modèle 3D est fait, 'transform.up' peut être l'axe Y de la bouteille.
        // Si votre bouteille est couchée par défaut, il faudra peut-être utiliser transform.forward.
        
        // 2. Vérifier si on penche assez
        if (angleActuel > anglePourVerser)
        {
            VerifierEtVerser();
        }
    }

    void VerifierEtVerser()
    {
        // On lance un rayon invisible vers le BAS (gravité) depuis le goulot
        RaycastHit hit;
        
        // On dessine le rayon en rouge dans la scène pour t'aider à débugger
        Debug.DrawRay(pointDeVerse.position, Vector3.down * 1.5f, Color.red);

        if (Physics.Raycast(pointDeVerse.position, Vector3.down, out hit, 1.5f)) // 1.5m de portée
        {
            // Si le rayon touche un objet avec le tag "Glass"
            if (hit.collider.CompareTag("Glass"))
            {
                // Gestion du délai (pour ne pas tout remplir en 1 milliseconde)
                if (Time.time > timer)
                {
                    // On récupère le script du verre et on ajoute du liquide
                    VerreContenu scriptVerre = hit.collider.GetComponent<VerreContenu>();
                    if (scriptVerre != null)
                    {
                        scriptVerre.AjouterLiquide();
                        
                        // Reset du timer
                        timer = Time.time + delaiEntreDoses;
                    }
                    else
                    {
                        // Cas particulier : le script est peut-être sur le parent du collider
                        scriptVerre = hit.collider.GetComponentInParent<VerreContenu>();
                        if(scriptVerre != null) scriptVerre.AjouterLiquide();
                    }
                }
            }
        }
    }
}
