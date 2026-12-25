using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public sealed partial class CharacterAssembly
    {
        public Vector3[] positions = new Vector3[0];
        public Vector3[] normals = new Vector3[0];
        public Vector2[] uvs = new Vector2[0];
        public byte[] bones = new byte[0];
        public float[] weights = new float[0];
        public int[] indices = new int[0];
        public int vertexCount;
        public int indexCount;

        static readonly byte[] napeHairs = { 3, 9, 21, 25, 28, 30 };
        static readonly float[] earShifts = { -0.032f, -0.032f, -0.058f, 0.02f, -0.045f, 0.026f, -0.055f, -0.032f };

        public void Clear()
        {
            vertexCount = 0;
            indexCount = 0;
            rigidParts.Clear();
            pieceStarts.Clear();
        }

        public static bool HasFeet(in CharacterWear wear) => CharacterGarments.BareFeet(wear.pants);

        public void Build(in CharacterProfile profile, in CharacterWear worn, List<CharacterPiece> extras)
        {
            const int noHair = -1;
            const int shortHair = 1;
            Clear();
            CharacterWear wear = CharacterCover.Over(profile, worn);
            bool hat = wear.hat >= 0 || wear.hairRule != CosmeticHats.keepsHair;
            int hair = wear.specialHair > 0 || wear.hairRule == CosmeticHats.hidesHair ? noHair : profile[Trait.Hair];
            bool flaps = WearHeadgear(wear);
            bool mask = maskFit.mouth;
            bool gas = wear.mask == gasMask;
            bool shades = wear.glasses >= 0;
            int gear = profile[Trait.FaceGear];
            bool patch = gear == 1 && !shades && !gas;
            bool redNose = gear == 5 && !mask;
            int eyes = profile[Trait.Eyes];
            if (shades && eyes == 12) eyes = 1;
            bool geared = extras != null && extras.Count > 0;
            AddBody(wear, geared);
            GloveHands(wear.outfit);
            if (!gas)
            {
                Add(CharacterPartGroup.EyeRight, eyes);
                if (!patch) Add(CharacterPartGroup.EyeLeft, eyes);
            }
            if (!gas) Add(CharacterPartGroup.Brows, profile[Trait.Brows]);
            int nose = profile[Trait.Nose];
            if (!mask)
            {
                if (!redNose) Add(CharacterPartGroup.Nose, nose);
                Add(CharacterPartGroup.Mouth, profile[Trait.Mouth]);
            }
            int ears = profile[Trait.Ears];
            int first = vertexCount;
            if (!flaps) Add(hat ? CharacterPartGroup.EarsUnderHat : CharacterPartGroup.Ears, ears);
            float poke = CoverEars(first, ears, hair);
            first = vertexCount;
            if (hair != noHair) Add(!hat ? CharacterPartGroup.Hair : flaps ? CharacterPartGroup.HairUnderFlaps : CharacterPartGroup.HairUnderHat, hair);
            else if (wear.hairRule != CosmeticHats.hidesHair) AddSpecialHair(wear.specialHair, hat);
            if (wear.backpack >= 0) Tuck(first, CharacterHeadgear.PackTop(wear.backpack));
            else if (wear.tuckTop > 0f) Tuck(first, wear.tuckTop, wear.outfit > 0 ? 0.03f : 0f);
            if (gas) PressUnderMask(first);
            first = vertexCount;
            Add(!mask ? CharacterPartGroup.Beard : gas ? CharacterPartGroup.BeardUnderGas : CharacterPartGroup.BeardUnderCloth, profile[Trait.Beard]);
            if (gas) PressUnderMask(first);
            if (HasFeet(wear))
            {
                int sock = profile[Trait.Socks];
                Add(CharacterPaint.HasSock(sock, true) ? CharacterPartGroup.SockRight : CharacterPartGroup.FootRight, 0);
                Add(CharacterPaint.HasSock(sock, false) ? CharacterPartGroup.SockLeft : CharacterPartGroup.FootLeft, 0);
            }
            if (wear.pants < 0) Add(CharacterPartGroup.Underwear, profile[Trait.Underwear]);
            if (!flaps) AddMirrored(CharacterPartGroup.Earrings, profile[Trait.Earrings], CharacterLibrary.LobeOffset(ears) + new Vector3(poke, 0f, 0f));
            AddPiercing(profile[Trait.Piercing], nose, mask, gas, shades);
            bool gearFits = gear == 2 || gear == 5 ? !mask : gear == 6 || gear == 7 ? !hat : !shades && !gas;
            if (gearFits) Add(CharacterPartGroup.FaceGear, gear);
            AddNecklace(profile[Trait.Necklace], wear);
            if (CharacterGarments.ShowsWrist(wear.shirt))
            {
                Add(CharacterPartGroup.WristRight, profile[Trait.WristRight]);
                Add(CharacterPartGroup.WristLeft, profile[Trait.WristLeft]);
            }
            Add(CharacterPartGroup.Ring, profile[Trait.Ring]);
            if (wear.outfit > 0) Add(CharacterPartGroup.CosmeticOutfit, wear.outfit);
            else
            {
                Add(CharacterPartGroup.Shirt, CharacterGarments.ShirtPiece(wear, geared));
                Add(CharacterPartGroup.Pants, CharacterGarments.PantsPiece(wear, geared));
                Add(CharacterPartGroup.Vest, wear.vest);
            }
            Add(CharacterPartGroup.Backpack, wear.backpack);
            if (wear.backpack >= 0) AddStraps(wear);
            Add(CharacterPartGroup.Hat, wear.hat);
            AddHeadgearExtras(wear);
            if (!gas) Add(CharacterPartGroup.Glasses, wear.glasses);
            first = vertexCount;
            if (gas) AddGasMask(hair == noHair && wear.hairRule != CosmeticHats.hidesHair ? shortHair : Mathf.Max(0, hair));
            else Add(CharacterPartGroup.Mask, wear.mask);
            if (wear.mask == 0 && hair != noHair && System.Array.IndexOf(napeHairs, (byte)hair) >= 0) HideKnot(first);
            for (int i = 0; extras != null && i < extras.Count; i++) Append(extras[i], Vector3.zero);
            Reshape(CharacterMorph.For(profile));
        }

        void AddSpecialHair(int variant, bool covered)
        {
            bool shorter = covered && CharacterLibrary.Has(CharacterPartGroup.CosmeticHairUnderHat, variant);
            Add(shorter ? CharacterPartGroup.CosmeticHairUnderHat : CharacterPartGroup.CosmeticHair, variant);
        }

        float CoverEars(int first, int ears, int hair)
        {
            const int longHair = 3;
            const int bob = 9;
            const int sideWaves = 21;
            if (hair != longHair && hair != bob && hair != sideWaves) return 0f;
            float shift = earShifts[Mathf.Clamp(ears, 0, earShifts.Length - 1)];
            for (int i = first; i < vertexCount; i++)
            {
                if (positions[i].x < 0f) positions[i].x -= shift;
                else if (hair != sideWaves) positions[i].x += shift;
            }
            return hair == sideWaves ? 0f : Mathf.Max(0f, shift);
        }

        void HideKnot(int first)
        {
            for (int i = first; i < vertexCount; i++)
            {
                if (positions[i].z < -0.17f && Mathf.Abs(positions[i].x) < 0.075f) positions[i].z += 0.12f;
            }
        }

        void AddPiercing(int piercing, int nose, bool mask, bool gas, bool shades)
        {
            if (piercing == 0 || piercing == 6 && (shades || gas) || piercing != 3 && piercing != 6 && mask) return;
            int first = vertexCount;
            Vector3 offset = piercing == 2 ? CharacterLibrary.SeptumOffset(nose) : piercing == 1 || piercing == 7 ? CharacterLibrary.NostrilOffset(nose) : Vector3.zero;
            Add(CharacterPartGroup.Piercing, piercing);
            if (offset == Vector3.zero) return;
            for (int i = first; i < vertexCount; i++)
            {
                float hold = piercing == 7 ? 1f - Mathf.Clamp01((positions[i].x - 0.034f) / 0.06f) : 1f;
                positions[i] += offset * hold;
            }
        }

        void AddNecklace(int necklace, in CharacterWear wear)
        {
            const int choker = 6;
            if (necklace != choker && (!CharacterGarments.OpenNeck(wear.shirt) || wear.vest >= 0)) return;
            int first = vertexCount;
            Add(CharacterPartGroup.Necklace, necklace);
            if (wear.shirt < 0 || necklace == choker) return;
            for (int i = first; i < vertexCount; i++)
            {
                Vector3 p = positions[i];
                var away = new Vector3(p.x * 0.35f, Mathf.Clamp01((p.y - 1.27f) * 9f) * 0.2f, p.z);
                positions[i] = p + away.normalized * 0.019f;
            }
        }

        void AddMirrored(CharacterPartGroup group, int variant, Vector3 offset)
        {
            int first = vertexCount;
            Add(group, variant);
            for (int i = first; i < vertexCount; i++) positions[i] += new Vector3(positions[i].x < 0f ? -offset.x : offset.x, offset.y, offset.z);
        }

        void Tuck(int first, float top, float room = 0f)
        {
            for (int i = first; i < vertexCount; i++)
            {
                Vector3 p = positions[i];
                if (p.y > top || p.z > -0.08f) continue;
                float limit = p.y > 1.43f ? -0.236f : Mathf.Lerp(-0.166f, -0.236f, Mathf.InverseLerp(1.36f, 1.43f, p.y));
                limit -= room;
                if (p.z >= limit) continue;
                p.z = limit;
                positions[i] = p;
            }
        }

        public void Add(CharacterPartGroup group, int variant)
        {
            if (variant < 0 || !Fits(ref group, ref variant)) return;
            CharacterPiece piece = CharacterLibrary.Find(group, variant);
            if (piece == null) return;
            Append(piece, Vector3.zero);
            if (!IsHair(group)) return;
            hairFirst = vertexCount - piece.vertexCount;
            hairLast = vertexCount;
        }

        public void Append(CharacterPiece piece, Vector3 offset)
        {
            int count = piece.vertexCount;
            pieceStarts.Add(vertexCount);
            Reserve(vertexCount + count, indexCount + piece.indices.Length);
            System.Array.Copy(piece.positions, 0, positions, vertexCount, count);
            System.Array.Copy(piece.normals, 0, normals, vertexCount, count);
            System.Array.Copy(piece.uvs, 0, uvs, vertexCount, count);
            System.Array.Copy(piece.bones, 0, bones, vertexCount * 4, count * 4);
            System.Array.Copy(piece.weights, 0, weights, vertexCount * 4, count * 4);
            if (offset != Vector3.zero)
            {
                for (int i = vertexCount; i < vertexCount + count; i++) positions[i] += offset;
            }
            for (int i = 0; i < piece.indices.Length; i++) indices[indexCount + i] = piece.indices[i] + vertexCount;
            vertexCount += count;
            indexCount += piece.indices.Length;
        }

        void Reserve(int vertices, int triangles)
        {
            if (positions.Length < vertices)
            {
                int size = Mathf.Max(vertices, positions.Length * 2, 8192);
                System.Array.Resize(ref positions, size);
                System.Array.Resize(ref normals, size);
                System.Array.Resize(ref uvs, size);
                System.Array.Resize(ref bones, size * 4);
                System.Array.Resize(ref weights, size * 4);
            }
            if (indices.Length < triangles) System.Array.Resize(ref indices, Mathf.Max(triangles, indices.Length * 2, 32768));
        }

        public void BuildView(in CharacterProfile profile, in CharacterWear worn, bool right)
        {
            Clear();
            CharacterWear wear = CharacterCover.Over(profile, worn);
            Add(right ? CharacterPartGroup.ViewArmRight : CharacterPartGroup.ViewArmLeft, 0);
            if (wear.outfit > 0) AddSleeve(wear.outfit, right);
            else if (!CharacterGarments.ShowsWrist(wear.shirt)) Add(right ? CharacterPartGroup.ViewCuffRight : CharacterPartGroup.ViewCuffLeft, wear.shirt);
            else Add(right ? CharacterPartGroup.ViewWristRight : CharacterPartGroup.ViewWristLeft, profile[right ? Trait.WristRight : Trait.WristLeft]);
            float thickness = CharacterMorph.Body(profile[Trait.Body]).lowerArm;
            if (thickness == 1f) return;
            Vector3 elbow = CharacterLook.viewElbow.normalized;
            Vector3 wrist = CharacterLook.viewWrist;
            if (!right)
            {
                elbow.x = -elbow.x;
                wrist.x = -wrist.x;
            }
            for (int i = 0; i < vertexCount; i++)
            {
                Vector3 away = positions[i] - wrist;
                float along = Vector3.Dot(away, elbow);
                if (along <= 0f) continue;
                positions[i] += (away - elbow * along) * ((thickness - 1f) * Mathf.Clamp01(along / 0.09f));
            }
        }

        void Reshape(CharacterMorph morph)
        {
            if (!morph.active) return;
            for (int i = 0; i < vertexCount; i++)
            {
                if (MoveRigid(i, morph)) continue;
                PieceSkin skin = default;
                for (int k = i * 4; k < i * 4 + 4; k++)
                {
                    if (weights[k] > 0f) skin.Add(bones[k], weights[k]);
                }
                morph.Apply(ref positions[i], ref normals[i], skin);
            }
        }
    }
}
