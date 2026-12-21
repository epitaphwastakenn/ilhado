using System.Collections;
using UnityEngine;

namespace Ilhado
{
    public partial class WaterRunner
    {
        bool rise;

        static float Flat(Vector3 value) => new Vector2(value.x, value.z).magnitude;

        Vector3 DeepSpot(float depth, int order)
        {
            Shore shore = FindShore(order, false);
            Vector3 best = shore.edge + shore.seaward * 40f;
            float score = float.MaxValue;
            float limit = Game.terrain.boundaryRadius - 24f;
            for (int k = 0; k < 180; k++)
            {
                Vector3 outward = Quaternion.Euler(0f, k * 2f, 0f) * Vector3.forward;
                for (float reach = limit; reach > 300f; reach -= 4f)
                {
                    Vector3 point = outward * reach;
                    float below = Game.terrain.seaLevel - Ground(point);
                    if (below < 0.5f) break;
                    float miss = Mathf.Abs(below - depth) * 30f + Vector3.Distance(point, shore.edge) * 0.1f;
                    if (miss >= score) continue;
                    score = miss;
                    best = new Vector3(point.x, Game.terrain.seaLevel, point.z);
                }
            }
            return best;
        }

        IEnumerator Drop(Vector3 point, float height, float yaw)
        {
            Still();
            point.y = Game.terrain.seaLevel + height;
            player.ServerTeleport(point, yaw);
            yield return new WaitForSeconds(0.25f);
        }

        IEnumerator Surface()
        {
            Still();
            rise = true;
            float start = Time.time;
            while (motor.isDiving && Time.time - start < 9f) yield return null;
            rise = false;
        }

        IEnumerator DiveTest()
        {
            if (player.cameraRig.isThirdPerson) GameInput.SimulatePress(GameButton.Perspective);
            var breath = player.GetComponent<PlayerBreath>();
            Vector3 deep = DeepSpot(7.5f, 0);
            float yaw = YawOf(FindShore(0, false).seaward);
            pilot.Note($"mar a {Ground(deep):F1} m, mapa da agua em {Game.terrain.waterMilliseconds:F0} ms");
            Clock(11f);
            yield return Drop(deep, -1.2f, yaw);
            yield return new WaitForSeconds(2.5f);
            float eye = player.eyePosition.y - WaterSurface.HeightAt(player.transform.position);
            Check("boia na superficie", motor.isSwimming && !motor.isDiving && Mathf.Abs(eye - motor.floatEyeHeight) < 0.12f, $"olho {eye:F2} m acima da onda, nadando={motor.isSwimming}");
            float swing = 0f;
            float low = 99f;
            float high = -99f;
            bool steady = true;
            for (float t = 0f; t < 8f; t += Time.deltaTime)
            {
                steady &= motor.isSwimming && !motor.isDiving;
                low = Mathf.Min(low, player.eyePosition.y);
                high = Mathf.Max(high, player.eyePosition.y);
                swing = Mathf.Max(swing, Mathf.Abs(player.eyePosition.y - WaterSurface.HeightAt(player.transform.position) - motor.floatEyeHeight));
                yield return null;
            }
            Check("acompanha a ondulacao", steady && swing < 0.16f && high - low > 0.05f, $"sobe e desce {high - low:F2} m com a onda em 8 s, erro maximo {swing:F2} m, sempre boiando={steady}");
            yield return MoveTest(yaw);
            yield return BreathTest(breath, yaw);
            yield return DrownTest(breath);
            yield return GunTest(yaw);
            yield return MeleeTest(yaw);
            yield return FallTest(deep, yaw);
            yield return ItemTest(deep);
            yield return BulletTest(deep);
            yield return BeachExit(yaw);
            yield return FollowTest();
        }

        IEnumerator MoveTest(float yaw)
        {
            Look(yaw, 55f);
            move = Vector2.up;
            yield return new WaitForSeconds(2.2f);
            float depth = motor.eyeDepth;
            Check("olhar para baixo e avancar mergulha", motor.isDiving && depth > 2f, $"profundidade {depth:F1} m em 2,2 s, velocidade {motor.velocity.magnitude:F1} m/s, capsula {player.GetComponent<CharacterController>().height:F2} m");
            Still();
            yield return new WaitForSeconds(0.8f);
            float hover = motor.eyeDepth;
            yield return new WaitForSeconds(2.5f);
            Check("paira parado debaixo d'agua", Mathf.Abs(motor.eyeDepth - hover) < 0.35f && motor.isDiving, $"variou {motor.eyeDepth - hover:F2} m em 2,5 s");
            crouch = true;
            float wait = Time.time + 9f;
            while (Time.time < wait && player.transform.position.y - Ground(player.transform.position) > 0.12f) yield return null;
            float gap = player.transform.position.y - Ground(player.transform.position);
            crouch = false;
            Check("agachar desce ate o fundo", gap < 0.15f, $"pes a {gap:F2} m do fundo, olho a {motor.eyeDepth:F1} m da superficie");
            var ear = player.cameraRig.worldCamera.GetComponent<UnderwaterView>();
            bool hears = SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null && ear != null;
            float cutoff = hears && ear.filter.enabled ? ear.filter.cutoffFrequency : 22000f;
            Look(yaw + 90f, 0f);
            move = Vector2.up;
            Vector3 from = player.transform.position;
            yield return new WaitForSeconds(2f);
            Check("nada na horizontal rente ao fundo", motor.isDiving && Flat(player.transform.position - from) > 4f, $"andou {Flat(player.transform.position - from):F1} m em 2 s");
            float start = Time.time;
            float below = motor.eyeDepth;
            yield return Surface();
            float climb = Time.time - start;
            yield return new WaitForSeconds(1.2f);
            if (hears) Check("som abafado debaixo d'agua", cutoff < 1000f && !ear.filter.enabled, $"corte {cutoff:F0} Hz no fundo, filtro ligado na superficie={ear.filter.enabled}");
            Check("pular sobe a superficie", !motor.isDiving && motor.isSwimming && motor.eyeDepth < 0f, $"{below:F1} m em {climb:F1} s, olho {-motor.eyeDepth:F2} m fora d'agua");
        }

        IEnumerator BreathTest(PlayerBreath breath, float yaw)
        {
            Look(yaw, 60f);
            move = Vector2.up;
            yield return new WaitUntil(() => motor.isDiving && motor.eyeDepth > 0.5f);
            Still();
            float air = breath.serverAir;
            yield return new WaitForSeconds(5f);
            float used = air - breath.serverAir;
            Check("folego gasta em 40 s", Mathf.Abs(used - 5f / breath.holdSeconds) < 0.012f, $"gastou {used * 100f:F1}% em 5 s, painel mostra {breath.breath01 * 100f:F0}%");
        }

        IEnumerator DrownTest(PlayerBreath breath)
        {
            float hold = breath.holdSeconds;
            breath.holdSeconds = 1.2f;
            player.vitals.godMode = false;
            player.vitals.ServerHeal(500f);
            float health = player.vitals.health.Value;
            yield return new WaitForSeconds(4.6f);
            float lost = health - player.vitals.health.Value;
            string cause = DamageSystem.Describe(new DamageInfo(1f, Vector3.zero, Vector3.zero, DamageSource.Drown));
            Check("sem ar perde vida", lost >= 15.9f && lost <= 32.1f, $"perdeu {lost:F0} de vida em ~3,4 s sem ar, causa=\"{cause}\"");
            yield return Shot("m10_afogando");
            breath.holdSeconds = hold;
            player.vitals.godMode = true;
            yield return Surface();
            float start = Time.time;
            while (breath.serverAir < 1f && Time.time - start < 8f) yield return null;
            Check("recupera o folego fora d'agua", breath.serverAir >= 1f, $"cheio em {Time.time - start:F1} s");
            player.vitals.ServerHeal(500f);
        }

        IEnumerator GunTest(float yaw)
        {
            DebugCheats.Give(player, "fuzil_ak", 1);
            DebugCheats.Give(player, "municao_762", 90);
            yield return new WaitForSeconds(0.6f);
            pilot.EquipAll(player);
            yield return new WaitForSeconds(0.5f);
            GameInput.SimulatePress(GameButton.Hotbar1);
            yield return new WaitForSeconds(1.2f);
            GameInput.SimulatePress(GameButton.Reload);
            yield return new WaitForSeconds(4f);
            int before = player.weapon.ammoInMagazine;
            Look(yaw, 50f);
            move = Vector2.up;
            yield return new WaitUntil(() => motor.isDiving && motor.eyeDepth > 0.6f);
            Still();
            Look(yaw, 0f);
            fire = true;
            yield return new WaitForSeconds(0.8f);
            yield return Shot("m20_arma_molhada");
            fire = false;
            int under = player.weapon.ammoInMagazine;
            yield return Surface();
            yield return new WaitForSeconds(0.8f);
            fire = true;
            yield return new WaitForSeconds(0.6f);
            fire = false;
            yield return new WaitForSeconds(0.3f);
            int above = player.weapon.ammoInMagazine;
            Check("arma de fogo nao dispara submersa", before > 0 && under == before && above < before, $"pente {before} -> submerso {under} -> na superficie {above} ({player.weapon.heldItem?.id})");
            GameInput.SimulatePress(GameButton.Hotbar9);
            yield return new WaitForSeconds(0.4f);
        }

        IEnumerator MeleeTest(float yaw)
        {
            DebugCheats.Give(player, "machado", 1);
            yield return new WaitForSeconds(0.6f);
            pilot.EquipAll(player);
            yield return new WaitForSeconds(0.5f);
            for (int i = 0; i < 9 && player.weapon.heldItem?.id != "machado"; i++)
            {
                GameInput.SimulatePress((GameButton)((int)GameButton.Hotbar1 + i));
                yield return new WaitForSeconds(0.35f);
            }
            Look(yaw, 50f);
            move = Vector2.up;
            yield return new WaitUntil(() => motor.isDiving && motor.eyeDepth > 1.2f);
            Still();
            Look(yaw, 0f);
            yield return new WaitForSeconds(1f);
            Enemy target = Game.enemies.ServerSpawn("mumia", player.transform.position, 1f);
            if (target == null) yield break;
            target.enabled = false;
            target.transform.position = player.eyePosition + Quaternion.Euler(0f, yaw, 0f) * Vector3.forward * 1.3f + Vector3.down * target.height * 0.55f;
            Physics.SyncTransforms();
            yield return null;
            float health = target.health.Value;
            fire = true;
            yield return new WaitForSeconds(1.4f);
            fire = false;
            float lost = target != null ? health - target.health.Value : health;
            Check("golpe corpo a corpo funciona submerso", motor.isDiving && lost > 1f, $"{player.weapon.heldItem?.id} tirou {lost:F0} de vida a {motor.eyeDepth:F1} m de fundo");
            if (target != null && target.IsSpawned) target.NetworkObject.Despawn(true);
            GameInput.SimulatePress(GameButton.Hotbar9);
            yield return Surface();
        }

        IEnumerator FallTest(Vector3 deep, float yaw)
        {
            player.vitals.ServerHeal(500f);
            yield return new WaitForSeconds(0.2f);
            player.vitals.godMode = false;
            float health = player.vitals.health.Value;
            yield return Drop(deep, 24f, yaw);
            float deepest = 0f;
            float speed = 0f;
            float start = Time.time;
            float entered = -1f;
            float back = -1f;
            while (Time.time - start < 11f)
            {
                speed = Mathf.Max(speed, -motor.velocity.y);
                if (motor.isSwimming && entered < 0f) entered = Time.time;
                deepest = Mathf.Max(deepest, motor.eyeDepth);
                if (entered > 0f && Time.time - entered > 0.6f && !motor.isDiving && motor.eyeDepth < 0.05f)
                {
                    back = Time.time - entered;
                    break;
                }
                yield return null;
            }
            float lost = health - player.vitals.health.Value;
            Check("cair do alto em agua funda", lost < 0.5f && deepest > 0.8f && back > 0f, $"queda de 24 m a {speed:F0} m/s, afundou {deepest:F1} m, voltou sozinho em {back:F1} s, perdeu {lost:F0} de vida");
            player.vitals.godMode = true;
        }

        IEnumerator ItemTest(Vector3 deep)
        {
            WorldItem wood = WorldItem.ServerSpawn(Game.items.Create("madeira", 5), deep + Vector3.up);
            WorldItem metal = WorldItem.ServerSpawn(Game.items.Create("metal", 5), deep + new Vector3(3f, 1f, 0f));
            yield return new WaitForSeconds(1f);
            float woodAt = wood != null ? wood.transform.position.y : -99f;
            float metalAt = metal != null ? metal.transform.position.y : 99f;
            float bottom = metal != null ? Ground(metal.transform.position) : 0f;
            Check("madeira boia e metal afunda", Mathf.Abs(woodAt + 0.05f) < 0.12f && Mathf.Abs(metalAt - bottom) < 0.2f, $"madeira em {woodAt:F2} m, metal em {metalAt:F2} m (fundo {bottom:F2} m)");
            if (wood != null) wood.ServerDespawn();
            if (metal != null) metal.ServerDespawn();
        }

        IEnumerator BulletTest(Vector3 deep)
        {
            float dry = 0f;
            float wet = 0f;
            ItemDefinition rifle = Game.items.Find("fuzil_ak");
            for (int pass = 0; pass < 2; pass++)
            {
                Vector3 at = pass == 0 ? new Vector3(deep.x, 40f, deep.z) : new Vector3(deep.x, -3.4f, deep.z);
                Enemy target = Game.enemies.ServerSpawn("mumia", at, 1f);
                if (target == null) yield break;
                target.enabled = false;
                if (pass == 1) target.transform.position = at;
                Vector3 center = target.transform.position + Vector3.up * target.height * 0.5f;
                float health = target.health.Value;
                var spec = new ProjectileSpec { origin = center + Vector3.up * (pass == 0 ? 4f : 5.5f), velocity = Vector3.down * 300f, range = 100f, damage = 40f, headshotMultiplier = 1f, structureMultiplier = 1f, ownerClientId = player.OwnerClientId, attackerKind = AttackerKind.Player, weaponItem = Game.items.IndexOf(rifle), hitscan = true };
                Physics.SyncTransforms();
                Game.projectiles.SpawnServer(spec);
                yield return null;
                float lost = target != null ? health - target.health.Value : health;
                if (pass == 0) dry = lost;
                else wet = lost;
                if (target != null && target.IsSpawned) target.NetworkObject.Despawn(true);
                yield return new WaitForSeconds(0.2f);
            }
            Check("bala perde forca na agua", dry > 1f && wet > 0f && wet < dry * 0.7f, $"dano no ar {dry:F0}, com o alvo a ~2,5 m de fundo {wet:F0}");
        }

        IEnumerator BeachExit(float yaw)
        {
            Shore shore = FindShore(0, false);
            yield return Drop(shore.edge + shore.seaward * 26f, -1.2f, yaw + 180f);
            yield return new WaitForSeconds(1f);
            Look(yaw + 180f, 40f);
            move = Vector2.up;
            yield return new WaitForSeconds(0.8f);
            Look(yaw + 180f, 0f);
            float start = Time.time;
            float jump = 0f;
            float last = player.eyePosition.y;
            while (Time.time - start < 16f && (motor.isSwimming || player.transform.position.y < Game.terrain.seaLevel - 0.3f))
            {
                yield return null;
                float now = player.eyePosition.y;
                jump = Mathf.Max(jump, Mathf.Abs(now - last) / Mathf.Max(0.001f, Time.deltaTime));
                last = now;
            }
            float took = Time.time - start;
            Still();
            yield return new WaitForSeconds(0.4f);
            Check("sai andando pela praia", !motor.isSwimming && !motor.isDiving && motor.isGrounded && jump < 6f && took < 15f, $"em {took:F1} s, altura do corpo {player.GetComponent<CharacterController>().height:F2} m, olho sobe no maximo a {jump:F1} m/s");
        }

        IEnumerator DiveShots()
        {
            if (player.cameraRig.isThirdPerson) GameInput.SimulatePress(GameButton.Perspective);
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = -1;
            float[] hours = { 11f, 16.6f, 23f };
            string[] names = { "dia", "tarde", "noite" };
            float[] depths = { 2.6f, 4.4f, 7f };
            for (int k = 0; k < hours.Length; k++)
            {
                Clock(hours[k]);
                float yaw = YawOf(FindShore(k % 2, false).seaward);
                if (k == 2) yield return new WaitForSeconds(5f);
                for (int i = 0; i < depths.Length; i++)
                {
                    yield return Drop(DeepSpot(depths[i], k % 2), -depths[i] + 0.55f, yaw + 60f);
                    crouch = true;
                    yield return new WaitForSeconds(0.9f);
                    crouch = false;
                    Look(yaw + 60f, 8f);
                    yield return new WaitForSeconds(0.7f);
                    yield return Shot($"f{k}{i}a_{names[k]}_fundo");
                    Look(yaw + 200f, -28f);
                    yield return new WaitForSeconds(0.3f);
                    yield return Shot($"f{k}{i}b_{names[k]}_acima");
                    if (k != 2 || i != 1) continue;
                    player.flashlight.Value = true;
                    Look(yaw + 60f, 14f);
                    yield return new WaitForSeconds(0.6f);
                    yield return Shot("f29_noite_lanterna");
                    yield return null;
                    player.flashlight.Value = false;
                }
            }
            Clock(12f);
            float along = YawOf(FindShore(0, false).seaward) + 90f;
            yield return Drop(DeepSpot(2.6f, 0), -1.5f, along);
            yield return new WaitForSeconds(1.8f);
            Look(along, 4f);
            for (int i = 0; i < 6; i++)
            {
                yield return Shot($"f3{i}_linha_dagua");
                yield return new WaitForSeconds(0.3f);
            }
        }
    }
}
