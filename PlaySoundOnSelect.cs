using UnityEngine;

public class PlaySoundOnSelect : MonoBehaviour
{
    private AudioSource audioSource;  // Reference to the AudioSource component

    void Start()
    {
        // Get the AudioSource component attached to the same GameObject
        audioSource = GetComponent<AudioSource>();
    }

    void OnMouseDown()
    {
        // This method is called when the object is clicked
        if (audioSource != null)
        {
            audioSource.Play();  // Play the sound
        }
    }
}
