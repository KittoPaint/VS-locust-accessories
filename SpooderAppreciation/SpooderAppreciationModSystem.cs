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
            api.Logger.Notification("PickupLocust mod started on {0}", api.Side);

            api.RegisterBlockEntityClass("spooderappreciation:blockentitylocustcontainer", typeof(BlockEntityLocustContainer));
            api.RegisterBlockClass("spooderappreciation:blocklocustcontainer", typeof(BlockLocustContainer));
         
            // api.Network.RegisterChannel("animalcagesnetwork").RegisterMessageType<CageConfig>(); // todo check if needed
            //api.RegisterEntityBehaviorClass("spooderappreciation:pickuplocust", typeof(PickupLocustBehavior));

            //if (api is ICoreServerAPI sapi)
            //{
            //    sapi.Event.OnEntityLoaded += (entity) =>
            //    {
            //        if (entity.Code?.Path.StartsWith("locust-") == true
            //        && !entity.HasBehavior("spooderappreciation:pickuplocust"))
            //        {
            //            entity.AddBehavior(new PickupLocustBehavior(entity));
            //            sapi.Logger.Notification("[SpooderAppreciation] Attached PickupLocust to {0}", entity.Code);
            //        }
            //    };
            //}
        }

    }
}
