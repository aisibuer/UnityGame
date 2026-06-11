using UnityEngine;

namespace PlantGame.Data
{
    [CreateAssetMenu(
        fileName = "NewItemDefinition",
        menuName = "Plant Game/Data/Item Definition"
    )]
    public sealed class ItemDefinition : GameDefinition
    {
        [Header("Item")]
        [SerializeField] private ItemType itemType;
        [SerializeField] private RarityType rarity;
        [SerializeField] private int maxStack = 99;
        [SerializeField] private int sellPrice = 1;

        public ItemType ItemType => itemType;
        public RarityType Rarity => rarity;
        public int MaxStack => maxStack;
        public int SellPrice => sellPrice;
    }
}