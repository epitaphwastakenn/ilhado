using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot5W
    {
        static readonly string[] abismoBlades = { "montante_geodo", "lamina_juramento", "sabre_sineiro", "foice_lume" };
        static readonly FieldInfo emberField = typeof(WeaponController).GetField("embers", hidden);

        internal static void RegisterAbismo()
        {
            AutoPilot.RegisterMode("l8Fotos", (pilot, player, t) => Drive(pilot, player, t, AbismoPictures));
            AutoPilot.RegisterMode("l8Efeitos", (pilot, player, t) => Drive(pilot, player, t, AbismoEffects));
            AutoPilot.RegisterMode("l8Teste", (pilot, player, t) => Drive(pilot, player, t, AbismoRules));
            AutoPilot.RegisterMode("l8Retrato", (pilot, player, t) => Drive(pilot, player, t, AbismoPortraits));
            AutoPilot.RegisterMode("l8Rede", (pilot, player, t) => Drive(pilot, player, t, AbismoNet));
            AutoPilot.ShareMode("l8Rede");
            RegisterHands();
        }

        static IEnumerator Rest(float seconds)
        {
            float done = 0f;
            while (done < seconds)
            {
                yield return null;
                done += Mathf.Min(Time.deltaTime, 0.034f);
            }
        }

        static void PlainFloor(Swatch color)
        {
            GameObject floor = GameObject.Find("PistaDeTeste");
            if (floor == null) return;
            Mesh mesh = floor.GetComponent<MeshFilter>().mesh;
            var spots = new Vector2[mesh.vertexCount];
            for (int i = 0; i < spots.Length; i++) spots[i] = Palette.Uv(color);
            mesh.uv = spots;
        }

        static void FillEmbers(PlayerAgent player, int amount)
        {
            var value = (NetworkVariable<byte>)emberField.GetValue(player.weapon);
            value.Value = (byte)amount;
        }

        static IEnumerator AbismoPictures(AutoPilot pilot, PlayerAgent player)
        {
            Vector3 feet = BuildRange(player, 60f);
            string hour = BladeFlag("-hora", "dn");
            string views = BladeFlag("-vista", "13");
            if (BladeFlag("-mao", "d") == "e") GameSettings.sessionLeftHanded = true;
            PlainFloor(Swatch.CavernRock);
            yield return new WaitForSeconds(0.6f);
            foreach (char moment in hour)
            {
                BladeClock(moment == 'n', 0.5f);
                yield return new WaitForSeconds(6f);
                foreach (string id in BladeFlag("-armas", string.Join(",", abismoBlades)).Split(','))
                {
                    foreach (char view in views)
                    {
                        bool third = view == '3';
                        player.cameraRig.SetThirdPerson(third);
                        player.motor.Teleport(feet + Vector3.up * 0.1f, 0f);
                        yield return Equip(player, id);
                        yield return Rest(1f);
                        string tag = $"{id}_{view}{moment}_";
                        if (third)
                        {
                            Portrait(player, tag + "a_frente", new Vector3(-1.5f, 0.2f, 2.3f), 50f);
                            Portrait(player, tag + "b_lado", new Vector3(2.7f, 0.1f, 0.5f), 50f);
                            Portrait(player, tag + "c_costas", new Vector3(0.8f, 0.5f, -2.6f), 50f);
                        }
                        else Picture(tag + "a_parado");
                        yield return null;
                        wantAim = true;
                        yield return Rest(0.45f);
                        if (third)
                        {
                            Portrait(player, tag + "d_guarda", new Vector3(-1.5f, 0.2f, 2.3f), 50f);
                            Portrait(player, tag + "e_guarda_lado", new Vector3(-2.7f, 0.1f, 0.5f), 50f);
                        }
                        else Picture(tag + "b_guarda");
                        yield return null;
                        wantAim = false;
                        yield return new WaitForSeconds(0.4f);
                        wantMove = Vector2.up;
                        float until = Time.time + 1.1f;
                        while (Time.time < until)
                        {
                            GameInput.simulatedSprint = true;
                            yield return null;
                        }
                        if (third) Portrait(player, tag + "f_correndo", new Vector3(-1.9f, 0.2f, 2.3f), 50f);
                        else Picture(tag + "c_correndo");
                        yield return null;
                        GameInput.simulatedSprint = false;
                        wantMove = Vector2.zero;
                        yield return new WaitForSeconds(0.4f);
                    }
                }
            }
        }

        static IEnumerator AbismoEffects(AutoPilot pilot, PlayerAgent player)
        {
            Vector3 feet = BuildRange(player, 60f);
            BladeClock(BladeFlag("-hora", "n") == "n", 0.5f);
            PlainFloor(Swatch.CavernRock);
            string views = BladeFlag("-vista", "13");
            string wanted = BladeFlag("-armas", string.Join(",", abismoBlades));
            var group = new List<Enemy>();
            yield return new WaitForSeconds(6f);
            foreach (char view in views)
            {
                bool third = view == '3';
                player.cameraRig.SetThirdPerson(third);
                if (wanted.Contains("montante_geodo"))
                {
                    yield return Equip(player, "montante_geodo");
                    for (int i = 0; i < 4; i++) group.Add(Dummy("mumia", feet + new Vector3(i % 2 * 0.9f - 0.4f, 0.1f, 3f + i * 2.1f), 60f));
                    yield return new WaitForSeconds(0.4f);
                    FillEmbers(player, 5);
                    yield return new WaitForSeconds(0.5f);
                    yield return Record(player, group, MeleeArt.heavyIndex, "geodo_fenda_" + view, third, new Vector3(6.5f, 2f, 5f), new Vector3(0f, -0.4f, 5f), 0.02f, 0.12f, 0.25f, 0.42f, 0.62f, 1f, 1.62f, 1.75f);
                    Sweep(group);
                    yield return Record(player, group, 2, "geodo_pedra_" + view, third, new Vector3(3.6f, 0.8f, 2f), new Vector3(0f, -0.4f, 1.4f), 0.04f, 0.14f, 0.4f);
                    player.motor.Teleport(feet + Vector3.up * 0.1f, 0f);
                }
                if (wanted.Contains("sabre_sineiro"))
                {
                    yield return Equip(player, "sabre_sineiro");
                    for (int i = -1; i <= 1; i++) group.Add(Dummy("mumia", feet + new Vector3(i * 1.6f, 0.1f, 2.4f), 60f));
                    yield return new WaitForSeconds(0.5f);
                    yield return Record(player, group, 0, "sino_nota_" + view, third, new Vector3(-3.2f, 0.6f, 3.4f), new Vector3(0f, -0.2f, 1f), 0.03f, 0.12f);
                    yield return Record(player, group, 2, "sino_anel_" + view, third, new Vector3(-5.4f, 2.4f, 5.4f), Vector3.zero, 0.03f, 0.1f, 0.2f, 0.34f, 0.5f);
                    yield return Record(player, group, MeleeArt.heavyIndex, "sino_dobre_" + view, third, new Vector3(-7f, 3.4f, 7f), Vector3.zero, 0.05f, 0.16f, 0.32f, 0.5f);
                    Sweep(group);
                }
                if (wanted.Contains("foice_lume"))
                {
                    yield return Equip(player, "foice_lume");
                    for (int i = 0; i < 6; i++) group.Add(Dummy("mumia", feet + Quaternion.Euler(0f, i * 60f + 20f, 0f) * new Vector3(0f, 0.1f, 3.9f), i == 0 ? 0.6f : 60f));
                    yield return new WaitForSeconds(0.5f);
                    yield return Record(player, group, 0, "foice_ceifa_" + view, third, new Vector3(-4f, 1.4f, 4f), Vector3.zero, -0.1f, -0.04f, 0.02f, 0.1f);
                    yield return Record(player, group, MeleeArt.heavyIndex, "foice_colheita_" + view, third, new Vector3(-5.5f, 3.6f, 5.5f), Vector3.zero, 0.02f, 0.15f, 0.3f, 0.45f, 0.62f, 0.9f);
                    Sweep(group);
                }
                if (!wanted.Contains("lamina_juramento")) continue;
                yield return Equip(player, "lamina_juramento");
                for (int i = -1; i <= 1; i++) group.Add(Dummy("mumia", feet + new Vector3(i * 1.7f, 0.1f, i == 0 ? 2f : 3f), 60f));
                yield return new WaitForSeconds(0.5f);
                yield return Record(player, group, 2, "juramento_escudada_" + view, third, new Vector3(-2.4f, 0.4f, 2.6f), new Vector3(0f, -0.1f, 0.4f), -0.12f, -0.05f, 0.01f, 0.08f);
                yield return new WaitForSeconds(0.6f);
                player.vitals.godMode = false;
                wantAim = true;
                float limit = Time.time + 1f;
                while (Time.time < limit && !player.weapon.act.guarding) yield return null;
                yield return null;
                yield return null;
                Time.timeScale = 0.1f;
                if (group[1] != null) group[1].Hurt(player, 20f, Vector3.back, DamageSource.Melee);
                yield return Capture(player, "juramento_clarao_" + view, third, new Vector3(4.6f, 1.2f, 3.4f), new Vector3(0f, 0f, 1.2f), Time.time, 0.03f, 0.1f, 0.2f, 0.34f);
                Time.timeScale = 1f;
                wantAim = false;
                player.vitals.godMode = true;
                Sweep(group);
                yield return new WaitForSeconds(0.3f);
            }
        }

        static IEnumerator Record(PlayerAgent player, List<Enemy> group, int index, string name, bool third, Vector3 eye, Vector3 focus, params float[] marks)
        {
            WeaponController weapon = player.weapon;
            MeleeAct act = weapon.act;
            act.Stop();
            Freeze(group);
            yield return new WaitForSeconds(0.25f);
            Freeze(group);
            act.charge = act.art.chargeTime;
            beginMove.Invoke(weapon, new object[] { index, Time.time, 0f });
            MeleeMove move = act.move;
            float strike = Time.time + (move.contact - act.progress) * act.length;
            Time.timeScale = 0.1f;
            yield return Capture(player, name, third, eye, focus, strike, marks);
            Time.timeScale = 1f;
            float until = Time.time + 1.2f;
            while (act.move != null && Time.time < until)
            {
                Freeze(group);
                yield return null;
            }
        }

        static IEnumerator Capture(PlayerAgent player, string name, bool third, Vector3 eye, Vector3 focus, float start, params float[] marks)
        {
            for (int i = 0; i < marks.Length; i++)
            {
                while (Time.time < start + marks[i])
                {
                    Time.timeScale = start + marks[i] - Time.time > 0.25f ? 0.5f : 0.1f;
                    yield return null;
                }
                Vector3 chest = player.transform.position + Vector3.up * 1.2f;
                if (third) pilot.DroneShot($"{name}_{i}", chest + player.transform.rotation * eye, chest + player.transform.rotation * focus, 58f, 400f);
                else Picture($"{name}_{i}");
                yield return null;
            }
        }
    }
}
