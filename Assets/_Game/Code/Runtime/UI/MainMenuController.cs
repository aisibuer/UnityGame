using PlantGame.Core;
using PlantGame.Save;
using PlantGame.Scenes;
using UnityEngine;

namespace PlantGame.UI
{
    public sealed class MainMenuController : MonoBehaviour
    {
        public void OnStartGameClicked()
        {
            Debug.Log("[MainMenuController] Start game clicked.");

            if (GameManager.Instance == null)
            {
                Debug.LogError("[MainMenuController] GameManager is missing.");
                return;
            }

            if (SaveSystem.Instance == null)
            {
                Debug.LogError("[MainMenuController] SaveSystem is missing.");
                return;
            }

            if (SceneLoader.Instance == null)
            {
                Debug.LogError("[MainMenuController] SceneLoader is missing.");
                return;
            }

            SaveSystem.Instance.LoadOrCreateSave();
            SceneLoader.Instance.LoadHome();
        }

        public void OnNewGameClicked()
        {
            Debug.Log("[MainMenuController] New game clicked.");

            if (GameManager.Instance == null)
            {
                Debug.LogError("[MainMenuController] GameManager is missing.");
                return;
            }

            if (SceneLoader.Instance == null)
            {
                Debug.LogError("[MainMenuController] SceneLoader is missing.");
                return;
            }

            GameManager.Instance.StartNewGame();
            SceneLoader.Instance.LoadHome();
        }

        public void OnQuitGameClicked()
        {
            Debug.Log("[MainMenuController] Quit game clicked.");

#if UNITY_EDITOR
            Debug.Log("[MainMenuController] Quit is ignored in Unity Editor.");
#else
            Application.Quit();
#endif
        }
    }
}