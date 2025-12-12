using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] TMP_Text finalScoreText;
    [SerializeField] Image trophyImage;
    [SerializeField] TMP_Text messageText;
    [SerializeField] RewardManager rewardManager;
    int finalScore;

    private void Start()
    {
        if (finalScoreText == null) 
            { finalScore = 0; }

        else
            { finalScore = UI.instance.score; }

        finalScoreText.text = "Score: " + finalScore;

        var reward = rewardManager.GetRewardForScore(finalScore);
        trophyImage.sprite = reward.trophySprite;
        messageText.text = reward.message;

    }

    public void Retry()
    {
        SceneManager.LoadScene("MainScene");
    }

    public void ExitToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
