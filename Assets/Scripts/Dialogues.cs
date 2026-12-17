using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.Rendering.Universal;

public class Dialogues : MonoBehaviour
{
    // for debug only
    public TextAsset dialogueText;

    public List<string> beginLines = new List<string>();
    public List<string> interrogationLines = new List<string>();
    public List<string> endWelcomeLines = new List<string>();
    public List<string> endNopeLines = new List<string>();
    public TMP_Text dialogueDisplay;

    public void LoadNewDialogue(TextAsset dialogueText) {
        
        var lines = dialogueText.text.Split(System.Environment.NewLine);
        beginLines.Clear();
        interrogationLines.Clear();
        endWelcomeLines.Clear();
        endNopeLines.Clear();
        var output = beginLines;
        foreach (var line in lines) {
            
            if (line.StartsWith("INTERROGATION")) {
                output = interrogationLines;
            }
            else if (line.StartsWith("ENDWELCOME")) {
                output = endWelcomeLines;
            }
            else if (line.StartsWith("ENDNOPE")) {
                output = endNopeLines;
            } else {
                output.Add(line);
            }
        }

    }
    public void ClearDialog()
    {
        dialogueDisplay.text = "";
    }
    public IEnumerator RunDialogue(List<string> lines) {
        // TODO: disable UI interaction while dialogue is running
        bool playerSpeaking = true;
        foreach (var line in lines) {
            if (line == "") {
                playerSpeaking = !playerSpeaking;
                continue;
            }

            dialogueDisplay.text = (playerSpeaking ? "<color=\"white\">" : "<color=\"black\">") + line +"</color>";
            playerSpeaking = !playerSpeaking;
            yield return new WaitForSeconds(4f);
        }
        // TODO: enable UI interaction



    }

    void Start()
    {
        // debug only
       // LoadNewDialogue(dialogueText);
        
    }

    void Update()
    {
        
    }
}
