using System.Collections.Generic;
using UnityEngine;
using TMPro; // ← これを追加！
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class ColorMixerUI : MonoBehaviour
{
    public Image baseImage;
    public List<Image> colorButtons;
    private List<Color> selectedColors = new List<Color>();

    public Color targetColor = new Color(0.6f, 0.4f, 0.2f); // 目標色
    public TMP_Text scoreText; // ← TextMeshPro用の変数

    public TMP_Text evaluationText; // 評価コメント用のTextMeshPro


    public static class GameResult
    {
        public static float score;

    }
    public void OnColorClicked(Image clickedImage)
    {
        if (selectedColors.Count >= 4)
        {
            selectedColors.RemoveAt(0);
        }
        selectedColors.Add(clickedImage.color);
    }



    public void OnConfirmClicked()
    {
        if (selectedColors.Count == 0) return;

        Color mixedColor = MixColors(selectedColors);
        baseImage.color = mixedColor;

        float score = CalculateScore(mixedColor);
        GameResult.score = score; // リザルトシーン用に保存

        // スコアは表示せず、評価コメントだけ表示
        if (score > 90)
            evaluationText.text = "Perfect";
        else if (score > 70)
            evaluationText.text = "So close";
        else
            evaluationText.text = "Completely different";

        // シーン移動する場合はここで呼び出し
        // SceneManager.LoadScene("result");
    }



    public void OnResetClicked()
    {
        selectedColors.Clear();
        baseImage.color = Color.white;
        scoreText.text = ""; // スコア表示をリセット
    }

    private Color MixColors(List<Color> colors)
    {
        if (colors.Count == 0) return Color.white;

        Color result = Color.black;
        foreach (Color c in colors)
        {
            result += c;
        }
        return result / colors.Count;
    }

    private float ColorDistance(Color a, Color b)
    {
        return Mathf.Sqrt(
            Mathf.Pow(a.r - b.r, 2) +
            Mathf.Pow(a.g - b.g, 2) +
            Mathf.Pow(a.b - b.b, 2)
        );
    }

    private float CalculateScore(Color mixedColor)
    {
        float distance = ColorDistance(mixedColor, targetColor);
        return Mathf.Max(0, 100 - distance * 100);
    }
}