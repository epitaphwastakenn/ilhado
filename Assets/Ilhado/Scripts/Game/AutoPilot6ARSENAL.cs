using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot5W
    {
        static readonly string[] arsenal = { "cajado_julgamento", "railgun", "lanca_chamas", "minigun", "bazuca_quadrupla" };

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void RegisterArsenal()
        {
            AutoPilot.RegisterMode("a6Fotos", (pilot, player, t) => Drive(pilot, player, t, ArsenalPhotos));
            AutoPilot.RegisterMode("a6Prova", (pilot, player, t) => Drive(pilot, player, t, ArsenalProof));
            AutoPilot.RegisterMode("a6Recarga", (pilot, player, t) => Drive(pilot, player, t, ArsenalReloads));
            RegisterArsenalLook();
        }

        static string Option(string key, string fallback)
        {
            string[] args = System.Environment.GetCommandLineArgs();
            int index = System.Array.IndexOf(args, key);
            return index >= 0 && index + 1 < args.Length ? args[index + 1] : fallback;
        }

        static IEnumerator Frames(string name, int count, float step, bool side)
        {
            for (int i = 0; i < count; i++)
            {
                Picture($"{name}_{i}");
                if (side && i == count - 1) pilot.DroneShot($"{name}_lado", OnStage(5.5f, 2.4f, 3.4f), OnStage(-0.5f, 1.2f, 8.5f), 60f, 600f);
                yield return new WaitForSeconds(step);
            }
        }

        static IEnumerator Volley(PlayerAgent player, string gun, string name, bool side)
        {
            switch (player.weapon.heldWeapon.action)
            {
                case WeaponAction.Charge:
                    wantFire = true;
                    while (player.weapon.heavy01 < 0.55f) yield return null;
                    Picture(name + "_carga");
                    while (!player.weapon.isHeavyFull) yield return null;
                    yield return new WaitForSeconds(0.2f);
                    Picture(name + "_cheia");
                    Time.timeScale = 0.15f;
                    wantFire = false;
                    int before = shots;
                    while (shots == before) yield return null;
                    yield return Frames(name + "_tiro", 4, 0.05f, side);
                    Time.timeScale = 1f;
                    break;
                case WeaponAction.Rocket:
                    for (int i = 0; i < 2; i++)
                    {
                        yield return Trigger(player);
                        Time.timeScale = 0.15f;
                        yield return Frames($"{name}_tiro{i}", 4, 0.09f, side);
                        Time.timeScale = 1f;
                        yield return new WaitForSeconds(0.5f);
                    }
                    break;
                default:
                    wantFire = true;
                    yield return new WaitForSeconds(player.weapon.heldWeapon.spinTime + 0.12f);
                    Time.timeScale = 0.3f;
                    yield return Frames(name + "_fogo", 2, 0.06f, false);
                    Time.timeScale = 1f;
                    yield return new WaitForSeconds(0.8f);
                    Time.timeScale = 0.3f;
                    yield return Frames(name + "_cheio", 3, 0.05f, side);
                    wantFire = false;
                    yield return new WaitForSeconds(0.05f);
                    Picture(name + "_fim");
                    Time.timeScale = 1f;
                    yield return new WaitForSeconds(0.4f);
                    break;
            }
        }

        static IEnumerator ArsenalPhotos(AutoPilot pilot, PlayerAgent player)
        {
            yield return Stage(player);
            Listen(player);
            string only = Option("-so", "");
            string moments = Option("-hora", "dn");
            pilot.Note("ajustes " + ArsenalTune.Apply(Option("-ajuste", ""), player));
            var cast = new List<Enemy>();
            foreach (bool night in new[] { false, true })
            {
                if (!moments.Contains(night ? "n" : "d")) continue;
                SetClock(night, night ? 0.4f : 0.55f);
                string prefix = night ? "n" : "d";
                yield return new WaitForSeconds(1f);
                foreach (string gun in arsenal)
                {
                    if (only.Length > 0 && !gun.StartsWith(only)) continue;
                    yield return Cast("mumia", cast);
                    foreach (Enemy enemy in cast) enemy.ApplySlow(100f, 60f);
                    yield return Equip(player, gun);
                    DebugCheats.Give(player, player.weapon.heldWeapon.ammoItem != null ? player.weapon.heldWeapon.ammoItem.id : "agua", 8);
                    Vector3 target = cast.Count > 0 ? cast[0].center : OnStage(0f, 1.2f, 13f);
                    yield return Face(player, target, 0.6f);
                    Picture($"{prefix}_{gun}_1parado");
                    wantAim = true;
                    yield return new WaitForSeconds(0.7f);
                    Picture($"{prefix}_{gun}_2mira");
                    wantAim = false;
                    yield return new WaitForSeconds(0.4f);
                    yield return Volley(player, gun, $"{prefix}_{gun}_3", true);
                    yield return new WaitForSeconds(0.3f);
                    player.cameraRig.SetThirdPerson(true);
                    yield return new WaitForSeconds(0.6f);
                    Portrait(player, $"{prefix}_{gun}_4retrato", new Vector3(1.5f, 0.3f, 1.9f), 46f);
                    Portrait(player, $"{prefix}_{gun}_5costas", new Vector3(-1.7f, 0.5f, -1.2f), 50f);
                    if (player.weapon.heldWeapon.action != WeaponAction.Charge || !night) yield return Volley(player, gun, $"{prefix}_{gun}_6terceira", false);
                    player.cameraRig.SetThirdPerson(false);
                    yield return new WaitForSeconds(0.3f);
                }
            }
        }

        static IEnumerator ArsenalReloads(AutoPilot pilot, PlayerAgent player)
        {
            yield return Stage(player);
            SetClock(false, 0.55f);
            string only = Option("-so", "");
            pilot.Note("ajustes " + ArsenalTune.Apply(Option("-ajuste", ""), player));
            foreach (string gun in arsenal)
            {
                if (only.Length > 0 && !gun.StartsWith(only)) continue;
                foreach (bool third in new[] { false, true })
                {
                    player.cameraRig.SetThirdPerson(third);
                    yield return Equip(player, gun);
                    WeaponDefinition weapon = player.weapon.heldWeapon;
                    if (weapon.ammoItem == null) continue;
                    DebugCheats.Give(player, weapon.ammoItem.id, weapon.magazineSize);
                    player.inventory.ServerSetHeldData(0);
                    yield return new WaitForSeconds(0.5f);
                    float limit = Time.time + 3f;
                    while (!player.weapon.isReloading && Time.time < limit)
                    {
                        GameInput.SimulatePress(GameButton.Reload);
                        yield return null;
                    }
                    int next = 0;
                    Time.timeScale = 0.35f;
                    while (player.weapon.isReloading)
                    {
                        if (player.weapon.reloadProgress01 >= (next + 0.5f) / 12f)
                        {
                            if (third) Portrait(player, $"{gun}_3a_{next:00}", new Vector3(1.4f, 0.35f, 1.6f), 44f);
                            else Picture($"{gun}_1a_{next:00}");
                            next++;
                        }
                        yield return null;
                    }
                    Time.timeScale = 1f;
                    Expect(player.weapon.ammoInMagazine == weapon.magazineSize, $"{gun} recarregou para {player.weapon.ammoInMagazine}");
                    yield return new WaitForSeconds(0.3f);
                }
            }
        }

        static float Health(Enemy enemy) => enemy != null && enemy.IsSpawned ? enemy.health.Value : 0f;

        static IEnumerator Hold(float seconds)
        {
            wantFire = true;
            yield return new WaitForSeconds(seconds);
            wantFire = false;
        }

        static IEnumerator ArsenalProof(AutoPilot pilot, PlayerAgent player)
        {
            Vector3 feet = BuildRange(player, 120f);
            Listen(player);
            AimPlate near = Target(feet, 0f, 7f);
            AimPlate middle = Target(feet, 0f, 9f);
            AimPlate far = Target(feet, 0f, 60f);
            yield return new WaitForSeconds(0.6f);
            Vector3 aim = far.transform.position;

            yield return Equip(player, "cajado_julgamento", "mod_bala_explosiva", "mod_pente_sortudo", "mod_calibre");
            WeaponController weapon = player.weapon;
            Expect(weapon.ammoInMagazine == 2000 && weapon.magazineSize == 2000, $"cajado comeca com {weapon.ammoInMagazine} de {weapon.magazineSize}");
            yield return Face(player, aim, 0.5f);
            near.Clear();
            middle.Clear();
            far.Clear();
            yield return Hold(4f);
            yield return new WaitForSeconds(0.4f);
            int spent = 2000 - player.inventory.heldStack.data;
            Expect(spent >= 32 && spent <= 38, $"cajado gastou {spent} em 4 s segurando ({weapon.heldWeapon.spinTime:0.00} s de preparo)");
            Expect(near.hits == spent && middle.hits == spent && far.hits == spent, $"feixe atravessa: {near.hits}/{middle.hits}/{far.hits} acertos em {spent} pulsos");
            Expect(Mathf.Abs(near.amount - weapon.heldWeapon.damage) < 0.1f, $"dano {near.amount:0.0} por pulso com Calibre e Bala Explosiva equipados (base {weapon.heldWeapon.damage:0})");
            int kept = player.inventory.heldStack.data;
            GameInput.SimulatePress(GameButton.Reload);
            yield return new WaitForSeconds(0.6f);
            Expect(!weapon.isReloading && player.inventory.heldStack.data == kept && !player.inventory.ServerReload(), "cajado nao recarrega");

            yield return Equip(player, "railgun");
            weapon = player.weapon;
            yield return Face(player, aim, 0.5f);
            near.Clear();
            middle.Clear();
            far.Clear();
            yield return Hold(0.4f);
            yield return new WaitForSeconds(0.5f);
            Expect(near.hits == 0 && player.inventory.heldStack.data == 4, "railgun solto antes da hora nao dispara nem gasta");
            wantAim = true;
            yield return Face(player, aim, 0.8f);
            yield return Hold(1.2f);
            yield return new WaitForSeconds(0.4f);
            wantAim = false;
            Expect(near.hits == 1 && middle.hits == 1 && far.hits == 1 && Mathf.Abs(near.amount - far.amount) < 0.5f, $"railgun mirando atravessa: {near.hits}/{middle.hits}/{far.hits} acertos de {near.amount:0} e {far.amount:0}, sobraram {player.inventory.heldStack.data}");

            yield return Equip(player, "lanca_chamas");
            weapon = player.weapon;
            yield return Face(player, aim, 0.5f);
            near.Clear();
            far.Clear();
            yield return Hold(2f);
            yield return new WaitForSeconds(0.3f);
            int burned = 100 - player.inventory.heldStack.data;
            Expect(burned >= 15 && burned <= 20 && near.hits >= burned - 1 && near.source == DamageSource.Fire && far.hits == 0, $"lanca-chamas: {burned} de combustivel, {near.hits} queimaduras a 7 m ({near.total:0} de dano), {far.hits} a 60 m");

            yield return Equip(player, "minigun");
            weapon = player.weapon;
            yield return Face(player, aim, 0.5f);
            near.Clear();
            float start = Time.time;
            wantFire = true;
            int frames = Time.frameCount;
            while (player.inventory.heldStack.data == 300 && Time.time - start < 3f) yield return null;
            float spin = Time.time - start;
            int loaded = player.inventory.heldStack.data;
            yield return new WaitForSeconds(2f);
            wantFire = false;
            int used = loaded - player.inventory.heldStack.data;
            Expect(spin > 0.7f && spin < 1.05f && used >= 36 && used <= 43, $"minigun: primeiro tiro em {spin:0.00} s, {used} tiros em 2 s, {near.hits} acertos, {(Time.frameCount - frames) / Mathf.Max(0.1f, Time.time - start):0} quadros/s");
            yield return new WaitForSeconds(1.6f);
            wantAim = true;
            yield return new WaitForSeconds(1f);
            start = Time.time;
            loaded = player.inventory.heldStack.data;
            wantFire = true;
            while (player.inventory.heldStack.data == loaded && Time.time - start < 3f) yield return null;
            Expect(Time.time - start < 0.2f, $"minigun mirando ja sai girando: tiro em {Time.time - start:0.00} s");
            wantFire = false;
            wantAim = false;

            yield return Equip(player, "bazuca_quadrupla");
            weapon = player.weapon;
            near.gameObject.SetActive(false);
            middle.gameObject.SetActive(false);
            far.Clear();
            for (int i = 0; i < 4; i++)
            {
                wantAim = i >= 2;
                yield return Face(player, far.transform.position, 0.6f);
                yield return Trigger(player);
                yield return new WaitForSeconds(0.65f);
                pilot.Note($"foguete {i + 1} {(wantAim ? "mirando" : "do quadril")}: {far.hits} danos ate agora");
            }
            wantAim = false;
            yield return new WaitForSeconds(1.8f);
            Expect(player.inventory.heldStack.data == 0 && far.total > 4f * 100f, $"bazuca: 4 foguetes, {far.hits} danos somando {far.total:0} a 60 m, sobraram {player.inventory.heldStack.data}");

            yield return StructureProof(player, feet);

            int staffs = 0;
            const int chests = 4000;
            for (int i = 0; i < chests; i++) staffs += Random.value < BossDirectorChance() ? 1 : 0;
            Expect(Mathf.Abs(staffs / (float)chests - 0.1f) < 0.02f, $"cajado em {100f * staffs / chests:0.0}% dos baus sorteados");
            foreach (LootTable table in Resources.FindObjectsOfTypeAll<LootTable>())
            {
                foreach (LootEntry entry in table.entries)
                {
                    if (entry.item != null && entry.item.id == BossDirector.staffId) Expect(false, "cajado na tabela " + table.id);
                }
            }
        }

        static float BossDirectorChance()
        {
            BossDirector director = Object.FindAnyObjectByType<BossDirector>(FindObjectsInactive.Include);
            return director != null ? director.staffChance : 0f;
        }

        static StructurePiece Wall(string id, Vector3 position, PlayerAgent player)
        {
            BuildPiece piece = Game.building != null && Game.building.catalog != null ? Game.building.catalog.Find(id) : null;
            return piece != null ? Game.building.ServerSpawnFor(piece, position, Quaternion.identity, player) : null;
        }

        static IEnumerator StructureProof(PlayerAgent player, Vector3 feet)
        {
            foreach (string id in new[] { "parede_madeira", "parede_pedra", "parede_metal" })
            {
                StructurePiece wall = Wall(id, feet + new Vector3(0f, 0f, 24f), player);
                if (wall == null)
                {
                    Expect(false, "parede " + id);
                    continue;
                }
                yield return Equip(player, "bazuca_quadrupla");
                yield return Face(player, wall.center, 0.5f);
                float full = wall.health.Value;
                yield return Trigger(player);
                yield return new WaitForSeconds(1.3f);
                float left = wall != null && wall.IsSpawned ? wall.health.Value : 0f;
                Expect(full - left > 250f && full - left < 400f, $"foguete em {id}: {full:0} -> {left:0}");
                if (wall != null && wall.IsSpawned) wall.NetworkObject.Despawn(true);
                yield return new WaitForSeconds(0.2f);
            }
        }
    }
}
