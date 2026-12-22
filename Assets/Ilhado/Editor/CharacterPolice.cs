using UnityEngine;

namespace Ilhado.EditorTools
{
    public static class CharacterPolice
    {
        const float beltHeight = 0.95f;

        static Influence Torso(Vector3 point) => CharacterBody.TorsoInfluence(point);

        public static void Build(Sculpt sculpt)
        {
            Belt(sculpt);
            Holster(sculpt);
            Radio(sculpt);
            CapBadge(sculpt);
            for (int side = -1; side <= 1; side += 2) SleevePatch(sculpt, side);
        }

        static void Belt(Sculpt sculpt)
        {
            Section section = CharacterBody.TorsoAt(beltHeight);
            var ring = new RingSpec(new Vector3(0f, beltHeight, section.offset), Vector3.up, section.width, section.depth, section.squareness);
            Shapes.Band(sculpt, ring, Vector3.forward, 0.004f, 0.03f, 0.024f, CharacterBody.columnSides, Torso, CharacterLook.black);
            Vector3 front = CharacterBody.TorsoSurface(0f, beltHeight);
            Shapes.Blob(sculpt, front + new Vector3(0f, 0f, 0.032f), new Vector3(0.032f, 0.026f, 0.009f), Quaternion.identity, 3.4f, 3.4f, 4, 12, Torso(front), CharacterLook.metalLight);
            Pouch(sculpt, -0.62f, new Vector3(0.026f, 0.034f, 0.018f), CharacterLook.leatherDark);
            Pouch(sculpt, -0.98f, new Vector3(0.026f, 0.034f, 0.018f), CharacterLook.leatherDark);
            Pouch(sculpt, 2.55f, new Vector3(0.036f, 0.03f, 0.018f), CharacterLook.black);
            Vector3 baton = Hip(-1.75f, beltHeight, 0.045f);
            Shapes.Tube(sculpt, new[] { baton + new Vector3(0f, 0.07f, 0.01f), baton + new Vector3(0f, -0.02f, 0f), baton + new Vector3(0f, -0.2f, -0.035f) }, new[] { 0.013f, 0.013f, 0.011f }, 8, Influence.One(CharacterBody.hips), CharacterLook.black, true, true, Vector3.forward);
        }

        static Vector3 Hip(float theta, float y, float lift) => CharacterBody.TorsoSurface(theta, y) + CharacterBody.TorsoNormal(theta, y) * lift;

        static void Pouch(Sculpt sculpt, float theta, Vector3 radii, int slot)
        {
            Vector3 center = Hip(theta, beltHeight, 0.04f);
            Quaternion rotation = Quaternion.LookRotation(CharacterBody.TorsoNormal(theta, beltHeight), Vector3.up);
            Shapes.Blob(sculpt, center, radii, rotation, 3.4f, 3.4f, 5, 10, Torso(center), slot);
            Shapes.Blob(sculpt, center + rotation * new Vector3(0f, radii.y * 0.45f, radii.z * 0.55f), new Vector3(radii.x * 1.06f, radii.y * 0.34f, radii.z * 0.6f), rotation, 3.4f, 3.4f, 4, 10, Torso(center), CharacterLook.black);
        }

        static void Holster(Sculpt sculpt)
        {
            Influence hips = Influence.One(CharacterBody.hips);
            Vector3 hip = Hip(1.45f, 0.87f, 0.045f);
            Shapes.Blob(sculpt, hip, new Vector3(0.026f, 0.085f, 0.046f), Quaternion.Euler(-6f, 0f, 6f), 3f, 2.8f, 6, 12, hips, CharacterLook.black);
            Shapes.Blob(sculpt, hip + new Vector3(0.006f, 0.05f, -0.004f), new Vector3(0.028f, 0.012f, 0.05f), Quaternion.Euler(-6f, 0f, 6f), 3.2f, 3.2f, 4, 12, hips, CharacterLook.leatherDark);
            Shapes.Blob(sculpt, hip + new Vector3(0.006f, 0.098f, -0.018f), new Vector3(0.015f, 0.036f, 0.022f), Quaternion.Euler(-22f, 0f, 4f), 3f, 3f, 5, 10, hips, CharacterLook.metalDark);
        }

        static void Radio(Sculpt sculpt)
        {
            const float theta = 0.55f;
            const float y = 1.255f;
            Vector3 normal = CharacterBody.TorsoNormal(theta, y);
            Vector3 center = CharacterBody.TorsoSurface(theta, y) + normal * 0.034f;
            Quaternion rotation = Quaternion.LookRotation(normal, Vector3.up);
            Influence torso = Torso(center);
            Shapes.Blob(sculpt, center, new Vector3(0.021f, 0.034f, 0.014f), rotation, 3.4f, 3.4f, 5, 10, torso, CharacterLook.black);
            Shapes.Blob(sculpt, center + rotation * new Vector3(0f, 0.008f, 0.012f), new Vector3(0.013f, 0.012f, 0.004f), rotation, 3f, 3f, 4, 10, torso, CharacterLook.metalDark);
            Vector3 top = center + rotation * new Vector3(0.012f, 0.03f, 0f);
            Shapes.Tube(sculpt, new[] { top, top + new Vector3(0.004f, 0.07f, -0.004f) }, new[] { 0.0055f, 0.004f }, 6, torso, CharacterLook.black, false, true, Vector3.forward);
        }

        static void SleevePatch(Sculpt sculpt, float side)
        {
            RingSpec ring = CharacterBody.armRings[3].Mirrored(side);
            Vector3 outward = new Vector3(side, 0f, 0f);
            Vector3 center = ring.center + outward * (ring.side + 0.012f);
            Quaternion rotation = Quaternion.LookRotation(outward, Vector3.up);
            Influence arm = CharacterBody.ArmInfluence(side, 3);
            Shapes.Blob(sculpt, center, new Vector3(0.027f, 0.032f, 0.007f), rotation, 2.8f, 2.6f, 4, 12, arm, CharacterLook.gold);
            Shapes.Blob(sculpt, center + outward * 0.003f, new Vector3(0.019f, 0.023f, 0.007f), rotation, 2.8f, 2.6f, 4, 12, arm, CharacterLook.tie);
        }

        static void CapBadge(Sculpt sculpt)
        {
            const float y = 1.775f;
            Influence head = Influence.One(CharacterBody.head);
            Vector3 normal = CharacterBody.HeadNormal(0f, y);
            Vector3 middle = CharacterBody.HeadSurface(0f, y) + normal * 0.031f;
            Quaternion frame = Quaternion.LookRotation(normal, Vector3.up);
            const int points = 6;
            const float radius = 0.036f;
            int center = sculpt.Add(middle + normal * 0.011f, head);
            var rim = new int[points * 2];
            var back = new int[points * 2];
            for (int i = 0; i < rim.Length; i++)
            {
                float angle = Mathf.PI * 0.5f + i * Mathf.PI / points;
                float reach = i % 2 == 0 ? radius : radius * 0.62f;
                Vector3 spot = middle + frame * new Vector3(Mathf.Cos(angle) * reach, Mathf.Sin(angle) * reach, 0f);
                rim[i] = sculpt.Add(spot + normal * 0.004f, head);
                back[i] = sculpt.Add(spot - normal * 0.008f, head);
            }
            for (int i = 0; i < rim.Length; i++)
            {
                int next = (i + 1) % rim.Length;
                sculpt.Triangle(rim[i], rim[next], center, normal, CharacterLook.gold);
                Vector3 away = sculpt.Position(rim[i]) + sculpt.Position(rim[next]) - 2f * middle;
                sculpt.Quad(rim[i], rim[next], back[next], back[i], away, CharacterLook.gold);
            }
        }
    }
}
