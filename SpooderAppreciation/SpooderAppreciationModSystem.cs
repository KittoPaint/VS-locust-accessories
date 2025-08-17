using SpooderAppreciation.src;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Config;
using Vintagestory.API.Server;

namespace SpooderAppreciation
{
    public class SpooderAppreciationModSystem : ModSystem
    {

        public override void StartPre(ICoreAPI api)
        {

        }

        public override void Start(ICoreAPI api)
        {
            base.Start(api);
            api.Logger.Notification("PickupLocust mod started on {0}", api.Side);
            api.RegisterEntityBehaviorClass("pickuplocust", typeof(PickupLocustBehavior));

            if (api.Side == EnumAppSide.Server)
            {
                var sapi = api as ICoreServerAPI;

                sapi.Event.OnEntitySpawn += (entity) =>
                {
                    if (entity.Code?.Path.StartsWith("locust-") == true)
                    {
                        entity.AddBehavior(new PickupLocustBehavior(entity));
                    }
                };
            }
        }

        public override void StartServerSide(ICoreServerAPI api)
        {
            Mod.Logger.Notification("Hello from template mod server side: " + Lang.Get("spooderappreciation:hello"));
        }

        public override void StartClientSide(ICoreClientAPI api)
        {
            Mod.Logger.Notification("Hello from template mod client side: " + Lang.Get("spooderappreciation:hello"));
        }

    }
}
