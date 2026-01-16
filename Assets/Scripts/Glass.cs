using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Glass : MonoBehaviour
{
    [Range(0f, 0.7f)]
    public float liquidLevel = 0f; // 0 = empty, 1 = full

    public AudioClip emptyNote;
    public AudioClip doNote;
    public AudioClip reNote;
    public AudioClip miNote;
    public AudioClip faNote;
    public AudioClip solNote;
    public AudioClip laNote;
    public AudioClip siNote;
    
    public GameObject[] liquidVisuals;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
        UpdateLiquidVisual();
    }
    
    void OnValidate()
    {
        UpdateLiquidVisual();
    }
    
    public void SetLiquidLevel(float newLevel)
    {
        liquidLevel = Mathf.Clamp(newLevel, 0f, 0.7f);
        UpdateLiquidVisual();
    }

    public void AddLevel()
    {
	SetLiquidLevel(liquidLevel + 0.1f);
    }

    public void RemoveLevel()
    {
	SetLiquidLevel(liquidLevel - 0.1f);
    }


    public void UpdateLiquidVisual()
    {
        if (liquidVisuals == null || liquidVisuals.Length != 7)
            return;

        foreach (var obj in liquidVisuals)
            obj.SetActive(false);

        if (liquidLevel < 0.1f)
            return;

        int index = Mathf.Clamp(Mathf.FloorToInt(liquidLevel / 0.1f) - 1, 0, 6);
        liquidVisuals[index].SetActive(true);
    }

    public void PlayGlassSound()
    {
        AudioClip clipToPlay = GetClipForLevel();
        if (clipToPlay != null)
        {
            audioSource.PlayOneShot(clipToPlay);
        }
    }
    
    //void Update()
    //{
    //    UpdateLiquidVisual();
    //}


    private AudioClip GetClipForLevel()
    {
        if (liquidLevel < 0.1f)
            return emptyNote;
        else if (liquidLevel < 0.2f)
            return doNote;
        else if (liquidLevel < 0.3f)
            return reNote;
        else if (liquidLevel < 0.4f)
            return miNote;
    	else if (liquidLevel < 0.5f)
            return faNote;
    	else if (liquidLevel < 0.6f)
            return solNote;
    	else if (liquidLevel < 0.7f)
            return laNote;
        else
            return siNote;
    }
}

