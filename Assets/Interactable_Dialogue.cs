using Unity.VisualScripting;
using UnityEngine;

public class Interactable_Dialogue : MonoBehaviour, IInteractable
{
    
    public DialogueManager dialogueManager;
    public bool inDialogue = false;

    private void Awake()
    {
        dialogueManager = ServiceHub.Instance.GetComponentInChildren<DialogueManager>();
    }
    public void Interact()
    {
        if(inDialogue == true)
        {
            inDialogue = dialogueManager.DialogueEnded();
            dialogueManager.DisplayNextSentence();
            return;
        }
        inDialogue = true;
        dialogueManager.StartDiologue(dialogue);
        
    }
    
    public Dialogue dialogue;
}
