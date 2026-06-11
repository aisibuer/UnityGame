// 初始化和开始新游戏 
using UnityEngine;

namespace PlantGame.Core 
{
    public sealed class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public bool IsInitialized { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        public void Initialize()
        {
            if (IsInitialized)
            {
                return;
            }

            IsInitialized = true;
            Debug.Log("[GameManager] Initialized.");
        }

        public void StartNewGame()
        {
            Debug.Log("[GameManager] Start new game.");

            if (Save.SaveSystem.Instance != null)
            {
                Save.SaveSystem.Instance.CreateNewSave();
            }
        }
    }
}