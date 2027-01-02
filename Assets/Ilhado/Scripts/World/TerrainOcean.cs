namespace Ilhado
{
    public partial class TerrainGenerator
    {
        public OceanShape ocean { get; private set; }
        public bool hasOcean => ocean != null;
        public float reachRadius => boundaryRadius;

        public bool InOcean(float x, float z) => ocean != null && (x < origin || z < origin || x > origin + extent || z > origin + extent);
    }
}
