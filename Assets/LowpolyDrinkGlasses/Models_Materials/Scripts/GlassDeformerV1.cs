using UnityEngine;

[ExecuteAlways]
public class GlassDeformerV1 : MonoBehaviour
{
    private Mesh baseMesh;
    private Mesh workingMesh;
    private Vector3[] originalVertices;
    private Vector3[] modifiedVertices;

    [Header("Paramètres de zones")]
    [Range(0f, 0.4f)] public float bottomLimit = 0.2f;
    [Range(0.6f, 1f)] public float topLimit = 0.8f;

    [Header("Largeurs")]
    [Range(0.1f, 3.0f)] public float bottomScale = 1f;
    [Range(0.1f, 3.0f)] public float middleScale = 1f;
    [Range(0.1f, 3.0f)] public float topScale = 1f;

    // Pour l'optimisation
    private float lastBot, lastMid, lastTop, lastLimitB, lastLimitT;

    void Start()
    {
        MeshFilter mf = GetComponent<MeshFilter>();
        if (mf == null || mf.sharedMesh == null) return;

        baseMesh = mf.sharedMesh;
        workingMesh = Instantiate(baseMesh);
        workingMesh.MarkDynamic(); // Optimise pour les changements fréquents
        mf.mesh = workingMesh;

        originalVertices = baseMesh.vertices;
        modifiedVertices = new Vector3[originalVertices.Length];
        
        DeformMesh(); // Premier calcul
    }

    void Update()
    {
        // On ne recalcule QUE si une valeur a bougé
        if (HasChanged())
        {
            DeformMesh();
            UpdateLastValues();
        }
    }

    bool HasChanged()
    {
        return !Mathf.Approximately(bottomScale, lastBot) ||
               !Mathf.Approximately(middleScale, lastMid) ||
               !Mathf.Approximately(topScale, lastTop) ||
               !Mathf.Approximately(bottomLimit, lastLimitB) ||
               !Mathf.Approximately(topLimit, lastLimitT);
    }

    void UpdateLastValues()
    {
        lastBot = bottomScale; lastMid = middleScale; lastTop = topScale;
        lastLimitB = bottomLimit; lastLimitT = topLimit;
    }

    void DeformMesh()
    {
        if (originalVertices == null || workingMesh == null) return;

        float minY = baseMesh.bounds.min.y;
        float maxY = baseMesh.bounds.max.y;
        float height = maxY - minY;

        for (int i = 0; i < originalVertices.Length; i++)
        {
            Vector3 v = originalVertices[i];
            float normalizedY = (v.y - minY) / height;
            float currentScale = 1f;

            if (normalizedY <= bottomLimit) 
                currentScale = bottomScale;
            else if (normalizedY < 0.5f) 
                currentScale = Mathf.Lerp(bottomScale, middleScale, (normalizedY - bottomLimit) / (0.5f - bottomLimit));
            else if (normalizedY < topLimit) 
                currentScale = Mathf.Lerp(middleScale, topScale, (normalizedY - 0.5f) / (topLimit - 0.5f));
            else 
                currentScale = topScale;

            modifiedVertices[i] = new Vector3(v.x * currentScale, v.y, v.z * currentScale);
        }

        workingMesh.vertices = modifiedVertices;
        workingMesh.RecalculateNormals();
        // Optionnel : workingMesh.RecalculateBounds(); 
    }
}