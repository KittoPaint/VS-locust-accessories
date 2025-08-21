using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.Datastructures;
using Vintagestory.API.MathTools;
using Vintagestory.GameContent;

namespace SpooderAppreciation.src
{
    internal class BlockEntityLocustContainer : BlockEntity
    {
        public byte[] tmpCapturedEntityBytes;
        public string tmpCapturedEntityClass;
        public string tmpCapturedEntityShape;
        public int tmpCapturedEntityTextureId;
        public string tmpCapturedEntityName;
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
            if (tmpCapturedEntityBytes != null && tmpCapturedEntityClass != null)
            {
                tree.SetBytes(BlockLocustContainer.CAPTURED_ENTITY, tmpCapturedEntityBytes);
                tree.SetString(BlockLocustContainer.CAPTURED_ENTITY_CLASS, tmpCapturedEntityClass);
                tree.SetString(BlockLocustContainer.CAPTURED_ENTITY_SHAPE, tmpCapturedEntityShape);
                tree.SetString(BlockLocustContainer.CAPTURED_ENTITY_NAME, tmpCapturedEntityName);
                tree.SetInt(BlockLocustContainer.CAPTURED_ENTITY_TEXTURE_ID, tmpCapturedEntityTextureId);
                tree.SetFloat(BlockLocustContainer.CAPTURED_ENTITY_ROTATION, PlacedYaw);
            }
        }

        public override void FromTreeAttributes(ITreeAttribute tree, IWorldAccessor worldAccessForResolve)
        {
            base.FromTreeAttributes(tree, worldAccessForResolve);
            tmpCapturedEntityBytes = tree.GetBytes(BlockLocustContainer.CAPTURED_ENTITY);
            tmpCapturedEntityClass = tree.GetString(BlockLocustContainer.CAPTURED_ENTITY_CLASS);
            tmpCapturedEntityShape = tree.GetString(BlockLocustContainer.CAPTURED_ENTITY_SHAPE);
            tmpCapturedEntityName = tree.GetString(BlockLocustContainer.CAPTURED_ENTITY_NAME);
            tmpCapturedEntityTextureId = tree.GetInt(BlockLocustContainer.CAPTURED_ENTITY_TEXTURE_ID);
            PlacedYaw = tree.GetFloat(BlockLocustContainer.CAPTURED_ENTITY_ROTATION, 0f);
        }

        public override void OnBlockPlaced(ItemStack byItemStack = null)
        {
            base.OnBlockPlaced(byItemStack);
            if (byItemStack != null)
            {
                tmpCapturedEntityBytes = byItemStack.Attributes.GetBytes(BlockLocustContainer.CAPTURED_ENTITY);
                tmpCapturedEntityClass = byItemStack.Attributes.GetString(BlockLocustContainer.CAPTURED_ENTITY_CLASS);
                tmpCapturedEntityShape = byItemStack.Attributes.GetString(BlockLocustContainer.CAPTURED_ENTITY_SHAPE);
                tmpCapturedEntityName = byItemStack.Attributes.GetString(BlockLocustContainer.CAPTURED_ENTITY_NAME);
                tmpCapturedEntityTextureId = byItemStack.Attributes.GetInt(BlockLocustContainer.CAPTURED_ENTITY_TEXTURE_ID);
            }
            MarkDirty(true);
        }
        public override bool OnTesselation(ITerrainMeshPool mesher, ITesselatorAPI tessThreadTesselator)
        {
            tryGenMesh();
            mesher.AddMeshData(currentMesh);
            return false;
        }
        protected virtual void tryGenMesh()
        {
            try
            {
                renderer = new CagedEntityRenderer(Api as ICoreClientAPI, tmpCapturedEntityName, tmpCapturedEntityTextureId, tmpCapturedEntityShape);
                currentMesh = renderer.genMesh(PlacedYaw);
            }
            catch (Exception) { }
        }
        private Entity GetCapturedEntity()
        {
            if (tmpCapturedEntityBytes != null && tmpCapturedEntityClass != null)
            {
                return EntityUtil.BytesToEntity(tmpCapturedEntityBytes, tmpCapturedEntityClass, Api.World);
            }
            else
            {
                return null;
            }
        }

    }
}
