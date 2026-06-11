using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PlantGame.Scenes
{
    public sealed class SceneLoader : MonoBehaviour
    {
        public static SceneLoader Instance { get; private set; }

        private bool isLoading;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        public void LoadMainMenu()
        {
            LoadScene(SceneNames.MainMenu);
        }

        public void LoadHome()
        {
            LoadScene(SceneNames.Home);
        }

        public void LoadScene(string sceneName)
        {
            if (string.IsNullOrWhiteSpace(sceneName))
            {
                Debug.LogError("[SceneLoader] Scene name is empty.");
                return;
            }

            if (isLoading)
            {
                Debug.LogWarning("[SceneLoader] A scene is already loading.");
                return;
            }

            StartCoroutine(LoadSceneRoutine(sceneName));
        }

        private IEnumerator LoadSceneRoutine(string sceneName)
        {
            isLoading = true;

            Debug.Log($"[SceneLoader] Loading scene: {sceneName}");

            AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);

            if (operation == null)
            {
                Debug.LogError($"[SceneLoader] Failed to load scene: {sceneName}");
                isLoading = false;
                yield break;
            }

            while (!operation.isDone)
            {
                yield return null;
            }

            Debug.Log($"[SceneLoader] Loaded scene: {sceneName}");

            isLoading = false;
        }
    }
}