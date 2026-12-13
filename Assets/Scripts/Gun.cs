using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Gun : MonoBehaviour
{
    [SerializeField] Camera cam;
    [SerializeField] Transform cameraPivot;
    [SerializeField] Animator animator;
    [SerializeField] InputActionReference _shootInput;
    [SerializeField] GameObject projectile;
    [SerializeField] Transform firePoint;
    [SerializeField] Transform startLookDirection, playerCenter;
    [SerializeField] int damage;
    [SerializeField] float fireRate;
    [SerializeField] string ammoItemId;
    [SerializeField] LayerMask cameraRayMask;

    bool canShoot = true;

    public void Init(GameObject projectile, int damage, float fireRate)
    {
        this.projectile = projectile;
        this.damage = damage;
        this.fireRate = fireRate;
    }

    public void Init(int damage, float fireRate)
    {
        this.damage = damage;
        this.fireRate = fireRate;
    }

    public void SetDamage(int damage) => this.damage = damage;

    private void Update()
    {
        Vector3 baseDirection = GetStartLookDirection();

        Vector3 cameraDirection = cam.transform.forward;

        Vector3 lookDirection = new Vector3(
            baseDirection.x,
            cameraDirection.y,
            baseDirection.z
        );

        float yAngle = Vector3.SignedAngle(
            baseDirection,
            lookDirection,
            transform.forward
        );

        float finalAngle = Mathf.Clamp(yAngle, 0, 90);

        animator.SetFloat("Y_angle", finalAngle);

        if (_shootInput.action.WasPressedThisFrame() && !InventoryManager.Instance.mainInventoryOpened)
        {
            Shoot();
        }
    }

    public void Shoot()
    {
        if (!canShoot)
            return;

        InventoryManager.Instance.ConsumeItem(ammoItemId, 1, out bool sucess);

        if(!sucess)
        {
            Debug.Log("No ammo!");
            return;
        }

        GameObject projectileCl = Instantiate(projectile, firePoint.position, Quaternion.identity);
        Bullet bulletComp = projectileCl.GetComponent<Bullet>();

        Vector3 direction = GetShootDirection();
        bulletComp.Shoot(damage, direction);
        StartCoroutine(WaitForCooldown());
    }

    public Vector3 GetShootDirection()
    {
        Ray cameraRay = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f));

        Vector3 targetPoint;

        if (Physics.Raycast(cameraRay, out RaycastHit hit, 1000f, cameraRayMask))
        {
            targetPoint = hit.point;
        }
        else
        {
            targetPoint = cameraRay.GetPoint(1000f);
        }

        return (targetPoint - firePoint.position).normalized;
    }

    Vector3 GetStartLookDirection()
    {
        Vector3 direction = startLookDirection.position - playerCenter.position;
        direction.Normalize();

        return direction;
    }

    IEnumerator WaitForCooldown()
    {
        canShoot = false;
        yield return new WaitForSeconds(fireRate);
        canShoot = true;
    }

}
