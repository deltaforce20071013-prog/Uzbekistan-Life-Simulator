using UnityEngine;

namespace UzbekistanLifeSimulator.World
{
    [CreateAssetMenu(
        fileName = "WorldRegionConfig",
        menuName = "Uzbekistan Life Simulator/World Region Config"
    )]
    public sealed class WorldRegionConfig : ScriptableObject
    {
        [SerializeField] private string regionId = "samarkand";
        [SerializeField] private string displayName = "Samarqand";
        [SerializeField] private Vector2 geographicCenter;
        [SerializeField, Min(100f)] private float chunkSizeMeters = 500f;

        public string RegionId => regionId;
        public string DisplayName => displayName;
        public Vector2 GeographicCenter => geographicCenter;
        public float ChunkSizeMeters => chunkSizeMeters;
    }
}
