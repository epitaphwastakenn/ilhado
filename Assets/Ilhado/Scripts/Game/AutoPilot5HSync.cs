using System.Collections;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public partial class WaterRunner
    {
        static PlayerAgent Other(PlayerAgent self)
        {
            foreach (PlayerAgent candidate in Game.players)
            {
                if (candidate != null && candidate != self) return candidate;
            }
            return null;
        }

        IEnumerator SyncHost()
        {
            float start = Time.time;
            while (Other(player) == null && Time.time - start < 80f) yield return null;
            PlayerAgent other = Other(player);
            if (other == null)
            {
                Check("cliente entrou", false, "ninguem entrou");
                yield break;
            }
            var breath = other.GetComponent<PlayerBreath>();
            var body = other.GetComponent<CharacterController>();
            Vector3 deep = DeepSpot(6f, 0);
            StartCoroutine(Tide(deep));
            WorldItem wood = WorldItem.ServerSpawn(Game.items.Create("madeira", 5), deep + new Vector3(2f, 1f, 0f));
            WorldItem metal = WorldItem.ServerSpawn(Game.items.Create("metal", 5), deep + new Vector3(-2f, 1f, 0f));
            float deepest = 0f;
            float low = 9f;
            float air = 1f;
            float strokes = 0f;
            float last = 0f;
            float health = 100f;
            bool swam = false;
            bool dove = false;
            bool headOk = false;
            float end = Time.time + 34f;
            while (Time.time < end && other != null)
            {
                PlayerMotor remote = other.motor;
                swam |= remote.isSwimming && !remote.isDiving;
                if (remote.isDiving)
                {
                    dove = true;
                    deepest = Mathf.Max(deepest, remote.eyeDepth);
                    low = Mathf.Min(low, body.height);
                    strokes += Mathf.Repeat(remote.strokePhase - last, 1f);
                    Physics.SyncTransforms();
                    Vector3 head = remote.HeadCenter();
                    if (Physics.Raycast(head + other.transform.right * 3f, -other.transform.right, out RaycastHit hit, 4f, Layers.playerMask, QueryTriggerInteraction.Ignore) && hit.collider.GetComponentInParent<PlayerAgent>() == other) headOk |= DamageSystem.IsHeadshot(other.vitals, hit.point);
                }
                last = remote.strokePhase;
                air = Mathf.Min(air, breath.serverAir);
                if (air < 0.72f) breath.holdSeconds = 1f;
                if (health < 88f) breath.holdSeconds = 40f;
                health = Mathf.Min(health, other.vitals.health.Value);
                yield return null;
            }
            Check("servidor ve o cliente nadar e mergulhar", swam && dove && deepest > 2.5f && low < 1f, $"nadou={swam} mergulhou={dove}, olho a {deepest:F1} m, capsula {low:F2} m");
            Check("servidor ve as bracadas", strokes > 1.5f, $"{strokes:F1} ciclos de nado");
            Check("tiro na cabeca do mergulhador", headOk, $"acertou={headOk}");
            Check("servidor conta o folego do cliente", air < 0.05f, $"minimo {air * 100f:F0}%");
            Check("cliente se afoga no servidor", health < 93f && health > 40f, $"vida minima {health:F0}");
            if (wood != null) wood.ServerDespawn();
            if (metal != null) metal.ServerDespawn();
            float patience = Time.time + 25f;
            while (Other(player) != null && Time.time < patience) yield return null;
        }

        IEnumerator SyncClient()
        {
            yield return new WaitForSeconds(1f);
            Vector3 deep = DeepSpot(6f, 0);
            StartCoroutine(Tide(deep));
            float yaw = YawOf(FindShore(0, false).seaward);
            motor.Teleport(new Vector3(deep.x, -1.2f, deep.z), yaw);
            yield return new WaitForSeconds(2.5f);
            Check("cliente boia", motor.isSwimming && !motor.isDiving, $"olho {-motor.eyeDepth:F2} m acima da onda");
            int items = 0;
            string where = string.Empty;
            foreach (WorldItem item in FindObjectsByType<WorldItem>())
            {
                if (Flat(item.transform.position - deep) > 4f) continue;
                items++;
                where += $" {item.stack.Value.definition?.id}={item.transform.position.y:F2}";
            }
            Check("cliente ve os itens na agua", items == 2, $"{items} itens:{where}");
            Look(yaw, 55f);
            move = Vector2.up;
            yield return new WaitForSeconds(2.4f);
            Look(yaw + 90f, 0f);
            yield return new WaitForSeconds(3f);
            Check("cliente mergulha", motor.isDiving && motor.eyeDepth > 2f, $"olho a {motor.eyeDepth:F1} m, {motor.velocity.magnitude:F1} m/s");
            Still();
            var breath = player.GetComponent<PlayerBreath>();
            float full = player.vitals.health.Value;
            float wait = Time.time + 20f;
            while (player.vitals.health.Value > full - 7f && Time.time < wait) yield return null;
            Check("cliente ve o folego acabar", breath.breath01 < 0.1f && player.vitals.health.Value < full, $"folego {breath.breath01 * 100f:F0}%, vida {player.vitals.health.Value:F0}");
            yield return Surface();
            float back = Time.time;
            while (breath.breath01 < 0.99f && Time.time - back < 9f) yield return null;
            Check("cliente respira de novo", breath.breath01 >= 0.99f, $"cheio em {Time.time - back:F1} s");
        }

        IEnumerator Tide(Vector3 spot)
        {
            double next = System.Math.Ceiling(NetworkManager.Singleton.ServerTime.Time / 5.0) * 5.0;
            for (int i = 0; i < 6; i++)
            {
                while (NetworkManager.Singleton.ServerTime.Time < next) yield return null;
                pilot.Note($"MARE t={next:F0} altura={WaterSurface.HeightAt(spot):F2} quebra={WaterSurface.BreakerPhase(spot.x, spot.z):F2}");
                next += 5.0;
            }
        }

        IEnumerator FollowTest()
        {
            Shore shore = FindShore(0, false);
            float yaw = YawOf(shore.seaward);
            Vector3 water = shore.edge + shore.seaward * 30f;
            yield return Drop(water, -1.2f, yaw + 180f);
            Enemy chaser = Game.enemies.ServerSpawn("mumia", shore.edge - shore.seaward * 5f, 1f);
            if (chaser == null)
            {
                Check("inimigo nao entra no fundo", false, "nao nasceu");
                yield break;
            }
            chaser.aggroRange = 60f;
            Vector3 from = chaser.transform.position;
            float wet = 0f;
            float close = 99f;
            float end = Time.time + 9f;
            while (Time.time < end && chaser != null)
            {
                wet = Mathf.Max(wet, Game.terrain.seaLevel - Ground(chaser.transform.position));
                close = Mathf.Min(close, Flat(chaser.transform.position - player.transform.position));
                yield return null;
            }
            float moved = chaser != null ? Flat(chaser.transform.position - from) : 0f;
            Check("inimigo nao entra no fundo", wet < 1.25f && moved > 2f && close > 3f, $"andou {moved:F1} m ate a beira, fundo maximo sob ele {wet:F2} m, chegou a {close:F1} m do nadador");
            if (chaser != null && chaser.IsSpawned) chaser.NetworkObject.Despawn(true);
        }

        Vector3 Patch(uint salt, float scale, float depth)
        {
            Vector3 best = DeepSpot(depth, 0);
            float score = 0f;
            float limit = Game.terrain.boundaryRadius - 20f;
            Vector3 shore = FindShore(0, false).edge;
            for (float x = -limit; x < limit; x += 6f)
            {
                for (float z = -limit; z < limit; z += 6f)
                {
                    if (x * x + z * z > limit * limit) continue;
                    float below = Game.terrain.seaLevel - Game.terrain.GetHeight(x, z);
                    if (Mathf.Abs(below - depth) > 0.8f || WaterSystem.FreshAt(WaterSurface.map.Sample(x, z).open) > 0.4f) continue;
                    float value = SeaLife.Noise(x * scale, z * scale, salt) - Vector3.Distance(new Vector3(x, 0f, z), shore) * 0.0002f;
                    if (value <= score) continue;
                    score = value;
                    best = new Vector3(x, Game.terrain.seaLevel, z);
                }
            }
            return best;
        }

        IEnumerator LifeShots()
        {
            if (player.cameraRig.isThirdPerson) GameInput.SimulatePress(GameButton.Perspective);
            Clock(11f);
            var life = FindAnyObjectByType<SeaLife>();
            Vector3 reef = Patch(31, 0.075f, 4.2f);
            Vector3 meadow = Patch(47, 0.058f, 3.6f);
            Vector3[] spots = { reef, meadow };
            string[] names = { "recife", "campo" };
            for (int k = 0; k < spots.Length; k++)
            {
                float yaw = YawOf(spots[k]);
                yield return Drop(spots[k] - Quaternion.Euler(0f, yaw, 0f) * Vector3.forward * 5f, Ground(spots[k]) + 1f, yaw);
                crouch = true;
                yield return new WaitForSeconds(1.6f);
                crouch = false;
                yield return new WaitUntil(() => life == null || life.isSettled);
                pilot.Note($"{names[k]}: {(life != null ? life.plantCount : 0)} plantas e corais por perto, {(life != null ? life.drawnCount : 0)} na vista, {(life != null ? life.fishCount : 0)} peixes");
                for (int i = 0; i < 4; i++)
                {
                    Look(yaw + i * 90f, 6f);
                    yield return new WaitForSeconds(0.35f);
                    yield return Shot($"l{k}{i}_{names[k]}");
                }
                if (life != null) life.cullByView = false;
                yield return null;
                Vector3 floor = spots[k];
                floor.y = Ground(floor);
                yield return Drone($"l{k}4_{names[k]}_perto", floor + new Vector3(1.6f, 0.8f, 1.2f), floor + Vector3.up * 0.25f, 70f, 900f);
                yield return Drone($"l{k}5_{names[k]}_alto", floor + new Vector3(7f, 2.6f, 5f), floor, 75f, 900f);
                floor.y = Game.terrain.seaLevel;
                yield return Drone($"l{k}6_{names[k]}_de_fora", floor + new Vector3(6f, 2.4f, 5f), floor, 75f, 900f);
                yield return null;
                if (life != null) life.cullByView = true;
            }
            Vector3 lake = Vector3.zero;
            float deepest = 0f;
            for (float x = -420f; x <= 420f; x += 5f)
            {
                for (float z = -420f; z <= 420f; z += 5f)
                {
                    float below = Game.terrain.seaLevel - Game.terrain.GetHeight(x, z);
                    if (below <= deepest || below > 2.6f || WaterSystem.FreshAt(WaterSurface.map.Sample(x, z).open) < 0.9f) continue;
                    deepest = below;
                    lake = new Vector3(x, 0f, z);
                }
            }
            if (deepest < 1.4f) yield break;
            yield return Drop(lake, -deepest + 0.4f, 30f);
            crouch = true;
            yield return new WaitForSeconds(1.8f);
            crouch = false;
            pilot.Note($"agua doce a {deepest:F1} m: {(life != null ? life.plantCount : 0)} plantas, {(life != null ? life.fishCount : 0)} peixes");
            for (int i = 0; i < 3; i++)
            {
                Look(i * 120f, 4f);
                yield return new WaitForSeconds(0.35f);
                yield return Shot($"l2{i}_agua_doce");
            }
        }
    }
}
