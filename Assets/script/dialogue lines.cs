using TMPro;
using UnityEngine;

public class dialoguelines : MonoBehaviour
{
   [SerializeField] string[] timelineTextLines;
    [SerializeField] TMP_Text dialogueText;
    int currentline=0;
    public void NextDialogueLine()
    {
        currentline++;
        dialogueText.text=timelineTextLines[currentline];
        
    }
}
