using UnityEngine;

namespace Starfall.Player
{
    public sealed class FollowCamera : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 shoulderOffset = new Vector3(0.65f, 2.3f, -5.2f);
        [SerializeField] private Vector3 aimOffset = new Vector3(0.45f, 1.85f, -3.2f);
        [SerializeField] private float sensitivity = 3f;
        [SerializeField] private float aimSensitivityMultiplier = 0.7f;
        [SerializeField] private float pitch = 12f;
        [SerializeField] private float minPitch = -15f;
        [SerializeField] private float maxPitch = 55f;
        [SerializeField] private float followSharpness = 14f;
        [SerializeField] private float collisionRadius = 0.2f;
        [SerializeField] private LayerMask cameraCollisionMask = ~0;
        [SerializeField] private float normalFov = 70f;
        [SerializeField] private float aimFov = 55f;
        private float yaw;
        private Camera playerCamera;
        public Transform Target { get => target; set => target = value; }
        public bool IsAiming { get; private set; }

        private void Start()
        {
            playerCamera = GetComponent<Camera>();
            if (target != null) yaw = target.eulerAngles.y;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void LateUpdate()
        {
            if (target == null) return;
            IsAiming = Input.GetMouseButton(1);
            float aimSensitivity = IsAiming ? aimSensitivityMultiplier : 1f;
            yaw += Input.GetAxis("Mouse X") * sensitivity * aimSensitivity;
            pitch = Mathf.Clamp(pitch - Input.GetAxis("Mouse Y") * sensitivity * aimSensitivity, minPitch, maxPitch);
            Quaternion orbit = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 focusPoint = target.position + Vector3.up * (IsAiming ? 1.45f : 1.3f);
            Vector3 offset = IsAiming ? aimOffset : shoulderOffset;
            Vector3 desiredPosition = focusPoint + orbit * offset;
            Vector3 fromFocus = desiredPosition - focusPoint;
            if (Physics.SphereCast(focusPoint, collisionRadius, fromFocus.normalized, out RaycastHit hit, fromFocus.magnitude, cameraCollisionMask, QueryTriggerInteraction.Ignore)
                && !hit.transform.IsChildOf(target))
                desiredPosition = focusPoint + fromFocus.normalized * Mathf.Max(0.15f, hit.distance - collisionRadius);
            float blend = 1f - Mathf.Exp(-followSharpness * Time.deltaTime);
            transform.position = Vector3.Lerp(transform.position, desiredPosition, blend);
            transform.rotation = Quaternion.LookRotation(focusPoint - transform.position, Vector3.up);
            if (playerCamera != null)
                playerCamera.fieldOfView = Mathf.Lerp(playerCamera.fieldOfView, IsAiming ? aimFov : normalFov, blend);
        }

        private void OnDisable()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}
