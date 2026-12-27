using System;
using UnityEngine;

namespace UzbekistanLifeSimulator.Core
{
    [Serializable]
    public sealed class GameSessionSettings
    {
        [SerializeField] private GameMode gameMode = GameMode.Offline;
        [SerializeField] private string worldRegionId = "samarkand";
        [SerializeField] private string playerId = "local-player";

        public GameMode Mode => gameMode;
        public string WorldRegionId => worldRegionId;
        public string PlayerId => playerId;

        public GameSessionSettings(GameMode mode, string regionId, string id)
        {
            gameMode = mode;
            worldRegionId = string.IsNullOrWhiteSpace(regionId) ? "samarkand" : regionId;
            playerId = string.IsNullOrWhiteSpace(id) ? "local-player" : id;
        }
    }
}
