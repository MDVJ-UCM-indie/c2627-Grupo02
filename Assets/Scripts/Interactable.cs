using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class Interactable : MonoBehaviour
{
    private enum InteractType
    {
        OBJECT,
        NPC,
        DOOR
    }

    [SerializeField] protected Outline outline;

    void OnClick()
    {
        // Interact();
    }

    private void OnMouseEnter()
    {
        outline.enabled = true;
    }

    private void OnMouseExit() => outline.enabled = false;

    public virtual void Interact()
    {
        outline.OutlineColor = Color.purple;
    }

    private void OnMouseDown()
    {
        // Interact();
    }
}
