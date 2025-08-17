using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.Datastructures;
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
            try
            {
                Item locustItem = player.World.ClassRegistry.CreateItem("spooderappreciation:capturedlocust");
                if (locustItem == null)
                {
                    player.Api.Logger.Error("[SpooderAppreciation] item is null");
                    return;
                }

                player.Api.Logger.Notification("[SpooderAppreciation] capturedlocust item FOUND: {0}", locustItem.Code);

                ItemStack locustStack = new ItemStack(locustItem, 1);
                //locustStack.Attributes = new TreeAttribute();
                //locustStack.Attributes = entity.Attributes.Clone();
                locustStack.Attributes.SetString("entityCode", entity.Code.ToString());

                if (!player.TryGiveItemStack(locustStack))
                {
                    sapi.World.SpawnItemEntity(locustStack, player.Pos.XYZ);
                }
                entity.Die(EnumDespawnReason.Removed);
            }
            catch (Exception ex)
            {
                player.Api.Logger.Error("[SpooderAppreciation] Exception in OnInteract: {0}\n{1}", ex.Message, ex.StackTrace);
            }
        }


        public override string PropertyName() => "spooderappreciation:pickuplocust";

        //bool HasTag(Entity entity, string tag)
        //{
        //    var tags = entity.Properties?.Attributes?["code"]?["tags"]?.AsArray<string>();
        //    if (tags == null) return false;
        //    return tags.Contains(tag, StringComparer.OrdinalIgnoreCase);
        //}

    }
}
