using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("References")]
    [SerializeField] Rigidbody _rb;
    [SerializeField] Transform _cameraPivot;
    [SerializeField] Transform _footPosition;
    [SerializeField] InputActionReference _moveInput;
    [SerializeField] InputActionReference _jumpInput;
    [SerializeField] InputActionReference _openInventoryInput, _closeAllInventoriesInput;
    [SerializeField] InputActionReference _attackInput;
    [SerializeField] Animator animator;
    [SerializeField] PlayerHealth playerHealth;

    [Header("Movement")]
    [SerializeField] float _speed = 5f;
    [SerializeField] float _jumpForce = 7f;

    [Header("Camera")]
    [SerializeField] float _mouseSensitivity = 0.1f;

    Vector2 _moveValue;

    float _yaw;
    float _pitch;
    bool _cameraLocked = false;

    void Awake()
    {
        if (_rb == null)
            _rb = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        MainPlayer.Instance.SetMainPlayer(gameObject);
    }

    void Update()
    {
        // Inputs déplacement
        if (playerHealth.IsDead)
        {
            if(_moveValue.magnitude > 0)
                _moveValue = Vector2.zero;

            SetCameraLocked(true);

            return;
        }

        if (InventoryManager.Instance.IsInventoryAlreadyOpened())
            _moveValue = Vector2.zero;

        else
            _moveValue = _moveInput.action.ReadValue<Vector2>();

        animator.SetFloat("RbMagnitude", Mathf.Clamp01(_rb.linearVelocity.magnitude));
        animator.SetBool("IsGrounded", IsGrounded());


        // Souris
        if (!_cameraLocked)
        {
            Vector2 mouseDelta = Mouse.current.delta.ReadValue();

            _yaw += mouseDelta.x * _mouseSensitivity;
            _pitch -= mouseDelta.y * _mouseSensitivity;

            _pitch = Mathf.Clamp(_pitch, -32f, 60f);

            // Rotation horizontale du joueur
            transform.rotation = Quaternion.Euler(0f, _yaw, 0f);

            // Rotation verticale du pivot caméra
            _cameraPivot.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
        }


        // Saut
        if (_jumpInput.action.WasPressedThisFrame() && IsGrounded())
        {
            _rb.AddForce(
                Vector3.up * _jumpForce,
                ForceMode.Impulse
            );
        }

        if (_openInventoryInput.action.WasPressedThisFrame() && !InventoryManager.Instance.CraftingInventory.IsOpened)
        {
            InventoryManager inventoryManager = InventoryManager.Instance;
            inventoryManager.OpenMainInventory(!inventoryManager.MainInventory.IsOpened);
            SetCameraLocked(inventoryManager.mainInventoryOpened);
        }

        if (_closeAllInventoriesInput.action.WasPressedThisFrame())
        {
            InventoryManager inventoryManager = InventoryManager.Instance;
            inventoryManager.CloseAllInventories();
        }
    }

    void FixedUpdate()
    {
        Vector3 forward = transform.forward;
        Vector3 right = transform.right;

        Vector3 direction =
            forward * _moveValue.y +
            right * _moveValue.x;

        direction.Normalize();


        Vector3 velocity = direction * _speed;

        velocity.y = _rb.linearVelocity.y;

        _rb.linearVelocity = velocity;
    }

    bool IsGrounded()
    {
        return Physics.Raycast(
            _footPosition.position,
            Vector3.down,
            0.5f
        );
    }

    public void SetCameraLocked(bool locked)
    {
        _cameraLocked = locked;
    }
}