using Nautilus.Assets;
using Nautilus.Crafting;

namespace DaftAppleGames.MoreAquariums
{
    /// <summary>
    /// Registers a room aquarium with glass in the shape of a Peeper
    /// </summary>
    public class PeeperAquariumPrefab : AquariumPrefab
    {
        public static PrefabInfo PrefabInfo { get; private set; }
        
        /// Properties of the aquarium
        private const string ClassId = "PeeperAquarium";
        private const string IconAssetName = "PeeperAquariumIcon.png";
        private const string PrefabAssetName = "PeeperAquariumPrefab.prefab";
        
        // Recipe for the builder
        private static readonly RecipeData Recipe = new RecipeData(
            new Ingredient(TechType.Titanium, 2),
            new Ingredient(TechType.CopperWire, 1),
            new Ingredient(TechType.Glass, 5));
        
        /// <summary>
        /// Registers the new prefab
        /// </summary>
        public static void Register() => PrefabInfo = RegisterInternal(ClassId, IconAssetName, PrefabAssetName, Recipe);
    }
}
