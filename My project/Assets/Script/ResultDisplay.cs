using TMPro;
using UnityEngine;
using static ColorMixerUI;

public class ResultDisplay : MonoBehaviour
{
    public TMP_Text resultText;
   
    void Start()
    {
        float score = GameResult.score;
        resultText.text = $" ";

        if (score > 90)
            resultText.text += "\na";
        else if (score > 70)
            resultText.text += "\nb";
        else
            resultText.text += "\nc";
    }

}
