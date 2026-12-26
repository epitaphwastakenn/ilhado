using System;
using System.Collections;
using System.IO;
using System.Reflection;
using UnityEngine;

namespace Ilhado
{
    public static class AutoPilot77COSTAS2
    {
        const int first = 11;
        const int count = 10;
        const float gap = 1.45f;

        public static void Register() => AutoPilot.RegisterMode("costas77", (pilot, player, t) => { if (t > 1.5f && pilot.Once("costas77")) pilot.StartCoroutine(Run(pilot, player)); });

        static void Check(AutoPilot pilot, bool ok, string text) => pilot.Note((ok ? "OK    " : "FALHA ") + text);

        static bool Stock(string folder)
        {
            CosmeticLibrary library = CosmeticLibrary.instance;
            if (library == null) return false;
            if (library.backs.Length < first + count) Array.Resize(ref library.backs, first + count);
            for (int i = first; i < first + count; i++) if (library.backs[i] == null) library.backs[i] = AutoPilot76COSTAS.ReadMesh(Path.Combine(folder, "costas_" + i.ToString("00") + ".bytes"));
            typeof(CosmeticLibrary).GetMethod("Survey", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(library, null);
            return CosmeticLibrary.Has(CosmeticSlot.Back, first) && CosmeticLibrary.Has(CosmeticSlot.Back, first + count - 1);
        }

        static CharacterProfile Look(int back, int body, int hair, int hat, int waist)
        {
            CharacterProfile look = CharacterProfile.Default();
            look[Trait.Body] = (byte)body;
            look[Trait.Hair] = (byte)hair;
            look[Trait.CosmeticHat] = (byte)hat;
            look[Trait.CosmeticBack] = (byte)back;
            look[Trait.CosmeticWaist] = (byte)waist;
            return look;
        }

        static IEnumerator Lineup(AutoPilot pilot, PlayerAgent player, string name, float speed, bool prone, bool crouch, Func<int, CharacterProfile> look, string[] clothes)
        {
            Vector3 middle = player.transform.position + Vector3.up * 40f;
            var stands = new Transform[count];
            var dolls = new CharacterModel[count];
            for (int i = 0; i < count; i++)
            {
                stands[i] = new GameObject("Boneco" + i).transform;
                stands[i].position = middle + new Vector3((i % 5 - 2f) * gap, i < 5 ? 0f : 20f, 0f);
                dolls[i] = UnityEngine.Object.Instantiate(Game.ui.previewPrefab, stands[i]).GetComponentInChildren<CharacterModel>(true);
                dolls[i].closeUp = true;
                dolls[i].autoAnimate = false;
                dolls[i].rushLook = true;
                dolls[i].prone = prone;
                dolls[i].groundNormal = Vector3.up;
                dolls[i].ApplyProfile(look(i));
                CharacterStage.Dress(dolls[i], clothes);
            }
            float least = Time.time + 1.8f;
            for (float until = Time.time + 8f; Time.time < until && (Time.time < least || Array.Exists(dolls, doll => !doll.lookReady || doll.lookBusy));)
            {
                for (int i = 0; i < count; i++) dolls[i].Animate(Vector3.forward * speed, true, crouch, speed > 5f, false, 0f, Time.deltaTime);
                yield return null;
            }
            bool all = true;
            for (int i = 0; i < count; i++) all &= dolls[i].CosmeticBody(CosmeticSlot.Back) != null && dolls[i].CosmeticBody(CosmeticSlot.Back).enabled;
            Check(pilot, all, name + ": as dez peças aparecem");
            for (int row = 0; row < 2; row++)
            {
                Vector3 center = middle + Vector3.up * (row * 20f + (prone ? 0.3f : 1f));
                float up = prone ? 2.2f : 0.5f;
                pilot.DroneShot(name + "_costas" + row, center + new Vector3(1.5f, up, -5.6f), center, 42f, 400f);
                pilot.DroneShot(name + "_lado" + row, center + new Vector3(5f, up, prone ? 2.5f : -3.2f), center, 46f, 400f);
            }
            for (int i = 0; i < count; i++) UnityEngine.Object.Destroy(stands[i].gameObject);
            yield return null;
        }

        static IEnumerator Drive(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            Vector3 spot = player.transform.position + player.transform.forward * 5f;
            spot.y = Mathf.Max(Game.terrain.GetHeight(spot.x, spot.z), 0f) + 0.3f;
            Vehicle vehicle = VehicleSystem.instance.Spawn("jipe", spot, Quaternion.identity, Swatch.ClothRed);
            vehicle.ServerSetup(vehicle.maxHealth, vehicle.tankLiters);
            yield return new WaitForSeconds(1.5f);
            player.seat.ServerEnter(vehicle, 0);
            yield return new WaitForSeconds(1.2f);
            Check(pilot, player.seat.isSeated, "sentado no jipe");
            player.model.SetFirstPersonMode(false);
            player.model.SetHeadless(false);
            foreach (int back in new[] { 11, 12, 15, 17, 18, 20 })
            {
                player.model.ApplyProfile(Look(back, 0, 1, 0, 0));
                yield return new WaitForSeconds(0.7f);
                Transform body = vehicle.transform;
                pilot.DroneShot("jipe_" + back, body.TransformPoint(new Vector3(-3f, 2.3f, -1.8f)), body.TransformPoint(new Vector3(0f, 1.1f, 0f)), 45f, 400f);
            }
            player.seat.ServerLeaveTo(spot + Vector3.right * 4f, 0f);
            yield return new WaitForSeconds(0.6f);
        }

        static IEnumerator Run(AutoPilot pilot, PlayerAgent player)
        {
            string[] args = Environment.GetCommandLineArgs();
            int index = Array.IndexOf(args, "-costasPasta");
            if (index >= 0) Check(pilot, Stock(args[index + 1]), "peças 11 a 20 na biblioteca");
            string[] coat = { "jaqueta", "calca_cargo", "colete_tatico" };
            string[] light = { "camiseta", "calca_jeans" };
            yield return Lineup(pilot, player, "corpos", 0f, false, false, i => Look(first + i, 1 + i % 6, 1 + i % 5, 0, 0), light);
            yield return Lineup(pilot, player, "deitados", 0f, true, false, i => Look(first + i, 0, 1 + i % 5, 0, 0), coat);
            yield return Lineup(pilot, player, "correndo", 6f, false, false, i => Look(first + i, 0, 3, 9, 1 + i), coat);
            player.cameraRig.SetThirdPerson(true);
            yield return new WaitForSeconds(0.8f);
            for (int i = 0; i < count; i++)
            {
                player.model.ApplyProfile(Look(first + i, 0, 1, 0, 0));
                yield return new WaitForSeconds(0.5f);
                pilot.Shot("terceira_" + (first + i));
                yield return null;
            }
            yield return Drive(pilot, player);
            pilot.Note("OK    fotos prontas");
            pilot.Leave();
        }
    }
}
