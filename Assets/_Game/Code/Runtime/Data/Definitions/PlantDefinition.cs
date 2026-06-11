using UnityEngine;

namespace PlantGame.Data
{
    [CreateAssetMenu(
        fileName = "NewPlantDefinition",
        menuName = "Plant Game/Data/Plant Definition"
    )]
    public sealed class PlantDefinition : GameDefinition
    {
        [Header("Plant")]
        [SerializeField] private string scientificName;
        [SerializeField] private PlantLifeForm lifeForm;
        [SerializeField] private RarityType rarity;

        [Header("Growth")]
        [SerializeField] private int growthDays = 3;

        [Header("Inventory")]
        [SerializeField] private ItemDefinition harvestItem;

        public string ScientificName => scientificName;
        public PlantLifeForm LifeForm => lifeForm;
        public RarityType Rarity => rarity;
        public int GrowthDays => growthDays;
        public ItemDefinition HarvestItem => harvestItem;
    }
}