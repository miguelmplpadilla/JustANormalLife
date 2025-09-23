using TMPro;
using UnityEngine;

public class DefaultGameController : MonoBehaviour
{
    public TextMeshProUGUI textDescription;
    
    public void EndGame(int endNum)
    {
        MinigamesHandler.instance.EndMinigame(endNum);
    }

    public void SetDescriptionText(string description)
    {
        textDescription.text = description;
    }
}
