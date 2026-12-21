using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot5F
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void RegisterStrike()
        {
            Mode("f5Strike", Strike);
            Mode("f5StrikeLook", StrikeLook);
        }

        static AirstrikeSystem air => AirstrikeSystem.instance;

        static IEnumerator Face(Vector3 point)
        {
            Vector3 flat = point - player.transform.position;
            float yaw = Mathf.Atan2(flat.x, flat.z) * Mathf.Rad2Deg;
            player.motor.Teleport(player.transform.position + Vector3.up * 0.05f, yaw);
            yield return new WaitForSeconds(0.4f);
            Vector3 sight = point - player.cameraRig.worldCamera.transform.position;
            float down = Mathf.Atan2(-sight.y, new Vector2(sight.x, sight.z).magnitude) * Mathf.Rad2Deg;
            player.motor.AddRecoil(player.motor.pitch - down, 0f);
            yield return new WaitForSeconds(0.25f);
        }

        static IEnumerator HoldRadio()
        {
            DebugCheats.Give(player, AirstrikeSystem.itemId, 1);
            yield return new WaitForSeconds(0.3f);
            if (AirstrikeRadio.Holds(player.weapon.heldItem)) yield break;
            player.inventory.RequestBindHotbarRpc(4, Game.items.IndexOf(AirstrikeSystem.itemId));
            yield return new WaitForSeconds(0.2f);
            player.inventory.RequestSelectRpc(4);
            yield return new WaitForSeconds(1f);
        }

        static BuildPiece PieceOf(PieceKind kind, BuildTier tier)
        {
            foreach (BuildPiece piece in Game.data.buildCatalog.pieces)
            {
                if (piece != null && piece.kind == kind && piece.tier == tier) return piece;
            }
            return null;
        }

        static StructurePiece Put(PieceKind kind, BuildTier tier, Vector3 position)
        {
            BuildPiece piece = PieceOf(kind, tier);
            return piece == null ? null : Game.building.ServerSpawnFor(piece, position, Quaternion.identity, player);
        }

        static IEnumerator Strike()
        {
            Check(air != null, "AirstrikeSystem pronto");
            if (air == null) yield break;
            Vector3 site = Clearing(0);
            yield return MovePlayer(site + new Vector3(0f, 0f, -34f));
            SetClock(false, 0.4f);
            Check(air.ServerCall(player, site) != null, "sem o rádio na mão: recusado");
            yield return HoldRadio();
            Check(AirstrikeRadio.Holds(player.weapon.heldItem), "rádio na mão pela tecla 5");
            yield return Face(site);
            yield return new WaitForSeconds(0.3f);
            pilot.Shot("mira_ok");
            float off = Vector3.Distance(AirstrikeRadio.target, site);
            Check(AirstrikeRadio.isValid && off < 6f, $"círculo segue a mira: {off:0.0} m do ponto");
            Check(!string.IsNullOrEmpty(AirstrikeRadio.prompt), "aviso na tela: " + AirstrikeRadio.prompt);
            Vector3 far = player.transform.position + Vector3.forward * 200f;
            Check(air.ServerCall(player, far) != null, "servidor recusa alvo a 200 m");
            if (Game.pois.TryFind(PoiKind.Trader, out PoiInfo trader))
            {
                string reason = StrikePlan.Blocked(trader.position);
                Check(reason != null && StrikePlan.Blocked(trader.position + new Vector3(Game.pois.safeZoneRadius + 25f, 0f, 0f)) == null, "zona segura bloqueada: " + reason);
            }
            StructurePiece stone = Put(PieceKind.Foundation, BuildTier.Stone, site);
            StructurePiece metal = Put(PieceKind.Foundation, BuildTier.Metal, site + new Vector3(0f, 0f, 9f));
            float stoneBefore = stone != null ? stone.health.Value : 0f;
            float metalBefore = metal != null ? metal.health.Value : 0f;
            Enemy enemy = Game.enemies.ServerSpawn("gosma", site + new Vector3(4f, 0.4f, 3f), 1f);
            bool spawned = enemy != null;
            BossBase boss = Game.bosses != null ? Game.bosses.ServerSpawnDebug(string.Empty, site + new Vector3(-5f, 0.5f, -3f)) : null;
            yield return new WaitForSeconds(1.5f);
            float bossBefore = boss != null ? boss.health.Value : 0f;
            yield return Face(site);
            GameInput.simulatedFireFrame = Time.frameCount;
            yield return new WaitForSeconds(0.25f);
            Check(player.weapon.useProgress01 > 0f, "chamando pelo rádio");
            Check(air.IsBusy(player.OwnerClientId), "um ataque por vez: ocupado durante a chamada");
            pilot.Shot("chamando");
            float begin = Time.time;
            while (air.strikes.Count == 0 && Time.time - begin < 4f) yield return null;
            Check(air.strikes.Count == 1 && player.inventory.ServerCount(Game.items.IndexOf(AirstrikeSystem.itemId)) == 0, "ataque lançado e rádio gasto");
            float called = Time.time;
            DebugCheats.Give(player, AirstrikeSystem.itemId, 1);
            yield return new WaitForSeconds(0.6f);
            player.inventory.RequestSelectRpc(4);
            yield return new WaitForSeconds(0.6f);
            Check(air.ServerCall(player, site) != null, "segundo ataque do mesmo jogador recusado");
            float firstBlast = 0f;
            int blasts = 0;
            float slowest = 1000f;
            int fires0 = fires.grounds.Count;
            while (Time.time - called < StrikePlan.lastImpact + 1f)
            {
                yield return null;
                if (Time.time - called > StrikePlan.firstImpact) slowest = Mathf.Min(slowest, 1f / Mathf.Max(0.0001f, Time.unscaledDeltaTime));
                if (fires.grounds.Count > fires0 && firstBlast <= 0f) firstBlast = Time.time - called;
                blasts = Mathf.Max(blasts, fires.grounds.Count - fires0);
            }
            Check(firstBlast > 4.5f && firstBlast < 7.5f, $"primeira bomba {firstBlast:0.0} s depois da chamada");
            pilot.Note($"marcas e focos no chão {blasts}, pior quadro do bombardeio {slowest:0} fps");
            Check(spawned && (enemy == null || !enemy.isAlive), "criatura no meio do círculo morreu");
            if (stone != null || stoneBefore > 0f) Check(stone == null || !stone.isAlive || stoneBefore - stone.health.Value > 380f, $"pedra no centro: {stoneBefore:0} -> {(stone != null && stone.isAlive ? stone.health.Value : 0f):0}");
            if (metal != null || metalBefore > 0f) pilot.Note($"metal a 9 m do centro: {metalBefore:0} -> {(metal != null && metal.isAlive ? metal.health.Value : 0f):0}");
            if (boss != null)
            {
                float lost = bossBefore - boss.health.Value;
                float cap = boss.maxHealthValue.Value * air.bossShare;
                Check(lost > 0f && lost <= cap + 40f, $"chefe perdeu {lost:0} (limite {cap:0} de {boss.maxHealthValue.Value:0})");
                boss.NetworkObject.Despawn(true);
            }
            yield return new WaitForSeconds(StrikePlan.endTime - StrikePlan.lastImpact);
            Check(air.strikes.Count == 0, "ataque encerrado");
            foreach (ShopCatalog shop in Game.data.shops)
            {
                bool sold = false;
                foreach (ShopEntry entry in shop.entries) sold |= entry.item != null && entry.item.id == AirstrikeSystem.itemId && entry.price == 3500;
                Check(sold, shop.traderName + " vende o rádio por 3500");
            }
        }

        static IEnumerator StrikeLook()
        {
            Vector3 site = Clearing(int.Parse(Option("-f5Site", "0")));
            string[] periods = Option("-f5Periods", "dia,noite").Split(',');
            foreach (string period in periods)
            {
                bool night = period == "noite";
                SetClock(night, night ? 0.4f : period == "tarde" ? 0.93f : 0.4f);
                yield return MovePlayer(site + new Vector3(3f, 0f, -38f));
                yield return new WaitForSeconds(night ? 5f : 1.5f);
                yield return HoldRadio();
                yield return Face(site);
                pilot.Shot(period + "_mira");
                yield return new WaitForSeconds(0.3f);
                if (Game.pois.TryFind(PoiKind.Trader, out PoiInfo trader) && period == periods[0])
                {
                    Vector3 way = OpenSide(trader.position, Game.pois.safeZoneRadius + 26f, 1.7f) - trader.position;
                    way.y = 0f;
                    yield return MovePlayer(trader.position + way);
                    yield return Face(Grounded(trader.position + way * 0.55f));
                    pilot.Shot("mira_proibida");
                    Check(!AirstrikeRadio.isValid, "círculo vermelho perto do comerciante: " + AirstrikeRadio.prompt);
                    yield return new WaitForSeconds(0.3f);
                    yield return MovePlayer(site + new Vector3(3f, 0f, -38f));
                    yield return Face(site);
                }
                yield return Face(site + Vector3.up * 6f);
                player.model.gameObject.SetActive(false);
                Vector3 eyeSpot = player.transform.position + new Vector3(0f, 2.2f, 0f);
                StrikeData strike = air.ServerLaunch(player.OwnerClientId, player.transform.position, site);
                Vector3 forward = StrikePlan.Forward(strike);
                Vector3 side = new Vector3(forward.z, 0f, -forward.x);
                Vector3 wide = Grounded(site - forward * 66f + side * 40f) + Vector3.up * 15f;
                float[] times = { 1.2f, 3f, 4.2f, 4.9f, 5.4f, 5.8f, 5.95f, 6.15f, 6.4f, 6.7f, 7f, 7.4f, 7.9f, 8.6f, 9.6f, 11.5f, 14f, 18f };
                for (int i = 0; i < times.Length; i++)
                {
                    while (air.clock - strike.time < times[i]) yield return null;
                    yield return new WaitForEndOfFrame();
                    int stamp = Mathf.RoundToInt(times[i] * 100f);
                    StrikePlan.Plane(strike, 0, times[i], out Vector3 plane, out Quaternion _);
                    Vector3 aim = times[i] < 5.6f ? Vector3.Lerp(plane, site + Vector3.up * 14f, 0.45f) : site + Vector3.up * 16f;
                    Snap($"{period}_jogador_{stamp:0000}", eyeSpot, Vector3.Lerp(site + Vector3.up * 8f, plane, times[i] < 5.6f ? 0.5f : 0.12f), 70f);
                    Snap($"{period}_longe_{stamp:0000}", wide, aim, 62f);
                    if (i == 3 || i == 5) Snap($"{period}_aviao_{stamp:0000}", plane - forward * 24f + side * 20f + Vector3.up * 5f, plane + side * 4f, 48f);
                }
                Develop();
                player.model.gameObject.SetActive(true);
                fires.ServerExtinguishAll();
                yield return new WaitForSeconds(2f);
            }
        }
    }
}
