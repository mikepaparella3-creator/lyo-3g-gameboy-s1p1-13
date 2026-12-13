using UnityEngine;
using NaughtyAttributes;

public class HoldingConfiguration : MonoBehaviour
{
    [SerializeField] float scaleFactor;
    [SerializeField] Vector3 rotation, holderRotation;
    [SerializeField] ItemType itemType;
    bool isFirearm => itemType == ItemType.FireArm;
    [ShowIf("isFirearm")] [SerializeField] Vector3 firingPointPos;

    public float ScaleFactor => scaleFactor;
    public Vector3 Rotation => rotation;
    public Vector3 FiringPointPos => firingPointPos;

    public Quaternion GetQuaternionRotation() => Quaternion.Euler(rotation);
    public Quaternion GetHolderQuaternionRotation() => Quaternion.Euler(holderRotation);

    public HoldingConfigurationData GetHoldingConfigurationData()
    {
        return new HoldingConfigurationData(scaleFactor, GetQuaternionRotation(), GetHolderQuaternionRotation(), firingPointPos, itemType);
    }
}

public enum ItemType
{
    Others,
    FireArm,
    MeleeWeapon
}
