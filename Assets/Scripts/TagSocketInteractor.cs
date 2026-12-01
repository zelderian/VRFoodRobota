using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

/// <summary>
/// ЛР7: сокет, який приймає лише предмети з потрібним тегом
/// (на підставку можна поставити тільки піцу).
/// </summary>
public class TagSocketInteractor : XRSocketInteractor
{
    public string acceptedTag = "Pizza";

    public override bool CanHover(IXRHoverInteractable interactable)
    {
        return base.CanHover(interactable) && interactable.transform.CompareTag(acceptedTag);
    }

    public override bool CanSelect(IXRSelectInteractable interactable)
    {
        return base.CanSelect(interactable) && interactable.transform.CompareTag(acceptedTag);
    }
}
