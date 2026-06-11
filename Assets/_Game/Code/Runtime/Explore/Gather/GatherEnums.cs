namespace PlantGame.Runtime.Explore.Gather
{
    /// <summary>
    /// 采集时进入的小游戏类型。
    /// 工具会决定使用哪一种小游戏。
    /// </summary>
    public enum GatherMiniGameType
    {
        None = 0,

        /// <summary>
        /// 铲子类工具使用。
        /// 类似宝石迷阵式挖矿三消。
        /// </summary>
        Match3Mining = 100,

        /// <summary>
        /// 镰刀类工具使用。
        /// 类似水果忍者式切割采集。
        /// </summary>
        SliceHarvest = 200
    }

    /// <summary>
    /// 采集小游戏评分。
    /// 数值越大，评分越高。
    /// 后面会用这个顺序做比较，所以不要随便改数值顺序。
    /// </summary>
    public enum GatherRating
    {
        None = 0,

        C = 10,
        B = 20,
        A = 30,
        S = 40,
        SS = 50
    }

    /// <summary>
    /// 格子里实际存放的资源类型。
    /// 
    /// 注意：
    /// 这是“格子库存类型”，不是最终获得的物品类型。
    /// 例如：
    /// 格子里存的是 PlantResource，
    /// 但结算时可能变成普通枝条、带花苞枝条、整株植物。
    /// </summary>
    public enum GatherResourceType
    {
        None = 0,

        /// <summary>
        /// 植物资源。
        /// 可以结算成枝条、带花苞枝条、整株植物等。
        /// </summary>
        Plant = 10,

        /// <summary>
        /// 昆虫资源。
        /// 可以结算成昆虫部分、完整昆虫等。
        /// </summary>
        Insect = 20,

        /// <summary>
        /// 土壤资源。
        /// 铲子的主要目标。
        /// </summary>
        Soil = 30,

        /// <summary>
        /// 杂质、垃圾、废料资源。
        /// 铲子和镰刀都可能采到。
        /// </summary>
        Impurity = 40
    }

    /// <summary>
    /// 采集结算后，玩家实际拿到的形态。
    /// 
    /// 例如：
    /// 同样是植物资源，用镰刀可能获得 PlantCutting，
    /// 用铲子极小概率获得 WholePlant。
    /// </summary>
    public enum GatherOutputForm
    {
        None = 0,

        /// <summary>
        /// 土壤类产物。
        /// </summary>
        Soil = 10,

        /// <summary>
        /// 杂质、垃圾、废料类产物。
        /// </summary>
        Impurity = 20,

        /// <summary>
        /// 普通植物枝条、叶片、插穗。
        /// </summary>
        PlantCutting = 30,

        /// <summary>
        /// 带花苞枝条。
        /// 直接售卖价值更高。
        /// </summary>
        BuddedCutting = 40,

        /// <summary>
        /// 整株植物。
        /// 可培育、繁殖，价值最高。
        /// </summary>
        WholePlant = 50,

        /// <summary>
        /// 昆虫部分，例如翅膀、甲壳、触角。
        /// </summary>
        InsectPart = 60,

        /// <summary>
        /// 完整昆虫。
        /// 比昆虫部分更稀有。
        /// </summary>
        WholeInsect = 70
    }

    /// <summary>
    /// 采集结算后的品质。
    /// 
    /// 注意：
    /// 这是“采集品质”，不是物品稀有度。
    /// 例如：
    /// 普通红双喜月季枝条也可以有 Excellent 品质。
    /// </summary>
    public enum GatherItemQuality
    {
        None = 0,

        /// <summary>
        /// 受损、残缺、低品质。
        /// </summary>
        Damaged = 10,

        /// <summary>
        /// 普通品质。
        /// </summary>
        Normal = 20,

        /// <summary>
        /// 良好品质。
        /// </summary>
        Good = 30,

        /// <summary>
        /// 优秀品质。
        /// </summary>
        Excellent = 40,

        /// <summary>
        /// 完美品质。
        /// </summary>
        Perfect = 50
    }
}