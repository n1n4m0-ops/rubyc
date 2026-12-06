using UnityEngine;

namespace Starfall.Player
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerMotor : MonoBehaviour
    {
        [SerializeField] private float walkSpeed = 6f;
        [SerializeField] private float sprintSpeed = 9f;
        [SerializeField] private float jumpHeight = 1.7f;
        [SerializeField] private float gravity = -24f;
        [SerializeField] private float dashSpeed = 15f;
        [SerializeField] private float dashDuration = 0.18f;
        [SerializeField] private float turnSpeed = 14f;

        private CharacterController controller;
        private float verticalVelocity;
        private float dashTimer;
        private Vector3 dashDirection;
        private Transform cameraTransform;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            if (Camera.main != null)
                cameraTransform = Camera.main.transform;
        }

        private void Update()
        {
            if (cameraTransform == null && Camera.main != null)
                cameraTransform = Camera.main.transform;

            Vector2 input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            input = Vector2.ClampMagnitude(input, 1f);

            Vector3 forward = cameraTransform != null ? cameraTransform.forward : transform.forward;
            Vector3 right = cameraTransform != null ? cameraTransform.right : transform.right;
            forward.y = 0f;
            right.y = 0f;
            forward.Normalize();
            right.Normalize();
            Vector3 moveDirection = forward * input.y + right * input.x;

            if (Input.GetKeyDown(KeyCode.Q) && dashTimer <= 0f)
            {
                dashDirection = moveDirection.sqrMagnitude > 0.01f ? moveDirection.normalized : transform.forward;
                dashTimer = dashDuration;
            }

            if (controller.isGrounded && verticalVelocity < 0f)
                verticalVelocity = -2f;

            if (controller.isGrounded && Input.GetKeyDown(KeyCode.Space))
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);

            verticalVelocity += gravity * Time.deltaTime;

            Vector3 horizontalVelocity;
            if (dashTimer > 0f)
            {
                dashTimer -= Time.deltaTime;
                horizontalVelocity = dashDirection * dashSpeed;
            }
            else
            {
                float speed = Input.GetKey(KeyCode.LeftShift) ? sprintSpeed : walkSpeed;
                horizontalVelocity = moveDirection * speed;
            }

            controller.Move((horizontalVelocity + Vector3.up * verticalVelocity) * Time.deltaTime);

            if (moveDirection.sqrMagnitude > 0.01f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(moveDirection, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
            }
        }
    }
}
