using System.Collections.Generic;

namespace Ilhado
{
    public sealed partial class OceanShape
    {
        public readonly List<SeaSpot> spots = new List<SeaSpot>();

        public SeaZone ZoneAt(float x, float z, float depth) => depth < 12f ? SeaZone.Shelf : SeaZone.Open;
    }
}
