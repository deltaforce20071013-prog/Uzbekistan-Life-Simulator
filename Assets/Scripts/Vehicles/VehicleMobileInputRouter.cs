using System.Collections.Generic;
using UnityEngine;

namespace UzbekistanLifeSimulator.Vehicles
{
    public enum VehicleButtonAction
    {
        SteerLeft,
        SteerRight,
        Throttle,
        Brake
    }

    /// <summary>
    /// Collects independent pointer holds so steering and pedals can be used
    /// simultaneously on a touchscreen.
    /// </summary>
    public sealed class VehicleMobileInputRouter : MonoBehaviour
    {
        [SerializeField] private VehicleInput vehicleInput;

        private readonly HashSet<int> leftPointers = new HashSet<int>();
        private readonly HashSet<int> rightPointers = new HashSet<int>();
        private readonly HashSet<int> throttlePointers = new HashSet<int>();
        private readonly HashSet<int> brakePointers = new HashSet<int>();

        private void Awake()
        {
            if (vehicleInput == null)
                vehicleInput = GetComponent<VehicleInput>();

            ApplyInput();
        }

        public void Press(VehicleButtonAction action, int pointerId)
        {
            GetPointerSet(action).Add(pointerId);
            ApplyInput();
        }

        public void Release(VehicleButtonAction action, int pointerId)
        {
            GetPointerSet(action).Remove(pointerId);
            ApplyInput();
        }

        public void ReleaseAll()
        {
            leftPointers.Clear();
            rightPointers.Clear();
            throttlePointers.Clear();
            brakePointers.Clear();
            ApplyInput();
        }

        private void OnDisable()
        {
            ReleaseAll();
        }

        private HashSet<int> GetPointerSet(VehicleButtonAction action)
        {
            switch (action)
            {
                case VehicleButtonAction.SteerLeft: return leftPointers;
                case VehicleButtonAction.SteerRight: return rightPointers;
                case VehicleButtonAction.Throttle: return throttlePointers;
                case VehicleButtonAction.Brake: return brakePointers;
                default: return new HashSet<int>();
            }
        }

        private void ApplyInput()
        {
            if (vehicleInput == null)
                return;

            float steering = 0f;
            if (leftPointers.Count > 0 && rightPointers.Count == 0)
                steering = -1f;
            else if (rightPointers.Count > 0 && leftPointers.Count == 0)
                steering = 1f;

            vehicleInput.SetSteering(steering);
            vehicleInput.SetThrottle(throttlePointers.Count > 0 ? 1f : 0f);
            vehicleInput.SetBrake(brakePointers.Count > 0 ? 1f : 0f);
        }
    }
}
