using TMPro;
using UnityEngine;

public class DebugTalk :MonoBehaviour
{
    private Interactable inter;


    private Outline outline;

    public string voiceLine;



    private void Awake()
    {
        inter = GetComponentInParent<Interactable>();
        inter.InteractWithEntity += Interact;
    }



    private void OnDestroy()
    {
        inter.InteractWithEntity -= Interact;
    }


    
    protected void Interact()
    {
        Debug.Log(voiceLine);
    }

}
