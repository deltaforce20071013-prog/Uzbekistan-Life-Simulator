using UnityEngine;

namespace UzbekistanLifeSimulator.Vehicles
{
    /// <summary>Touch UI calls these methods; values are clamped to safe ranges.</summary>
    public sealed class VehicleInput : MonoBehaviour
    {
        public float Steering { get; private set; }
        public float Throttle { get; private set; }
        public float Brake { get; private set; }

        public void SetSteering(float value) => Steering = Mathf.Clamp(value, -1f, 1f);
        public void SetThrottle(float value) => Throttle = Mathf.Clamp01(value);
        public void SetBrake(float value) => Brake = Mathf.Clamp01(value);

        public void ResetInput()
        {
            Steering = 0f;
            Throttle = 0f;
            Brake = 0f;
        }
    }
}
