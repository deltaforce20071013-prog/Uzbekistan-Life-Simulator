using UnityEngine;

namespace UzbekistanLifeSimulator.Vehicles
{
    public enum VehicleDriveLayout
    {
        FrontWheelDrive,
        RearWheelDrive,
        AllWheelDrive
    }

    /// <summary>
    /// Shared tuning data for a vehicle. Create one asset per vehicle in Unity.
    /// Values are starting points and must be validated with the finished model.
    /// </summary>
    [CreateAssetMenu(
        fileName = "VehicleDefinition",
        menuName = "Uzbekistan Life Simulator/Vehicles/Vehicle Definition")]
    public sealed class VehicleDefinition : ScriptableObject
    {
        [Header("Identity")]
        [SerializeField] private string vehicleId = "sedan_01";
        [SerializeField] private string displayName = "Compact Sedan";

        [Header("Dimensions (metres)")]
        [Min(500f)] [SerializeField] private float massKg = 1350f;
        [Min(0.1f)] [SerializeField] private float wheelbase = 2.65f;
        [Min(0.1f)] [SerializeField] private float trackWidth = 1.50f;
        [Min(0.05f)] [SerializeField] private float wheelRadius = 0.31f;

        [Header("Drivetrain")]
        [SerializeField] private VehicleDriveLayout driveLayout = VehicleDriveLayout.FrontWheelDrive;
        [Min(0f)] [SerializeField] private float motorTorque = 900f;
        [Min(0f)] [SerializeField] private float brakeTorque = 1800f;
        [Range(5f, 45f)] [SerializeField] private float maxSteerAngle = 30f;
        [Min(10f)] [SerializeField] private float maxSpeedKmh = 180f;

        public string VehicleId => vehicleId;
        public string DisplayName => displayName;
        public float MassKg => massKg;
        public float Wheelbase => wheelbase;
        public float TrackWidth => trackWidth;
        public float WheelRadius => wheelRadius;
        public VehicleDriveLayout DriveLayout => driveLayout;
        public float MotorTorque => motorTorque;
        public float BrakeTorque => brakeTorque;
        public float MaxSteerAngle => maxSteerAngle;
        public float MaxSpeedKmh => maxSpeedKmh;

#if UNITY_EDITOR
        private void OnValidate()
        {
            massKg = Mathf.Max(500f, massKg);
            wheelbase = Mathf.Max(0.1f, wheelbase);
            trackWidth = Mathf.Max(0.1f, trackWidth);
            wheelRadius = Mathf.Max(0.05f, wheelRadius);
            motorTorque = Mathf.Max(0f, motorTorque);
            brakeTorque = Mathf.Max(0f, brakeTorque);
            maxSpeedKmh = Mathf.Max(10f, maxSpeedKmh);
        }
#endif
    }
}
