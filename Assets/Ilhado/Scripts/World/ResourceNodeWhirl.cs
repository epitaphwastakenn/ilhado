using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public partial class ResourceNode
    {
        const float whirlPluck = 0.55f;
        const float whirlCeiling = 95f;

        static readonly Dictionary<Mesh, Mesh> barkMeshes = new Dictionary<Mesh, Mesh>();

        Vector3 whirlVelocity;
        Vector3 whirlAxis;
        float whirlHold;
        float whirlSeat;
        bool stripped;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetBark() => barkMeshes.Clear();

        public bool isStripped => stripped;

        void BeginWhirl()
        {
            motion = Motion.Whirl;
            timer = 0f;
            whirlVelocity = Vector3.zero;
            whirlAxis = Random.onUnitSphere;
            whirlHold = Random.Range(3.5f, 7.5f);
            whirlSeat = Random.Range(0.9f, 1.5f);
            enabled = true;
        }

        void UpdateWhirl()
        {
            float dt = Time.deltaTime;
            if (timer < whirlPluck)
            {
                float lift = timer / whirlPluck;
                transform.rotation = Quaternion.AngleAxis(34f * lift * lift, fallAxis) * baseRotation;
                transform.position = basePosition + Vector3.up * (lift * lift * 1.6f);
                return;
            }
            Vector3 position = transform.position;
            bool held = timer < whirlHold && Tornado.isLive && Tornado.force > 0.05f;
            if (held)
            {
                Tornado.Compass(position, out Vector3 inward, out Vector3 around, out float gap);
                float rise = position.y - Tornado.foot.y;
                float seat = Tornado.Radius(rise) * whirlSeat;
                Vector3 wanted = around * 24f + inward * Mathf.Clamp((gap - seat) * 1.4f, -12f, 14f) + Vector3.up * Mathf.Clamp((whirlCeiling - rise) * 0.4f, 0f, 15f) + Tornado.velocity;
                whirlVelocity = Vector3.MoveTowards(whirlVelocity, wanted, 42f * dt);
            }
            else
            {
                whirlVelocity += Vector3.down * (17f * dt);
            }
            position += whirlVelocity * dt;
            transform.position = position;
            transform.rotation = Quaternion.AngleAxis(150f * dt, whirlAxis) * transform.rotation;
            if (held && timer < whirlHold) return;
            float ground = Game.terrain != null && Game.terrain.isGenerated ? Mathf.Max(Game.terrain.GetHeight(position.x, position.z), Game.terrain.seaLevel - 1f) : basePosition.y;
            if (position.y > ground && timer < 22f) return;
            if (fallVfx != null) Vfx.Spawn(fallVfx, new Vector3(position.x, ground + 0.4f, position.z), Quaternion.identity, 1.8f);
            Sfx.PlayAt(SfxId.TreeFall, position, 1f, Random.Range(0.85f, 1f));
            shoved = false;
            HideNow();
        }

        public bool Strip(bool quiet = false)
        {
            if (stripped || kind != ResourceKind.Wood || burntMesh == null || burnStage != BurnStage.Green || isDepleted) return false;
            Mesh bare = BarkOf(burntMesh);
            if (bare == null) return false;
            RememberGreen();
            stripped = true;
            for (int i = 0; i < filters.Length; i++)
            {
                if (filters[i] != null) filters[i].sharedMesh = bare;
            }
            if (!quiet && depleteVfx != null) Vfx.Spawn(depleteVfx, basePosition + Vector3.up * Mathf.Max(2f, burnRoot.w * 0.7f), Quaternion.identity);
            return true;
        }

        public void Leaf()
        {
            if (!stripped) return;
            stripped = false;
            if (burnStage == BurnStage.Green && greenMeshes != null) RestoreMeshes();
        }

        static Mesh BarkOf(Mesh charred)
        {
            if (barkMeshes.TryGetValue(charred, out Mesh bark) && bark != null) return bark;
            if (!charred.isReadable) return null;
            bark = Instantiate(charred);
            bark.name = charred.name + "SemFolhas";
            Vector2[] uv = bark.uv;
            Vector2 light = Palette.Uv(Swatch.BarkLight);
            Vector2 dark = Palette.Uv(Swatch.BarkDark);
            for (int i = 0; i < uv.Length; i++) uv[i] = Luma(Palette.At(uv[i])) > 0.2f ? light : dark;
            bark.uv = uv;
            barkMeshes[charred] = bark;
            return bark;
        }

        static float Luma(Color32 color) => (color.r * 0.3f + color.g * 0.59f + color.b * 0.11f) / 255f;
    }
}
