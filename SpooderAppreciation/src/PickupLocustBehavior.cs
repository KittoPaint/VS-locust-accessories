using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.MathTools;
using Vintagestory.API.Server;
using Vintagestory.GameContent;

namespace SpooderAppreciation.src
{
    internal class PickupLocustBehavior : EntityBehavior
    {
        public PickupLocustBehavior(Entity entity) : base(entity)
        {
        }

        public override void OnInteract(EntityAgent byEntity, ItemSlot itemslot, Vec3d hitPosition, EnumInteractMode mode, ref EnumHandling handled)
        {
            if (mode == EnumInteractMode.Interact && byEntity is EntityPlayer player)
            {
                var sapi = entity.Api as ICoreServerAPI;
                sapi?.Logger.Debug("OnInteract triggered: {0} by {1}", entity.Code, byEntity?.GetName());

                if (sapi != null
                    && player.Controls.RightMouseDown
                    && entity.Code.Path.StartsWith("locust")) // todo hacked "*locust*-hacked"
                {
                    HandlePickup(sapi, player, entity);
                    handled = EnumHandling.PreventDefault;
                }
            }
        }

        private void HandlePickup(ICoreServerAPI sapi, EntityPlayer player, Entity entity)
        {
            // Create an itemstack representing the locust
            ItemStack locustStack = new ItemStack(sapi.World.GetItem(new AssetLocation("spooderappreciation:capturedlocust")));

            // Try to give to player
            if (!player.TryGiveItemStack(locustStack))
            {
                sapi.World.SpawnItemEntity(locustStack, player.Pos.XYZ);
            }

            // Remove the entity from world
            entity.Die(EnumDespawnReason.Removed);
        }


        public override string PropertyName() => "pickuplocust";

        //bool HasTag(Entity entity, string tag)
        //{
        //    var tags = entity.Properties?.Attributes?["code"]?["tags"]?.AsArray<string>();
        //    if (tags == null) return false;
        //    return tags.Contains(tag, StringComparer.OrdinalIgnoreCase);
        //}

    }
}
