using System;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.Datastructures;

namespace SpooderAppreciation.src
{
    internal class BlockEntityLocustContainer : BlockEntity
    {
        public CagedEntityRenderer renderer;
        protected MeshData currentMesh;
        public float PlacedYaw { get; set; }
        public override void Initialize(ICoreAPI api)
        {
            base.Initialize(api);
            MarkDirty(true);
        }
        public override void OnBlockBroken(IPlayer byPlayer = null)
        {
            Entity entity = GetCapturedEntity();
            if (entity != null)
            {
                entity.Pos.SetPos(Pos);
                entity.ServerPos.SetPos(Pos);
                Api.World.SpawnEntity(entity);
            }
        }
        public override void ToTreeAttributes(ITreeAttribute tree)
        {
            base.ToTreeAttributes(tree);
            LocustContainerData data = (Block as BlockLocustContainer).data;
            if (data.tmpCapturedEntityBytes != null && data.tmpCapturedEntityClass != null)
            {
                tree.SetBytes(LocustContainerData.CAPTURED_ENTITY, data.tmpCapturedEntityBytes);
                tree.SetString(LocustContainerData.CAPTURED_ENTITY_CLASS, data.tmpCapturedEntityClass);
                tree.SetString(LocustContainerData.CAPTURED_ENTITY_SHAPE, data.tmpCapturedEntityShape);
                tree.SetString(LocustContainerData.CAPTURED_ENTITY_NAME, data.tmpCapturedEntityName);
                tree.SetInt(LocustContainerData.CAPTURED_ENTITY_TEXTURE_ID, data.tmpCapturedEntityTextureId);
                tree.SetFloat(LocustContainerData.CAPTURED_ENTITY_ROTATION, PlacedYaw);
            }
        }

        public override void FromTreeAttributes(ITreeAttribute tree, IWorldAccessor worldAccessForResolve)
        {
            base.FromTreeAttributes(tree, worldAccessForResolve);
            LocustContainerData data = (Block as BlockLocustContainer).data;
            data.tmpCapturedEntityBytes = tree.GetBytes(LocustContainerData.CAPTURED_ENTITY);
            data.tmpCapturedEntityClass = tree.GetString(LocustContainerData.CAPTURED_ENTITY_CLASS);
            data.tmpCapturedEntityShape = tree.GetString(LocustContainerData.CAPTURED_ENTITY_SHAPE);
            data.tmpCapturedEntityName = tree.GetString(LocustContainerData.CAPTURED_ENTITY_NAME);
            data.tmpCapturedEntityTextureId = tree.GetInt(LocustContainerData.CAPTURED_ENTITY_TEXTURE_ID);
            PlacedYaw = tree.GetFloat(LocustContainerData.CAPTURED_ENTITY_ROTATION, 0f);
        }

        public override void OnBlockPlaced(ItemStack byItemStack = null)
        {
            base.OnBlockPlaced(byItemStack);
            if (byItemStack != null)
            {
                LocustContainerData data = (Block as BlockLocustContainer).data;
                data.tmpCapturedEntityBytes = byItemStack.Attributes.GetBytes(LocustContainerData.CAPTURED_ENTITY);
                data.tmpCapturedEntityClass = byItemStack.Attributes.GetString(LocustContainerData.CAPTURED_ENTITY_CLASS);
                data.tmpCapturedEntityShape = byItemStack.Attributes.GetString(LocustContainerData.CAPTURED_ENTITY_SHAPE);
                data.tmpCapturedEntityName = byItemStack.Attributes.GetString(LocustContainerData.CAPTURED_ENTITY_NAME);
                data.tmpCapturedEntityTextureId = byItemStack.Attributes.GetInt(LocustContainerData.CAPTURED_ENTITY_TEXTURE_ID);
            }
            MarkDirty(true);
        }
        public override bool OnTesselation(ITerrainMeshPool mesher, ITesselatorAPI tessThreadTesselator)
        {
            tryGenMesh();
            mesher.AddMeshData(currentMesh);
            return false;
        }
        private void tryGenMesh()
        {
            try
            {
                LocustContainerData data = (Block as BlockLocustContainer).data;
                renderer = new CagedEntityRenderer(Api as ICoreClientAPI, data.tmpCapturedEntityName, data.tmpCapturedEntityTextureId, data.tmpCapturedEntityShape);
                currentMesh = renderer.genMesh(PlacedYaw);
            }
            catch (Exception) { }
        }
        private Entity GetCapturedEntity()
        {
            LocustContainerData data = (Block as BlockLocustContainer).data;
            if (data.tmpCapturedEntityBytes != null && data.tmpCapturedEntityClass != null)
            {
                return EntityUtil.BytesToEntity(data.tmpCapturedEntityBytes, data.tmpCapturedEntityClass, Api.World);
            }
            else
            {
                return null;
            }
        }

    }
}
