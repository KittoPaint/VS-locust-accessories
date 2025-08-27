using SpooderAppreciation.src.blockentity;
using SpooderAppreciation.src.util;
using System;
using System.Collections.Generic;
using System.Text;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.Config;
using Vintagestory.API.MathTools;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SpooderAppreciation.src.blocks
{
    internal class BlockLocustContainer : Block
    {
        public static Dictionary<string, CapturedEntityTextures> EntitiyTextureIds(ICoreAPI api)
        {
            Dictionary<string, CapturedEntityTextures> entityTextureSubIds;
            object obj;

            if (api.ObjectCache.TryGetValue("entityTextureSubIds", out obj))
            {
                entityTextureSubIds = obj as Dictionary<string, CapturedEntityTextures>;
            }
            else
            {
                api.ObjectCache["entityTextureSubIds"] = entityTextureSubIds = new Dictionary<string, CapturedEntityTextures>();
            }

            return entityTextureSubIds;
        }

        public override void OnHeldInteractStart(ItemSlot itemslot, EntityAgent byEntity, BlockSelection blockSel, EntitySelection entitySel, bool firstEvent, ref EnumHandHandling handling)
        {
            if (!firstEvent || byEntity != null ? byEntity.Controls.Sneak : false) return;
            if (itemslot.Itemstack.Attributes.HasAttribute(LocustContainerData.CAPTURED_ENTITY) && IsRealeasable(byEntity, itemslot.Itemstack))
            {
                ReleaseEntity(itemslot, byEntity, blockSel, ref handling);
            }
            else if (entitySel != null && IsCatchable(byEntity, entitySel.Entity))
            {
                CatchEntity(itemslot, byEntity, entitySel.Entity, ref handling);
            }
        }

        private void CatchEntity(ItemSlot slot, EntityAgent byEntity, Entity entity, ref EnumHandHandling handling)
        {
            if (!entity.Alive) return;
            handling = EnumHandHandling.PreventDefault;
            ItemStack newStack = new ItemStack(api.World.GetBlock(CodeWithVariant("type", "full")));
            slot.TakeOutWhole();
            slot.Itemstack = newStack;
            LocustContainerData.SaveAttributes(slot.Itemstack, entity);
            if (api.Side == EnumAppSide.Server) entity.Die(EnumDespawnReason.PickedUp);
        }

        private void ReleaseEntity(ItemSlot slot, EntityAgent byEntity, BlockSelection blockSel, ref EnumHandHandling handling)
        {
            if (blockSel == null) return;
            handling = EnumHandHandling.PreventDefault;
            if (api.Side == EnumAppSide.Server)
            {
                byte[] entityBytes = slot.Itemstack.Attributes.GetBytes(LocustContainerData.CAPTURED_ENTITY);
                string entityClass = slot.Itemstack.Attributes.GetString(LocustContainerData.CAPTURED_ENTITY_CLASS);
                Entity entity = EntityUtil.BytesToEntity(entityBytes, entityClass, api.World);
                if (entity != null && api.Side == EnumAppSide.Server)
                {
                    Vec3d pos = new Vec3d(blockSel.Position.X + 0.5f, blockSel.Position.Y + 0.5f, blockSel.Position.Z + 0.5f);
                    switch (blockSel.Face.Index)
                    {
                        case BlockFacing.indexNORTH:
                            pos = pos.Add(0.0f, 0.0f, -1.0f);
                            break;
                        case BlockFacing.indexEAST:
                            pos = pos.Add(1.0f, 0.0f, 0.0f);
                            break;
                        case BlockFacing.indexSOUTH:
                            pos = pos.Add(0.0f, 0.0f, 1.0f);
                            break;
                        case BlockFacing.indexWEST:
                            pos = pos.Add(-1.0f, 0.0f, 0.0f);
                            break;
                        case BlockFacing.indexUP:
                            pos = pos.Add(0.0f, 1.0f, 0.0f);
                            break;
                        case BlockFacing.indexDOWN:
                            pos = pos.Add(0.0f, -1.0f, 0.0f);
                            break;
                        default:
                            pos = pos.Add(0.0f, 1.0f, 0.0f);
                            break;
                    }
                    entity.Pos.SetPos(pos);
                    entity.ServerPos.SetPos(pos);
                    api.World.SpawnEntity(entity);
                 
                }
                ItemStack newStack = new ItemStack(api.World.GetBlock(CodeWithVariant("type", "empty")));
                slot.TakeOutWhole();
                slot.Itemstack = newStack;
                LocustContainerData.ClearAttributes(slot.Itemstack);
            }
        }

        public override void GetHeldItemInfo(ItemSlot inSlot, StringBuilder dsc, IWorldAccessor world, bool withDebugInfo)
        {
            base.GetHeldItemInfo(inSlot, dsc, world, withDebugInfo);
            string entityName = inSlot.Itemstack.Attributes.GetString(LocustContainerData.CAPTURED_ENTITY_NAME);
            if (inSlot.Itemstack.Attributes.HasAttribute(LocustContainerData.CAPTURED_ENTITY_NAME))
            {
                dsc.AppendLine("(" + Lang.Get("item-creature-" + entityName) + ")");
            }
        }

        public override bool DoPlaceBlock(IWorldAccessor world, IPlayer byPlayer, BlockSelection blockSel, ItemStack byItemStack)
        {
            bool placed = base.DoPlaceBlock(world, byPlayer, blockSel, byItemStack);
            if (placed)
            {
                var be = world.BlockAccessor.GetBlockEntity(blockSel.Position) as BlockEntityLocustContainer;
                if (be != null && byPlayer?.Entity != null)
                {
                    float yaw = (float)(byPlayer.Entity.ServerPos.Yaw - Math.PI / 2);
                    be.PlacedYaw = yaw;
                    be.MarkDirty(true);
                }
            }
            return placed;
        }

        public override ItemStack OnPickBlock(IWorldAccessor world, BlockPos pos)
        {
            BlockEntityLocustContainer be = api.World.BlockAccessor.GetBlockEntity(pos) as BlockEntityLocustContainer;
            if (be != null && be.data.tmpCapturedEntityBytes != null && be.data.tmpCapturedEntityClass != null)
            {
                ItemStack stack = new ItemStack(this);
                LocustContainerData.SaveAttributes(stack, be.data);
                return stack;
            }
            return new ItemStack(world.BlockAccessor.GetBlock(CodeWithVariant("type", "empty")));
        }

        public override void OnCollectTextures(ICoreAPI api, ITextureLocationDictionary textureDict)
        {
            base.OnCollectTextures(api, textureDict);
            lock (this)
            {
                for (int i = 0; i < api.World.EntityTypes.Count; i++)
                {
                    EntityProperties item = api.World.EntityTypes[i];

                    CapturedEntityTextures tt = new CapturedEntityTextures();

                    if (item.Client.FirstTexture != null)
                    {
                        int count = 0;
                        item.Client.FirstTexture.Bake(api.Assets);
                        textureDict.AddTextureLocation(new AssetLocationAndSource(item.Client.FirstTexture.Baked.BakedName, "Item code ", item.Code));
                        tt.TextureSubIdsByCode[count] = textureDict[new AssetLocationAndSource(item.Client.FirstTexture.Baked.BakedName)];
                        if (item.Client.FirstTexture.Alternates != null)
                        {
                            foreach (var val in item.Client.FirstTexture.Alternates)
                            {
                                count++;
                                val.Bake(api.Assets);
                                textureDict.AddTextureLocation(new AssetLocationAndSource(val.Baked.BakedName, "Item code ", item.Code));
                                tt.TextureSubIdsByCode[count] = textureDict[new AssetLocationAndSource(val.Baked.BakedName)];
                            }
                        }
                    }
                    EntitiyTextureIds(api)[item.Code.GetName()] = tt;
                }
            }
        }
        private static bool IsCatchable(Entity byEntity, Entity entity)
        {
            return entity.Code.Path.StartsWith("locust")
                && entity.WatchedAttributes.GetString("guardedPlayerUid", null) == byEntity.WatchedAttributes.GetString("playerUID", null);
        }

        private static bool IsRealeasable(Entity byEntity, ItemStack itemStack)
        {
            return byEntity.WatchedAttributes.GetString("playerUID") == itemStack.Attributes.GetString(LocustContainerData.CAPTURED_ENTITY_OWNER);
        }

    }
}
