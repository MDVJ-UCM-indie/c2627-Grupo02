using TMPro;
using UnityEngine;

public class Stairs :MonoBehaviour
{
    private Interactable inter;


    private Outline outline;

    private Vector3 TPCoord;

    [SerializeField] private Stairs other;


    private void Awake()
    {
        inter = GetComponentInParent<Interactable>();
        inter.InteractWithEntity += Interact;
        TPCoord = gameObject.transform.position;
    }



    private void OnDestroy()
    {
        inter.InteractWithEntity -= Interact;
    }


    
    protected void Interact()
    {
        Debug.Log("Escaleras, "+other.TPCoord);
        // GameManager.PersistentGameManager.player.transform.position = other.TPCoord;
        var player = GameManager.PersistentGameManager.player;
        var cc = player.GetComponent<CharacterController>();

        if (cc != null) cc.enabled = false;
        player.transform.position = other.TPCoord;
        player.GetComponent<ClickMovement>().nextPosition = other.TPCoord;
        if (cc != null) cc.enabled = true;
    }

}
