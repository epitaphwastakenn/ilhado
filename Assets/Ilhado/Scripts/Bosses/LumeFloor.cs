using UnityEngine;

namespace Ilhado
{
    public class LumeFloor : MonoBehaviour
    {
        public enum Kind : byte
        {
            Rose,
            Web,
            Spokes,
            Judgement
        }

        static readonly int kindId = Shader.PropertyToID("_Kind");
        static readonly int ownId = Shader.PropertyToID("_Own");
        static readonly int centerId = Shader.PropertyToID("_Center");
        static readonly int tallId = Shader.PropertyToID("_Tall");
        static readonly int levelId = Shader.PropertyToID("_Level");
        static readonly int shadeId = Shader.PropertyToID("_Shade");
        static readonly int turnId = Shader.PropertyToID("_Turn");
        static readonly int flashId = Shader.PropertyToID("_Flash");
        static readonly int inkAId = Shader.PropertyToID("_InkA");
        static readonly int inkBId = Shader.PropertyToID("_InkB");
        static readonly int inkCId = Shader.PropertyToID("_InkC");
        static readonly int safeId = Shader.PropertyToID("_Safe");
        static readonly int reachId = Shader.PropertyToID("_Reach");
        static readonly int[] armIds = { Shader.PropertyToID("_Arm0"), Shader.PropertyToID("_Arm1"), Shader.PropertyToID("_Arm2"), Shader.PropertyToID("_Arm3"), Shader.PropertyToID("_Arm4"), Shader.PropertyToID("_Arm5") };

        public Renderer body;
        public Transform volume;
        public bool ownMesh;

        MaterialPropertyBlock block;
        bool shown;

        void Awake()
        {
            block = new MaterialPropertyBlock();
            Hide();
        }

        MaterialPropertyBlock paint => block ??= new MaterialPropertyBlock();

        public void Hide()
        {
            shown = false;
            if (body != null) body.enabled = false;
        }

        public void Use(Kind kind, Color inkA, Color inkB, Color inkC)
        {
            paint.SetFloat(kindId, (float)kind);
            paint.SetColor(inkAId, inkA);
            paint.SetColor(inkBId, inkB);
            paint.SetColor(inkCId, inkC);
            for (int i = 0; i < armIds.Length; i++) paint.SetVector(armIds[i], Vector4.zero);
            paint.SetVector(safeId, Vector4.zero);
            paint.SetFloat(flashId, 0f);
            paint.SetFloat(shadeId, 0f);
            paint.SetFloat(ownId, ownMesh ? 1f : 0f);
        }

        public void Place(Vector3 center, float radius, float tall)
        {
            transform.SetPositionAndRotation(center, Quaternion.identity);
            volume.localScale = new Vector3(radius, tall * 2f, radius);
            paint.SetVector(centerId, new Vector4(center.x, center.y, center.z, radius));
            paint.SetFloat(tallId, tall);
        }

        public void Light(float level, float shade, float turn, float flash = 0f)
        {
            paint.SetFloat(levelId, level);
            paint.SetFloat(shadeId, shade);
            paint.SetFloat(turnId, turn);
            paint.SetFloat(flashId, flash);
            Commit(level > 0.002f || flash > 0.002f || shade > 0.002f);
        }

        public void Shelter(Vector3 center, float radius, float strength) => paint.SetVector(safeId, new Vector4(center.x, strength, center.z, radius));

        public void Arm(int index, float angle, float gap, float half, float strength)
        {
            if (index < armIds.Length) paint.SetVector(armIds[index], new Vector4(angle, gap, half, strength));
        }

        public void Reach(float from, float to, float half, float way) => paint.SetVector(reachId, new Vector4(from, to, half, way));

        void Commit(bool visible)
        {
            if (body == null) return;
            if (visible != shown)
            {
                shown = visible;
                body.enabled = visible;
            }
            if (visible) body.SetPropertyBlock(paint);
        }
    }
}
