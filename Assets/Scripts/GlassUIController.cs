using UnityEngine;

[ExecuteAlways]
public class GlassDeformerAllInOne : MonoBehaviour
{
    private Mesh baseMesh;
    private Mesh workingMesh;
    private Vector3[] originalVertices;
    private Vector3[] modifiedVertices;

    [Header("Paramètres de zones")]
    [Range(0f, 0.4f)] public float bottomLimit = 0.2f;
    [Range(0.6f, 1f)] public float topLimit = 0.8f;

    [Header("Largeurs (Variables d'élargissement)")]
    [Range(0.1f, 3.0f)] public float bottomScale = 1f;
    [Range(0.1f, 3.0f)] public float middleScale = 1f;
    [Range(0.1f, 3.0f)] public float topScale = 1f;

    private float lastBot, lastMid, lastTop, lastLimitB, lastLimitT;

    // --- FONCTIONS POUR BOUTONS UI (ALL-IN-ONE) ---

    public void SetTopScale(float value) => topScale = Mathf.Clamp(value, 0.1f, 3.0f);
    public void SetMiddleScale(float value) => middleScale = Mathf.Clamp(value, 0.1f, 3.0f);
    public void SetBottomScale(float value) => bottomScale = Mathf.Clamp(value, 0.1f, 3.0f);

    public void StepTop(float step) => SetTopScale(topScale + step);
    public void StepMiddle(float step) => SetMiddleScale(middleScale + step);
    public void StepBottom(float step) => SetBottomScale(bottomScale + step);

    // ----------------------------------------------

    void Start()
    {
        MeshFilter mf = GetComponent<MeshFilter>();
        if (mf == null || mf.sharedMesh == null) return;

        // On clone le mesh pour ne pas modifier l'original dans tes assets
        baseMesh = mf.sharedMesh;
        workingMesh = Instantiate(baseMesh);
        workingMesh.MarkDynamic();
        mf.mesh = workingMesh;

        originalVertices = baseMesh.vertices;
        modifiedVertices = new Vector3[originalVertices.Length];
        
        DeformMesh();
    }

    void Update()
    {
        // HasChanged permet de ne pas surcharger le CPU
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
        if (height <= 0) height = 0.001f;

        for (int i = 0; i < originalVertices.Length; i++)
        {
            Vector3 v = originalVertices[i];
            float normalizedY = (v.y - minY) / height;
            float currentScale = 1f;

            // Logique de transition entre les zones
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
    }
}