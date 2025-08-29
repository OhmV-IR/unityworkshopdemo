using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : NetworkBehaviour {
    private InputAction move;
    private InputAction look;
    [SerializeField] private float moveSpeed;
    [SerializeField] private float lookSpeed;
    [SerializeField] private Rigidbody playerRb;
    [SerializeField] private Transform cameraTransform;
    private float pitch = 0f;

    void Start(){
        if (IsOwner)
        {
            cameraTransform.gameObject.SetActive(true);
        }
        move = InputSystem.actions.FindAction("Move");
        look = InputSystem.actions.FindAction("Look");
        Cursor.lockState = CursorLockMode.Locked;
        playerRb.freezeRotation = true;
    }

    void Update(){
        if (!IsOwner) return;
        Vector2 lookDir = look.ReadValue<Vector2>() * Time.deltaTime * lookSpeed;
        pitch -= lookDir.y;
        pitch = Mathf.Clamp(pitch, -90f, 90f);
        cameraTransform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        transform.Rotate(Vector3.up * lookDir.x);
    }

    void FixedUpdate(){
        if (!IsOwner) return;
        Vector2 moveDir = move.ReadValue<Vector2>();
        Vector3 moveVec = transform.forward * moveDir.y + transform.right * moveDir.x;
        moveVec *= Time.fixedDeltaTime * moveSpeed;
        playerRb.MovePosition(playerRb.position + moveVec);
    }
}