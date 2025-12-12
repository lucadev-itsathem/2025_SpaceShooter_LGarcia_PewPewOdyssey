
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI : MonoBehaviour
{
    [SerializeField] Image healthBar;
    [SerializeField] public TMP_Text scoreText;
    [SerializeField] PlayerSpaceShip player;
    public static UI instance;

    void Start()
    {
        if (player == null) player = Object.FindFirstObjectByType<PlayerSpaceShip>();
        instance = this;
    }

    void Update()
    {
        if (player != null && healthBar != null)
        {
            healthBar.fillAmount = player.health / player.maxHealth;
        }
    }

    public int score = 0;
    public void AddScore(int value)
    {
        score += value;
        if (scoreText != null) scoreText.text = "Score: " + score;
    }
}
