using UnityEngine;

namespace Ilhado
{
    [DisallowMultipleComponent]
    public class PieceGround : MonoBehaviour
    {
        public byte[] floors = new byte[0];
        public int floorSide;
        public float floorReach;
        public float[] relief = new float[0];
        public int reliefSide;
        public float reliefStep;
        public Vector2 reliefCorner;
    }
}
