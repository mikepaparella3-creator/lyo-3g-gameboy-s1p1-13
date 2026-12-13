using System.Collections;
using UnityEngine;

public class ItemEquipper : MonoBehaviour
{
    [SerializeField] Transform holdPoint;
    [SerializeField] Transform modelsParent;
    [SerializeField] GameObject fireArmModel, meleeWeaponModel, othersModel;
    [SerializeField] Transform firingPoint;
    [SerializeField] MeshFilter meshFilter;
    [SerializeField] MeshRenderer meshRenderer;
    [SerializeField] Animator animator;
    [SerializeField] RuntimeAnimatorController disarmedController;
    [SerializeField] MeleeHitboxesManager meleeHitboxesManager;
    [SerializeField] AttackManager attackManager;
    [SerializeField] int disarmedDamage;

    void Start()
    {
        Inventory quickBar = InventoryManager.Instance.QuickBarInventory;

        quickBar.OnSelectedSlotChanged += SetHoldObject;

        StartCoroutine(InitializeEquippedItem(quickBar));
    }

    IEnumerator InitializeEquippedItem(Inventory quickBar)
    {
        yield return new WaitUntil(() => quickBar.IsReady);

        SetHoldObject(quickBar.SelectedSlot != null
            ? quickBar.SelectedSlot.StoredDrop
            : null);
    }

    private void OnDestroy()
    {
        if (InventoryManager.Instance != null &&
            InventoryManager.Instance.QuickBarInventory != null)
        {
            InventoryManager.Instance.QuickBarInventory.OnSelectedSlotChanged
                -= SetHoldObject;
        }
    }

    public void SetHoldObject(DropData dropData)
    {
        if (dropData == null)
        {
            SetEmptyHand();
            return;
        }

        GameObject dropPrefab = dropData.PrefabReference;

        MeshFilter dropMeshFilter = dropPrefab.GetComponent<MeshFilter>();
        MeshRenderer dropMeshRenderer = dropPrefab.GetComponent<MeshRenderer>();

        HoldingConfiguration holdingConfiguration = dropPrefab.GetComponent<HoldingConfiguration>();

        if (!holdingConfiguration)
        {
            SetEmptyHand();
            Debug.LogWarning($"HoldingConfiguration manquant sur {dropPrefab.name}");
            return;
        }

        HoldingConfigurationData holdingConfigurationData = holdingConfiguration.GetHoldingConfigurationData();
        SetModel(holdingConfigurationData.GetItemType, out GameObject holdItemModel);

        meshFilter = holdItemModel.GetComponent<MeshFilter>();
        meshRenderer = holdItemModel.GetComponent<MeshRenderer>();

        meshFilter.sharedMesh = dropMeshFilter.sharedMesh;
        meshRenderer.sharedMaterial = dropMeshRenderer.sharedMaterial;

        holdItemModel.transform.localScale = holdingConfigurationData.Scale;
        holdItemModel.transform.localRotation = holdingConfigurationData.QuaternionRotation;
        holdPoint.transform.localRotation = holdingConfigurationData.HolderQuaternionRotation;

        if(dropData is WeaponDropData weaponDropData)
        {
            Debug.Log("Is weapon drop data");
            animator.runtimeAnimatorController = weaponDropData.AnimatorController;

            if (weaponDropData is MeleeWeaponDropData meleeWeaponDropData)
            {
                attackManager.EnableMelee();
                attackManager.InitMelee(meleeWeaponDropData);
            }

            else if (weaponDropData is FireArmDropData fireArmDropData)
            {
                attackManager.EnableFireArm();
                attackManager.InitFireArm(fireArmDropData);
            }
        }

        else
        {
            Debug.Log("Is not weapon drop data");
            animator.runtimeAnimatorController = disarmedController;
            attackManager.SetDisarmed();
        }
    }

    void SetModel(ItemType itemType, out GameObject enabledModel)
    {
        Debug.Log("Model setted, itemTime: " + itemType.ToString());
        switch(itemType)
        {
            case ItemType.Others:
                DisableAllModels();
                enabledModel = othersModel;
                othersModel.SetActive(true);
                return;

            case ItemType.FireArm:
                DisableAllModels();
                enabledModel = fireArmModel;
                fireArmModel.SetActive(true);
                return;

            case ItemType.MeleeWeapon:
                DisableAllModels();
                enabledModel = meleeWeaponModel;
                meleeWeaponModel.SetActive(true);
                return;

            default:
                enabledModel = null;
                Debug.Log("Returned null model");
                return;
        }
    }

    void DisableAllModels()
    {
        foreach(Transform tr in modelsParent)
        {
            if (tr.gameObject)
                tr.gameObject.SetActive(false);
        }
    }

    void SetEmptyHand()
    {
        if (meshFilter != null)
            meshFilter.sharedMesh = null;

        if (meshRenderer != null)
            meshRenderer.sharedMaterial = null;

        DisableAllModels();

        animator.runtimeAnimatorController = disarmedController;
        attackManager.SetDisarmed();
    }
}
