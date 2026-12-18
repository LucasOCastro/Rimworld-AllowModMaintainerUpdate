using System.Reflection;
using HarmonyLib;
using Verse;

namespace AllowModUpdate
{
    public class ModEntry : Mod
    {
        public ModEntry(ModContentPack content) : base(content)
        {
            Log.Message("AllowModUpdate loaded");
            new Harmony(Content.ModMetaData.PackageId)
                .PatchAll(Assembly.GetExecutingAssembly());
        }
    }
}