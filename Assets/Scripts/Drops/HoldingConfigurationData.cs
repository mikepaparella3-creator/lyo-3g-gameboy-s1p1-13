using UnityEngine;

public class HoldingConfigurationData
{
    Vector3 scale;
    Quaternion quaternionRotation, holderQuaternionRotation;
    Vector3 firingPointPos;
    ItemType itemType;

    public Vector3 Scale => scale;
    public Quaternion QuaternionRotation => quaternionRotation;
    public Quaternion HolderQuaternionRotation => holderQuaternionRotation;
    public Vector3 FiringPointPos => firingPointPos;
    public ItemType GetItemType => itemType;

    public HoldingConfigurationData(float scaleFactor, Quaternion quaternionRotation, Quaternion holderQuaternionRotation, Vector3 firingPointPos, ItemType itemType)
    {
        scale = Vector3.one * scaleFactor;
        this.quaternionRotation = quaternionRotation;
        this.holderQuaternionRotation = holderQuaternionRotation;
        this.firingPointPos = firingPointPos;
        this.itemType = itemType;
    }
}
