using UnityEngine;

public class RewardManager : MonoBehaviour
{
    [System.Serializable]
    public struct Reward
    {
        public int minScore;
        public Sprite trophySprite;
        public string message;
    }

    public Reward[] rewards;

    public Reward GetRewardForScore(int score)
    {
        Reward chosen = default;
        bool found = false;

        for (int i = 0; i < rewards.Length; i++)
        {
            if (score >= rewards[i].minScore)
            {
                chosen = rewards[i];
                found = true;
            }
        }

        if (!found)
        {
            return new Reward { minScore = 0, trophySprite = null, message = "" };
        }
        return chosen;
    }
}
