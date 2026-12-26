using System.Collections;
using System.Linq;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot80REI
    {
        const string relicId = "reliquia_rei_oco";

        static int passed;
        static int failed;

        static void Check(AutoPilot pilot, bool ok, string text)
        {
            if (ok) passed++;
            else failed++;
            pilot.Note((ok ? "OK    " : "FALHA ") + text);
        }

        static void Close(AutoPilot pilot, string name)
        {
            pilot.Note($"RESULTADO {name}: {passed} certas, {failed} falhas");
            passed = failed = 0;
            Done(pilot);
        }

        static ItemLocation Locate(PlayerAgent player, string id)
        {
            ushort item = Game.items.IndexOf(id);
            InventoryModel model = player.inventory.model;
            for (int page = 0; page < model.pages.Length; page++)
            {
                foreach (GridItem found in model.pages[page].items) if (found.stack.item == item) return ItemLocation.AtPage((InventoryPage)page, found.x, found.y);
            }
            return ItemLocation.none;
        }

        static IEnumerator Wear(PlayerAgent player, string id)
        {
            for (float t = 0f; t < 4f && player.inventory.model.equipment[(int)EquipSlot.Relic].item != Game.items.IndexOf(id); t += 0.5f)
            {
                ItemLocation at = Locate(player, id);
                if (!at.isNone) player.inventory.RequestUseRpc(at);
                yield return new WaitForSeconds(0.5f);
            }
        }

        static DamageInfo Blow(PlayerAgent player, float amount, DamageSource source)
        {
            Vector3 chest = player.transform.position + Vector3.up * 1.2f;
            return new DamageInfo(amount, chest + player.transform.forward * 0.35f, -player.transform.forward, source);
        }

        static IEnumerator Relic(AutoPilot pilot, PlayerAgent player)
        {
            if (Has("-reiEscuro")) Night();
            PlayerVitals vitals = player.vitals;
            ItemDefinition item = Game.items.Find(relicId);
            Check(pilot, item != null && item.icon != null && item.mesh != null, "item, malha e ícone da Coroa Oca");
            if (item == null)
            {
                Close(pilot, "coroa");
                yield break;
            }
            pilot.Note("texto: " + InventoryText.Stats(item).Replace("\n", " | "));
            player.inventory.ServerClear();
            DebugCheats.Give(player, "mochila_viagem", 1);
            DebugCheats.Give(player, relicId, 1);
            yield return new WaitForSeconds(0.5f);
            yield return Wear(player, relicId);
            vitals.godMode = false;
            Check(pilot, vitals.hollowMax == 50f, $"escudo máximo {vitals.hollowMax}");
            yield return new WaitForSeconds(2.2f);
            Check(pilot, vitals.hollowGuard.Value == 50f, $"carregou ao vestir: {vitals.hollowGuard.Value}");
            foreach (DamageSource source in new[] { DamageSource.Bullet, DamageSource.Melee, DamageSource.Explosion, DamageSource.Boss, DamageSource.Fire, DamageSource.Vehicle, DamageSource.Trap, DamageSource.Laser })
            {
                vitals.ServerHeal(500f);
                vitals.hollowGuard.Value = 50f;
                float before = vitals.health.Value;
                vitals.ApplyDamage(Blow(player, 20f, source));
                Check(pilot, Mathf.Abs(vitals.health.Value - before) < 0.01f && vitals.hollowGuard.Value < 50f && vitals.hollowGuard.Value >= 30f - 0.01f, $"{source}: escudo {vitals.hollowGuard.Value:0.0}, vida {vitals.health.Value:0.0}");
            }
            vitals.hollowGuard.Value = 50f;
            vitals.ServerHeal(500f);
            float full = vitals.health.Value;
            vitals.ApplyDamage(Blow(player, 6f, DamageSource.Hunger));
            Check(pilot, vitals.hollowGuard.Value == 50f && vitals.health.Value < full, "fome não gasta o escudo");
            vitals.ServerHeal(500f);
            vitals.hollowGuard.Value = 50f;
            vitals.ApplyDamage(Blow(player, 70f, DamageSource.Fall));
            float broke = Time.time;
            Check(pilot, vitals.hollowGuard.Value == 0f && vitals.health.Value < full - 10f && vitals.isAlive, $"golpe de 70 quebra o escudo e o resto passa: vida {vitals.health.Value:0.0}");
            yield return new WaitForSeconds(5f);
            pilot.Shot("a_hud_voltando");
            Check(pilot, vitals.hollowGuard.Value == 0f && vitals.hollowWait > 3.5f && vitals.hollowWait < 6f, $"5 s depois ainda vazio, faltam {vitals.hollowWait:0.0} s");
            vitals.ApplyDamage(Blow(player, 3f, DamageSource.Bullet));
            float again = Time.time;
            while (vitals.hollowGuard.Value <= 0f && Time.time - again < 14f) yield return null;
            Check(pilot, Mathf.Abs(Time.time - again - PlayerVitals.hollowDelay) < 0.5f, $"tiro no meio zera a contagem: voltou {Time.time - again:0.0} s depois dele, {Time.time - broke:0.0} s depois de quebrar");
            vitals.ServerHeal(500f);
            yield return new WaitForSeconds(0.5f);
            pilot.Shot("b_hud_cheio");
            if (SystemInfo.graphicsDeviceType != UnityEngine.Rendering.GraphicsDeviceType.Null) yield return GuardPictures(pilot, player);
            Check(pilot, player.stats.Get(StatId.HeadshotDamagePercent) == 35f && MeleeArts.Rewards(StatId.HeadshotDamagePercent), "cabeça +35% vale para arma de fogo e corpo a corpo");
            player.inventory.ServerClear();
            yield return new WaitForSeconds(0.6f);
            Check(pilot, vitals.hollowGuard.Value == 0f && vitals.hollowMax == 0f, "sem a coroa o escudo some");
            Close(pilot, "coroa");
        }

        static IEnumerator GuardPictures(AutoPilot pilot, PlayerAgent player)
        {
            PlayerVitals vitals = player.vitals;
            vitals.hollowGuard.Value = 50f;
            vitals.ApplyDamage(Blow(player, 8f, DamageSource.Bullet));
            yield return new WaitForSeconds(0.09f);
            pilot.Shot("c_primeira_pessoa_segura");
            yield return new WaitForSeconds(1f);
            vitals.hollowGuard.Value = 8f;
            vitals.ApplyDamage(Blow(player, 10f, DamageSource.Bullet));
            yield return new WaitForSeconds(0.12f);
            pilot.Shot("d_primeira_pessoa_quebra");
            yield return new WaitForSeconds(1.2f);
            if (!player.cameraRig.isThirdPerson) player.cameraRig.SetThirdPerson(true);
            yield return new WaitForSeconds(0.7f);
            Vector3 feet = player.transform.position;
            Vector3 eye = feet + player.transform.forward * 3f + player.transform.right * 1.3f + Vector3.up * 1.7f;
            foreach ((string name, float held, float hit, float wait) in new[] { ("e_segura", 50f, 8f, 0.08f), ("f_segura_depois", 50f, 8f, 0.22f), ("g_quebra", 6f, 9f, 0.1f), ("h_quebra_depois", 6f, 9f, 0.32f) })
            {
                vitals.ServerHeal(500f);
                vitals.hollowGuard.Value = held;
                vitals.ApplyDamage(Blow(player, hit, DamageSource.Bullet));
                yield return new WaitForSeconds(wait);
                pilot.DroneShot(name, eye, feet + Vector3.up * 1.15f, 44f, 600f);
                yield return new WaitForSeconds(1.2f);
            }
            HollowGuardView.Show(player, feet + Vector3.up * 1.2f, HollowGuardEvent.Ready);
            yield return new WaitForSeconds(0.38f);
            pilot.DroneShot("i_volta", eye, feet + Vector3.up * 1.15f, 44f, 600f);
            yield return new WaitForSeconds(1f);
            player.cameraRig.SetThirdPerson(false);
            yield return new WaitForSeconds(0.4f);
        }

        static IEnumerator Until(System.Func<bool> ready, float seconds)
        {
            for (float t = 0f; t < seconds && !ready(); t += Time.deltaTime) yield return null;
        }

        static void Stand(PlayerAgent player, BossBase boss, float distance)
        {
            Vector3 spot = boss.transform.position + boss.transform.forward * distance;
            spot.y = BossWorld.TerrainHeight(spot) + 0.3f;
            player.ServerTeleport(spot, boss.transform.eulerAngles.y + 180f);
        }

        static DamageInfo Shot(PlayerAgent player, Vector3 point, float amount, bool critical)
        {
            return new DamageInfo(amount, point, (point - player.transform.position).normalized, DamageSource.Bullet, critical).WithAttacker(AttackerKind.Player, player.OwnerClientId, 0);
        }

        static HollowPlate PlateOf(ReiOco boss, byte piece) => boss.GetComponentsInChildren<HollowPlate>(false).FirstOrDefault(plate => plate.piece == piece);

        static IEnumerator Proof(AutoPilot pilot, PlayerAgent player)
        {
            Vector3 arena = Stage(player, 14f);
            player.vitals.godMode = false;
            ReiOco boss = Raise(pilot, arena, false);
            if (boss == null) yield break;
            boss.scripted = "espada";
            Check(pilot, DamageSystem.IsImmune(boss, player), "não toma dano enquanto se monta na chegada");
            yield return Until(() => boss.animState.Value == (byte)HollowAct.Throw, 20f);
            Check(pilot, boss.animState.Value == (byte)HollowAct.Throw, "jogou a espada");
            player.vitals.godMode = true;
            yield return Until(() => boss.exposed.Value, 1f);
            yield return new WaitForSeconds(0.8f);
            Vector3 palm = boss.transform.TransformPoint(boss.headCenter);
            Check(pilot, palm.y - boss.transform.position.y < 9f || Mathf.Abs(boss.headCenter.x) > 0.8f, $"o ponto fraco foi para a mão aberta: {boss.headCenter}");
            float before = boss.health.Value;
            DamageSystem.Apply(boss, Shot(player, palm, boss.maxHealthValue.Value * 0.032f, true));
            float after = boss.health.Value;
            yield return Until(() => boss.animState.Value == (byte)HollowAct.Struck, 3f);
            Check(pilot, boss.animState.Value == (byte)HollowAct.Struck && boss.health.Value < after - boss.maxHealthValue.Value * 0.03f, $"tiro na mão: a própria espada tirou {(after - boss.health.Value) / boss.maxHealthValue.Value * 100f:0.0}% da vida (o tiro, {(before - after) / boss.maxHealthValue.Value * 100f:0.0}%)");
            float open = 0f;
            for (float t = 0f; t < 6f && (boss.animState.Value == (byte)HollowAct.Struck || boss.exposed.Value); t += Time.deltaTime)
            {
                if (boss.exposed.Value) open += Time.deltaTime;
                yield return null;
            }
            Check(pilot, open > 3.6f, $"janela de {open:0.0} s com a espada no peito");
            for (int round = 0; round < 2; round++) yield return Apart(pilot, player, boss, round == 1);
            Stand(player, boss, 12f);
            player.vitals.godMode = true;
            boss.scripted = "desmonte";
            yield return Until(() => boss.inCourt && !boss.invulnerable.Value, 30f);
            yield return new WaitForSeconds(3f);
            boss.ServerKill();
            yield return new WaitForSeconds(0.6f);
            Check(pilot, !boss.isAlive && boss.GetComponentsInChildren<HollowPlate>(false).Length == 0, "morreu desmontado: nenhuma peça continua recebendo dano");
            yield return new WaitForSeconds(boss.deathDuration + 1.5f);
            Check(pilot, boss == null || !boss.IsSpawned, "sumiu depois da morte");
            BossChest chest = Object.FindObjectsByType<BossChest>().FirstOrDefault(found => found.IsSpawned);
            Check(pilot, chest != null, "deixou o baú");
            Close(pilot, "regras");
        }

        static IEnumerator Apart(AutoPilot pilot, PlayerAgent player, ReiOco boss, bool struggle)
        {
            string round = struggle ? "lutando para sair" : "sem lutar";
            player.vitals.godMode = true;
            yield return Until(() => !boss.exposed.Value && boss.courtStart.Value < 0d, 20f);
            Stand(player, boss, 12f);
            boss.health.Value = Mathf.Max(boss.health.Value, boss.maxHealthValue.Value * 0.9f);
            boss.scripted = "desmonte";
            yield return Until(() => boss.inCourt, 30f);
            Check(pilot, boss.inCourt && boss.invulnerable.Value, "caiu em pedaços e fica imune enquanto levanta");
            yield return Until(() => !boss.invulnerable.Value, 6f);
            yield return new WaitForSeconds(1f);
            int plates = boss.GetComponentsInChildren<HollowPlate>(false).Length;
            Check(pilot, plates == boss.plateParts.Length && boss.solidParts.All(part => !part.activeInHierarchy), $"{plates} partes soltas recebem dano, o corpo inteiro saiu");
            float spread = 0f;
            for (byte p = ReiOco.pieceChest; p <= ReiOco.pieceBootRight; p++) spread = Mathf.Max(spread, BossBase.PlanarDistance(PlateOf(boss, p).transform.position, boss.transform.position));
            Check(pilot, spread > 6f, $"peças giram a até {spread:0.0} m do centro");
            HollowPlate arm = PlateOf(boss, ReiOco.pieceArmLeft);
            float whole = boss.health.Value;
            float share = boss.maxHealthValue.Value * boss.plateShare;
            DamageSystem.Apply(arm, Shot(player, arm.transform.position, share * 0.5f, false));
            Check(pilot, Mathf.Abs(whole - boss.health.Value - share * 0.5f) < 1f && boss.PieceHealth(ReiOco.pieceArmLeft) < 0.6f && boss.PieceAlive(ReiOco.pieceArmLeft), $"meia vida do braço: peça {boss.PieceHealth(ReiOco.pieceArmLeft):0.00}, Rei perdeu {whole - boss.health.Value:0}");
            DamageSystem.Apply(arm, Shot(player, arm.transform.position, share * 0.6f, false));
            Check(pilot, !boss.PieceAlive(ReiOco.pieceArmLeft), "braço quebrou");
            whole = boss.health.Value;
            HollowPlate boot = PlateOf(boss, ReiOco.pieceBootLeft);
            HollowPlate chest = PlateOf(boss, ReiOco.pieceChest);
            var blast = new DamageInfo(100f, boot.transform.position, Vector3.up, DamageSource.Explosion).WithAttacker(AttackerKind.Player, player.OwnerClientId, 0);
            DamageSystem.Apply(boot, blast);
            DamageSystem.Apply(chest, blast);
            Check(pilot, Mathf.Abs(whole - boss.health.Value - 100f) < 1f, $"uma explosão em duas peças conta uma vez só: {whole - boss.health.Value:0}");
            player.vitals.godMode = false;
            yield return Until(() => boss.captive.Value == player.OwnerClientId || boss.animState.Value == (byte)HollowAct.Mend, 34f);
            bool worn = boss.captive.Value == player.OwnerClientId;
            Check(pilot, worn, "o peitoral vestiu quem ficou embaixo");
            if (worn)
            {
                yield return new WaitForSeconds(1.6f);
                float off = Vector3.Distance(player.transform.position, boss.captiveSeat.position);
                Check(pilot, player.motor.isGripped && off < 0.6f, $"está dentro do Rei, a {off:0.00} m do assento");
                Check(pilot, PlateOf(boss, ReiOco.pieceHeart) != null, "a chama do peito pode ser acertada");
                float health = player.vitals.health.Value;
                float since = Time.time;
                if (struggle) DamageSystem.Apply(PlateOf(boss, ReiOco.pieceHeart), Shot(player, boss.captiveSeat.position, boss.maxHealthValue.Value * (boss.struggleShare + 0.005f), false));
                yield return Until(() => boss.captive.Value == DamageInfo.noClient, 9f);
                yield return new WaitForSeconds(0.25f);
                float lost = health - player.vitals.health.Value;
                Check(pilot, struggle ? lost < 1f && Time.time - since < 1f : lost > 5f && Time.time - since > 4f, $"{round}: saiu em {Time.time - since:0.0} s e perdeu {lost:0} de vida");
                yield return new WaitForSeconds(1.2f);
                Check(pilot, !player.motor.isGripped && player.GetComponent<CharacterController>().enabled && BossBase.PlanarDistance(player.transform.position, boss.transform.position) > 3f, $"foi cuspido a {BossBase.PlanarDistance(player.transform.position, boss.transform.position):0.0} m");
                player.vitals.ServerHeal(500f);
            }
            player.vitals.godMode = true;
            yield return Until(() => boss.animState.Value == (byte)HollowAct.Mend, 4f);
            float open = 0f;
            for (float t = 0f; t < 14f && boss.animState.Value == (byte)HollowAct.Mend; t += Time.deltaTime)
            {
                if (boss.exposed.Value) open += Time.deltaTime;
                yield return null;
            }
            float expected = boss.mendWindow + boss.mendPerPlate + (worn && struggle ? 1.5f : 0f);
            Check(pilot, Mathf.Abs(open - expected) < 0.5f, $"janela da remontagem {open:0.0} s, esperada {expected:0.0} s");
            yield return Until(() => boss.courtStart.Value < 0d, 5f);
            yield return new WaitForSeconds(0.3f);
            Check(pilot, boss.solidParts.All(part => part.activeInHierarchy) && boss.GetComponentsInChildren<HollowPlate>(false).Length == 0, "inteiro de novo");
        }
    }
}
