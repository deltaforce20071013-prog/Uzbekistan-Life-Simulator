using UnityEngine;

namespace UzbekistanLifeSimulator.Cameras
{
    /// <summary>Simple FPP/TPP camera foundation without extra package dependencies.</summary>
    public sealed class VehicleCameraController : MonoBehaviour
    {
        [SerializeField] private Transform vehicle;
        [SerializeField] private Transform cockpitAnchor;
        [SerializeField] private Camera targetCamera;
        [SerializeField] private Vector3 thirdPersonOffset = new Vector3(0f, 3.2f, -7f);
        [SerializeField, Min(0.01f)] private float positionSmoothTime = 0.12f;
        [SerializeField, Min(0.01f)] private float rotationSharpness = 8f;
        [SerializeField] private bool firstPerson;

        private Vector3 positionVelocity;

        public void SetFirstPerson(bool enabled) => firstPerson = enabled;
        public void ToggleCamera() => firstPerson = !firstPerson;

        private void LateUpdate()
        {
            if (vehicle == null || targetCamera == null)
                return;

            if (firstPerson && cockpitAnchor != null)
            {
                targetCamera.transform.SetPositionAndRotation(
                    cockpitAnchor.position,
                    cockpitAnchor.rotation
                );
                positionVelocity = Vector3.zero;
                return;
            }

            Vector3 desiredPosition = vehicle.TransformPoint(thirdPersonOffset);
            targetCamera.transform.position = Vector3.SmoothDamp(
                targetCamera.transform.position,
                desiredPosition,
                ref positionVelocity,
                positionSmoothTime
            );

            Vector3 lookPoint = vehicle.position + Vector3.up * 1.2f;
            Vector3 direction = lookPoint - targetCamera.transform.position;
            if (direction.sqrMagnitude > 0.001f)
            {
                Quaternion desiredRotation = Quaternion.LookRotation(direction, Vector3.up);
                targetCamera.transform.rotation = Quaternion.Slerp(
                    targetCamera.transform.rotation,
                    desiredRotation,
                    rotationSharpness * Time.deltaTime
                );
            }
        }
    }
}
