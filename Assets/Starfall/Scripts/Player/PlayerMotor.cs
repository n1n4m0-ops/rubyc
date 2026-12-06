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
        [SerializeField] private float dashCooldown = 0.65f;
        [SerializeField] private float turnSpeed = 14f;
        [Header("Parkour")]
        [SerializeField] private float vaultDistance = 1.15f;
        [SerializeField] private float vaultDuration = 0.38f;
        [SerializeField] private float vaultLift = 1.05f;
        [SerializeField] private LayerMask parkourMask = ~0;

        private CharacterController controller;
        private float verticalVelocity;
        private float dashTimer;
        private float dashCooldownTimer;
        private Vector3 dashDirection;
        private Transform cameraTransform;
        private float vaultTimer;
        private Vector3 vaultStart;
        private Vector3 vaultForward;
        private bool isVaulting;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            if (Camera.main != null) cameraTransform = Camera.main.transform;
        }

        private void Update()
        {
            if (cameraTransform == null && Camera.main != null) cameraTransform = Camera.main.transform;
            dashCooldownTimer = Mathf.Max(0f, dashCooldownTimer - Time.deltaTime);

            Vector2 input = Vector2.ClampMagnitude(new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")), 1f);
            Vector3 forward = cameraTransform != null ? cameraTransform.forward : transform.forward;
            Vector3 right = cameraTransform != null ? cameraTransform.right : transform.right;
            forward.y = 0f; right.y = 0f; forward.Normalize(); right.Normalize();
            Vector3 moveDirection = (forward * input.y + right * input.x).normalized;

            if (isVaulting)
            {
                UpdateVault();
                return;
            }

            if (Input.GetKeyDown(KeyCode.Space) && controller.isGrounded && TryBeginVault(moveDirection))
                return;

            if (Input.GetKeyDown(KeyCode.Q) && dashCooldownTimer <= 0f)
            {
                dashDirection = moveDirection.sqrMagnitude > 0.01f ? moveDirection : transform.forward;
                dashTimer = dashDuration;
                dashCooldownTimer = dashCooldown;
            }

            if (controller.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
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
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(moveDirection), turnSpeed * Time.deltaTime);
        }

        private bool TryBeginVault(Vector3 moveDirection)
        {
            if (moveDirection.sqrMagnitude < 0.01f) return false;
            Vector3 origin = transform.position + Vector3.up * 0.75f;
            if (!Physics.Raycast(origin, moveDirection, out RaycastHit obstacle, vaultDistance, parkourMask, QueryTriggerInteraction.Ignore)) return false;
            if (obstacle.collider.transform.IsChildOf(transform)) return false;
            Vector3 clearanceOrigin = origin + Vector3.up * 1.15f;
            if (Physics.Raycast(clearanceOrigin, moveDirection, vaultDistance + 0.35f, parkourMask, QueryTriggerInteraction.Ignore)) return false;

            isVaulting = true;
            vaultTimer = 0f;
            vaultStart = transform.position;
            vaultForward = moveDirection.normalized;
            verticalVelocity = 0f;
            return true;
        }

        private void UpdateVault()
        {
            vaultTimer += Time.deltaTime / Mathf.Max(0.05f, vaultDuration);
            float t = Mathf.Clamp01(vaultTimer);
            Vector3 desired = vaultStart + vaultForward * vaultDistance * t + Vector3.up * (Mathf.Sin(t * Mathf.PI) * vaultLift);
            controller.Move(desired - transform.position);
            if (t >= 1f)
            {
                isVaulting = false;
                verticalVelocity = -2f;
            }
        }
    }
}
