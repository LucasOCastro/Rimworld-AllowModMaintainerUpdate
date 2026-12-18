using HarmonyLib;
using Verse.Steam;

namespace AllowModUpdate
{
    [HarmonyPatch(typeof(WorkshopItemHook))]
    public class AllowUpdatePatches
    {
        [HarmonyPostfix, HarmonyPatch(nameof(WorkshopItemHook.MayHaveAuthorNotCurrentUser), MethodType.Getter)]
        public static void Allow_Postfix(ref bool __result)
        {
            __result = false;
        }
    }
}