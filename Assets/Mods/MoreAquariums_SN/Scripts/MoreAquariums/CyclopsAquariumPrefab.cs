using Nautilus.Assets;
using Nautilus.Crafting;

namespace DaftAppleGames.MoreAquariums
{
    /// <summary>
    /// Registers a room aquarium with glass in the shape of a Cyclops
    /// </summary>
    public class CyclopsAquariumPrefab : AquariumPrefab
    {
        public static PrefabInfo PrefabInfo { get; private set; }
        
        /// Properties of the aquarium
        private const string ClassId = "CyclopsAquarium";
        private const string DisplayName = "Cyclops Aquarium";
        private const string Description = "A Cyclops-shaped glass aquarium with capacity for 4 fish.";
        private const string IconAssetName = "CyclopsAquariumIcon.png";
        private const string PrefabAssetName = "CyclopsAquariumPrefab.prefab";
        
        // Recipe for the builder
        private static readonly RecipeData Recipe = new RecipeData(
            new Ingredient(TechType.Titanium, 2),
            new Ingredient(TechType.CopperWire, 1),
            new Ingredient(TechType.Glass, 5));
        
        /// <summary>
        /// Registers the new prefab
        /// </summary>
        public static void Register() => PrefabInfo = RegisterInternal(ClassId, DisplayName, Description, IconAssetName, PrefabAssetName, Recipe);
    }
}
