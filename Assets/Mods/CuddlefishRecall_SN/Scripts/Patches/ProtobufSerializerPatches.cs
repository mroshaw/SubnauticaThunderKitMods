using HarmonyLib;
using UnityEngine;

namespace DaftAppleGames.CuddlefishRecall_SN.Patches
{
    /// <summary>
    /// Harmony patches for the save game serializer
    /// </summary>
    internal class ProtobufSerializerPatches
    {
        [HarmonyPatch(typeof(ProtobufSerializer))]
        internal class ProtobufSerializerPatch
        {
            /// <summary>
            /// Keeps the Cuddlefish PingInstance out of save games. It's recreated on load by the mod, but if the mod
            /// were uninstalled, a visible ping would be restored with no origin and break all HUD pings.
            /// </summary>
            [HarmonyPatch("ShouldSerialize")]
            [HarmonyPostfix]
            public static void ShouldSerialize_Postfix(Component comp, ref bool __result)
            {
                if (__result && comp is PingInstance && comp.GetComponent<CreatureRecallAction>())
                {
                    __result = false;
                }
            }
        }
    }
}
