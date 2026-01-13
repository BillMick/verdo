using UnityEngine;
using TMPro;
public class ChangeColor : MonoBehaviour
{
    public Renderer cubeRenderer;
    public Material Red;
    public Material Blue;
    public Material Green;
    public TextMeshProUGUI consoleText;
    private Color currentColor;

    public void SetColorGreen()
    {
        cubeRenderer.material = Green;
        consoleText.text += $"** Cube color changed to Green.\n";
    }

    public void SetColorRed()
    {
        cubeRenderer.material = Red;
        consoleText.text += $"** Cube color changed to Red.\n";
    }

    public void SetColorBlue()
    {
        cubeRenderer.material = Blue;
        consoleText.text += $"** Cube color changed to Blue.\n";
    }
}
