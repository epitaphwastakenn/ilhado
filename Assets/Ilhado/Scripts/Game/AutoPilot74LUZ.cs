using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot6LUZ
    {
        struct Glimpse
        {
            public string name;
            public Vector3 from;
            public Vector3 look;
        }

        struct Inside
        {
            public string name;
            public string id;
            public Vector3 place;
            public float yaw;
        }

        static readonly Inside[] insides =
        {
            new Inside { name = "tocha", id = "tocha_parede", place = new Vector3(-1.1f, 1.6f, 2.84f), yaw = 180f },
            new Inside { name = "tochacanto", id = "tocha_parede", place = new Vector3(-2.84f, 1.9f, 2.45f), yaw = 90f },
            new Inside { name = "tochadiagonal", id = "tocha_parede", place = new Vector3(1.387f, 1.7f, 1.387f), yaw = 225f },
            new Inside { name = "teto", id = "lampiao_teto", place = new Vector3(1.3f, 3f, -1.3f) },
            new Inside { name = "chao", id = "tocha_chao", place = new Vector3(2.4f, 0f, -2.4f) },
            new Inside { name = "mesa", id = "lampiao_mesa", place = new Vector3(-2.5f, 0f, 0.3f) },
            new Inside { name = "braseiro", id = "braseiro", place = new Vector3(-0.8f, 0f, 0.6f) },
            new Inside { name = "fogueira", id = "fogueira", place = new Vector3(0.3f, 0f, -0.9f) }
        };

        static readonly Inside[] extras =
        {
            new Inside { name = "abajur", id = "abajur", place = new Vector3(-2.55f, 0f, 1.6f) },
            new Inside { name = "luminaria", id = "luminaria_pe", place = new Vector3(2.45f, 0f, -0.5f) },
            new Inside { name = "lustre", id = "lustre", place = new Vector3(-1.5f, 3f, 1.4f) },
            new Inside { name = "poste", id = "poste_madeira", place = new Vector3(-1f, 0f, -1.2f) }
        };

        static bool Flag(string flag) => Array.IndexOf(Environment.GetCommandLineArgs(), flag) >= 0;

        static void RegisterSealed()
        {
            Mode("luzFresta", Sealed);
        }

        static string Argument(string flag, string fallback)
        {
            string[] args = Environment.GetCommandLineArgs();
            int at = Array.IndexOf(args, flag);
            return at >= 0 && at + 1 < args.Length ? args[at + 1] : fallback;
        }

        static List<StructurePiece> SealedHouse(Vector3 site, string tier, int level, bool ramps)
        {
            var list = new List<StructurePiece>();
            StructurePiece Put(string id, float x, float y, float z, float yaw)
            {
                StructurePiece piece = Raise(id + "_" + tier, site + new Vector3(x, y, z), yaw);
                if (level > 0) piece.ServerSetLevel(level);
                list.Add(piece);
                return piece;
            }
            Put("fundacao", -half, 0f, -half, 0f);
            Put("fundacao", half, 0f, -half, 0f);
            Put("fundacao", -half, 0f, half, 0f);
            Put("fundacao_diagonal", half, 0f, half, 0f);
            Put("batente", -half, 0f, -half * 2f, 0f);
            Put("porta", -half, 0f, -half * 2f, 0f);
            Put("parede", half, 0f, -half * 2f, 0f);
            Put("parede", half * 2f, 0f, -half, 90f);
            Put("parede_diagonal", half, 0f, half, 45f);
            Put("parede", -half, 0f, half * 2f, 0f);
            Put("parede", -half * 2f, 0f, half, 90f);
            Put("meia_parede", -half * 2f, 0f, -half, 90f);
            Put("meia_parede", -half * 2f, storey * 0.5f, -half, 90f);
            Put(ramps ? "rampa" : "piso", -half, storey, -half, ramps ? 90f : 0f);
            Put(ramps ? "rampa" : "piso", half, storey, -half, ramps ? 270f : 0f);
            Put("piso", -half, storey, half, 0f);
            Put("piso_diagonal", half, storey, half, 0f);
            if (!Flag("-frestaAndar")) return list;
            foreach (float x in new[] { -half, half }) Put("parede", x, storey, -half * 2f, 0f);
            Put("parede", half * 2f, storey, -half, 90f);
            Put("parede_diagonal", half, storey, half, 45f);
            Put("parede", -half, storey, half * 2f, 0f);
            foreach (float z in new[] { -half, half }) Put("parede", -half * 2f, storey, z, 90f);
            foreach (float x in new[] { -half, half }) Put("piso", x, storey * 2f, -half, 0f);
            Put("piso", -half, storey * 2f, half, 0f);
            Put("piso_diagonal", half, storey * 2f, half, 0f);
            return list;
        }

        static List<Glimpse> Glimpses(Vector3 site)
        {
            var list = new List<Glimpse>();
            for (int turn = 0; turn < 8; turn++)
            {
                Vector3 way = Quaternion.Euler(0f, turn * 45f, 0f) * Vector3.forward;
                float edge = turn % 2 == 0 ? 3f : turn == 1 ? 2.1f : 4.2f;
                list.Add(new Glimpse { name = "perto" + turn * 45, from = site + way * (edge + 2.6f) + Vector3.up * 1.7f, look = site + way * edge + Vector3.up * 1.4f });
                if (turn % 2 == 1) list.Add(new Glimpse { name = "alto" + turn * 45, from = site + way * (edge + 3f) + Vector3.up * 5.6f, look = site + way * edge * 0.7f + Vector3.up * 2.4f });
                if (turn % 2 == 1) list.Add(new Glimpse { name = "longe" + turn * 45, from = site + way * 13f + Vector3.up * 2.4f, look = site + Vector3.up * 1.2f });
            }
            return list;
        }

        static int Escaped(byte[] lit, byte[] dark, out float peak)
        {
            int count = 0;
            peak = 0f;
            for (int at = 0; at < lit.Length; at += 3)
            {
                float gain = (lit[at] - dark[at]) * 0.3f + (lit[at + 1] - dark[at + 1]) * 0.59f + (lit[at + 2] - dark[at + 2]) * 0.11f;
                if (gain <= 3f) continue;
                count++;
                peak = Mathf.Max(peak, gain);
            }
            return count;
        }

        static void SaveGain(string name, byte[] lit, byte[] dark)
        {
            var gain = new byte[lit.Length];
            for (int i = 0; i < lit.Length; i++) gain[i] = (byte)Mathf.Clamp((lit[i] - dark[i]) * 6, 0, 255);
            var picture = new Texture2D(width, height, TextureFormat.RGB24, false);
            picture.LoadRawTextureData(gain);
            picture.Apply();
            File.WriteAllBytes(Path.Combine(pilot.shotFolder, name + "_ganho.png"), picture.EncodeToPNG());
            UnityEngine.Object.Destroy(picture);
        }

        static void Seek(string label, Light[] lights, List<Glimpse> views, bool keep)
        {
            int total = 0;
            int most = -1;
            float peak = 0f;
            var worst = new Glimpse();
            var text = new System.Text.StringBuilder();
            foreach (Glimpse view in views)
            {
                byte[] lit = Take(null, view.from, view.look, 62f);
                foreach (Light light in lights) light.enabled = false;
                byte[] dark = Take(null, view.from, view.look, 62f);
                foreach (Light light in lights) light.enabled = true;
                int count = Escaped(lit, dark, out float high);
                total += count;
                peak = Mathf.Max(peak, high);
                if (count > 0) text.Append(' ').Append(view.name).Append('=').Append(count);
                if (count <= most) continue;
                most = count;
                worst = view;
            }
            Check(total <= 12, $"{label}: {total} pixels acesos por fora, pico {peak:0}{text}");
            if (!keep && total <= 12) return;
            byte[] on = Take(label, worst.from, worst.look, 62f);
            foreach (Light light in lights) light.enabled = false;
            byte[] off = Take(null, worst.from, worst.look, 62f);
            foreach (Light light in lights) light.enabled = true;
            SaveGain(label, on, off);
        }

        static void Rooms(string label, Vector3 site, List<Light> all)
        {
            foreach (int pick in new[] { -1, 0, 3, 7 })
            {
                if (pick >= all.Count) continue;
                for (int i = 0; i < all.Count; i++) all[i].enabled = pick < 0 || i == pick;
                Take($"{label}_dentro{pick}_a", site + new Vector3(-2.4f, 1.7f, 2.3f), site + new Vector3(1.6f, 1.3f, -2f), 74f);
                Take($"{label}_dentro{pick}_b", site + new Vector3(2.4f, 1.7f, -2.3f), site + new Vector3(-1.8f, 1.6f, 1.6f), 74f);
            }
            foreach (Light light in all) light.enabled = true;
        }

        static IEnumerator Hall(Vector3 site, List<Glimpse> views)
        {
            foreach (string tier in new[] { "metal", "madeira", "pedra" })
            {
                List<StructurePiece> house = Box(site, 4, 2, tier, true);
                yield return new WaitForSeconds(0.5f);
                StructurePiece hearth = Raise("braseiro", site + new Vector3(-5f, 0f, 0f), 0f);
                yield return new WaitForSeconds(0.8f);
                hearth.lamp.enabled = false;
                Physics.SyncTransforms();
                yield return new WaitForEndOfFrame();
                Seek("salao_" + tier, new[] { hearth.GetComponentInChildren<Light>() }, views, true);
                hearth.NetworkObject.Despawn(true);
                foreach (StructurePiece piece in house) if (piece != null) piece.NetworkObject.Despawn(true);
                yield return new WaitForSeconds(0.4f);
            }
        }

        static IEnumerator Sealed()
        {
            AutoPilot5ST.FreezeEnemies();
            Vector3 site = AutoPilot4G.TestSite();
            site.y = Level(site, 7f) + 0.14f;
            yield return Night(true);
            player.motor.Teleport(Ground(site + new Vector3(0f, 0f, -16f)) + Vector3.up * 0.1f, 0f);
            yield return new WaitForSeconds(0.8f);
            if (Array.IndexOf(Environment.GetCommandLineArgs(), "-frestaSalao") >= 0)
            {
                var wide = new List<Glimpse>();
                foreach (float x in new[] { -4f, 0f, 4f }) foreach (float z in new[] { -7f, 7f }) wide.Add(new Glimpse { name = $"alto{x}_{z}", from = site + new Vector3(x, 5.6f, z), look = site + new Vector3(x, 2.6f, z * 0.2f) });
                wide.Add(new Glimpse { name = "ponta", from = site + new Vector3(10f, 5f, 0f), look = site + new Vector3(4f, 2.6f, 0f) });
                yield return Hall(site, wide);
            }
            string[] tiers = Argument("-frestaPecas", "metal,metal2,metal3,madeira,pedra").Split(',');
            string[] budgets = Argument("-frestaSombras", "3,0").Split(',');
            string only = Argument("-frestaLuz", string.Empty);
            bool ramps = Array.IndexOf(Environment.GetCommandLineArgs(), "-frestaRampa") >= 0;
            Vector3 upstairs = Flag("-frestaAndar") ? Vector3.up * storey : Vector3.zero;
            List<Glimpse> views = Glimpses(site + upstairs);
            if (upstairs.y > 0f) views.AddRange(Glimpses(site));
            if (upstairs.y > 0f) views.Add(new Glimpse { name = "embaixo", from = site + new Vector3(-2.4f, 1.7f, 2.3f), look = site + new Vector3(1.6f, 1.3f, -2f) });
            foreach (string name in tiers)
            {
                int level = name.EndsWith("3") ? 2 : name.EndsWith("2") ? 1 : 0;
                List<StructurePiece> house = SealedHouse(site, name.TrimEnd('2', '3'), level, ramps);
                yield return new WaitForSeconds(0.6f);
                var all = new List<Light>();
                var lamps = new List<StructurePiece>();
                foreach (Inside inside in Flag("-frestaExtra") ? extras : insides)
                {
                    if (only.Length > 0 && Array.IndexOf(only.Split(','), inside.name) < 0) continue;
                    StructurePiece piece = Raise(inside.id, site + upstairs + inside.place, inside.yaw);
                    lamps.Add(piece);
                    all.Add(piece.GetComponentInChildren<Light>());
                }
                yield return new WaitForSeconds(0.7f);
                foreach (StructurePiece piece in lamps)
                {
                    if (piece.lamp != null) piece.lamp.enabled = false;
                    if (piece.TryGetComponent(out Campfire fire)) fire.enabled = false;
                }
                Physics.SyncTransforms();
                foreach (string budgetName in budgets)
                {
                    GraphicsOptions.lamps.Set(int.Parse(budgetName));
                    yield return new WaitForSeconds(0.2f);
                    foreach (Light light in all) light.enabled = false;
                    for (int i = 0; i < all.Count; i++)
                    {
                        all[i].enabled = true;
                        yield return new WaitForEndOfFrame();
                        Seek($"{name}_s{budgetName}_{lamps[i].pieceId}{i}", new[] { all[i] }, views, false);
                        all[i].enabled = false;
                    }
                    foreach (Light light in all) light.enabled = true;
                    yield return new WaitForEndOfFrame();
                    Seek($"{name}_s{budgetName}_todas", all.ToArray(), views, true);
                    Rooms($"{name}_s{budgetName}", site + upstairs, all);
                }
                foreach (StructurePiece piece in lamps) if (piece != null) piece.NetworkObject.Despawn(true);
                foreach (StructurePiece piece in house) if (piece != null) piece.NetworkObject.Despawn(true);
                yield return new WaitForSeconds(0.4f);
            }
        }
    }
}
