using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;

namespace SpooderAppreciation.src.util
{
    internal class LocustContainerData
    {
        public const string CAPTURED_ENTITY = "capturedEntity";
        public const string CAPTURED_ENTITY_CLASS = "capturedEntityClass";
        public const string CAPTURED_ENTITY_NAME = "capturedEntityName";
        public const string CAPTURED_ENTITY_SHAPE = "capturedEntityShape";
        public const string CAPTURED_ENTITY_TEXTURE_ID = "capturedEntityTextureId";
        public const string CAPTURED_ENTITY_ROTATION = "capturedEntityRotation";
        public const string CAPTURED_ENTITY_OWNER = "capturedEntityOwner";

        public byte[] tmpCapturedEntityBytes;
        public string tmpCapturedEntityClass;
        public string tmpCapturedEntityShape;
        public int tmpCapturedEntityTextureId;
        public string tmpCapturedEntityName;
        public string tmpCapturedEntityOwner;

        public static void SaveAttributes(ItemStack stack, Entity entity)
        {
            stack.Attributes.SetBytes(LocustContainerData.CAPTURED_ENTITY, EntityUtil.EntityToBytes(entity));
            stack.Attributes.SetString(LocustContainerData.CAPTURED_ENTITY_CLASS, entity.Class);
            stack.Attributes.SetString(LocustContainerData.CAPTURED_ENTITY_NAME, entity.Properties.Code.GetName());
            stack.Attributes.SetString(LocustContainerData.CAPTURED_ENTITY_SHAPE, entity.Properties.Client.Shape.Base.Clone().WithPathPrefix("shapes/")
                                                    .WithPathPrefix(entity.Properties.Client.Shape.Base.Domain + ":").WithPathAppendix(".json").Path);
            stack.Attributes.SetInt(LocustContainerData.CAPTURED_ENTITY_TEXTURE_ID, entity.WatchedAttributes.GetInt("textureIndex", 0));
            stack.Attributes.SetString(LocustContainerData.CAPTURED_ENTITY_OWNER, entity.WatchedAttributes.GetString("guardedPlayerUid", null));
        }
        public static void SaveAttributes(ItemStack stack, LocustContainerData data)
        {
            stack.Attributes.SetBytes(LocustContainerData.CAPTURED_ENTITY, data.tmpCapturedEntityBytes);
            stack.Attributes.SetString(LocustContainerData.CAPTURED_ENTITY_CLASS, data.tmpCapturedEntityClass);
            stack.Attributes.SetString(LocustContainerData.CAPTURED_ENTITY_NAME, data.tmpCapturedEntityName);
            stack.Attributes.SetString(LocustContainerData.CAPTURED_ENTITY_SHAPE, data.tmpCapturedEntityShape);
            stack.Attributes.SetInt(LocustContainerData.CAPTURED_ENTITY_TEXTURE_ID, data.tmpCapturedEntityTextureId);
            stack.Attributes.SetString(LocustContainerData.CAPTURED_ENTITY_OWNER, data.tmpCapturedEntityOwner);
        }
        public static void ClearAttributes(ItemStack stack)
        {
            stack.Attributes.RemoveAttribute(LocustContainerData.CAPTURED_ENTITY);
            stack.Attributes.RemoveAttribute(LocustContainerData.CAPTURED_ENTITY_CLASS);
            stack.Attributes.RemoveAttribute(LocustContainerData.CAPTURED_ENTITY_NAME);
            stack.Attributes.RemoveAttribute(LocustContainerData.CAPTURED_ENTITY_SHAPE);
            stack.Attributes.RemoveAttribute(LocustContainerData.CAPTURED_ENTITY_TEXTURE_ID);
            stack.Attributes.RemoveAttribute(LocustContainerData.CAPTURED_ENTITY_OWNER);
        }
    }
}
