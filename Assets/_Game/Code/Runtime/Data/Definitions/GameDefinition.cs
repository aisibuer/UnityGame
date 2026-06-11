using UnityEngine;

namespace PlantGame.Data
{
    public abstract class GameDefinition : ScriptableObject
    {
        [Header("Basic")]
        [SerializeField] private string id;
        [SerializeField] private string displayName;
        [SerializeField] private string displayNameKey;
        [SerializeField] private Sprite icon;

        public string Id => id;
        public string DisplayName => displayName;
        public string DisplayNameKey => displayNameKey;
        public Sprite Icon => icon;
    }
}