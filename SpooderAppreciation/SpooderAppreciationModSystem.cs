using HarmonyLib;
using SpooderAppreciation.src.blockentity;
using SpooderAppreciation.src.blocks;
using Vintagestory.API.Common;

namespace SpooderAppreciation
{
    public class SpooderAppreciationModSystem : ModSystem
    {
        Harmony harmony;
        public override void Start(ICoreAPI api)
        {
            base.Start(api);
            harmony = new Harmony("spooderappreciation");
            harmony.PatchAll();
            api.RegisterBlockEntityClass("spooderappreciation:blockentitylocustcontainer", typeof(BlockEntityLocustContainer));
            api.RegisterBlockClass("spooderappreciation:blocklocustcontainer", typeof(BlockLocustContainer));
        }

        public override void Dispose()
        {
            harmony?.UnpatchAll("spooderappreciation");
        }

    }
}
