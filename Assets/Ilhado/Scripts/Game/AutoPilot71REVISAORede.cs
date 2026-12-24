using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot71REVISAO
    {
        static PlayerAgent Friend()
        {
            foreach (PlayerAgent agent in Game.players) if (agent != null && agent != player && (!Game.isServer || agent.isIdentified)) return agent;
            return null;
        }

        static IEnumerator Until(System.Func<bool> ready, float limit)
        {
            for (float until = Time.time + limit; Time.time < until && !ready();) yield return null;
        }

        static string LookOf(PlayerAgent agent)
        {
            CharacterModel model = agent != null && agent.avatar != null ? agent.avatar.model : null;
            if (model == null) return "sem modelo";
            CharacterWear wear = model.CurrentWear();
            return $"máscara {wear.mask}, trinca {wear.maskWear}";
        }

        static int CrackOf(PlayerAgent agent)
        {
            CharacterModel model = agent != null && agent.avatar != null ? agent.avatar.model : null;
            if (model == null) return -1;
            CharacterWear wear = model.CurrentWear();
            return wear.mask == 1 ? wear.maskWear : -1;
        }

        static IEnumerator Hosted()
        {
            Quiet();
            player.vitals.godMode = true;
            AutoPilot71NATUREZA.Audit(pilot, Game.terrain);
            Tell($"mapa {pilot.mapNumber}: soma dos assentamentos {AutoPilot71NATUREZA.settled:X8}");
            AutoPilot71MASCARA.Clock(false, 0.4f);
            AutoPilot71MASCARA.FreeStand(24f, 88f, out Vector3 inside);
            player.motor.Teleport(inside, 180f);
            player.inventory.ServerClear();
            yield return AutoPilot71MASCARA.Wear(player, 0.1f);
            yield return Bodies();
            player.motor.Teleport(inside, 180f);
            yield return Until(() => Friend() != null, 150f);
            PlayerAgent guest = Friend();
            Check(guest != null, "convidado entrou depois da máscara já trincada");
            if (guest == null) yield break;
            guest.vitals.godMode = true;
            guest.ServerTeleport(inside + Vector3.back * 2f, 0f);
            Fire.ServerIgniteTarget(player.vitals, 5f, 14f, DamageInfo.noClient);
            yield return Wait(9f);
            FireSystem.instance.ServerExtinguishAll();
            guest.vitals.godMode = false;
            guest.inventory.ServerAdd(GasMask.Used(maskItem, 16f / GasMask.life));
            yield return Until(() => CrackOf(guest) >= 3, 6f);
            Check(CrackOf(guest) == 3, "anfitrião vê o visor trincado do convidado: " + LookOf(guest));
            yield return Wait(1f);
            AutoPilot71MASCARA.Portrait(pilot, guest, "amigo_trincado", 18f, 0.04f, 1.05f, 40f);
            guest.inventory.ServerAdd(GasMask.Used(maskItem, 1f));
            yield return Until(() => !AutoPilot71MASCARA.TryMask(guest, out _) || GasMask.Left(guest.inventory.model.Equipped(EquipSlot.Mask)) > 100f, 30f);
            foreach (float moment in new[] { 0.1f, 0.25f, 0.5f })
            {
                yield return Wait(moment);
                AutoPilot71MASCARA.Portrait(pilot, guest, $"amigo_quebra_{Time.time % 100f:00.00}", 25f, 0.1f, 2.4f, 46f);
            }
            yield return Until(() => AutoPilot71MASCARA.TryMask(guest, out _), 6f);
            float worn = AutoPilot71MASCARA.LeftOf(guest);
            yield return Until(() => CrackOf(guest) == 0, 4f);
            Check(worn > 170f && CrackOf(guest) == 0, $"convidado troca pela reserva no meio da quebra: {worn:0} s, {LookOf(guest)}");
            guest.vitals.godMode = true;
            yield return Wait(3f);
            Enemy third = Game.enemies.ServerSpawn(AltarSystem.GuardiansOf(Game.terrain.biome)[0], inside + Vector3.right * 2.5f, 20f);
            if (third != null) third.enabled = false;
            Fire.ServerIgniteTarget(guest.vitals, 5f, 9f, DamageInfo.noClient);
            Fire.ServerIgniteTarget(player.vitals, 5f, 9f, DamageInfo.noClient);
            if (third != null) Fire.ServerIgniteTarget(third, 5f, 9f, DamageInfo.noClient);
            yield return Wait(2.5f);
            yield return new WaitForEndOfFrame();
            pilot.DroneShot("tres_queimando", inside + new Vector3(4.5f, 1.8f, -3.5f), inside + new Vector3(0.6f, 0.9f, -1f), 55f, 300f);
            Tell($"queimando juntos: {FireSystem.instance.bodies.Count} corpos");
            yield return Wait(1f);
            bool lake = Lake(out Vector3 water);
            if (lake) guest.ServerTeleport(water, 0f);
            float began = Time.time;
            yield return Until(() => !FireSystem.instance.IsBurning(guest.vitals), 10f);
            Check(lake && Time.time - began < 2f, $"convidado apaga na água em {Time.time - began:0.0} s");
            AutoPilot71MASCARA.Calm();
            yield return Wait(2f);
            guest.ServerTeleport(inside + Vector3.back * 2f, 0f);
            yield return Wait(1.5f);
            guest.vitals.godMode = false;
            Fire.ServerIgniteTarget(guest.vitals, 5f, 9f, DamageInfo.noClient);
            yield return Wait(1.5f);
            DamageSystem.Apply(guest.vitals, new DamageInfo(9000f, inside, Vector3.up, DamageSource.Debug));
            yield return Until(() => guest == null || guest.isAlive, 25f);
            yield return Wait(2f);
            if (guest == null) yield break;
            guest.vitals.godMode = true;
            if (Hillside(14f, 24f, 0, out Vector3 slope))
            {
                Game.resources.ServerPlantBush(slope);
                yield return Wait(0.3f);
                foreach (PlantedBush bush in Object.FindObjectsByType<PlantedBush>()) Tell($"arbusto plantado em {bush.transform.position:F3} girado {bush.transform.eulerAngles:F1}");
            }
            ChallengeAltar altar = ChallengeAltar.all[0];
            Vector3 stand = altar.transform.position + altar.transform.rotation * Quaternion.Euler(0f, 60f, 0f) * Vector3.forward * 12f;
            stand.y = Game.terrain.GetHeight(stand.x, stand.z) + 0.2f;
            guest.ServerTeleport(stand, 0f);
            player.motor.Teleport(stand + Vector3.right * 2f, 0f);
            yield return Wait(46f);
            yield return Duel(altar, guest, "altar com convidado");
            yield return Wait(4f);
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-revMais") < 0) yield break;
            yield return Skull();
            yield return Stones();
        }

        static IEnumerator Bodies()
        {
            GroundLoot loot = GroundLoot.instance;
            foreach (GroundLoot.MaskCache cache in loot.serverMaskCaches)
            {
                if (cache.kind != PoiKind.DeadZone) continue;
                int rounds = 40;
                int beside = 0;
                int total = 0;
                float farthest = 0f;
                float highest = 0f;
                var used = new HashSet<int>();
                Vector3 last = Vector3.zero;
                for (int round = 0; round < rounds; round++)
                {
                    loot.ServerRollMasks(cache);
                    total += loot.CountMasks(cache);
                    for (int i = loot.serverSpots.Count; i < loot.entries.Count; i++)
                    {
                        GroundLootEntry entry = loot.entries[i];
                        if (entry.isEmpty || entry.item != maskItem) continue;
                        beside++;
                        int nearest = 0;
                        for (int k = 1; k < cache.bodies.Count; k++) if ((cache.bodies[k] - entry.position).sqrMagnitude < (cache.bodies[nearest] - entry.position).sqrMagnitude) nearest = k;
                        used.Add(nearest);
                        farthest = Mathf.Max(farthest, Flat(cache.bodies[nearest] - entry.position).magnitude);
                        highest = Mathf.Max(highest, Mathf.Abs(cache.bodies[nearest].y - entry.position.y));
                        last = entry.position;
                    }
                    yield return null;
                }
                Check(cache.bodies.Count > 0 && total == rounds * 2 && beside == total, $"zona: {cache.bodies.Count} ossadas no cenário, {beside} de {total} máscaras ao lado de uma, usou {used.Count} ossadas, a no máximo {farthest:0.00} m e {highest:0.00} m de altura");
                if (last == Vector3.zero) continue;
                player.motor.Teleport(last + Vector3.up * 0.1f + Vector3.right * 0.7f, 0f);
                yield return Wait(2.5f);
                int taken = 0;
                foreach (float turn in new[] { 0f, 90f, 180f, 270f })
                {
                    Vector3 eye = last + Quaternion.Euler(0f, turn, 0f) * Vector3.forward * 1.5f + Vector3.up * 1.3f;
                    if (Physics.Linecast(eye, last + Vector3.up * 0.25f, Layers.worldMask | Layers.defaultMask, QueryTriggerInteraction.Ignore) || taken > 1) continue;
                    pilot.DroneShot($"ossada_{taken++}", eye, last + Vector3.up * 0.1f, 60f, 200f);
                }
            }
        }

        static IEnumerator Guested()
        {
            AutoPilot71NATUREZA.Audit(pilot, Game.terrain);
            Tell($"mapa {pilot.mapNumber}: soma dos assentamentos {AutoPilot71NATUREZA.settled:X8}");
            GameSettings.sessionLeftHanded = true;
            yield return Until(() => Friend() != null, 20f);
            PlayerAgent host = Friend();
            yield return Until(() => Flat(host.transform.position - player.transform.position).magnitude < 5f, 20f);
            yield return Until(() => CrackOf(host) == 3, 6f);
            Check(CrackOf(host) == 3, "quem entra depois vê o visor do amigo já trincado: " + LookOf(host));
            yield return Wait(1.5f);
            FireView view = FireView.current;
            Check(FireSystem.instance.bodies.Count > 0, $"quem entra depois vê o amigo queimando ({FireSystem.instance.bodies.Count})");
            AutoPilot71MASCARA.Portrait(pilot, host, "anfitriao_trincado", 18f, 0.04f, 1.05f, 40f);
            yield return AutoPilot71MASCARA.Third(player, true);
            yield return Until(() => AutoPilot71MASCARA.TryMask(player, out _), 20f);
            HudHazard hazard = Game.ui.hud.hazard;
            yield return Until(() => !AutoPilot71MASCARA.TryMask(player, out _), 40f);
            bool leaked = false;
            bool broke = false;
            bool shot = false;
            for (float until = Time.time + 0.9f; Time.time < until;)
            {
                leaked |= hazard.isVisorShown;
                broke |= hazard.isBreaking;
                if (!shot && Time.time > until - 0.6f)
                {
                    shot = true;
                    pilot.Shot("quebra_terceira");
                }
                yield return null;
            }
            Check(broke && !leaked, $"quebra em terceira pessoa não joga o visor na tela (quebrou {broke}, visor na tela {leaked})");
            if (GasMask.TrySpare(player, out ItemLocation at)) player.inventory.RequestUseRpc(at);
            yield return AutoPilot71MASCARA.Third(player, false);
            yield return Wait(1f);
            Check(AutoPilot71MASCARA.LeftOf(player) > 170f && !hazard.isBreaking && hazard.wear01 < 0.05f && hazard.visor01 > 0.9f, $"visor novo limpo depois da troca: {hazard.maskText}, desgaste {hazard.wear01:0.00}, visor {hazard.visor01:0.00}");
            yield return Until(() => view.selfPower > 0.9f, 20f);
            yield return Wait(1f);
            pilot.Shot("fogo_mascara_canhoto");
            Check(Game.ui.hud.burn.isLayerShown && hazard.isVisorShown && player.isLeftHanded, $"fogo com máscara e mão esquerda: chamas {Game.ui.hud.burn.isLayerShown}, visor {hazard.isVisorShown}, mãos {view.handFlames}");
            yield return Until(() => !view.isSelfBurning, 12f);
            yield return Wait(0.8f);
            Check(!Game.ui.hud.burn.isLayerShown && view.selfPower <= 0f, $"tela limpa depois da água: força {view.selfPower:0.00}");
            yield return Until(() => view.selfPower > 0.9f, 20f);
            yield return Until(() => !player.isAlive, 12f);
            yield return Wait(1f);
            Check(!Game.ui.hud.burn.isLayerShown && !Game.ui.hud.burn.isPanelShown && !hazard.isVisorShown, "morto queimando: nada fica na tela");
            pilot.Shot("morto_queimando");
            yield return Wait(0.5f);
            for (int i = 0; i < 12 && !player.isAlive; i++)
            {
                player.RequestRespawnRpc(false);
                yield return Wait(0.8f);
            }
            yield return Wait(1f);
            Check(player.isAlive && view.selfPower <= 0f && !Game.ui.hud.burn.isLayerShown && !hazard.isVisorShown, $"renasceu com a tela limpa (vivo {player.isAlive}, fogo {view.selfPower:0.00}, visor {hazard.isVisorShown})");
            ChallengeAltar altar = null;
            yield return Until(() =>
            {
                foreach (ChallengeAltar one in ChallengeAltar.all) if (one != null && Flat(one.transform.position - player.transform.position).magnitude < 16f) altar = one;
                return altar != null;
            }, 40f);
            foreach (PlantedBush bush in Object.FindObjectsByType<PlantedBush>()) Tell($"arbusto plantado em {bush.transform.position:F3} girado {bush.transform.eulerAngles:F1}");
            if (altar == null)
            {
                Check(false, "convidado não chegou ao altar");
                yield break;
            }
            yield return Wait(1f);
            yield return Shoves(altar);
            float hurt = 0f;
            void Feel(DamageInfo info) => hurt += info.attackerKind == AttackerKind.Enemy ? info.amount : 0f;
            GameEvents.localDamaged += Feel;
            yield return Until(() => altar == null || altar.phase == AltarState.Active, 60f);
            yield return Wait(3f);
            pilot.Shot("altar_luta");
            int seen = Champions().Count;
            yield return Until(() => altar == null || altar.phase == AltarState.Cooling, 70f);
            if (altar == null) yield break;
            GameEvents.localDamaged -= Feel;
            yield return Wait(1.5f);
            pilot.DroneShot("altar_vencido", altar.transform.position + new Vector3(8f, 4f, 8f), altar.transform.position + Vector3.up * 2f, 55f, 500f);
            Check(seen > 0 && altar.phase == AltarState.Cooling && hurt > 0f, $"convidado viu a luta: {seen} gigantes, levou {hurt:0} de dano, altar {altar.phase}, aviso '{altar.GetPrompt(player)}'");
        }

        static IEnumerator Shoves(ChallengeAltar altar)
        {
            int stuck = 0;
            int count = 0;
            for (int ring = 0; ring < 2; ring++)
            {
                for (int i = 0; i < 12; i++)
                {
                    Vector3 around = altar.transform.rotation * Quaternion.Euler(0f, i * 30f, 0f) * Vector3.forward;
                    Vector3 stand = altar.transform.position + around * (ring == 0 ? 6.2f : 2.2f);
                    Vector3 way = ring == 0 ? -around : around;
                    if (Physics.Raycast(stand + Vector3.up * 2f, Vector3.down, out RaycastHit hit, 6f, Layers.groundMask, QueryTriggerInteraction.Ignore)) stand.y = hit.point.y;
                    player.motor.Teleport(stand + Vector3.up * 0.05f, Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg);
                    yield return Wait(0.1f);
                    steer = Vector2.up;
                    yield return Wait(0.45f);
                    Vector3 pushed = player.transform.position;
                    float best = 0f;
                    for (int d = 0; d < 4 && best < 0.8f; d++)
                    {
                        steer = d == 0 ? Vector2.down : d == 1 ? Vector2.left : d == 2 ? Vector2.right : Vector2.up;
                        yield return Wait(0.35f);
                        best = Mathf.Max(best, Flat(player.transform.position - pushed).magnitude);
                    }
                    steer = Vector2.zero;
                    count++;
                    if (best < 0.8f) stuck++;
                }
            }
            Check(stuck == 0, $"convidado empurra pilares e pedestal {count} vezes: {stuck} preso");
        }
    }
}
