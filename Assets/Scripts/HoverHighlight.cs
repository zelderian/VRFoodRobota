using UnityEngine;

/// <summary>
/// ЛР7: підсвічування страви, коли на неї наведено промінь або руку
/// (викликається з Hover Entered / Hover Exited компонента XR Grab Interactable).
/// </summary>
public class HoverHighlight : MonoBehaviour
{
    public Color highlight = new Color(0.5f, 0.8f, 1f);

    Renderer[] renderers;
    Color[] baseColors;

    void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>();
        baseColors = new Color[renderers.Length];
        for (int i = 0; i < renderers.Length; i++)
            baseColors[i] = renderers[i].material.color;
    }

    public void OnHoverEnter()
    {
        foreach (var r in renderers) r.material.color = highlight;
    }

    public void OnHoverExit()
    {
        for (int i = 0; i < renderers.Length; i++)
            renderers[i].material.color = baseColors[i];
    }
}
