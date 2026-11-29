using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Di chuyển")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField][Range(0.1f, 1f)] private float airControl = 0.85f;

    [Header("Nhảy & Trọng lực")]
    [SerializeField] private float jumpHeight = 1.8f;
    [SerializeField] private float gravity = -20f;

    private CharacterController controller;
    private Vector3 currentHorizontalVelocity;
    private float verticalVelocity;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        // 1. Đọc input di chuyển (WASD)
        float x = (kb.dKey.isPressed ? 1f : 0f) - (kb.aKey.isPressed ? 1f : 0f);
        float z = (kb.wKey.isPressed ? 1f : 0f) - (kb.sKey.isPressed ? 1f : 0f);
        Vector3 moveDir = new Vector3(x, 0f, z).normalized;

        // 2. Xử lý chạm đất, nhảy (Space) và trọng lực
        bool grounded = controller.isGrounded;
        bool jumpedThisFrame = false;

        if (grounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        if (kb.spaceKey.wasPressedThisFrame && grounded)
        {
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            jumpedThisFrame = true;
        }

        if (!jumpedThisFrame)
        {
            verticalVelocity += gravity * Time.deltaTime;
        }

        // 3. Làm mượt vận tốc ngang (trên đất phản hồi nhanh, trên không điều chỉnh theo airControl)
        Vector3 desiredHorizontal = moveDir * moveSpeed;
        float accelRate = grounded ? 25f : (25f * airControl);
        currentHorizontalVelocity = Vector3.MoveTowards(
            currentHorizontalVelocity,
            desiredHorizontal,
            accelRate * Time.deltaTime
        );

        // 4. Gộp ngang + dọc và gọi Move() một lần duy nhất mỗi frame
        Vector3 finalMove = currentHorizontalVelocity + (Vector3.up * verticalVelocity);
        controller.Move(finalMove * Time.deltaTime);
    }
}