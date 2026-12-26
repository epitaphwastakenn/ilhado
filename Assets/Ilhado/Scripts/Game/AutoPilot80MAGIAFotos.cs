using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot5W
    {
        static readonly string[] magics = { "cajado_lume", "grimorio_queda", "cetro_vazio" };
        static readonly string[] magicGuns = { "besta_pesada", "arcabuz_cristal" };

        static Vector3 hall;
        static bool inHall;

        internal static void RegisterMagic()
        {
            AutoPilot.RegisterMode("magFotos", (pilot, player, t) => Drive(pilot, player, t, MagicPhotos));
            AutoPilot.RegisterMode("magRecarga", (pilot, player, t) => Drive(pilot, player, t, MagicReloads));
            AutoPilot.RegisterMode("magProva", (pilot, player, t) => Drive(pilot, player, t, MagicProof));
            RegisterMagicNet();
        }

        static void Slab(string name, Vector3 center, Vector3 size, Swatch swatch)
        {
            var slab = GameObject.CreatePrimitive(PrimitiveType.Cube);
            slab.name = name;
            slab.layer = Layers.structure;
            slab.transform.position = center;
            slab.transform.localScale = size;
            Mesh mesh = slab.GetComponent<MeshFilter>().mesh;
            var uvs = new Vector2[mesh.vertexCount];
            for (int i = 0; i < uvs.Length; i++) uvs[i] = Palette.Uv(swatch);
            mesh.uv = uvs;
            WeaponDummy.Paint(slab, Color.white);
        }

        static void Wall(Vector3 center, Vector3 size, bool side)
        {
            const float brick = 2f;
            float length = side ? size.z : size.x;
            int columns = Mathf.RoundToInt(length / brick);
            for (int row = 0; row < 9; row++)
            {
                for (int i = 0; i < columns; i++)
                {
                    float along = -length * 0.5f + (i + 0.5f + (row % 2) * 0.25f) * brick;
                    float lift = -4f + row;
                    float depth = 0.05f * ((i * 7 + row * 3) % 4);
                    Vector3 spot = center + (side ? new Vector3(-Mathf.Sign(center.x - hall.x) * depth, lift, along) : new Vector3(along, lift, -Mathf.Sign(center.z - hall.z - 14f) * depth));
                    Slab("Pedra", spot, side ? new Vector3(size.x, 0.96f, brick - 0.05f) : new Vector3(brick - 0.05f, 0.96f, size.z), (i + row * 2) % 7 == 0 ? Swatch.CastleStone : (i * 3 + row) % 4 == 0 ? Swatch.BasaltDark : Swatch.CastleStoneDark);
                }
            }
        }

        static void Torch(Vector3 position, Color color, float range, float intensity)
        {
            var lamp = new GameObject("Tocha").AddComponent<Light>();
            lamp.transform.position = position;
            lamp.type = LightType.Point;
            lamp.color = color;
            lamp.range = range;
            lamp.intensity = intensity;
            lamp.shadows = LightShadows.None;
        }

        static IEnumerator Hall(PlayerAgent player)
        {
            inHall = true;
            hall = new Vector3(0f, 260f, 0f);
            for (int x = 0; x < 7; x++)
            {
                for (int z = 0; z < 15; z++) Slab("Piso", hall + new Vector3(-9f + x * 3f, -0.5f, -6.5f + z * 3f), new Vector3(2.95f, 1f, 2.95f), (x + z) % 2 == 0 ? Swatch.BasaltDark : Swatch.CastleStoneDark);
            }
            Slab("Teto", hall + new Vector3(0f, 9.5f, 14f), new Vector3(22f, 1f, 46f), Swatch.BasaltDark);
            Wall(hall + new Vector3(-10.5f, 4.5f, 14f), new Vector3(1f, 9f, 44f), true);
            Wall(hall + new Vector3(10.5f, 4.5f, 14f), new Vector3(1f, 9f, 44f), true);
            Wall(hall + new Vector3(0f, 4.5f, 36.5f), new Vector3(22f, 9f, 1f), false);
            Wall(hall + new Vector3(0f, 4.5f, -8.5f), new Vector3(22f, 9f, 1f), false);
            for (int i = 0; i < 5; i++)
            {
                foreach (int side in new[] { -1, 1 })
                {
                    Slab("Coluna", hall + new Vector3(side * 7.4f, 4.5f, -2f + i * 8f), new Vector3(1.2f, 9f, 1.2f), Swatch.CastleStoneDark);
                    Slab("Base", hall + new Vector3(side * 7.4f, 0.35f, -2f + i * 8f), new Vector3(1.8f, 0.7f, 1.8f), Swatch.CastleStone);
                    if (i % 2 == 1) Torch(hall + new Vector3(side * 6.4f, 3.4f, -2f + i * 8f), new Color(1f, 0.6f, 0.28f, 1f), 12f, 2.4f);
                }
            }
            Torch(hall + new Vector3(-2f, 5f, -3f), new Color(0.7f, 0.82f, 1f, 1f), 12f, 0.7f);
            Torch(hall + new Vector3(0f, 6f, 20f), new Color(0.55f, 0.75f, 1f, 1f), 18f, 0.9f);
            Physics.SyncTransforms();
            player.vitals.godMode = true;
            player.motor.Teleport(hall + Vector3.up * 0.1f, 0f);
            yield return new WaitForSeconds(1.5f);
        }

        static Vector3 Spot(float x, float y, float z) => inHall ? hall + new Vector3(x, y, z) : OnStage(x, y, z);

        static IEnumerator Crowd(string id, List<Enemy> cast, params Vector2[] spots)
        {
            Game.enemies.ServerKillAll(inHall ? hall : stagePosition, 90f);
            cast.Clear();
            yield return new WaitForSeconds(0.3f);
            foreach (Vector2 spot in spots)
            {
                Enemy enemy = Game.enemies.ServerSpawn(id, Spot(spot.x, 0.05f, spot.y), 90f);
                if (enemy == null) continue;
                enemy.ApplySlow(100f, 90f);
                cast.Add(enemy);
            }
            yield return new WaitForSeconds(0.4f);
        }

        static IEnumerator Slowly(string name, int count, float step, System.Action<string> picture)
        {
            Time.timeScale = 0.12f;
            for (int i = 0; i < count; i++)
            {
                picture($"{name}_{i}");
                float next = Time.time + step;
                while (Time.time < next) yield return null;
            }
            Time.timeScale = 1f;
        }

        static IEnumerator Release(PlayerAgent player)
        {
            int before = shots;
            wantFire = false;
            float limit = Time.time + 2f;
            while (shots == before && Time.time < limit) yield return null;
        }

        static IEnumerator Weave(PlayerAgent player, float hold)
        {
            float until = Time.time + hold;
            Press(player);
            wantFire = true;
            GameInput.simulatedFire = true;
            while (Time.time < until) yield return null;
        }

        static IEnumerator MagicPhotos(AutoPilot pilot, PlayerAgent player)
        {
            if (Option("-palco", "salao") == "campo") yield return Stage(player);
            else yield return Hall(player);
            Listen(player);
            MagicTune.Apply(Option("-ajuste", ""));
            string only = Option("-so", "");
            string parts = Option("-parte", "123");
            bool night = Option("-hora", "n") == "n";
            SetClock(night, night ? 0.45f : 0.55f);
            yield return new WaitForSeconds(1f);
            var cast = new List<Enemy>();
            string foe = Option("-bicho", "mumia");
            foreach (string gun in magics)
            {
                if (only.Length > 0 && !gun.StartsWith(only)) continue;
                yield return Crowd(foe, cast, new Vector2(0f, 12f), new Vector2(3f, 13f), new Vector2(-3.2f, 13.6f), new Vector2(1.4f, 15.4f));
                yield return Equip(player, gun);
                Vector3 target = Spot(0f, gun == "grimorio_queda" ? 0.05f : 1.2f, gun == "grimorio_queda" ? 10f : 12f);
                yield return Face(player, target, 0.7f);
                if (parts.Contains("1")) yield return MagicFirst(player, gun, target);
                if (parts.Contains("3")) yield return MagicThird(player, gun, target);
            }
            foreach (string gun in magicGuns)
            {
                if (only.Length > 0 && !gun.StartsWith(only)) continue;
                yield return Crowd(foe, cast, new Vector2(0f, 9f), new Vector2(2.4f, 10f), new Vector2(-2.6f, 10.6f));
                yield return Equip(player, gun);
                DebugCheats.Give(player, player.weapon.heldWeapon.ammoItem.id, 20);
                Vector3 target = Spot(0f, 1.2f, 9f);
                yield return Face(player, target, 0.7f);
                if (parts.Contains("1")) yield return GunFirst(player, gun);
                if (parts.Contains("3")) yield return GunThird(player, gun);
            }
        }

        static IEnumerator MagicFirst(PlayerAgent player, string gun, Vector3 target)
        {
            Picture(gun + "_1a_0parado");
            yield return new WaitForSeconds(0.6f);
            Picture(gun + "_1a_1parado");
            wantAim = true;
            yield return new WaitForSeconds(0.6f);
            Picture(gun + "_1a_2mira");
            wantAim = false;
            yield return new WaitForSeconds(0.5f);
            MagicKind kind = player.weapon.heldWeapon.magic;
            if (kind == MagicKind.Lume)
            {
                yield return Trigger(player);
                yield return Slowly(gun + "_1a_3toque", 6, 0.035f, Picture);
                yield return new WaitForSeconds(0.8f);
            }
            yield return Weave(player, kind == MagicKind.Lume ? 0.5f : 0.22f);
            Picture(gun + "_1a_4segura0");
            yield return new WaitForSeconds(kind == MagicKind.Lume ? 0.28f : 0.25f);
            Picture(gun + "_1a_4segura1");
            yield return new WaitForSeconds(0.5f);
            Picture(gun + "_1a_4segura2");
            yield return Release(player);
            yield return Slowly(gun + "_1a_5solta", 7, 0.045f, Picture);
            if (kind != MagicKind.Lume)
            {
                yield return Slowly(gun + "_1a_6efeito", kind == MagicKind.Void ? 14 : 10, kind == MagicKind.Void ? 0.16f : 0.12f, Picture);
                yield return new WaitForSeconds(0.6f);
                Picture(gun + "_1a_7depois");
            }
            yield return new WaitForSeconds(1f);
            float limit = Time.time + 14f;
            while (player.weapon.castsLeft > 0 && Time.time < limit)
            {
                if (kind == MagicKind.Lume) yield return Trigger(player);
                else yield return HoldFor(player, 0.4f);
            }
            Picture(gun + "_1a_8vazio");
            yield return new WaitForSeconds(5f);
        }

        static IEnumerator MagicThird(PlayerAgent player, string gun, Vector3 target)
        {
            MagicKind kind = player.weapon.heldWeapon.magic;
            player.cameraRig.SetThirdPerson(true);
            while (player.weapon.energy01 < 1f) yield return null;
            yield return new WaitForSeconds(0.6f);
            Picture(gun + "_3a_0jogo");
            Portrait(player, gun + "_3a_1frente", new Vector3(0.9f, 0.15f, 2.1f), 42f);
            Portrait(player, gun + "_3a_1lado", new Vector3(-1.9f, 0.2f, 1f), 42f);
            yield return Weave(player, 0.85f);
            Portrait(player, gun + "_3a_2segura", new Vector3(1.2f, 0.25f, 2f), 46f);
            Portrait(player, gun + "_3a_2seguralado", new Vector3(-1.9f, 0.3f, 1f), 46f);
            Picture(gun + "_3a_2seguracostas");
            yield return Release(player);
            yield return Slowly(gun + "_3a_3solta", 5, 0.06f, name => Portrait(player, name, new Vector3(1.6f, 0.3f, 1.7f), 50f));
            Vector3 from = inHall ? hall + new Vector3(5.6f, 3f, 3.4f) : OnStage(8f, 3.4f, 4f);
            int count = kind == MagicKind.Lume ? 4 : kind == MagicKind.Fall ? 9 : 14;
            float step = kind == MagicKind.Lume ? 0.05f : kind == MagicKind.Fall ? 0.13f : 0.2f;
            yield return Slowly(gun + "_3a_4lado", count, step, name => pilot.DroneShot(name, from, target + Vector3.up * 1.4f, 58f, 600f));
            if (kind == MagicKind.Fall)
            {
                yield return new WaitForSeconds(0.35f);
                pilot.DroneShot(gun + "_3a_5broto", from, target + Vector3.up * 1.4f, 58f, 600f);
            }
            yield return new WaitForSeconds(1f);
            player.cameraRig.SetThirdPerson(false);
            yield return new WaitForSeconds(0.4f);
        }

        static IEnumerator GunFirst(PlayerAgent player, string gun)
        {
            Picture(gun + "_1a_0parado");
            wantAim = true;
            yield return new WaitForSeconds(0.7f);
            Picture(gun + "_1a_1mira");
            wantAim = false;
            yield return new WaitForSeconds(0.5f);
            yield return Trigger(player);
            yield return Slowly(gun + "_1a_2tiro", 8, 0.03f, Picture);
            yield return Slowly(gun + "_1a_3depois", 8, 0.09f, Picture);
            yield return new WaitForSeconds(4f);
        }

        static IEnumerator GunThird(PlayerAgent player, string gun)
        {
            player.cameraRig.SetThirdPerson(true);
            yield return new WaitForSeconds(0.6f);
            Picture(gun + "_3a_0jogo");
            Portrait(player, gun + "_3a_1frente", new Vector3(1.2f, 0.2f, 1.9f), 42f);
            Portrait(player, gun + "_3a_1lado", new Vector3(-1.9f, 0.25f, 0.7f), 42f);
            Vector3 from = inHall ? hall + new Vector3(5.6f, 2.6f, 3f) : OnStage(6f, 3f, 3f);
            yield return Trigger(player);
            yield return Slowly(gun + "_3a_2tiro", 6, 0.03f, name => pilot.DroneShot(name, from, Spot(0f, 1f, 7f), 62f, 600f));
            yield return Slowly(gun + "_3a_3depois", 8, 0.1f, name => pilot.DroneShot(name, from, Spot(0f, 1f, 7f), 62f, 600f));
            yield return new WaitForSeconds(3f);
            player.cameraRig.SetThirdPerson(false);
            yield return new WaitForSeconds(0.4f);
        }

        static IEnumerator MagicReloads(AutoPilot pilot, PlayerAgent player)
        {
            yield return Hall(player);
            SetClock(false, 0.55f);
            Torch(hall + new Vector3(-1.5f, 3f, -1f), new Color(1f, 0.95f, 0.88f, 1f), 12f, 7f);
            string only = Option("-so", "");
            int frames = int.Parse(Option("-quadros", "14"));
            foreach (string gun in magicGuns)
            {
                if (only.Length > 0 && !gun.StartsWith(only)) continue;
                foreach (bool third in new[] { false, true })
                {
                    if (Option("-vista", "13").IndexOf(third ? '3' : '1') < 0) continue;
                    player.cameraRig.SetThirdPerson(third);
                    yield return Equip(player, gun);
                    WeaponDefinition weapon = player.weapon.heldWeapon;
                    DebugCheats.Give(player, weapon.ammoItem.id, weapon.magazineSize);
                    player.inventory.ServerSetHeldData(0);
                    yield return new WaitForSeconds(0.6f);
                    if (third) Portrait(player, gun + "_3a_vazia", new Vector3(-1.3f, 0.35f, 1.5f), 44f);
                    else Picture(gun + "_1a_vazia");
                    float limit = Time.time + 3f;
                    while (!player.weapon.isReloading && Time.time < limit)
                    {
                        GameInput.SimulatePress(GameButton.Reload);
                        yield return null;
                    }
                    int next = 0;
                    float began = Time.time;
                    Time.timeScale = 0.3f;
                    while (player.weapon.isReloading)
                    {
                        if ((Time.time - began) / weapon.reloadTime >= (next + 0.5f) / frames)
                        {
                            if (third) Portrait(player, $"{gun}_3a_{next:00}", new Vector3(-1.3f, 0.35f, 1.5f), 44f);
                            else Picture($"{gun}_1a_{next:00}");
                            next++;
                        }
                        yield return null;
                    }
                    Time.timeScale = 1f;
                    Expect(player.weapon.ammoInMagazine == weapon.magazineSize, $"{gun} recarregou para {player.weapon.ammoInMagazine} em {Time.time - began:0.00} s");
                    yield return new WaitForSeconds(0.3f);
                    if (third) Portrait(player, gun + "_3a_pronta", new Vector3(-1.3f, 0.35f, 1.5f), 44f);
                    else Picture(gun + "_1a_pronta");
                }
            }
        }
    }
}
