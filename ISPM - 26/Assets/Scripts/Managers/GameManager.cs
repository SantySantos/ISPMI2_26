using Enums;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;

namespace Managers
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public static GameState gameState;

        private HPSystemComponent playerHealth;

        [FormerlySerializedAs("Player")] [SerializeField]
        public GameObject player;

        public float elapsedTime { get; private set; }

        public int ObstaclesTaken { get; private set; }

        public float DamageDealt { get; private set; }

        public int currentScore { get; private set; }

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }

            if (player != null)
            {
                if (playerHealth == null)
                {
                    playerHealth = player.GetComponent<HPSystemComponent>();

                    if (playerHealth == null)
                    {
                        Debug.LogWarning("Player has no HP system, ADD ONE");
                    }
                }
            }

            gameState = GameState.MainMenu;

            if (playerHealth != null)
            {
                playerHealth.OnDeath += GameOver;
            }
        }

        public void SetPlayer(GameObject player)
        {
            if(player.GetComponent<HPSystemComponent>() != null)
            {
                this.player = player;
                return;
            }

            Debug.LogWarning("Incorrect Assignation of Player");
            
        }
        
        public void IncreaseObstaclesTaken() => ObstaclesTaken++;

        public void IncreaseObstaclesTaken(int amount)
        {
            //can't increment negative values 
            if (amount <= 0)
                return;

            ObstaclesTaken += amount;
        }

        public void IncreaseDamageDealtTaken(float damage)
        {
            if (damage <= 0)
                return;

            DamageDealt += damage;
        }

        public void IncreaseScore(int amount, int multiplier = 1)
        {
            if (multiplier <= 0)
                return;

            currentScore += (amount * multiplier);
        }

        private void Update()
        {
            switch (gameState)
            {
                case GameState.MainMenu:

                    break;

                case GameState.Playing:
                    if (playerHealth == null && player != null)
                    {
                        playerHealth = player.GetComponent<HPSystemComponent>();
                    }
                    
                    else if (playerHealth == null)
                        Debug.LogWarning("Player has no HP system, ADD ONE");

                    elapsedTime += Time.deltaTime;
                    Debug.Log("Time: " + elapsedTime);
                    break;

                case GameState.Paused:
                    
                    break;
                
                case GameState.GameOver:
                    
                    break;
                
            }
        }

        private void OnDisable()
        {
            if (playerHealth != null)
            {
                playerHealth.OnDeath -= GameOver;
            }
        }

        public void GameOver()
        {
            gameState = GameState.GameOver;

            if (TimeManager.Instance != null)
                TimeManager.Instance.isGameRunning = false; // stops timePassed

            Time.timeScale = 0f; // freezes physics and time-based movement

            Debug.Log("Game Over");

        }

        public void StartRun(GameObject newPlayer)
        {
            elapsedTime = 0f;
            ObstaclesTaken = 0;
            DamageDealt = 0f;
            currentScore = 0;

            Time.timeScale = 1f;
            gameState = GameState.Playing;

            if (TimeManager.Instance != null)
            {
                TimeManager.Instance.ResetTimer();
                TimeManager.Instance.isGameRunning = true;
            }

            BindPlayer(newPlayer);
        }

        private void BindPlayer(GameObject newPlayer)
        {
            HPSystemComponent health = newPlayer.GetComponent<HPSystemComponent>();
            if (health == null) return;

            if (playerHealth != null)
                playerHealth.OnDeath -= GameOver;

            player = newPlayer;
            playerHealth = health;
            playerHealth.OnDeath += GameOver;
        }
    }
}