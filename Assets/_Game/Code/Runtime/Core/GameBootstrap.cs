using PlantGame.Data;
using PlantGame.Save;
using PlantGame.Scenes;
using UnityEngine; 
using PlantGame.Inventory;
namespace PlantGame.Core
{
    public sealed class GameBootstrap : MonoBehaviour
    {
        [Header("Startup")]
        [SerializeField] private bool loadMainMenuOnStart = true;

        private static bool hasBootstrapped;

        private void Awake()
        {
            if (hasBootstrapped)
            {
                Destroy(gameObject);
                return;
            }

            hasBootstrapped = true;

            DontDestroyOnLoad(gameObject);

            CreateCoreSystems();
            InitializeCoreSystems();
        }

        private void Start()
        {
            if (loadMainMenuOnStart && SceneLoader.Instance != null)
            {
                SceneLoader.Instance.LoadMainMenu();
            }
        }

        private void CreateCoreSystems()
        {
            CreateSystemIfMissing<GameManager>("GameManager");
            CreateSystemIfMissing<SceneLoader>("SceneLoader");
            CreateSystemIfMissing<SaveSystem>("SaveSystem");
            CreateSystemIfMissing<DataRegistry>("DataRegistry");
            CreateSystemIfMissing<InventoryManager>("InventoryManager");
        }

        private void InitializeCoreSystems()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.Initialize();
            }

            if (DataRegistry.Instance != null)
            {
                DataRegistry.Instance.Initialize();
            }

            if (SaveSystem.Instance != null)
            {
                SaveSystem.Instance.Initialize();
            }

            if (InventoryManager.Instance != null)
            {
                InventoryManager.Instance.Initialize();
            }

            Debug.Log("[GameBootstrap] Bootstrap completed.");
        }

        private T CreateSystemIfMissing<T>(string objectName) where T : Component
        {
            T existingSystem = FindAnyObjectByType<T>();

            if (existingSystem != null)
            {
                return existingSystem;
            }

            GameObject systemObject = new GameObject(objectName);
            systemObject.transform.SetParent(transform);

            return systemObject.AddComponent<T>();
        }
    }
}