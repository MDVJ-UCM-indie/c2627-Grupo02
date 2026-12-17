using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class Interactable : MonoBehaviour
{
    [SerializeField] public Outline outline;

    public Action InteractWithEntity;
    void OnClick()
    {
        Interact();
    }

    private void OnMouseEnter()
    {
        if(!GameManager.PersistentGameManager.blockInteraction)
            outline.enabled = true;
    }

    private void OnMouseExit() => outline.enabled = false;

    public void Interact()
    {
        InteractWithEntity?.Invoke();
        outline.OutlineColor = Color.purple;
    }
/*
    private void OnMouseDown()
    {
        if (!blockInteraction)
        {
            Interact();
            
        }
    }*/
}
