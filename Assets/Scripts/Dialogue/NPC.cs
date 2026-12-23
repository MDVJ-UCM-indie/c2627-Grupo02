using UnityEngine;
using Yarn.Unity;
using Yarn.Unity.Attributes;


public class NPC: MonoBehaviour
{
    [SerializeField] private DialogueRunner yarnRunner;
    [SerializeField] private YarnProject yarnProject;
    [SerializeField, YarnNode(nameof(yarnProject))] string nodo;
    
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
        yarnRunner.RunDialogue(nodo);
        Debug.Log("Fin de conversacion");
        
    }
}