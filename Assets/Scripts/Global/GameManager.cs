using JetInAir.Character;
using JetInAir.UISystem;
using UnityEngine;
using UnityEngine.Serialization;

namespace JetInAir
{
    public enum GameResultType
    {
        Successful,
        Failed,
    }
    public sealed class GameManager:PersistentSingleton<GameManager>
    {
        public PlayerController playerController;
        public UIGamePanel gamePanel;
        public Transform player;
        [SerializeField] private int score;
        public int maxScore;

        public int gameCompletion;
        public bool hasBoss;
        public int Score
        {
            get => score;
            set => score = Mathf.Clamp(value, 0, maxScore);
        }
        public void AddScore(int scoreToApply) => Score += scoreToApply;
        public void ReduceScore(int scoreToApply) => Score -= scoreToApply;
        public void ResetScore() => Score = 0;

        public void BeforeStartGame()
        {
            
        }
        public void StartGame()
        {
            
        }
        public void EndGame()
        {
            
        }

        public void AfterEndGame()
        {
            
        }
    }
}