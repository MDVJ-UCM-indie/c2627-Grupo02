using TMPro;
using UnityEngine;

public class Stairs :MonoBehaviour
{
    private Interactable inter;


    private Outline outline;

    private Transform arrivalPoint;

    [SerializeField] public Stairs Other;


    private void Awake()
    {
        inter = GetComponentInParent<Interactable>();
        inter.InteractWithEntity += Interact;
        arrivalPoint = gameObject.transform;
    }



    private void OnDestroy()
    {
        inter.InteractWithEntity -= Interact;
    }


    
    protected void Interact()
    {
        if (Other == null) return;
        var player = GameManager.PersistentGameManager.player;
        player.GetComponent<ClickMovement>().Teleport(Other.arrivalPoint.position);
    }

}
