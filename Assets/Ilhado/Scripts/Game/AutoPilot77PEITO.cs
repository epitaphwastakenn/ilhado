using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot77PEITO
    {
        sealed class Doll
        {
            public GameObject stand;
            public CharacterModel model;
            public Transform piece;
            public int variant;
        }

        const int perRow = 4;
        const float gap = 1.15f;
        const float spread = 9f;
        static readonly Vector3 joint = new Vector3(0f, 0.88f, 0f);
        static readonly string[] stances = { "parado", "correndo", "agachado", "deitado", "fuzil", "baixo" };
        static readonly string[] shirts = { "camiseta", "jaqueta", "camiseta", "moletom" };

        public static void Register()
        {
            AutoPilot.RegisterMode("peitoFotos", (pilot, player, t) => { if (t > 1f && pilot.Once("peitoFotos")) pilot.StartCoroutine(Photos(pilot, player)); });
        }

        static float Advance(string shirt, bool vest) => vest ? 0.045f : shirt == "camiseta" ? 0f : 0.012f;

        static Mesh Fit(Mesh mesh, float advance)
        {
            Vector3[] points = mesh.vertices;
            for (int i = 0; i < points.Length; i++) points[i].z += Mathf.Clamp(points[i].z / 0.1f, -1f, 1f) * advance;
            mesh.vertices = points;
            mesh.RecalculateBounds();
            return mesh;
        }

        static void Pose(Doll doll, int stance, float dt)
        {
            CharacterModel model = doll.model;
            Vector3 speed = stance == 1 ? model.transform.forward * 6.5f : Vector3.zero;
            model.prone = stance == 3;
            model.groundNormal = Vector3.up;
            model.Animate(speed, true, stance == 2, stance == 1, false, stance == 5 ? 50f : 0f, dt);
        }

        static void Swing(Doll doll, bool running)
        {
            CosmeticSway kind = CosmeticChests.kinds[doll.variant];
            float reach = !running || kind == CosmeticSway.None ? 0f : (kind == CosmeticSway.Tail ? 24f : 31f) * CosmeticChests.sways[doll.variant];
            Vector3 pivot = CosmeticChests.pivots[doll.variant];
            Quaternion turn = Quaternion.Euler(reach, kind == CosmeticSway.Tail ? reach * 0.8f : 0f, 0f);
            doll.piece.SetLocalPositionAndRotation(pivot - joint - turn * pivot, turn);
        }

        static Doll Create(UiRoot ui, Transform frame, Vector3 center, string folder, int variant, bool full)
        {
            int i = variant - 1;
            var doll = new Doll { stand = new GameObject("Boneco de teste") };
            doll.stand.transform.SetPositionAndRotation(center + frame.right * ((i % perRow - 1.5f) * gap) + frame.forward * (1 - i / perRow) * spread, Quaternion.LookRotation(frame.forward));
            GameObject body = UnityEngine.Object.Instantiate(ui.previewPrefab, doll.stand.transform);
            body.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
            doll.model = body.GetComponentInChildren<CharacterModel>(true);
            CharacterProfile profile = CharacterProfile.Default();
            profile[Trait.Hair] = (byte)(1 + i % 5);
            if (full) profile[Trait.CosmeticBack] = (byte)(1 + i % 10);
            if (full) profile[Trait.CosmeticWaist] = (byte)(1 + (i + 1) % 10);
            doll.model.ApplyProfile(profile);
            string shirt = shirts[i % shirts.Length];
            bool vest = i % 5 == 4;
            doll.model.SetClothing(EquipSlot.Shirt, Game.items.Find(shirt));
            doll.model.SetClothing(EquipSlot.Pants, Game.items.Find("calca_cargo"));
            if (vest) doll.model.SetClothing(EquipSlot.Vest, Game.items.Find("colete_tatico"));
            Mesh piece = Fit(AutoPilot76COSTAS.ReadMesh(Path.Combine(folder, "peito_" + variant.ToString("00") + ".bytes")), Advance(shirt, vest));
            doll.piece = AutoPilot76COSTAS.Attach(doll.model, doll.model.torso, joint, piece).transform;
            doll.variant = variant;
            return doll;
        }

        static IEnumerator Photos(AutoPilot pilot, PlayerAgent player)
        {
            string folder = AutoPilot76COSTAS.Argument("-peitoPasta");
            bool full = Array.IndexOf(Environment.GetCommandLineArgs(), "-peitoJunto") >= 0;
            UiRoot ui = UnityEngine.Object.FindAnyObjectByType<UiRoot>();
            Transform frame = player.transform;
            Vector3 center = frame.position + Vector3.up * 45f;
            var dolls = new List<Doll>();
            int count = CosmeticChests.names.Length;
            bool tables = CosmeticChests.sways.Length == count && CosmeticChests.pivots.Length == count && CosmeticChests.kinds.Length == count;
            pilot.Note((tables ? "OK    " : "FALHA ") + "tabelas do peito com " + count + " linhas");
            for (int variant = 1; variant < count; variant++)
            {
                Doll doll = Create(ui, frame, center, folder, variant, full);
                Mesh piece = doll.piece.GetComponent<MeshFilter>().sharedMesh;
                int triangles = piece.triangles.Length / 3;
                Bounds bounds = piece.bounds;
                pilot.Note((triangles >= 800 && triangles <= 3500 ? "OK    " : "FALHA ") + $"{CosmeticChests.names[variant]}: {triangles} triângulos, altura {bounds.min.y:0.00} a {bounds.max.y:0.00}, frente {bounds.max.z:0.00}");
                dolls.Add(doll);
            }
            AutoPilot76COSTAS.Floor(center, frame, dolls[0].model.heldMaterial);
            float until = Time.realtimeSinceStartup + 25f;
            while (Time.realtimeSinceStartup < until && !dolls.TrueForAll(doll => doll.model.lookReady && !doll.model.lookBusy)) yield return null;
            yield return new WaitForSeconds(2f);
            for (int stance = 0; stance < stances.Length; stance++)
            {
                if (stance >= 4) foreach (Doll doll in dolls) doll.model.SetHeldItem(stance == 4 ? Game.items.Find("fuzil_ak") : null);
                for (float time = 0f; time < (stance == 4 ? 1.5f : 1.1f); time += Time.deltaTime)
                {
                    foreach (Doll doll in dolls) Pose(doll, stance, Time.deltaTime);
                    yield return null;
                }
                foreach (Doll doll in dolls) Swing(doll, stance == 1);
                for (int row = 0; row < 3; row++)
                {
                    for (int k = 0; k < dolls.Count; k++) dolls[k].stand.SetActive(k / perRow == row);
                    Vector3 middle = center + frame.forward * (1 - row) * spread + Vector3.up * (stance == 3 ? 0.4f : stance == 2 ? 0.75f : 1.05f);
                    Vector3 side = stance == 1 ? frame.right * 2.2f : stance == 3 ? frame.right * 1.2f + Vector3.up * 0.8f : frame.right * 0.8f;
                    pilot.DroneShot(stances[stance] + "_" + row, middle + frame.forward * 4.4f + side + Vector3.up * 0.3f, middle, 36f, 400f);
                    if (stance == 0 || stance == 4) pilot.DroneShot(stances[stance] + "_atras_" + row, middle - frame.forward * 4.4f + side + Vector3.up * 0.8f, middle, 36f, 400f);
                    if (stance == 0) pilot.DroneShot("longe_" + row, middle + frame.forward * 10f + Vector3.up * 0.5f, middle, 60f, 400f);
                }
                foreach (Doll doll in dolls) doll.stand.SetActive(true);
                yield return null;
            }
            foreach (Doll doll in dolls) UnityEngine.Object.Destroy(doll.stand);
            pilot.Note("OK    fotos prontas");
            pilot.Leave();
        }
    }
}
