using System;
using UnityEngine;

namespace UzbekistanLifeSimulator.Offline
{
    [Serializable]
    public sealed class LocalPlayerSave
    {
        public int schemaVersion = 1;
        public string playerId = "local-player";
        public string selectedVehicleId = "starter-sedan";
        public float currency;
        public Vector3 position;
        public Quaternion rotation = Quaternion.identity;
    }
}
