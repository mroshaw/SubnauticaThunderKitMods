using Nautilus.Json;
using Nautilus.Options;
using Nautilus.Options.Attributes;
using static DaftAppleGames.CuddlefishRecall_SN.CuddlefishRecallPlugin;

namespace DaftAppleGames.CuddlefishRecall_SN
{    /// <summary>
    /// Nautilus mod config class
    /// </summary>
    [Menu("Cuddle Fish Recall")]
    public class ModConfigFile : ConfigFile
    {
        [Choice("Recall Method", "Teleport", "Swim")]
        public RecallMoveMethod RecallMoveMethod = RecallMoveMethod.SwimTo;

        /// <summary>
        /// Health regen
        /// </summary>
        [Slider("Health Regen Multiplier", Step = 0.1f, Format = "{0:F2}", Min = 0.0f, Max = 1.0f, DefaultValue = 0.1f)]
        public float HealthRegenModifier = 0.1f;

        [Slider("Recall Swim Velocity", Step = 0.1f, Format = "{0:F2}", Min = 1.0f, Max = 10.0f, DefaultValue = 3.0f)]
        public float RecallSwimVelocity = 3.0f;

        /// <summary>
        /// Keep the HUD indicator visible when Cuddlefish are not being recalled
        /// </summary>
        [Toggle("Always Show Indicator", Tooltip="Show the Cuddlefish location indicator at all times, not just during a recall."), OnChange(nameof(OnAlwaysShowIndicatorChanged))]
        public bool AlwaysShowIndicator = false;
        
        /// <summary>
        /// Enable detailed logging
        /// </summary>
        [Toggle("Detailed logging", Tooltip="Use this to produce a detailed log when reporting bugs. Logs are written to %LOCALAPPDATA%low\\Unknown Worlds\\Subnautica\\Player.log"), OnChange(nameof(OnLoggingChanged))]
        public bool DetailedLogging = false;
        
        /// <summary>
        /// Apply the indicator setting to all Cuddlefish already in the world
        /// </summary>
        private void OnAlwaysShowIndicatorChanged(ToggleChangedEventArgs eventArgs)
        {
            foreach (CreatureRecallAction recallAction in UnityEngine.Object.FindObjectsOfType<CreatureRecallAction>())
            {
                recallAction.UpdateIdlePing();
            }
        }

        /// <summary>
        /// Handle toggling of detailed logging
        /// </summary>
        private void OnLoggingChanged(ToggleChangedEventArgs eventArgs)
        {
            ModDebugLog.SetDetailedLoggingState(eventArgs.Value);
        }
    }
}