using SpooderAppreciation.src;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Config;
using Vintagestory.API.Server;

namespace SpooderAppreciation
{
    public class SpooderAppreciationModSystem : ModSystem
    {
        public override void Start(ICoreAPI api)
        {
            base.Start(api);
            api.RegisterBlockEntityClass("spooderappreciation:blockentitylocustcontainer", typeof(BlockEntityLocustContainer));
            api.RegisterBlockClass("spooderappreciation:blocklocustcontainer", typeof(BlockLocustContainer));
        }

    }
}
