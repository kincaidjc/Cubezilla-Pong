using UnityEditor.Build;
using UnityEngine;

public class WallState : MonoBehaviour
{
    private Renderer wallRenderer;
    private Color originalColor;
    private int stateIndex = -1;

    private Color[] colors =
    {
        Color.green, Color.yellow, Color.blue, Color.purple
    };
    public int StateIndex
    {
        get { return stateIndex; }
    }

    private void Start()
    {
        wallRenderer = GetComponent<Renderer>();
        originalColor = wallRenderer.material.color;
    }

    public void SetState(int newStateIndex)
    {
        stateIndex = newStateIndex;

        if (stateIndex == -1)
        {
            wallRenderer.material.color = originalColor;
            return;
        }

        wallRenderer.material.color = colors[stateIndex];
    }
}
