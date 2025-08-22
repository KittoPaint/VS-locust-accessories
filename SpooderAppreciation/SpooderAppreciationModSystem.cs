using SpooderAppreciation.src;
using Vintagestory.API.Common;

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
