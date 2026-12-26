using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot5W
    {
        static readonly string[] allBlades = { "espada_curta", "espada_longa", "montante", "alabarda", "martelo_guerra", "lamina_azul", "lamina_verde", "lamina_vermelha", "presa_venenosa", "espada_do_heroi", "pe_de_cabra" };
        static readonly MethodInfo beginMove = typeof(WeaponController).GetMethod("BeginMove", BindingFlags.Instance | BindingFlags.NonPublic);

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void RegisterBlades()
        {
            AutoPilot.RegisterMode("m7Fotos", (pilot, player, t) => Drive(pilot, player, t, BladePictures));
            AutoPilot.RegisterMode("v74Espada", (pilot, player, t) => Drive(pilot, player, t, VenomPictures));
            AutoPilot.RegisterMode("m7Teste", (pilot, player, t) => Drive(pilot, player, t, BladeTest));
            AutoPilot.RegisterMode("m7Mundo", (pilot, player, t) => Drive(pilot, player, t, BladeWorld));
            AutoPilot.RegisterMode("m7Rede", (pilot, player, t) => Drive(pilot, player, t, BladeNet));
            AutoPilot.ShareMode("m7Rede");
            AutoPilot.RegisterMode("m7Revisao", (pilot, player, t) => Drive(pilot, player, t, BladeReview));
            AutoPilot.RegisterMode("m7Chefes", (pilot, player, t) => Drive(pilot, player, t, BladeBosses));
        }

        static string BladeFlag(string flag, string fallback)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int index = System.Array.IndexOf(args, flag);
            return index >= 0 && index + 1 < args.Length ? args[index + 1] : fallback;
        }

        static IEnumerable<int> MovesOf(MeleeArt art)
        {
            string wanted = BladeFlag("-golpes", string.Empty);
            if (wanted == "nenhum") yield break;
            if (wanted.Length > 0)
            {
                foreach (string part in wanted.Split(',')) yield return int.Parse(part);
                yield break;
            }
            for (int i = 0; i < art.combo.Length; i++) yield return i;
            yield return MeleeArt.heavyIndex;
            yield return MeleeArt.sprintIndex;
            yield return MeleeArt.airIndex;
        }

        static IEnumerator BladePictures(AutoPilot pilot, PlayerAgent player)
        {
            BuildRange(player, 40f);
            string view = BladeFlag("-vista", "13");
            if (BladeFlag("-hora", "d") == "n") BladeClock(true, 0.5f);
            if (BladeFlag("-mao", "d") == "e") GameSettings.sessionLeftHanded = true;
            yield return new WaitForSeconds(0.6f);
            foreach (string id in BladeFlag("-armas", string.Join(",", allBlades)).Split(','))
            {
                for (int pass = 0; pass < 2; pass++)
                {
                    bool third = pass == 1;
                    if (!view.Contains(third ? "3" : "1")) continue;
                    if (BladeFlag("-hora", "d") == "m") BladeClock(id.StartsWith("lamina") || id == "espada_do_heroi", 0.5f);
                    player.cameraRig.SetThirdPerson(third);
                    yield return Equip(player, id);
                    WeaponController weapon = player.weapon;
                    MeleeAct act = weapon.act;
                    if (act.art == null)
                    {
                        Expect(false, id + " sem estilo");
                        continue;
                    }
                    yield return new WaitForSeconds(0.5f);
                    Snap(player, id, third, "a_parado");
                    yield return null;
                    wantAim = true;
                    yield return new WaitForSeconds(0.35f);
                    Snap(player, id, third, "b_guarda");
                    yield return null;
                    wantAim = false;
                    yield return new WaitForSeconds(0.3f);
                    MeleeArt art = act.art;
                    foreach (int index in MovesOf(art))
                    {
                        MeleeMove move = art.Move(index);
                        if (act.art != art) yield return Equip(player, id);
                        if (act.art != art) continue;
                        act.Stop();
                        yield return new WaitForSeconds(0.3f);
                        act.charge = art.chargeTime;
                        beginMove.Invoke(weapon, new object[] { index, Time.time, 0f });
                        Time.timeScale = 0.1f;
                        float[] marks = { move.wind * 0.55f, move.wind, Mathf.Lerp(move.wind, move.contact, 0.6f), move.contact, Mathf.Lerp(move.contact, move.follow, 0.5f), move.follow, Mathf.Lerp(move.follow, 1f, 0.5f) };
                        int next = 0;
                        while (act.move == move && next < marks.Length)
                        {
                            if (act.progress >= marks[next]) Snap(player, id, third, $"g{index:00}_{next++}");
                            yield return null;
                        }
                        Time.timeScale = 1f;
                        Expect(next == marks.Length, $"{id} {move.title}: {next} fotos na {(third ? "terceira" : "primeira")} pessoa");
                    }
                }
            }
        }

        static void Snap(PlayerAgent player, string id, bool third, string label)
        {
            if (third && BladeFlag("-camera", "") == "costas") Picture($"{id}_3_{label}");
            else if (third) Portrait(player, $"{id}_3_{label}", new Vector3(-1.7f, 0.35f, 2.5f), 46f);
            else Picture($"{id}_1_{label}");
        }

        static Enemy Dummy(string id, Vector3 position, float health)
        {
            Enemy enemy = Game.enemies.ServerSpawn(id, position, health);
            if (enemy == null) return null;
            enemy.moveSpeed = 0f;
            enemy.Relocate(position);
            return enemy;
        }

        static void Freeze(List<Enemy> group)
        {
            foreach (Enemy enemy in group)
            {
                if (enemy == null || !enemy.isAlive) continue;
                enemy.HoldAttack(5f);
                enemy.Daze(1f);
            }
        }

        static void Sweep(List<Enemy> group)
        {
            foreach (Enemy enemy in group) if (enemy != null && enemy.IsSpawned) enemy.ServerVanish();
            group.Clear();
        }

        static float Health(List<Enemy> group)
        {
            float total = 0f;
            foreach (Enemy enemy in group) if (enemy != null) total += enemy.isAlive ? enemy.health.Value : 0f;
            return total;
        }

        static IEnumerator Click(PlayerAgent player, int times, List<Enemy> group)
        {
            MeleeAct act = player.weapon.act;
            for (int i = 0; i < times; i++)
            {
                int serial = act.serial;
                float limit = Time.time + 2f;
                while (act.serial == serial && Time.time < limit)
                {
                    GameInput.simulatedFireFrame = Time.frameCount;
                    Freeze(group);
                    yield return null;
                }
            }
            float end = Time.time + 1.6f;
            while (act.move != null && Time.time < end)
            {
                Freeze(group);
                yield return null;
            }
        }

        static IEnumerator BladeTest(AutoPilot pilot, PlayerAgent player)
        {
            Vector3 feet = BuildRange(player, 60f);
            WeaponController weapon = player.weapon;
            var group = new List<Enemy>();
            yield return new WaitForSeconds(0.8f);
            foreach (string id in BladeFlag("-armas", string.Join(",", allBlades)).Split(','))
            {
                yield return Equip(player, id);
                MeleeAct act = weapon.act;
                player.motor.Teleport(feet + Vector3.up * 0.1f, 0f);
                for (int i = -1; i <= 1; i++) group.Add(Dummy("mumia", feet + new Vector3(i * 1.1f, 0.1f, 1.9f), 40f));
                yield return new WaitForSeconds(0.3f);
                float before = Health(group);
                float started = Time.time;
                yield return Click(player, act.art.combo.Length, group);
                float combo = before - Health(group);
                float took = Time.time - started;
                int struck = 0;
                foreach (Enemy enemy in group) if (enemy != null && enemy.health.Value < before / 3f - 1f) struck++;
                Expect(struck >= (id == "alabarda" ? 2 : 3) && combo > weapon.heldWeapon.meleeDamage * act.art.combo.Length, $"{id}: combo de {act.art.combo.Length} acertou {struck} alvos, {combo:0} de dano em {took:0.00} s");
                Sweep(group);
                player.motor.Teleport(feet + Vector3.up * 0.1f, 0f);
                group.Add(Dummy("mumia", feet + new Vector3(0f, 0.1f, 2f), 40f));
                yield return new WaitForSeconds(0.4f);
                before = Health(group);
                wantFire = true;
                GameInput.simulatedFireFrame = Time.frameCount + 1;
                float limit = Time.time + 3f;
                while (Time.time < limit && !(act.charging && act.charge01 >= 1f))
                {
                    Freeze(group);
                    yield return null;
                }
                bool charged = act.charging && act.charge01 >= 1f;
                wantFire = false;
                yield return null;
                yield return null;
                bool heavy = act.index == MeleeArt.heavyIndex;
                yield return Click(player, 0, group);
                float cut = before - Health(group);
                Expect(charged && heavy && cut > weapon.heldWeapon.meleeDamage * act.art.heavy.damage * 0.8f, $"{id}: segurou, carregou e soltou {act.art.heavy.title}, {cut:0} de dano");
                Sweep(group);
                yield return Movement(player, feet, group, id);
                yield return Defence(player, feet, group, id);
            }
            yield return Extras(player, feet, group);
        }

        static IEnumerator Movement(PlayerAgent player, Vector3 feet, List<Enemy> group, string id)
        {
            MeleeAct act = player.weapon.act;
            player.motor.Teleport(feet + Vector3.up * 0.1f, 0f);
            player.vitals.ServerReviveFull();
            group.Add(Dummy("mumia", feet + new Vector3(0f, 0.1f, 9f), 40f));
            wantMove = Vector2.up;
            float until = Time.time + 2.4f;
            float before = 0f;
            bool ran = false;
            while (Time.time < until)
            {
                GameInput.simulatedSprint = true;
                Freeze(group);
                if (before <= 0f) before = Health(group);
                if (!ran && group[0] != null && player.motor.isSprinting && group[0].transform.position.z - player.transform.position.z < act.art.sprint.range + 0.6f) GameInput.simulatedFireFrame = Time.frameCount;
                if (act.index == MeleeArt.sprintIndex)
                {
                    ran = true;
                    wantMove = Vector2.zero;
                }
                yield return null;
            }
            GameInput.simulatedSprint = false;
            wantMove = Vector2.zero;
            Expect(ran && Health(group) < before - 1f, $"{id}: {act.art.sprint.title} correndo, {before - Health(group):0} de dano");
            Sweep(group);
            player.vitals.ServerReviveFull();
            player.motor.Teleport(feet + Vector3.up * 5f, 0f);
            group.Add(Dummy("mumia", feet + new Vector3(0f, 0.1f, 1.4f), 40f));
            yield return null;
            yield return null;
            before = Health(group);
            bool fell = false;
            until = Time.time + 2.5f;
            while (Time.time < until && !(fell && act.move == null))
            {
                if (!fell) GameInput.simulatedFireFrame = Time.frameCount;
                fell |= act.index == MeleeArt.airIndex;
                Freeze(group);
                yield return null;
            }
            Expect(fell && player.motor.isGrounded && Health(group) < before - 1f, $"{id}: {act.art.air.title} do alto, {before - Health(group):0} de dano");
            Sweep(group);
        }

        static IEnumerator Defence(PlayerAgent player, Vector3 feet, List<Enemy> group, string id)
        {
            MeleeAct act = player.weapon.act;
            player.motor.Teleport(feet + Vector3.up * 0.1f, 0f);
            player.vitals.godMode = false;
            player.vitals.ServerReviveFull();
            yield return new WaitForSeconds(5.3f);
            Enemy foe = Dummy("mumia", feet + new Vector3(0f, 0.1f, 2f), 40f);
            group.Add(foe);
            yield return new WaitForSeconds(0.3f);
            float full = player.vitals.health.Value;
            wantAim = true;
            float raised = Time.time + 2f;
            while (Time.time < raised && !act.guarding) yield return null;
            raised = Time.time;
            foe.HoldAttack(9f);
            yield return null;
            float late = Time.time - raised;
            foe.Hurt(player, 20f, Vector3.back, DamageSource.Melee);
            yield return null;
            bool parried = Mathf.Approximately(player.vitals.health.Value, full) && foe.isStaggered;
            yield return new WaitForSeconds(0.7f);
            float before = player.vitals.health.Value;
            foe.Hurt(player, 20f, Vector3.back, DamageSource.Melee);
            yield return null;
            float blocked = before - player.vitals.health.Value;
            before = player.vitals.health.Value;
            float mirrored = foe.health.Value;
            if (act.art.deflects)
            {
                foe.Hurt(player, 20f, Vector3.back, DamageSource.Bullet);
                yield return new WaitForSeconds(0.3f);
                Expect(Mathf.Approximately(before, player.vitals.health.Value) && foe.health.Value < mirrored - 1f, $"{id}: bala devolvida, {mirrored - foe.health.Value:0} de dano em quem atirou");
            }
            before = player.vitals.health.Value;
            foe.FaceNow(Vector3.forward);
            player.motor.Teleport(feet + Vector3.up * 0.1f, 180f);
            yield return new WaitForSeconds(0.25f);
            foe.Hurt(player, 20f, Vector3.forward, DamageSource.Melee);
            yield return null;
            float back = before - player.vitals.health.Value;
            wantAim = false;
            Expect(parried && Mathf.Abs(blocked - 20f * (1f - act.art.block)) < 0.6f && Mathf.Abs(back - 20f) < 0.6f, $"{id}: aparou={parried} {late * 1000f:0} ms depois de levantar (janela de {act.art.parry * 1000f:0}), guarda deixou passar {blocked:0.0} de 20, pelas costas {back:0.0}");
            player.vitals.godMode = true;
            player.vitals.ServerReviveFull();
            Sweep(group);
            yield return new WaitForSeconds(0.2f);
        }

        static IEnumerator Extras(PlayerAgent player, Vector3 feet, List<Enemy> group)
        {
            WeaponController weapon = player.weapon;
            player.motor.Teleport(feet + Vector3.up * 0.1f, 0f);
            yield return Equip(player, "presa_venenosa");
            Enemy foe = Dummy("mumia", feet + new Vector3(0f, 0.1f, 1.9f), 40f);
            Enemy near = Dummy("mumia", feet + new Vector3(2.4f, 0.1f, 3f), 40f);
            group.Add(foe);
            group.Add(near);
            yield return new WaitForSeconds(0.3f);
            yield return Click(player, 2, group);
            int stacks = MeleeVenom.StacksOn(foe);
            float before = near.health.Value;
            yield return Click(player, 2, group);
            yield return new WaitForSeconds(1.2f);
            Expect(stacks >= 2 && near.health.Value < before, $"veneno: {stacks} cargas depois de 2 cortes, estouro contaminou o vizinho ({before - near.health.Value:0} de dano)");
            Sweep(group);
            yield return Equip(player, "espada_do_heroi");
            player.motor.Teleport(feet + Vector3.up * 0.1f, 0f);
            player.vitals.ServerReviveFull();
            foe = Dummy("mumia", feet + new Vector3(0f, 0.1f, 12f), 40f);
            group.Add(foe);
            yield return new WaitForSeconds(0.3f);
            before = foe.health.Value;
            yield return Click(player, 1, group);
            yield return new WaitForSeconds(0.8f);
            float beam = before - foe.health.Value;
            player.vitals.godMode = false;
            player.vitals.ApplyDamage(new DamageInfo(40f, feet, Vector3.zero, DamageSource.Debug));
            player.vitals.godMode = true;
            before = foe.health.Value;
            yield return Click(player, 1, group);
            yield return new WaitForSeconds(0.8f);
            Expect(beam > 20f && before - foe.health.Value < 0.5f, $"meia-lua a 12 m: {beam:0} de dano com vida cheia, {before - foe.health.Value:0} ferido");
            Sweep(group);
            yield return Equip(player, "espada_longa", "mod_vampiro", "mod_bala_fogo", "mod_bala_eletrica");
            player.motor.Teleport(feet + Vector3.up * 0.1f, 0f);
            foe = Dummy("mumia", feet + new Vector3(0f, 0.1f, 1.9f), 40f);
            near = Dummy("mumia", feet + new Vector3(0f, 0.1f, 6.5f), 40f);
            group.Add(foe);
            group.Add(near);
            yield return new WaitForSeconds(0.3f);
            float life = player.vitals.health.Value;
            before = near.health.Value;
            yield return Click(player, 1, group);
            yield return new WaitForSeconds(0.6f);
            Expect(player.vitals.health.Value >= life + 1.5f && near.health.Value < before - 1f, $"melhorias nos golpes: curou {player.vitals.health.Value - life:0.0}, choque saltou {before - near.health.Value:0} para o vizinho");
            Sweep(group);
            yield return Equip(player, "espada_curta", "mod_espinhos", "mod_gatilho_leve", "mod_bala_gosma");
            player.motor.Teleport(feet + Vector3.up * 0.1f, 0f);
            foe = Dummy("mumia", feet + new Vector3(0f, 0.1f, 1.9f), 40f);
            group.Add(foe);
            yield return new WaitForSeconds(0.3f);
            before = foe.health.Value;
            player.vitals.godMode = false;
            wantAim = true;
            yield return null;
            yield return null;
            yield return null;
            foe.Hurt(player, 20f, Vector3.back, DamageSource.Melee);
            yield return null;
            wantAim = false;
            player.vitals.godMode = true;
            float thorn = before - foe.health.Value;
            yield return Click(player, 1, group);
            Expect(thorn > 4f && thorn < 8f && weapon.act.speed > 1.1f && foe.speedScale < 0.9f, $"espinhos devolveram {thorn:0.0} de um golpe aparado, cadência deixou o golpe {weapon.act.speed:0.00}x, gosma deixou o alvo a {foe.speedScale * 100f:0}%");
            Sweep(group);
            yield return Equip(player, "faca", "mod_vampiro");
            player.motor.Teleport(feet + Vector3.up * 0.1f, 0f);
            foe = Dummy("mumia", feet + new Vector3(0f, 0.1f, 1.6f), 40f);
            group.Add(foe);
            yield return new WaitForSeconds(0.3f);
            before = foe.health.Value;
            int cuts = 0;
            weapon.actionPlayed += action => cuts += action == AvatarAction.Swing ? 1 : 0;
            float stop = Time.time + 1.2f;
            while (Time.time < stop)
            {
                GameInput.simulatedFireFrame = Time.frameCount;
                Freeze(group);
                yield return null;
            }
            yield return new WaitForSeconds(0.5f);
            Expect(cuts >= 2 && foe.health.Value < before - 20f, $"faca antiga continua igual: {cuts} golpes, {before - foe.health.Value:0} de dano");
            Sweep(group);
        }

        static IEnumerator BladeWorld(AutoPilot pilot, PlayerAgent player)
        {
            player.vitals.godMode = true;
            yield return new WaitForSeconds(1f);
            var group = new List<Enemy>();
            foreach (string id in BladeFlag("-armas", string.Join(",", allBlades)).Split(','))
            {
                yield return Equip(player, id);
                for (int pass = 0; pass < 2; pass++)
                {
                    player.cameraRig.SetThirdPerson(pass == 1);
                    Vector3 ahead = player.transform.forward;
                    Vector3 side = player.transform.right;
                    for (int i = -1; i <= 1; i++)
                    {
                        Vector3 spot = player.transform.position + ahead * 2.1f + side * i * 1.2f;
                        spot.y = Game.terrain.GetHeight(spot.x, spot.z) + 0.1f;
                        group.Add(Dummy("bandido", spot, 30f));
                    }
                    yield return new WaitForSeconds(0.4f);
                    Picture($"{id}_{pass}_0");
                    yield return null;
                    for (int hit = 0; hit < player.weapon.act.art.combo.Length; hit++)
                    {
                        MeleeAct act = player.weapon.act;
                        int serial = act.serial;
                        float limit = Time.time + 2f;
                        while (act.serial == serial && Time.time < limit)
                        {
                            GameInput.simulatedFireFrame = Time.frameCount;
                            Freeze(group);
                            yield return null;
                        }
                        while (act.move != null && act.progress < act.move.contact + 0.03f) yield return null;
                        Picture($"{id}_{pass}_{hit + 1}");
                        yield return null;
                    }
                    yield return new WaitForSeconds(0.8f);
                    Sweep(group);
                }
            }
        }

        static IEnumerator BladeNet(AutoPilot pilot, PlayerAgent player)
        {
            float limit = Time.time + 130f;
            PlayerAgent other = null;
            if (Game.isServer)
            {
                yield return Equip(player, "lamina_azul");
                wantAim = true;
            }
            while (other == null && Time.time < limit)
            {
                foreach (PlayerAgent one in Game.players) if (one != null && one != player && one.IsSpawned && one.isIdentified && one.weapon != null) other = one;
                yield return null;
            }
            if (other == null)
            {
                Expect(false, "o outro jogador não chegou");
                yield break;
            }
            Vector3 feet = BuildRange(null, 60f);
            string given = BladeFlag("-arma", "lamina_verde");
            if (Game.isServer)
            {
                yield return new WaitForSeconds(5f);
                wantAim = false;
                yield return Equip(player, "alabarda");
                wantFire = true;
                GameInput.simulatedFireFrame = Time.frameCount + 1;
                yield return new WaitForSeconds(4f);
                wantFire = false;
                player.vitals.godMode = true;
                other.vitals.godMode = true;
                player.motor.Teleport(feet + new Vector3(4f, 0.1f, 2f), 270f);
                other.ServerTeleport(feet + new Vector3(0f, 0.1f, 0f), 0f);
                DebugCheats.Give(other, given, 1);
                limit = Time.time + 90f;
                while (Time.time < limit && Game.players.Count > 1 && other.weapon.act.art == null) yield return null;
                yield return new WaitForSeconds(1f);
                var group = new List<Enemy>();
                for (int i = -1; i <= 1; i++) group.Add(Dummy("mumia", feet + new Vector3(i * 1.1f, 0.1f, 1.9f), 60f));
                float before = Health(group);
                int seen = 0;
                int serial = other.weapon.act.serial;
                bool guarded = false;
                float parry = 0f;
                float until = Time.time + 60f;
                bool tested = false;
                while (Time.time < until && Game.players.Count > 1 && !(tested && !other.weapon.act.guarding))
                {
                    Freeze(group);
                    if (other.weapon.act.serial != serial)
                    {
                        serial = other.weapon.act.serial;
                        seen++;
                    }
                    if (!tested && other.weapon.act.guarding)
                    {
                        tested = true;
                        guarded = true;
                        yield return new WaitForSeconds(0.9f);
                        other.vitals.godMode = false;
                        float full = other.vitals.health.Value;
                        group[1].Hurt(other, 20f, Vector3.back, DamageSource.Melee);
                        yield return null;
                        parry = full - other.vitals.health.Value;
                        other.vitals.godMode = true;
                    }
                    yield return null;
                }
                Expect(seen >= 5, $"anfitrião viu {seen} golpes do visitante");
                Expect(before - Health(group) > 200f, $"golpes do visitante causaram {before - Health(group):0} de dano");
                Expect(guarded && parry > 0.5f && parry < 8f, $"guarda do visitante deixou passar {parry:0.0} de 20");
                Sweep(group);
                yield return Equip(player, "espada_longa");
                Game.world.SetPvp(true);
                player.motor.Teleport(feet + new Vector3(0f, 0.1f, 1.9f), 180f);
                player.vitals.godMode = false;
                player.vitals.ServerReviveFull();
                float lowest = 100f;
                int hits = 0;
                float last = player.vitals.health.Value;
                until = Time.time + 13f;
                while (Time.time < until && Game.players.Count > 1)
                {
                    float now = player.vitals.health.Value;
                    if (now < last - 0.5f)
                    {
                        hits++;
                        pilot.Note($"golpe do visitante no anfitrião: {last - now:0.0}");
                    }
                    last = now;
                    lowest = Mathf.Min(lowest, now);
                    if (now < 45f) player.vitals.ServerReviveFull();
                    if (now < 45f) last = 100f;
                    yield return null;
                }
                Expect(hits >= 2 && lowest < 99f, $"PvP: {hits} golpes do visitante feriram o anfitrião");
                Game.world.SetPvp(false);
                yield break;
            }
            float met = Time.time + 1.5f;
            bool dressed = false;
            while (Time.time < met)
            {
                dressed |= other.weapon.act.art != null && other.weapon.isGuarding && other.GetComponentInChildren<BladeGlow>() != null;
                yield return null;
            }
            Portrait(other, "anfitriao_guarda", new Vector3(-1.7f, 0.35f, 2.5f), 46f);
            yield return null;
            yield return null;
            Expect(dressed, "quem chega depois vê a lâmina acesa e a guarda erguida do anfitrião");
            limit = Time.time + 20f;
            while (Time.time < limit && !other.weapon.act.charging) yield return null;
            yield return new WaitForSeconds(0.9f);
            bool charging = other.weapon.act.charging;
            Portrait(other, "anfitriao_carga", new Vector3(-1.7f, 0.35f, 2.5f), 60f);
            yield return null;
            Portrait(other, "anfitriao_carga_lado", new Vector3(3f, 0.35f, 0.6f), 60f);
            yield return null;
            yield return null;
            Expect(charging, "visitante vê o anfitrião carregando o golpe");
            player.motor.Teleport(feet + new Vector3(0f, 0.1f, 0f), 0f);
            ushort index = Game.items.IndexOf(given);
            limit = Time.time + 20f;
            while (Time.time < limit && player.inventory.model.Count(index) == 0) yield return null;
            int slot = player.inventory.model.Equipped(EquipSlot.Secondary).item == index ? 2 : 3;
            if (slot == 3) player.inventory.RequestBindHotbarRpc(3, index);
            player.inventory.RequestSelectRpc((byte)slot);
            yield return new WaitForSeconds(3f);
            MeleeAct act = player.weapon.act;
            Expect(act.art != null, "visitante segura " + given);
            if (act.art == null) yield break;
            var none = new List<Enemy>();
            yield return Click(player, 8, none);
            wantAim = true;
            float breath = player.vitals.currentStamina;
            limit = Time.time + 3f;
            while (Time.time < limit)
            {
                breath = Mathf.Min(breath, player.vitals.currentStamina);
                yield return null;
            }
            Expect(Game.players.Count > 1 && breath < player.vitals.maxStamina - 1f, $"pancada na guarda gastou fôlego: caiu a {breath:0} de {player.vitals.maxStamina:0}");
            wantAim = false;
            limit = Time.time + 40f;
            while (Time.time < limit && Game.world != null && !Game.world.pvp.Value) yield return null;
            yield return new WaitForSeconds(6f);
            yield return Click(player, 3, none);
            yield return new WaitForSeconds(2f);
        }
    }
}
