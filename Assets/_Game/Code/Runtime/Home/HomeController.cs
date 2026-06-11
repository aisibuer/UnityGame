using PlantGame.Save;
using PlantGame.Scenes;
using UnityEngine;
namespace PlantGame.Home
{
    public sealed class HomeController : MonoBehaviour
    {
        [Header("Panels")]
        [SerializeField] private GameObject bedPanel;
        [SerializeField] private GameObject portalPanel;
        [SerializeField] private GameObject phonePanel;
        [SerializeField] private GameObject messagePanel;

        [Header("Roots")]
        [SerializeField] private GameObject homeButtonsRoot;

        private void Start()
        {
            CloseAllPanels();

            Debug.Log("[HomeController] Home scene started.");
        }

        public void OnBedClicked()
        {
            Debug.Log("[HomeController] Bed clicked.");

            CloseAllPanels();

            if (bedPanel != null)
            {
                bedPanel.SetActive(true);
            }
        }

        public void OnSaveGameClicked()
        {
            Debug.Log("[HomeController] Save game clicked.");

            if (SaveSystem.Instance == null)
            {
                Debug.LogError("[HomeController] SaveSystem is missing.");
                return;
            }

            SaveSystem.Instance.Save();
            ShowMessagePanel();
        }

        public void OnSleepClicked()
        {
            Debug.Log("[HomeController] Sleep clicked.");

            if (SaveSystem.Instance == null)
            {
                Debug.LogError("[HomeController] SaveSystem is missing.");
                return;
            }

            SaveSystem.Instance.AdvanceOneDay();
            ShowMessagePanel();
        }

        public void OnPortalClicked()
        {
            Debug.Log("[HomeController] Portal clicked.");

            CloseAllPanels();

            if (portalPanel != null)
            {
                portalPanel.SetActive(true);
            }
        }

        public void OnGoStallClicked()
        {
            Debug.Log("[HomeController] Go stall clicked.");

            // 摊位场景还没创建，先只打印日志。
            // 后面创建 Stall 场景后，这里改成：
            // SceneLoader.Instance.LoadScene(SceneNames.Stall);

            ShowMessagePanel();
        }

        public void OnGoSpaceshipClicked()
{
    Debug.Log("[HomeController] Go spaceship clicked.");

    if (SceneLoader.Instance == null)
    {
        Debug.LogError("[HomeController] SceneLoader is missing.");
        return;
    }

    SceneLoader.Instance.LoadScene(SceneNames.Explore);
}

        public void OnPhoneClicked()
        {
            Debug.Log("[HomeController] Phone clicked.");

            CloseAllPanels();

            if (phonePanel != null)
            {
                phonePanel.SetActive(true);
            }
        }

        public void OnPhoneCallClicked()
        {
            Debug.Log("[HomeController] Phone call clicked.");
            ShowMessagePanel();
        }

        public void OnMessageClicked()
        {
            Debug.Log("[HomeController] Message clicked.");
            ShowMessagePanel();
        }

        public void OnOnlineShopClicked()
        {
            Debug.Log("[HomeController] Online shop clicked.");
            ShowMessagePanel();
        }

        public void OnShipFuelClicked()
        {
            Debug.Log("[HomeController] Ship fuel app clicked.");
            ShowMessagePanel();
        }

        public void OnSocialMediaClicked()
        {
            Debug.Log("[HomeController] Social media clicked.");
            ShowMessagePanel();
        }

        public void OnClosePanelClicked()
        {
            Debug.Log("[HomeController] Close panel clicked.");

            CloseAllPanels();
        }

        public void OnReturnMainMenuClicked()
        {
            Debug.Log("[HomeController] Return main menu clicked.");

            if (SceneLoader.Instance == null)
            {
                Debug.LogError("[HomeController] SceneLoader is missing.");
                return;
            }

            SceneLoader.Instance.LoadMainMenu();
        }

        private void CloseAllPanels()
        {
            if (bedPanel != null)
            {
                bedPanel.SetActive(false);
            }

            if (portalPanel != null)
            {
                portalPanel.SetActive(false);
            }

            if (phonePanel != null)
            {
                phonePanel.SetActive(false);
            }
 
            if (messagePanel != null)
            {
                messagePanel.SetActive(false);
            }
        }

        private void ShowMessagePanel()
        {
            if (messagePanel != null)
            {
                messagePanel.SetActive(true);
            }
        }
    }
}