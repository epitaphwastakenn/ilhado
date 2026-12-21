using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot5W
    {
        static readonly string[] boltGuns = { "rifle_caca", "awp", "sniper_50" };
        static readonly float[] boltMoments = { 0.08f, 0.21f, 0.33f, 0.46f, 0.6f, 0.76f, 0.92f };
        static readonly FieldInfo slowField = typeof(Enemy).GetField("slowFraction", hidden);

        static void Picture(string name)
        {
            Camera screen = Game.pixels != null ? Game.pixels.screenCamera : null;
            if (screen != null && screen.targetTexture != null)
            {
                foreach (Canvas canvas in Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include))
                {
                    if (!canvas.isRootCanvas || canvas.renderMode != RenderMode.ScreenSpaceOverlay) continue;
                    canvas.renderMode = RenderMode.ScreenSpaceCamera;
                    canvas.worldCamera = screen;
                    canvas.planeDistance = 5f;
                }
            }
            pilot.Shot(name);
        }

        static void Portrait(PlayerAgent player, string name, Vector3 offset, float fieldOfView = 34f)
        {
            Vector3 chest = player.transform.position + Vector3.up * 1.35f;
            pilot.DroneShot(name, chest + player.transform.rotation * offset, chest + player.transform.forward * 0.25f, fieldOfView, 400f);
        }

        static AimPlate Target(Vector3 feet, float x, float z) => AimPlate.Create("Alvo", feet + new Vector3(x, 0.9f, z), new Vector3(0.7f, 1.8f, 0.5f), new Color(0.85f, 0.3f, 0.2f, 1f));

        static IEnumerator Face(PlayerAgent player, Vector3 point, float seconds)
        {
            float until = Time.time + seconds;
            while (Time.time < until)
            {
                Vector3 direction = (point - player.eyePosition).normalized;
                float yaw = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
                float pitch = -Mathf.Asin(Mathf.Clamp(direction.y, -1f, 1f)) * Mathf.Rad2Deg;
                float step = 1f - Mathf.Exp(-14f * Time.deltaTime);
                player.motor.AddRecoil(Mathf.DeltaAngle(pitch, player.motor.pitch) * step, Mathf.DeltaAngle(player.motor.yaw, yaw) * step);
                yield return null;
            }
        }

        static IEnumerator Trigger(PlayerAgent player, float patience = 2.6f)
        {
            int before = shots;
            float limit = Time.time + patience;
            while (shots == before && Time.time < limit)
            {
                Press(player);
                yield return null;
            }
            pressBuffer.SetValue(player.weapon, -1f);
        }

        static IEnumerator BoltTest(AutoPilot pilot, PlayerAgent player)
        {
            Vector3 feet = BuildRange(player, 80f);
            Listen(player);
            AimPlate target = Target(feet, 0f, 40f);
            yield return new WaitForSeconds(0.6f);
            foreach (bool third in new[] { false, true })
            {
                player.cameraRig.SetThirdPerson(third);
                foreach (string gun in boltGuns)
                {
                    yield return Equip(player, gun);
                    WeaponController weapon = player.weapon;
                    WeaponDefinition definition = weapon.heldWeapon;
                    wantAim = true;
                    yield return Face(player, target.transform.position, 1.1f);
                    bool scoped = weapon.isScoped;
                    yield return Trigger(player);
                    float fired = Time.time;
                    float lowest = 1f;
                    float opened = -1f;
                    float closed = -1f;
                    float scopedAgain = -1f;
                    int next = 0;
                    Time.timeScale = 0.12f;
                    while (Time.time - fired < 1f / definition.fireRate)
                    {
                        float t = weapon.boltProgress01;
                        if (t > 0f && opened < 0f) opened = Time.time - fired;
                        if (opened > 0f && t <= 0f && closed < 0f) closed = Time.time - fired;
                        lowest = Mathf.Min(lowest, weapon.aimBlend);
                        if (closed > 0f && weapon.isScoped && scopedAgain < 0f) scopedAgain = Time.time - fired;
                        if (next < boltMoments.Length && t >= boltMoments[next])
                        {
                            if (third) Portrait(player, $"b3_{gun}_{next}", new Vector3(1.55f, 0.35f, 0.75f));
                            else Picture($"b1_{gun}_{next}");
                            next++;
                        }
                        yield return null;
                    }
                    Time.timeScale = 1f;
                    Expect(scoped && opened >= 0f && closed > 0f && lowest < 0.85f && scopedAgain > 0f, $"{gun} {(third ? "3a" : "1a")}: ciclo de {opened:0.00} a {closed:0.00} s, luneta abriu (mira minima {lowest:0.00}) e voltou em {scopedAgain:0.00} s, proximo tiro em {1f / definition.fireRate:0.00} s, malha do ferrolho={definition.boltMesh != null}, curso={definition.boltTravel:0.000}");
                    int cycles = 0;
                    int before = shots;
                    bool cycling = false;
                    float limit = Time.time + 6.5f;
                    while (shots - before < 3 && Time.time < limit)
                    {
                        Press(player);
                        if (weapon.isCyclingBolt && !cycling) cycles++;
                        cycling = weapon.isCyclingBolt;
                        yield return null;
                    }
                    yield return new WaitForSeconds(0.1f);
                    if (weapon.isCyclingBolt && !cycling) cycles++;
                    Expect(cycles == shots - before, $"{gun}: {shots - before} tiros seguidos, {cycles} ciclos de ferrolho");
                }
            }
        }

        static IEnumerator SniperTest(AutoPilot pilot, PlayerAgent player)
        {
            Vector3 feet = BuildRange(player, 420f);
            Listen(player);
            AimPlate near = Target(feet, 0f, 120f);
            AimPlate lure = Target(feet, -5f, 70f);
            AimPlate far = Target(feet, 6f, 380f);
            yield return new WaitForSeconds(0.6f);
            foreach (string gun in new[] { "rifle_caca", "awp", "sniper_50", "fuzil_dmr" })
            {
                foreach (AimPlate target in new[] { near, far })
                {
                    yield return Equip(player, gun, "mod_balas_magneticas", "mod_bumerangue", "mod_ricochete");
                    bool modded = player.stats.Has(StatId.MagneticStrength) && player.stats.Has(StatId.Boomerang) && player.stats.Has(StatId.Ricochet);
                    wantAim = true;
                    yield return Face(player, target.transform.position, 1.2f);
                    int hits = 0;
                    int slowest = 0;
                    for (int i = 0; i < 3; i++)
                    {
                        yield return Face(player, target.transform.position, 0.8f);
                        near.Clear();
                        far.Clear();
                        lure.Clear();
                        int frame = -1;
                        onShot = () => frame = Time.frameCount;
                        yield return Trigger(player);
                        int until = Time.frameCount + 12;
                        while (target.hits == 0 && Time.frameCount < until) yield return null;
                        onShot = null;
                        if (target.hits == 0) continue;
                        hits++;
                        slowest = Mathf.Max(slowest, Time.frameCount - frame);
                        if (lure.hits > 0) hits = -9;
                    }
                    Expect(modded && hits == 3 && slowest <= 1, $"{gun} com ima, bumerangue e ricochete (ativos={modded}) a {(target == near ? 120 : 380)} m: {hits}/3 no alvo, isca intacta, atraso {slowest} quadros");
                }
            }
        }

        static IEnumerator ElectricTest(AutoPilot pilot, PlayerAgent player)
        {
            Vector3 feet = BuildRange(player, 80f);
            Listen(player);
            AimPlate first = Target(feet, 0f, 16f);
            AimPlate second = Target(feet, 3.6f, 18f);
            AimPlate third = Target(feet, 7.5f, 16f);
            AimPlate fourth = Target(feet, 11.8f, 18f);
            AimPlate fifth = Target(feet, 16f, 16f);
            AimPlate hidden = Target(feet, -2.6f, 18f);
            var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.layer = Layers.structure;
            wall.transform.position = feet + new Vector3(-1.3f, 2f, 17f);
            wall.transform.localScale = new Vector3(0.3f, 4f, 9f);
            WeaponDummy.Paint(wall, new Color(0.5f, 0.52f, 0.55f, 1f));
            var all = new[] { first, second, third, fourth, fifth, hidden };
            yield return new WaitForSeconds(0.6f);
            foreach (string gun in new[] { "fuzil_ak", "escopeta_pump", "awp", "megabuster" })
            {
                yield return Equip(player, gun, "mod_bala_eletrica");
                wantAim = true;
                yield return Face(player, first.transform.position, 1f);
                foreach (AimPlate plate in all) plate.Clear();
                if (gun == "fuzil_ak") yield return Trigger(player);
                else yield return Trigger(player);
                float fired = Time.time;
                int picture = 0;
                Time.timeScale = 0.2f;
                while (Time.time - fired < 0.42f)
                {
                    if (picture < 4 && Time.time - fired > 0.06f + picture * 0.055f)
                    {
                        Picture($"e_{gun}_{picture}");
                        if (picture == 3) pilot.DroneShot($"e_{gun}_lado", feet + new Vector3(6f, 5f, 4f), feet + new Vector3(5f, 0.9f, 17f), 60f, 300f);
                        picture++;
                    }
                    yield return null;
                }
                Time.timeScale = 1f;
                float body = first.total;
                bool falloff = Mathf.Abs(second.total - body * 0.8f) < 0.2f && Mathf.Abs(third.total - body * 0.64f) < 0.2f && Mathf.Abs(fourth.total - body * 0.512f) < 0.2f;
                Expect(first.hits > 0 && falloff && second.hits == 1 && third.hits == 1 && fourth.hits == 1 && fifth.hits == 0 && hidden.hits == 0, $"{gun}: 1o {body:0.0} ({first.hits} impactos), saltos {second.total:0.0} / {third.total:0.0} / {fourth.total:0.0}, 5o alvo {fifth.hits}, atras da parede {hidden.hits}");
            }
            foreach (AimPlate plate in all) Object.Destroy(plate.gameObject);
            yield return ShockCreatures(player);
        }

        static IEnumerator ShockCreatures(PlayerAgent player)
        {
            pilot.TeleportNear(player, PoiKind.Town, 40f);
            yield return new WaitForSeconds(1.5f);
            var group = new List<Enemy>();
            Vector3 center = player.transform.position + player.transform.forward * 13f;
            for (int i = 0; i < 4; i++)
            {
                Enemy enemy = Game.enemies.ServerSpawn("pirata", center + player.transform.right * ((i - 1.5f) * 3f), 40f);
                if (enemy != null) group.Add(enemy);
            }
            yield return Equip(player, "fuzil_m4", "mod_bala_eletrica");
            wantAim = true;
            var before = new List<float>();
            foreach (Enemy enemy in group) before.Add(enemy.health.Value);
            float strongest = 0f;
            int slowed = 0;
            for (int i = 0; i < 6; i++)
            {
                yield return Face(player, group[1].transform.position + Vector3.up, 0.5f);
                yield return Trigger(player);
                float until = Time.time + 0.35f;
                bool pictured = false;
                while (Time.time < until)
                {
                    int now = 0;
                    foreach (Enemy enemy in group)
                    {
                        float slow = (float)slowField.GetValue(enemy);
                        strongest = Mathf.Max(strongest, slow);
                        if (slow > 0f) now++;
                    }
                    slowed = Mathf.Max(slowed, now);
                    if (!pictured && Time.time > until - 0.2f)
                    {
                        pictured = true;
                        Picture("e_criaturas_" + i);
                    }
                    yield return null;
                }
            }
            yield return new WaitForSeconds(0.75f);
            float left = 0f;
            int damaged = 0;
            for (int i = 0; i < group.Count; i++)
            {
                left = Mathf.Max(left, (float)slowField.GetValue(group[i]));
                if (group[i].health.Value < before[i] - 0.1f) damaged++;
            }
            Expect(Mathf.Abs(strongest - 0.25f) < 0.01f && slowed >= 2 && left <= 0f, $"criaturas: lentidao {strongest * 100f:0}% em ate {slowed} ao mesmo tempo, {damaged}/4 feridas, 0,75 s depois lentidao {left * 100f:0}%");
            Game.enemies.ServerKillAll(player.transform.position, 60f);
        }

        struct Burning
        {
            public Component target;
            public float dps;
            public float seconds;
            public ulong owner;
        }

        static IEnumerator FireTest(AutoPilot pilot, PlayerAgent player)
        {
            var burns = new List<Burning>();
            var areas = new List<Vector3>();
            System.Action<Component, float, float, ulong> onTarget = (target, dps, seconds, owner) => burns.Add(new Burning { target = target, dps = dps, seconds = seconds, owner = owner });
            System.Action<Vector3, float, ulong> onArea = (position, radius, owner) => areas.Add(position);
            bool alive = Fire.igniteTarget != null;
            pilot.Note($"sistema de fogo ligado: alvo={Fire.igniteTarget != null} area={Fire.igniteArea != null}");
            Fire.igniteTarget += onTarget;
            Fire.igniteArea += onArea;
            Vector3 feet = BuildRange(player, 80f);
            Listen(player);
            AimPlate target = Target(feet, 0f, 14f);
            yield return new WaitForSeconds(0.6f);
            foreach (string gun in new[] { "fuzil_ak", "awp", "escopeta_pump", "megabuster" })
            {
                yield return Equip(player, gun, "mod_bala_fogo");
                wantAim = true;
                yield return Face(player, target.transform.position, 1f);
                target.Clear();
                burns.Clear();
                yield return Trigger(player);
                float fired = Time.time;
                Time.timeScale = 0.2f;
                int picture = 0;
                while (Time.time - fired < 0.4f)
                {
                    if (picture < 3 && Time.time - fired > 0.03f + picture * 0.07f)
                    {
                        Picture($"f_{gun}_{picture}");
                        if (picture == 1) pilot.DroneShot($"f_{gun}_lado", feet + new Vector3(6f, 2.2f, 5f), feet + new Vector3(0f, 1.2f, 9f), 60f, 300f);
                        picture++;
                    }
                    yield return null;
                }
                Time.timeScale = 1f;
                bool right = burns.Count > 0 && burns[0].target == target && Mathf.Approximately(burns[0].dps, 5f) && Mathf.Approximately(burns[0].seconds, 4f) && burns[0].owner == player.OwnerClientId;
                Expect(right, $"{gun}: {burns.Count} chamadas de queimadura, dano {(burns.Count > 0 ? burns[0].dps : 0f):0.#}/s por {(burns.Count > 0 ? burns[0].seconds : 0f):0.#} s no alvo certo");
            }
            Object.Destroy(target.gameObject);
            Game.world.SetPvp(true);
            yield return null;
            foreach (string id in new[] { "parede_madeira", "parede_pedra", "parede_metal" })
            {
                BuildPiece piece = Game.building.catalog.Find(id);
                if (piece == null)
                {
                    Expect(false, "peca " + id);
                    continue;
                }
                var state = new StructureSave { pieceId = id, position = feet + Vector3.forward * 12f, rotation = Quaternion.identity, health = piece.maxHealth, ownerName = "Vizinho" };
                StructurePiece built = Game.building.ServerSpawn(piece, state, true);
                yield return Equip(player, "fuzil_ak", "mod_bala_fogo");
                wantAim = true;
                yield return Face(player, feet + new Vector3(0f, 1.2f, 12f), 1f);
                burns.Clear();
                yield return Trigger(player);
                yield return new WaitForSeconds(0.3f);
                bool wood = id == "parede_madeira";
                Expect(wood ? burns.Count == 1 && burns[0].target == built : burns.Count == 0, $"{id}: {burns.Count} queimaduras, vida {built.health.Value:0.0}/{piece.maxHealth:0}");
                if (wood)
                {
                    float before = built.health.Value;
                    yield return new WaitForSeconds(4.5f);
                    float after = built != null ? built.health.Value : 0f;
                    Expect(!alive || before - after > 1f && before - after < 60f, $"parede de madeira 4,5 s depois: {before:0.0} -> {after:0.0}");
                }
                if (built != null) built.NetworkObject.Despawn(true);
                yield return null;
            }
            Fire.igniteTarget -= onTarget;
            Fire.igniteArea -= onArea;
            if (alive) yield return BurnCreature(player);
        }

        static IEnumerator BurnCreature(PlayerAgent player)
        {
            yield return Stage(player);
            foreach (int count in new[] { 1, 3 })
            {
                Enemy enemy = Game.enemies.ServerSpawn("mumia", OnStage(0f, 0f, 14f), 60f);
                yield return Equip(player, "awp", "mod_bala_fogo");
                Handling saved = Steady(player.weapon.heldWeapon);
                float burned = 0f;
                for (int i = 0; i < count; i++)
                {
                    yield return Face(player, enemy.transform.position + Vector3.up * 1.1f, 0.5f);
                    yield return Trigger(player);
                    yield return new WaitForSeconds(0.25f);
                    float last = enemy.health.Value;
                    float until = Time.time + (i == count - 1 ? 6f : 0.8f);
                    while (Time.time < until && enemy.isAlive)
                    {
                        burned += Mathf.Max(0f, last - enemy.health.Value);
                        last = enemy.health.Value;
                        if (i == 0 && pilot.Once("w5Burning" + count)) pilot.DroneShot("f_criatura_queimando_" + count, OnStage(4f, 2f, 9f), enemy.transform.position + Vector3.up, 50f, 300f);
                        yield return null;
                    }
                }
                Restore(player.weapon.heldWeapon, saved);
                Expect(count == 1 ? burned > 15f && burned < 25f : burned > 20f && burned < 40f, $"criatura real com {count} tiros incendiarios: {burned:0.0} de dano de fogo (sem acumular)");
                Game.enemies.ServerKillAll(stagePosition, 80f);
                yield return new WaitForSeconds(0.4f);
            }
        }

        static IEnumerator BusterTest(AutoPilot pilot, PlayerAgent player)
        {
            Vector3 feet = BuildRange(player, 120f);
            Listen(player);
            AimPlate front = Target(feet, 0f, 14f);
            AimPlate middle = Target(feet, 0f, 18f);
            AimPlate back = Target(feet, 0f, 22f);
            AimPlate beside = Target(feet, 0.55f, 30f);
            var all = new[] { front, middle, back, beside };
            yield return new WaitForSeconds(0.6f);
            yield return Equip(player, "megabuster");
            WeaponController weapon = player.weapon;
            pilot.Note(InventoryText.Tooltip(weapon.heldItem, Game.items.Create("megabuster"), TooltipContext.Plain).Replace('\n', '|'));
            yield return Face(player, front.transform.position, 0.8f);
            Picture("m1_parado");
            yield return Trigger(player);
            float fired = Time.time;
            Time.timeScale = 0.12f;
            for (int i = 0; i < 3; i++)
            {
                while (Time.time - fired < 0.012f + i * 0.045f) yield return null;
                Picture("m1_tiro_" + i);
                yield return null;
            }
            Time.timeScale = 1f;
            yield return new WaitForSeconds(0.4f);
            Expect(front.hits == 1 && middle.hits == 0 && Mathf.Abs(front.total - 20f) < 0.6f, $"toque: {front.total:0.0} de dano, atras {middle.hits}");
            for (int level = 1; level <= 2; level++)
            {
                yield return new WaitForSeconds(1.2f);
                yield return Face(player, front.transform.position, 0.4f);
                foreach (AimPlate plate in all) plate.Clear();
                GameInput.simulatedFireFrame = Time.frameCount;
                wantFire = true;
                float hold = Time.time + (level == 1 ? 0.75f : 1.55f);
                while (Time.time < hold) yield return null;
                float light = front.total;
                int seen = weapon.chargeLevel;
                Picture("m1_carga_" + level);
                foreach (AimPlate plate in all) plate.Clear();
                int before = shots;
                wantFire = false;
                while (shots == before && Time.time < hold + 0.5f) yield return null;
                fired = Time.time;
                Time.timeScale = 0.12f;
                for (int i = 0; i < 4; i++)
                {
                    while (Time.time - fired < 0.012f + i * 0.045f) yield return null;
                    Picture($"m1_nivel{level}_{i}");
                    yield return null;
                }
                Time.timeScale = 1f;
                yield return new WaitForSeconds(0.6f);
                float expected = 20f * (level == 1 ? 2f : 4f);
                bool pierced = level == 1 ? middle.hits == 1 && back.hits == 0 : middle.hits == 1 && back.hits == 1;
                Expect(seen == level && Mathf.Abs(front.total - expected) < 1f && front.hits == 1 && pierced, $"carga {level}: toque inicial {light:0.0}, tiro {front.total:0.0}, segundo alvo {middle.total:0.0}, terceiro {back.total:0.0}, de raspao {beside.total:0.0}");
            }
            yield return new WaitForSeconds(1.5f);
            foreach (AimPlate plate in all) plate.Clear();
            float start = Time.time;
            float vented = -1f;
            int taps = shots;
            while (Time.time - start < 10f)
            {
                GameInput.simulatedFireFrame = Time.frameCount;
                if (weapon.isVenting && vented < 0f)
                {
                    vented = Time.time - start;
                    yield return new WaitForSeconds(0.25f);
                    Picture("m1_superaqueceu");
                }
                yield return null;
            }
            Expect(vented > 0f && front.total > 200f, $"clicando sem parar 10 s: {shots - taps} tiros, {front.total:0} de dano ({front.total / 10f:0} por segundo), superaqueceu em {vented:0.0} s");
            yield return new WaitForSeconds(2f);
            player.cameraRig.SetThirdPerson(true);
            yield return new WaitForSeconds(0.5f);
            Portrait(player, "m3_parado", new Vector3(1.6f, 0.3f, 1.5f), 44f);
            Picture("m3_camera");
            wantAim = true;
            yield return new WaitForSeconds(0.6f);
            Portrait(player, "m3_mira", new Vector3(1.6f, 0.3f, 1.5f), 44f);
            GameInput.simulatedFireFrame = Time.frameCount;
            wantFire = true;
            yield return new WaitForSeconds(1.6f);
            Portrait(player, "m3_carga", new Vector3(1.6f, 0.3f, 1.8f), 44f);
            Picture("m3_carga_camera");
            wantFire = false;
            yield return null;
            yield return null;
            Portrait(player, "m3_disparo", new Vector3(2.2f, 0.4f, 2.4f), 50f);
            wantAim = false;
            wantMove = Vector2.up;
            yield return new WaitForSeconds(0.5f);
            Portrait(player, "m3_andando", new Vector3(1.6f, 0.3f, 1.5f), 44f);
            wantMove = Vector2.zero;
            player.cameraRig.SetThirdPerson(false);
            yield return DrownedBuster(player);
        }

        static IEnumerator DrownedBuster(PlayerAgent player)
        {
            float sea = Game.terrain.seaLevel;
            Vector3 deep = Vector3.zero;
            for (int i = 0; i < 9000; i++)
            {
                float distance = 200f + i * 0.08f;
                var spot = new Vector3(Mathf.Cos(i * 2.39996f) * distance, sea - 2.5f, Mathf.Sin(i * 2.39996f) * distance);
                if (Game.terrain.GetHeight(spot.x, spot.z) > sea - 7f) continue;
                deep = spot;
                break;
            }
            player.ServerTeleport(deep, 0f);
            yield return new WaitForSeconds(1f);
            bool under = WaterRules.BlocksShot(player);
            int before = shots;
            for (int i = 0; i < 3; i++)
            {
                GameInput.simulatedFireFrame = Time.frameCount;
                wantFire = true;
                yield return new WaitForSeconds(0.3f);
                wantFire = false;
                yield return new WaitForSeconds(0.1f);
            }
            Picture("m4_debaixo_dagua");
            Expect(under && shots == before && !player.weapon.isCharging, $"debaixo d'agua: mergulhado={under}, {shots - before} tiros, carregando={player.weapon.isCharging}");
        }
    }
}
