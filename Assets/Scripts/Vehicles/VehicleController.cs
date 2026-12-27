using UnityEngine;

namespace UzbekistanLifeSimulator.Vehicles
{
    /// <summary>
    /// Prototype WheelCollider controller. Assign four WheelColliders and optional
    /// visual wheel transforms in the Inspector. Final tuning requires device tests.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(VehicleInput))]
    public sealed class VehicleController : MonoBehaviour
    {
        [Header("Wheel colliders")]
        [SerializeField] private WheelCollider frontLeft;
        [SerializeField] private WheelCollider frontRight;
        [SerializeField] private WheelCollider rearLeft;
        [SerializeField] private WheelCollider rearRight;

        [Header("Wheel visuals")]
        [SerializeField] private Transform frontLeftMesh;
        [SerializeField] private Transform frontRightMesh;
        [SerializeField] private Transform rearLeftMesh;
        [SerializeField] private Transform rearRightMesh;

        [Header("Prototype tuning")]
        [SerializeField, Min(0f)] private float motorTorque = 900f;
        [SerializeField, Min(0f)] private float brakeTorque = 1800f;
        [SerializeField, Range(5f, 45f)] private float maxSteerAngle = 30f;
        [SerializeField, Min(0f)] private float centerOfMassOffset = 0.45f;

        private Rigidbody body;
        private VehicleInput vehicleInput;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            vehicleInput = GetComponent<VehicleInput>();

            Vector3 center = body.centerOfMass;
            center.y -= centerOfMassOffset;
            body.centerOfMass = center;
        }

        private void FixedUpdate()
        {
            if (!HasRequiredWheels())
                return;

            float steer = vehicleInput.Steering * maxSteerAngle;
            frontLeft.steerAngle = steer;
            frontRight.steerAngle = steer;

            float torque = vehicleInput.Throttle * motorTorque;
            rearLeft.motorTorque = torque;
            rearRight.motorTorque = torque;

            ApplyBrake(vehicleInput.Brake * brakeTorque);

            UpdateWheelVisual(frontLeft, frontLeftMesh);
            UpdateWheelVisual(frontRight, frontRightMesh);
            UpdateWheelVisual(rearLeft, rearLeftMesh);
            UpdateWheelVisual(rearRight, rearRightMesh);
        }

        private bool HasRequiredWheels()
        {
            return frontLeft != null && frontRight != null &&
                   rearLeft != null && rearRight != null;
        }

        private void ApplyBrake(float torque)
        {
            frontLeft.brakeTorque = torque;
            frontRight.brakeTorque = torque;
            rearLeft.brakeTorque = torque;
            rearRight.brakeTorque = torque;
        }

        private static void UpdateWheelVisual(WheelCollider wheel, Transform visual)
        {
            if (wheel == null || visual == null)
                return;

            wheel.GetWorldPose(out Vector3 position, out Quaternion rotation);
            visual.SetPositionAndRotation(position, rotation);
        }

        private void OnDisable()
        {
            if (vehicleInput != null)
                vehicleInput.ResetInput();
        }
    }
}
