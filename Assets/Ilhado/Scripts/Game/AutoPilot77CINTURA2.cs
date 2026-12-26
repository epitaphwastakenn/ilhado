using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot77CINTURA2
    {
        sealed class Doll
        {
            public GameObject stand;
            public CharacterModel model;
        }

        const int perRow = 5;
        const int firstVariant = 11;
        const float gap = 1.6f;
        static readonly string[] stances = { "parado", "correndo", "agachado", "deitado", "arma", "correndo2" };

        public static void Register()
        {
            AutoPilot.RegisterMode("cinturaFotos", (pilot, player, t) => { if (t > 1f && pilot.Once("cinturaFotos")) pilot.StartCoroutine(Photos(pilot, player)); });
        }

        static void Load(AutoPilot pilot, string folder)
        {
            CosmeticLibrary library = CosmeticLibrary.instance;
            int count = CosmeticWaists.names.Length;
            var pieces = new Mesh[count];
            Array.Copy(library.waists, pieces, Mathf.Min(count, library.waists.Length));
            bool tables = CosmeticWaists.sways.Length == count && CosmeticWaists.pivots.Length == count;
            for (int i = 0; i < count; i++) CosmeticMotion.Of(CosmeticSlot.Waist, i);
            pilot.Note((tables ? "OK    " : "FALHA ") + "tabelas da cintura com " + count + " linhas");
            for (int i = firstVariant; i < count; i++)
            {
                Mesh piece = AutoPilot76COSTAS.ReadMesh(Path.Combine(folder, "cintura_" + i.ToString("00") + ".bytes"));
                int triangles = piece.triangles.Length / 3;
                pilot.Note((triangles >= 800 && triangles <= 3500 ? "OK    " : "FALHA ") + $"{CosmeticWaists.names[i]}: {triangles} triângulos, {CosmeticMotion.Of(CosmeticSlot.Waist, i)} {CosmeticWaists.sways[i]} ({piece.name})");
                pieces[i] = piece;
            }
            library.waists = pieces;
            typeof(CosmeticLibrary).GetMethod("Survey", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(library, null);
        }

        static void Pose(Doll doll, int stance, float dt)
        {
            CharacterModel model = doll.model;
            bool runs = stance == 1 || stance == 5;
            model.prone = stance == 3;
            model.groundNormal = Vector3.up;
            model.Animate(runs ? model.transform.forward * 6.5f : Vector3.zero, true, stance == 2, runs, false, 0f, dt);
        }

        static Doll Create(UiRoot ui, Transform frame, Vector3 center, int i, string chests, bool full, int body, int back)
        {
            var doll = new Doll { stand = new GameObject("Boneco de teste") };
            doll.stand.transform.SetPositionAndRotation(center + frame.right * ((i % perRow - 2) * gap) + frame.forward * (i / perRow * -5f + 2.5f), Quaternion.LookRotation(frame.forward));
            GameObject shape = UnityEngine.Object.Instantiate(ui.previewPrefab, doll.stand.transform);
            shape.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
            doll.model = shape.GetComponentInChildren<CharacterModel>(true);
            CharacterProfile profile = CharacterProfile.Default();
            profile[Trait.Hair] = (byte)(1 + i % 5);
            profile[Trait.Body] = (byte)(body < 0 ? i % CharacterTraits.CountOf(Trait.Body) : body);
            profile[Trait.CosmeticWaist] = (byte)(firstVariant + i);
            if (full) profile[Trait.CosmeticBack] = (byte)(back > 0 ? back : 1 + i);
            doll.model.ApplyProfile(profile);
            doll.model.SetClothing(EquipSlot.Shirt, Game.items.Find(i % 2 == 0 ? "camiseta" : "jaqueta"));
            doll.model.SetClothing(EquipSlot.Pants, Game.items.Find("calca_cargo"));
            if (i % 3 == 2) doll.model.SetClothing(EquipSlot.Vest, Game.items.Find("colete_tatico"));
            if (full && chests.Length > 0) AutoPilot76COSTAS.Attach(doll.model, doll.model.torso, new Vector3(0f, 0.88f, 0f), AutoPilot76COSTAS.ReadMesh(Path.Combine(chests, "peito_" + (1 + i).ToString("00") + ".bytes")));
            return doll;
        }

        static IEnumerator Photos(AutoPilot pilot, PlayerAgent player)
        {
            string chests = AutoPilot76COSTAS.Argument("-peitoPasta");
            bool full = Array.IndexOf(Environment.GetCommandLineArgs(), "-cinturaJunto") >= 0;
            int body = int.TryParse(AutoPilot76COSTAS.Argument("-cinturaCorpo"), out int chosen) ? chosen : 0;
            int back = int.TryParse(AutoPilot76COSTAS.Argument("-cinturaCostas"), out int behind) ? behind : 0;
            UiRoot ui = UnityEngine.Object.FindAnyObjectByType<UiRoot>();
            Transform frame = player.transform;
            Vector3 center = frame.position + Vector3.up * 45f;
            Load(pilot, AutoPilot76COSTAS.Argument("-cinturaPasta"));
            var dolls = new List<Doll>();
            for (int i = 0; i < CosmeticWaists.names.Length - firstVariant; i++) dolls.Add(Create(ui, frame, center, i, chests, full, body, back));
            AutoPilot76COSTAS.Floor(center, frame, dolls[0].model.heldMaterial);
            yield return new WaitForSeconds(3f);
            for (int stance = 0; stance < stances.Length; stance++)
            {
                foreach (Doll doll in dolls) if (stance >= 4) doll.model.SetHeldItem(stance == 4 ? Game.items.Find("fuzil_ak") : null);
                for (float time = 0f; time < (stance == 5 ? 1.27f : 1.5f); time += Time.deltaTime)
                {
                    foreach (Doll doll in dolls) Pose(doll, stance, Time.deltaTime);
                    yield return null;
                }
                for (int row = 0; row < 2; row++)
                {
                    for (int k = 0; k < dolls.Count; k++) dolls[k].stand.SetActive(k / perRow == row);
                    Vector3 middle = center + frame.forward * (row * -5f + 2.5f) + Vector3.up * (stance == 3 ? 0.35f : stance == 2 ? 0.7f : 0.95f);
                    Vector3 side = stance == 1 || stance == 5 ? frame.right * 2f : stance == 3 ? frame.right * 2f + Vector3.up * 1.2f : frame.right * 0.9f;
                    pilot.DroneShot(stances[stance] + "_" + row, middle - frame.forward * 5.6f + side + Vector3.up * 0.9f, middle, 42f, 400f);
                    pilot.DroneShot(stances[stance] + "_frente_" + row, middle + frame.forward * 5.6f + side + Vector3.up * 0.4f, middle, 42f, 400f);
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
