using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.MathTools;
using Vintagestory.API.Server;

namespace SpooderAppreciation.src
{
    internal class CapturedLocustItem : Item
    {
        public override void OnHeldInteractStart(ItemSlot slot, EntityAgent byEntity, BlockSelection blockSel, EntitySelection entitySel, bool firstEvent, ref EnumHandHandling handling)
        { 
            if (!(byEntity is EntityPlayer player)) return;
            if (!(byEntity.World is IServerWorldAccessor sapi)) return;

            Vec3d spawnPos = blockSel?.Position.ToVec3d() ?? player.Pos.XYZ;

            SpawnCapturedLocust(sapi, player, slot, spawnPos);

            handling = EnumHandHandling.PreventDefault;
        }

        private void SpawnCapturedLocust(IServerWorldAccessor sapi, EntityPlayer player, ItemSlot slot, Vec3d pos)
        {
            if (slot.Itemstack.Attributes == null) return;

            string entityCode = slot.Itemstack.Attributes.GetString("entityCode");
            Entity spawned = sapi.ClassRegistry.CreateEntity(entityCode);

            if (spawned == null) return;

            spawned.Pos.SetPos(pos);
            spawned.ServerPos.SetPos(pos);
            spawned.ServerPos.Pitch = player.Pos.Pitch;

           // spawned.Attributes.(stack.Attributes);

            sapi.SpawnEntity(spawned);

           // sapi.Logger.Notification("[SpooderAppreciation] Spawned {0} for {1}", entityCode, player.PlayerName);

            // Consume item
            if (slot.Itemstack.StackSize > 1)
            {
                slot.Itemstack.StackSize -= 1;
            }
            else
            {
                slot.Itemstack = null; // remove last item
            }
        }

    }
}
