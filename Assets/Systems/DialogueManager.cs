using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class DialogueManager : MonoBehaviour
{
    public Queue<string> sentances;
    public UIManager UIManager;
    public PlayerMovementController player;

    private void Start()
    {
        sentances = new Queue<string>();
    }
    public void StartDiologue(Dialogue dialogue)
    {
        sentances.Clear();
        UIManager.ShowDialoguePanel();
        foreach(string sentance in dialogue.sentances)
        {
            sentances.Enqueue(sentance);
        }
        DisplayNextSentence();
    }
    public void DisplayNextSentence()
    {
        player.DisableMovment();
        if(sentances.Count == 0)
        {
            UIManager.HideDialoguePanel();
            player.EnableMovement();
            return;
        }
        string sentance = sentances.Dequeue();
        UIManager.ChangeText(sentance);
    }
    public bool DialogueEnded()
    {
        return sentances.Count > 0;
    }



}
