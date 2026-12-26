using UnityEngine;


public class NPC: MonoBehaviour
{
    [SerializeField] private DialogueData dialogue;
    private Interactable inter;

    private void Awake()
    {
        inter = GetComponent<Interactable>();
        inter.InteractWithEntity += Talk;
    }

    private void OnDestroy()
    {
        inter.InteractWithEntity -= Talk;
    }

    private void Talk()
    {
        DialogueManager.Instance.StartDialogue(dialogue);
    }
}