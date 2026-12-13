using System.Collections;
using UnityEngine;

public class Drop : MonoBehaviour
{
    [SerializeField] protected Sprite icon;
    [SerializeField] protected int quantity, maxStackQuantity;
    [SerializeField] protected string itemId;
    [SerializeField] protected string folderPath;
    [SerializeField] protected ItemCategory itemCategory;
    [SerializeField] protected DropTrigger dropTrigger;
    [SerializeField] protected float throwForce = 5;
    protected Rigidbody rb;

    public void SetQuantity(int newQuantity)
    {
        if(newQuantity >  maxStackQuantity)
        {
            newQuantity = maxStackQuantity;
        }

        quantity = newQuantity;
    }

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        dropTrigger.gameObject.SetActive(false);
    }

    IEnumerator Start()
    {
        yield return new WaitForSecondsRealtime(0.5f);
        dropTrigger.gameObject.SetActive(true);
    }

    public virtual void AddToInventory()
    {
        Debug.Log("Drop picked");
        InventoryManager.Instance.AddItem(GetDropData(), out bool sucess);

        if (sucess)
            Destroy(gameObject);
    }

    public void Throw(Vector3 direction)
    {
        rb.AddForce(direction * throwForce, ForceMode.Impulse);
    }

    IEnumerator DisableTrigger(float duration)
    {
        dropTrigger.enabled = false;
        yield return new WaitForSecondsRealtime(duration);
        dropTrigger.enabled = true;
    }

    public virtual DropData GetDropData()
    {
        return new DropData(icon, gameObject.name, itemId, quantity, maxStackQuantity, folderPath, itemCategory);
    }
}
