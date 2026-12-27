using UnityEngine;

namespace UzbekistanLifeSimulator.Core
{
    /// <summary>Attach to a GameObject in the future Boot scene.</summary>
    public sealed class GameBootstrap : MonoBehaviour
    {
        [SerializeField] private GameMode startingMode = GameMode.Offline;
        [SerializeField] private string startingRegionId = "samarkand";

        public GameSessionSettings Session { get; private set; }

        private void Awake()
        {
            Session = new GameSessionSettings(
                startingMode,
                startingRegionId,
                "local-player"
            );

            Debug.Log($"[ULS] Mode={Session.Mode}, Region={Session.WorldRegionId}");
        }
    }
}
