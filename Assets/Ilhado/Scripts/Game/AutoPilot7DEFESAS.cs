using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot6LUZ
    {
        static readonly Dictionary<string, StructurePiece> forts = new Dictionary<string, StructurePiece>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void RegisterDefenses()
        {
            forts.Clear();
            Mode("defesaProva", DefenseProof);
            Mode("defesaArmas", DefenseGuns);
            Mode("defesaFotos", DefensePictures);
            Mode("defesaTudo", DefenseEverything);
            Mode("defesaRede", DefenseShared);
            Mode("defesaVolta", DefenseReturn);
            Mode("defesaMao", DefenseHands);
            AutoPilot.ShareMode("defesaRede");
        }

        static StructurePiece Fort(string id, Vector3 from, Vector3 target, float yaw = 0f, string key = null)
        {
            BuildingSystem building = Game.building;
            BuildPiece piece = Game.data.buildCatalog.Find(id);
            if (piece == null)
            {
                Check(false, $"peça fora do catálogo: {id}");
                return null;
            }
            Physics.SyncTransforms();
            string reason = "sem encaixe";
            Vector3 position = Vector3.zero;
            Quaternion rotation = Quaternion.identity;
            bool fits = building.TrySnap(piece, new Ray(from, (target - from).normalized), yaw, out position, out rotation) && building.ValidatePlacement(piece, position, rotation, player, false, out reason);
            player.inventory.ServerAdd(new ItemStack(Game.items.IndexOf(id), 1));
            int before = building.count;
            if (!fits || !building.ServerBuild(piece, position, rotation, player, out reason) || building.count == before)
            {
                Check(false, $"colocar {id} em {target:0.0}: {reason}");
                return null;
            }
            StructurePiece made = building.structures[building.count - 1];
            forts[key ?? id] = made;
            return made;
        }

        static Enemy Dummy(Vector3 place, float health = 6f, bool awake = false)
        {
            Enemy enemy = Game.enemies.ServerSpawn("gosma", place, health);
            if (enemy == null) return null;
            var body = enemy.GetComponent<CharacterController>();
            if (body != null) body.enabled = false;
            enemy.transform.position = place;
            if (body != null) body.enabled = true;
            enemy.enabled = awake;
            return enemy;
        }

        static IEnumerator Arrive(Vector3 feet, Vector3 target)
        {
            yield return Stand(feet, target);
            for (float left = 6f; left > 0f && !player.motor.isPlaced; left -= Time.deltaTime) yield return null;
            for (float left = 2.5f; left > 0f; left -= Time.deltaTime)
            {
                AutoPilot5ST.Aim(player, target);
                yield return null;
                if (left < 1.8f && player.motor.isGrounded && Vector3.Angle(player.AimRay().direction, target - player.eyePosition) < 1.5f) break;
            }
            yield return new WaitForSeconds(0.4f);
        }

        static void Load(StructurePiece piece, string id, int amount, int data = 0, uint extra = 0) => piece.storage.ServerAdd(new ItemStack(Game.items.IndexOf(id), amount, data, extra));

        static IEnumerator DefenseProof()
        {
            AutoPilot5ST.FreezeEnemies();
            yield return Night(false);
            Vector3 site = FortSite();
            for (int x = 0; x < 4; x++) for (int z = 0; z < 4; z++) Raise("fundacao_pedra", site + new Vector3((x - 1.5f) * 3f, 0f, (z - 1.5f) * 3f), 0f);
            yield return new WaitForSeconds(0.5f);
            Physics.SyncTransforms();
            yield return ProveWire(site);
            yield return ProveTops(site);
            yield return ProveCrush(site);
            yield return ProveTrap(site);
            yield return ProvePower(site);
            yield return ProveSentry(site);
            yield return ProveSave();
            yield return ProveFall();
            yield return ProveFlame(site);
            StructurePiece last = Raise("sentinela", site + new Vector3(1.5f, 0f, -1.5f), 180f);
            Load(last, "fuzil_ak", 1);
            Load(last, Game.items.Find("fuzil_ak").weapon.ammoItem.id, 60);
            yield return new WaitForSeconds(1f);
            yield return ProveBoss(site, last);
        }

        static IEnumerator DefenseEverything()
        {
            AutoPilot5ST.FreezeEnemies();
            yield return Night(false);
            Vector3 slope = Ground(AutoPilot4G.TestSite() + new Vector3(9f, 0f, -9f));
            var tilted = new List<StructurePiece>();
            string[] ids = { "gerador", "sentinela", "armadilha_escopeta" };
            for (int i = 0; i < ids.Length; i++) tilted.Add(Raise(ids[i], Ground(slope + new Vector3(i * 1.7f, 0f, 0f)), 180f));
            ((Generator)tilted[0].device).ServerSet(30f, true);
            Load(tilted[1], "fuzil_m4", 1);
            Load(tilted[2], "cartucho_12", 6);
            yield return new WaitForSeconds(2f);
            for (int i = 0; i < ids.Length; i++) Take("ladeira_" + ids[i], tilted[i].center + new Vector3(0.7f, 0.35f, -1.9f), tilted[i].center - Vector3.up * 0.15f, 50f);
            foreach (string id in new[] { "sentinela", "armadilha_escopeta" })
            {
                player.inventory.ServerClear();
                yield return Hold(id);
                Vector3 mark = Ground(slope + new Vector3(1.7f, 0f, -5f));
                yield return Arrive(Ground(mark + new Vector3(0f, 0f, 3f)) + Vector3.up * 0.05f, mark);
                pilot.Shot("previa_" + id);
                yield return null;
            }
            player.inventory.RequestSelectRpc(0);
            foreach (StructurePiece piece in tilted) piece.NetworkObject.Despawn(true);
            yield return new WaitForSeconds(0.5f);
            yield return DefenseGuns();
        }

        static IEnumerator ProveWire(Vector3 site)
        {
            Vector3 spot = site + new Vector3(-3f, 0f, -3f);
            yield return Arrive(spot + new Vector3(0f, 0.05f, -2.2f), spot);
            StructurePiece wire = Fort("arame_farpado", player.eyePosition, spot);
            if (wire == null) yield break;
            yield return new WaitForSeconds(0.3f);
            Check(!((BarbedWire)wire.device).onWall.Value && wire.GetComponent<WireShape>().onGround.activeSelf, "arame no chão mostra a versão de chão");
            Vector3 end = wire.transform.position + wire.transform.right * 2f;
            StructurePiece next = Fort("arame_farpado", player.eyePosition, end, 0f, "arame_b");
            if (next != null) Check(Mathf.Abs(Vector3.Distance(next.transform.position, wire.transform.position) - 3f) < 0.05f, $"o segundo rolo emenda no primeiro: distância {Vector3.Distance(next.transform.position, wire.transform.position):0.00}");
            StructurePiece wall = Raise("parede_pedra", site + new Vector3(-3f, 0f, 6f), 0f);
            yield return new WaitForSeconds(0.4f);
            yield return Arrive(site + new Vector3(-3f, 0.05f, 2.6f), wall.transform.position + Vector3.up * 3f);
            StructurePiece crown = Fort("arame_farpado", player.eyePosition, wall.transform.position + Vector3.up * 3.05f, 0f, "arame_muro");
            yield return new WaitForSeconds(0.4f);
            if (crown != null) Check(((BarbedWire)crown.device).onWall.Value && crown.GetComponent<WireShape>().onWall.activeSelf && Mathf.Abs(crown.transform.position.y - wall.transform.position.y - 3.17f) < 0.06f, $"arame em cima do muro: altura {crown.transform.position.y - wall.transform.position.y:0.00}");
            yield return Arrive(spot + new Vector3(0f, 0.05f, -2.4f), spot);
            Enemy slime = Dummy(spot + new Vector3(0f, 0.1f, 0.5f), 6f, true);
            float full = slime.health.Value;
            slime.ServerAlert(player);
            bool slowed = false;
            for (float left = 9f; left > 0f && slime != null && slime.isAlive && !(slowed && slime.health.Value < full - 1f); left -= Time.deltaTime)
            {
                slowed |= slime.isSlowed;
                yield return null;
            }
            Check(slime != null && slowed && slime.health.Value < full, $"criatura presa e cortada no arame: lenta={slowed} vida {(slime != null ? slime.health.Value : 0f):0} de {full:0}");
            if (slime != null && slime.isAlive) slime.ServerVanish();
            Check(wire.health.Value < wire.fullHealth, $"o arame gasta quando corta: {wire.health.Value:0.0} de {wire.fullHealth:0}");
            player.vitals.godMode = false;
            float life = player.vitals.health.Value;
            yield return Arrive(spot + new Vector3(0f, 0.05f, -0.2f), spot + Vector3.forward * 4f);
            Vector3 start = player.transform.position;
            float walked = 0f;
            float pace = 0f;
            while (walked < 1.1f)
            {
                GameInput.simulatedMove = Vector2.up;
                walked += Time.deltaTime;
                if (walked < 0.6f) pace = Vector3.Distance(player.transform.position, start) / walked;
                yield return null;
            }
            GameInput.simulatedMove = Vector2.zero;
            Check(player.vitals.health.Value < life && pace > 0.3f && pace < 3f, $"o arame segura e corta quem passa: vida {life:0} -> {player.vitals.health.Value:0}, passo {pace:0.0} m/s");
            player.vitals.godMode = true;
        }

        static IEnumerator ProveTrap(Vector3 site)
        {
            Vector3 spot = site + new Vector3(3.6f, 0f, -4.6f);
            yield return Arrive(spot + new Vector3(0f, 0.05f, 2.4f), spot);
            StructurePiece piece = Fort("armadilha_escopeta", player.eyePosition, spot);
            if (piece == null) yield break;
            var trap = (ShotgunTrap)piece.device;
            Check(!piece.storage.Accepts(Game.items.Find("fuzil_ak")) && piece.storage.Accepts(Game.items.Find("cartucho_12")), "a armadilha só aceita cartucho 12");
            yield return new WaitForSeconds(2f);
            Enemy first = Dummy(trap.muzzle.position + trap.muzzle.forward * 3f + Vector3.down * 0.4f, 20f);
            yield return new WaitForSeconds(1f);
            Check(first.health.Value >= first.healthMax.Value, "vazia ela não dispara");
            first.ServerVanish();
            yield return new WaitForSeconds(0.5f);
            Load(piece, "cartucho_12", 3);
            yield return Arrive(piece.transform.position + piece.transform.forward * 2.4f, piece.center);
            yield return new WaitForSeconds(1.2f);
            Check(trap.rounds.Value == 3, $"carregada com 3 e o dono na frente não dispara: {trap.rounds.Value} cartuchos");
            string prompt = player.interactor.currentPrompt;
            Check(prompt != null && prompt.Contains("3 cartuchos"), $"aviso da armadilha: \"{prompt}\" alvo {player.interactor.current} distância {Vector3.Distance(player.eyePosition, piece.center):0.0} vê {piece.storage.Sees(player)} mira {Vector3.Angle(player.AimRay().direction, piece.center - player.eyePosition):0}");
            yield return Arrive(piece.transform.position + piece.transform.right * 3.4f, piece.center);
            Enemy second = Dummy(trap.muzzle.position + trap.muzzle.forward * 2.6f + Vector3.down * 0.4f, 30f);
            float full = second.health.Value;
            yield return new WaitForSeconds(4f);
            Check(second != null && second.health.Value < full - 60f && trap.rounds.Value == 0, $"dispara na criatura até acabar: vida {second.health.Value:0} de {full:0}, sobram {trap.rounds.Value}");
            if (second.isAlive) second.ServerVanish();
        }

        static IEnumerator ProvePower(Vector3 site)
        {
            Vector3 spot = site + new Vector3(4.4f, 0f, 3.6f);
            yield return Arrive(spot + new Vector3(-2f, 0.05f, 0f), spot);
            StructurePiece piece = Fort("gerador", player.eyePosition, spot);
            if (piece == null) yield break;
            var generator = (Generator)piece.device;
            yield return Arrive(piece.transform.position + piece.transform.forward * 1.7f, piece.center);
            Check(player.interactor.currentPrompt == "Gerador sem gasolina: traga um galão", $"gerador vazio avisa: \"{player.interactor.currentPrompt}\" alvo {player.interactor.current} mira {Vector3.Angle(player.AimRay().direction, piece.center - player.eyePosition):0} altura {player.transform.position.y - piece.transform.position.y:0.00}");
            ushort can = Game.items.IndexOf("galao_gasolina");
            player.inventory.ServerAdd(new ItemStack(can, 1));
            int had = player.inventory.model.Count(can);
            yield return new WaitForSeconds(0.6f);
            string prompt = player.interactor.currentPrompt;
            GameInput.SimulatePress(GameButton.Interact);
            yield return new WaitForSeconds(0.8f);
            Check(generator.isRunning && Mathf.Abs(generator.fuel.Value - 20f) < 0.5f && player.inventory.model.Count(can) == had - 1, $"E com galão abastece e liga: \"{prompt}\" tanque {generator.fuel.Value:0.0}");
            prompt = player.interactor.currentPrompt;
            GameInput.SimulatePress(GameButton.Interact);
            yield return new WaitForSeconds(0.6f);
            Check(!generator.isRunning, $"E desliga: \"{prompt}\"");
            GameInput.SimulatePress(GameButton.Interact);
            yield return new WaitForSeconds(0.6f);
            Check(generator.isRunning, "E liga de novo");
        }

        static IEnumerator ProveSentry(Vector3 site)
        {
            Vector3 spot = site + new Vector3(1.4f, 0f, 1.4f);
            yield return Arrive(spot + new Vector3(0f, 0.05f, -2.4f), spot);
            StructurePiece piece = Fort("sentinela", player.eyePosition, spot, 180f);
            if (piece == null) yield break;
            var sentry = (Sentry)piece.device;
            var generator = (Generator)forts["gerador"].device;
            yield return new WaitForSeconds(0.8f);
            Check(sentry.state == SentryState.NoGun, $"com energia e sem arma: {sentry.state}");
            uint extra = Attachments.With(Attachments.With(0, AttachSlot.Muzzle, Attachments.suppressor), AttachSlot.Side, Attachments.laser);
            Load(piece, "fuzil_ak", 1, 0, extra);
            yield return new WaitForSeconds(0.8f);
            Check(sentry.state == SentryState.NoAmmo && sentry.shownGun.Value.extra == extra && sentry.gunRenderer.enabled, $"arma com acessórios à mostra e sem munição: {sentry.state} extra {sentry.shownGun.Value.extra:X}");
            string ammo = Game.items.Find("fuzil_ak").weapon.ammoItem.id;
            Load(piece, ammo, 60);
            generator.running.Value = false;
            yield return new WaitForSeconds(1.2f);
            Check(sentry.state == SentryState.NoPower, $"gerador desligado: {sentry.state}");
            generator.running.Value = true;
            yield return new WaitForSeconds(1f);
            Check(sentry.state == SentryState.Watching, $"pronta: {sentry.state}");
            Vector3 ahead = Ground(site + new Vector3(1.4f, 0f, 15f)) + Vector3.up * 0.1f;
            yield return Arrive(piece.transform.position + piece.transform.forward * 3f + Vector3.up * 0.05f, ahead);
            Enemy far = Dummy(ahead, 30f);
            far.enabled = false;
            float full = far.health.Value;
            float life = player.vitals.health.Value;
            float wait = 0f;
            while (wait < 6f && far.health.Value >= full)
            {
                wait += Time.deltaTime;
                yield return null;
            }
            yield return new WaitForSeconds(2f);
            int left = sentry.shownRounds.Value;
            Check(far.health.Value < full && wait > 0.6f, $"atira na criatura a {Vector3.Distance(ahead, piece.center):0} m depois do aviso ({wait:0.0} s): vida {far.health.Value:0} de {full:0}, {left} tiros");
            Check(player.vitals.health.Value >= life, "o dono na linha de tiro não se machuca");
            yield return ProveSwitch(piece, sentry);
            if (far.isAlive) far.ServerVanish();
            yield return new WaitForSeconds(2f);
            StructurePiece wall = Raise("parede_pedra", piece.transform.position + piece.transform.forward * 2.2f, piece.transform.eulerAngles.y);
            yield return new WaitForSeconds(0.4f);
            Enemy hidden = Dummy(piece.transform.position + piece.transform.forward * 5f + Vector3.up * 0.1f, 30f);
            float whole = hidden.health.Value;
            yield return new WaitForSeconds(3f);
            Check(hidden.health.Value >= whole && wall.health.Value >= wall.fullHealth, $"não atira através da parede: vida {hidden.health.Value:0} de {whole:0}");
            hidden.ServerVanish();
            wall.ServerDestroy(false);
        }

        static IEnumerator ProveSwitch(StructurePiece piece, Sentry sentry)
        {
            yield return Arrive(piece.transform.position - piece.transform.forward * 1.7f + Vector3.up * 0.05f, piece.center + Vector3.up * 0.2f);
            string prompt = player.interactor.currentPrompt;
            sentry.AskSwitch();
            yield return new WaitForSeconds(0.6f);
            Check(!sentry.enabledByOwner.Value && sentry.state == SentryState.Off, $"desligar pela mão do dono: \"{prompt}\"");
            sentry.AskSwitch();
            yield return new WaitForSeconds(0.5f);
            Check(sentry.enabledByOwner.Value, "liga de novo");
            yield return ProveHold(piece, sentry);
            yield return ProveRaid(piece);
            yield return Arrive(piece.transform.position - piece.transform.forward * 1.7f + Vector3.up * 0.05f, piece.center + Vector3.up * 0.2f);
            GameInput.SimulatePress(GameButton.Interact);
            yield return new WaitForSeconds(0.9f);
            Check(ContainerBase.current == piece.storage, "E abre a sentinela");
            if (Game.ui != null && !Game.ui.headless) pilot.Shot("sentinela_aberta");
            yield return new WaitForSeconds(0.3f);
            if (Game.ui != null) Game.ui.CloseAll();
            yield return new WaitForSeconds(0.4f);
        }

        static IEnumerator ProveSave()
        {
            Load(forts["sentinela"], Game.items.Find("fuzil_ak").weapon.ammoItem.id, 60);
            yield return new WaitForSeconds(0.6f);
            var saves = new List<StructureSave>();
            foreach (StructureSave save in Game.building.CaptureStructures())
            {
                BuildPiece definition = Game.data.buildCatalog.Find(save.pieceId);
                if (definition != null && definition.group == BuildGroup.Defense) saves.Add(JsonUtility.FromJson<StructureSave>(JsonUtility.ToJson(save)));
            }
            var gone = new List<StructurePiece>();
            foreach (StructurePiece piece in Game.building.structures) if (piece.device != null) gone.Add(piece);
            uint extra = 0;
            float fuel = 0f;
            foreach (StructurePiece piece in gone)
            {
                if (piece.device is Sentry sentry) extra = sentry.shownGun.Value.extra;
                if (piece.device is Generator generator) fuel = generator.fuel.Value;
                piece.NetworkObject.Despawn(true);
            }
            forts.Clear();
            yield return new WaitForSeconds(0.6f);
            Game.building.RestoreStructures(saves);
            yield return new WaitForSeconds(4f);
            int back = 0;
            int tops = 0;
            foreach (StructurePiece piece in Game.building.structures)
            {
                if (piece.device == null) continue;
                back++;
                forts[piece.pieceId] = piece;
                if (piece.device is BarbedWire wire && wire.onWall.Value) tops++;
            }
            Check(back == saves.Count && back >= 6 && tops == 1, $"salvar e carregar: {back} de {saves.Count} defesas, {tops} arame no muro");
            var again = (Generator)forts["gerador"].device;
            var turret = (Sentry)forts["sentinela"].device;
            Check(again.isRunning && Mathf.Abs(again.fuel.Value - fuel) < 0.6f, $"gerador volta ligado com {again.fuel.Value:0.0} L");
            Check(extra != 0 && turret.shownGun.Value.extra == extra && turret.state == SentryState.Watching, $"sentinela volta armada com os acessórios: {turret.state} {turret.shownGun.Value.extra:X}");
        }

        static IEnumerator ProveFall()
        {
            StructurePiece piece = forts["sentinela"];
            var sentry = (Sentry)piece.device;
            uint extra = sentry.shownGun.Value.extra;
            Vector3 place = piece.transform.position;
            float before = piece.health.Value;
            var bite = new DamageInfo(12f, piece.center, Vector3.forward, DamageSource.Melee).WithAttacker(AttackerKind.Enemy, 0, 0);
            piece.ApplyDamage(bite);
            Check(piece.health.Value < before, $"criatura machuca a sentinela: {before:0} -> {piece.health.Value:0}");
            yield return Arrive(Ground(place - piece.transform.forward * 26f) + Vector3.up * 0.1f, place);
            Enemy angry = Dummy(place + piece.transform.forward * 5.4f + Vector3.up * 0.1f, 40f, true);
            float near = float.MaxValue;
            before = piece.health.Value;
            for (float left = 16f; left > 0f && piece.isAlive && angry != null && angry.isAlive && piece.health.Value >= before; left -= Time.deltaTime)
            {
                near = Mathf.Min(near, Vector3.Distance(angry.transform.position, place));
                yield return null;
            }
            Check(piece.health.Value < before, $"criatura baleada vai bater na sentinela: {before:0} -> {piece.health.Value:0}, chegou a {near:0.0} m, vida dela {(angry != null ? angry.health.Value : 0f):0}, {sentry.state}");
            if (angry != null && angry.isAlive) angry.ServerVanish();
            piece.ServerDestroy(false);
            yield return new WaitForSeconds(1f);
            bool found = false;
            foreach (DeathBag bag in Object.FindObjectsByType<DeathBag>())
            {
                if (Vector3.Distance(bag.transform.position, place) > 4f) continue;
                foreach (GridItem item in bag.EnsureGrid().items) found |= item.stack.extra == extra && item.stack.definition.id == "fuzil_ak";
            }
            Check(found, "sentinela destruída solta a arma com os acessórios");
            var generator = (Generator)forts["gerador"].device;
            generator.ServerSet(0.02f, true);
            yield return new WaitForSeconds(2.5f);
            Check(!generator.running.Value && generator.fuel.Value <= 0f, "sem gasolina o gerador para sozinho");
        }

        static IEnumerator ProveFlame(Vector3 site)
        {
            ((Generator)forts["gerador"].device).ServerSet(20f, true);
            StructurePiece piece = Raise("sentinela", site + new Vector3(-1.5f, 0f, -1.5f), 0f);
            Load(piece, "lanca_chamas", 1);
            Load(piece, Game.items.Find("lanca_chamas").weapon.ammoItem.id, 60);
            Enemy prey = Dummy(piece.transform.position + piece.transform.forward * 6f + Vector3.up * 0.1f, 60f);
            float full = prey.health.Value;
            float time = 0f;
            while (time < 14f && prey.health.Value >= full)
            {
                time += Time.deltaTime;
                yield return null;
            }
            Check(prey.health.Value < full, $"lança-chamas na sentinela queima a criatura em {time:0.0} s: vida {prey.health.Value:0} de {full:0}, {((Sentry)piece.device).state}");
            if (prey.isAlive) prey.ServerVanish();
        }

        static IEnumerator DefenseGuns()
        {
            AutoPilot5ST.FreezeEnemies();
            yield return Night(false);
            Vector3 site = FortSite();
            for (int x = 0; x < 3; x++) for (int z = 0; z < 3; z++) Raise("fundacao_pedra", site + new Vector3((x - 1f) * 3f, 0f, (z - 1f) * 3f), 0f);
            yield return new WaitForSeconds(0.5f);
            StructurePiece power = Raise("gerador", site + new Vector3(-3.4f, 0f, -3f), 90f);
            ((Generator)power.device).ServerSet(60f, true);
            StructurePiece piece = Raise("sentinela", site + new Vector3(0f, 0f, 0f), 0f);
            var sentry = (Sentry)piece.device;
            yield return Arrive(site + new Vector3(2.9f, 0.05f, 1.2f), piece.center);
            Vector3 close = Ground(site + new Vector3(0f, 0f, 9f)) + Vector3.up * 0.1f;
            Enemy prey = Dummy(close, 4000f);
            string[] args = System.Environment.GetCommandLineArgs();
            int since = System.Array.IndexOf(args, "-desde");
            foreach (ItemDefinition item in Game.items.items)
            {
                if (item == null || item.weapon == null || !item.weapon.isGun || since > 0 && item.id != "cajado_julgamento" && string.CompareOrdinal(item.id, args[since + 1]) < 0) continue;
                piece.storage.ServerClear();
                yield return new WaitForSeconds(0.5f);
                if (prey == null || !prey.isAlive) prey = Dummy(close, 4000f);
                prey.health.Value = prey.healthMax.Value;
                Load(piece, item.id, 1, item.weapon.ammoItem == null ? item.weapon.magazineSize : 0);
                if (item.weapon.ammoItem != null) Load(piece, item.weapon.ammoItem.id, Mathf.Min(item.weapon.ammoItem.maxStack, 60));
                float full = prey.health.Value;
                float time = 0f;
                bool shot = false;
                while (time < 12f)
                {
                    time += Time.deltaTime;
                    if (prey.health.Value < full)
                    {
                        shot = true;
                        break;
                    }
                    yield return null;
                }
                yield return new WaitForSeconds(0.12f);
                Take("arma_" + item.id, piece.transform.position + new Vector3(1.75f, 1.55f, 1.15f), piece.center + new Vector3(0f, 0.42f, 0.18f), 42f);
                yield return new WaitForSeconds(1.2f);
                Check(shot, $"{item.id}: acertou em {time:0.0} s, dano {full - prey.health.Value:0}, estado {sentry.state}");
            }
        }

        static IEnumerator DefensePictures()
        {
            AutoPilot5ST.FreezeEnemies();
            yield return Night(false);
            Vector3 site = FortSite();
            Box(site, 2, 2, "pedra", false);
            yield return new WaitForSeconds(0.5f);
            Vector3 front = site + new Vector3(0f, 0f, -6.5f);
            yield return Arrive(Ground(front + new Vector3(-1.5f, 0f, -2.6f)) + Vector3.up * 0.05f, Ground(front + new Vector3(-1.5f, 0f, 0f)));
            Fort("arame_farpado", player.eyePosition, Ground(front + new Vector3(-1.5f, 0f, 0f)), 0f, "a1");
            Fort("arame_farpado", player.eyePosition, Ground(front + new Vector3(0.6f, 0f, 0f)), 0f, "a2");
            foreach (float x in new[] { -1.5f, 1.5f })
            {
                yield return Arrive(Ground(site + new Vector3(x, 0f, -5.4f)) + Vector3.up * 0.05f, site + new Vector3(x, 3.1f, -3f));
                Fort("arame_farpado", player.eyePosition, site + new Vector3(x, 3.1f, -3f), 0f, "m" + x);
            }
            StructurePiece power = Raise("gerador", Ground(site + new Vector3(4.6f, 0f, 1.6f)), 90f);
            ((Generator)power.device).ServerSet(42f, true);
            StructurePiece sentry = Raise("sentinela", Ground(site + new Vector3(4.6f, 0f, -2.4f)), 180f);
            Load(sentry, "metralhadora", 1);
            Load(sentry, Game.items.Find("metralhadora").weapon.ammoItem.id, 60);
            StructurePiece trap = Raise("armadilha_escopeta", site + new Vector3(0f, 0f, 2.2f), 180f);
            Load(trap, "cartucho_12", 5);
            yield return new WaitForSeconds(2.5f);
            Vector3 rolls = Ground(front);
            foreach (bool night in new[] { false, true })
            {
                yield return Stand(Ground(site + new Vector3(8f, 0f, -9f)) + Vector3.up * 0.05f, site);
                yield return Night(night);
                string period = night ? "noite" : "dia";
                Take(period + "_conjunto", site + new Vector3(10.5f, 3.6f, -11.5f), site + new Vector3(1.6f, 0.9f, -2f), 50f);
                Take(period + "_arame", rolls + new Vector3(2.6f, 1.5f, -2.8f), rolls + new Vector3(-0.2f, 0.35f, 0f), 55f);
                Take(period + "_arame_perto", rolls + new Vector3(0f, 0.9f, -1.7f), rolls + new Vector3(0f, 0.4f, 0f), 50f);
                Take(period + "_muro", site + new Vector3(3.4f, 4.4f, -6.4f), site + new Vector3(0f, 3.3f, -3f), 50f);
                foreach (StructurePiece piece in new[] { power, sentry, trap })
                {
                    for (int i = 0; i < (night ? 1 : 3); i++)
                    {
                        Vector3 side = Quaternion.Euler(0f, piece.transform.eulerAngles.y + 32f + i * 120f, 0f) * Vector3.forward;
                        Take(period + "_" + piece.pieceId + "_" + i, piece.center + side * 1.9f + Vector3.up * 0.7f, piece.center + Vector3.up * 0.05f, 48f);
                    }
                }
                yield return Photo(period + "_olho_sentinela", sentry.transform.position + sentry.transform.forward * 2.1f + sentry.transform.right * 1.2f + Vector3.up * 0.05f, sentry.center + Vector3.up * 0.2f);
                yield return Photo(period + "_olho_gerador", power.transform.position + power.transform.forward * 1.9f + power.transform.right * 0.7f + Vector3.up * 0.05f, power.center);
                yield return Photo(period + "_olho_armadilha", site + new Vector3(1f, 0.05f, -1.6f), trap.center);
            }
            ((Generator)power.device).ServerSet(42f, false);
            yield return new WaitForSeconds(2.5f);
            Take("noite_sem_energia", sentry.center + new Vector3(1.2f, 0.7f, -1.7f), sentry.center, 48f);
            ((Generator)power.device).ServerSet(42f, true);
            yield return Night(false);
            foreach (string id in new[] { "gerador", "sentinela", "arame_farpado", "armadilha_escopeta" })
            {
                player.inventory.ServerClear();
                yield return Hold(id);
                yield return Arrive(Ground(site + new Vector3(8.5f, 0f, -3f)) + Vector3.up * 0.05f, Ground(site + new Vector3(8.5f, 0f, -6f)));
                pilot.Shot("fantasma_" + id);
                yield return null;
                yield return null;
                GameInput.SimulatePress(GameButton.Perspective);
                yield return new WaitForSeconds(0.6f);
                AutoPilot5ST.Aim(player, Ground(site + new Vector3(8.5f, 0f, -6f)));
                yield return null;
                pilot.Shot("terceira_" + id);
                yield return null;
                yield return null;
                GameInput.SimulatePress(GameButton.Perspective);
                yield return new WaitForSeconds(0.5f);
            }
            yield return Hold("arame_farpado");
            StructurePiece spare = Raise("parede_pedra", site + new Vector3(-4.5f, 0f, -3f), 0f);
            yield return Arrive(Ground(site + new Vector3(-4.5f, 0f, -6f)) + Vector3.up * 0.05f, spare.transform.position + Vector3.up * 3.1f);
            pilot.Shot("fantasma_arame_muro");
            yield return null;
            player.inventory.RequestSelectRpc(0);
            yield return Photo("ligacao", sentry.transform.position - sentry.transform.forward * 1.9f + Vector3.up * 0.05f, sentry.center);
            Enemy prey = Dummy(Ground(site + new Vector3(4.6f, 0f, -13f)) + Vector3.up * 0.1f, 300f);
            yield return Arrive(sentry.transform.position + sentry.transform.right * 2.6f + Vector3.up * 0.05f, sentry.center);
            yield return new WaitForSeconds(1.2f);
            for (int i = 0; i < 3; i++)
            {
                Take("fogo_" + i, sentry.transform.position + new Vector3(2.2f, 1.5f, 1f), sentry.center + new Vector3(0f, 0.3f, -0.5f), 55f);
                yield return new WaitForSeconds(0.11f);
            }
            if (prey != null && prey.isAlive) prey.ServerVanish();
            if (Game.ui == null || Game.ui.headless) yield break;
            Game.ui.OpenBuildMenu();
            yield return new WaitForSeconds(0.4f);
            Game.ui.buildMenu.SelectTab(3);
            yield return new WaitForSeconds(0.6f);
            pilot.Shot("menu_defesa");
            yield return new WaitForSeconds(0.4f);
            Game.ui.CloseAll();
            yield return new WaitForSeconds(0.4f);
            Game.ui.OpenRecipe(Game.items.Find("sentinela"));
            yield return new WaitForSeconds(1f);
            pilot.Shot("receita_sentinela");
            yield return new WaitForSeconds(0.4f);
            Game.ui.CloseAll();
        }

        static IEnumerator DefenseShared()
        {
            if (!Game.isHost)
            {
                yield return DefenseGuest();
                yield break;
            }
            Vector3 site = FortSite();
            for (int x = 0; x < 3; x++) for (int z = 0; z < 5; z++) Raise("fundacao_pedra", site + new Vector3((x - 1f) * 3f, 0f, (z - 1f) * 3f), 0f);
            yield return new WaitForSeconds(0.5f);
            StructurePiece power = Raise("gerador", site + new Vector3(-3f, 0f, -3f), 0f);
            ((Generator)power.device).ServerSet(33f, true);
            StructurePiece piece = Raise("sentinela", site, 0f);
            var sentry = (Sentry)piece.device;
            uint extra = Attachments.With(0, AttachSlot.Muzzle, Attachments.brake);
            Load(piece, "fuzil_ak", 1, 0, extra);
            Load(piece, Game.items.Find("fuzil_ak").weapon.ammoItem.id, 60);
            StructurePiece trap = Raise("armadilha_escopeta", site + new Vector3(3f, 0f, 4f), 180f);
            Load(trap, "cartucho_12", 4);
            Raise("arame_farpado", site + new Vector3(3f, 0f, -1.2f), 0f);
            Game.world.pvp.Value = false;
            yield return Arrive(site + new Vector3(-3f, 0.05f, 0f), piece.center);
            PlayerAgent guest = null;
            for (float left = 100f; left > 0f && guest == null; left -= Time.deltaTime)
            {
                foreach (PlayerAgent agent in Game.players) if (agent != player && agent.IsSpawned && !string.IsNullOrEmpty(agent.displayName)) guest = agent;
                yield return null;
            }
            if (guest == null)
            {
                Check(false, "convidado não entrou");
                yield break;
            }
            yield return new WaitForSeconds(6f);
            Vector3 mark = site + new Vector3(0f, 0.05f, 7f);
            guest.vitals.spawnProtection = 0f;
            for (float left = 12f; left > 0f && guest.vitals.isProtected; left -= Time.deltaTime) yield return null;
            for (float left = 90f; left > 0f && Vector3.Distance(guest.transform.position, mark) > 1.5f; left -= 2f)
            {
                guest.ServerTeleport(mark, 180f);
                yield return new WaitForSeconds(2f);
            }
            Check(Vector3.Distance(guest.transform.position, mark) < 1.5f, $"visitante no lugar: {guest.transform.position - mark}");
            yield return new WaitForSeconds(3f);
            Check(guest.vitals.health.Value >= 99f && sentry.state == SentryState.Watching, $"PvP desligado: não atira no visitante, vida {guest.vitals.health.Value:0}, {sentry.state}");
            Game.world.pvp.Value = true;
            float full = guest.vitals.health.Value;
            pilot.Note($"visitante protegido={guest.vitals.isProtected} quando o PvP liga");
            float time = 0f;
            while (time < 8f && guest.vitals.health.Value >= full)
            {
                time += Time.deltaTime;
                yield return null;
            }
            Check(guest.vitals.health.Value < full && time > 0.6f, $"PvP ligado: atira em quem não é do grupo depois de {time:0.0} s, vida {guest.vitals.health.Value:0}");
            Game.world.pvp.Value = false;
            yield return new WaitForSeconds(1.5f);
            if (!guest.isAlive) yield return new WaitForSeconds(8f);
            yield return ProveRider(guest, sentry, mark);
            guest.groupId.Value = 77;
            player.groupId.Value = 77;
            if (guest.isAlive) guest.vitals.ServerReviveFull();
            guest.ServerTeleport(mark, 180f);
            yield return new WaitForSeconds(1f);
            Game.world.pvp.Value = true;
            int rounds = sentry.shownRounds.Value;
            float mate = guest.vitals.health.Value;
            yield return new WaitForSeconds(3.5f);
            Check(guest.isAlive && !guest.vitals.isProtected && mate > 50f && guest.vitals.health.Value >= mate && sentry.shownRounds.Value == rounds, $"amigo do grupo vivo não leva tiro: {mate:0} -> {guest.vitals.health.Value:0}, vivo={guest.isAlive}, protegido={guest.vitals.isProtected}, tiros {rounds} -> {sentry.shownRounds.Value}");
            Game.world.pvp.Value = false;
            guest.vitals.ServerReviveFull();
            float limit = Time.time + 45f;
            while (Time.time < limit && guest != null && Game.players.Contains(guest)) yield return null;
            yield return new WaitForSeconds(6f);
        }

        static IEnumerator DefenseGuest()
        {
            Sentry sentry = null;
            Generator generator = null;
            ShotgunTrap trap = null;
            for (float left = 60f; left > 0f && (sentry == null || generator == null || trap == null); left -= 0.3f)
            {
                foreach (StructurePiece piece in Game.building.structures)
                {
                    if (piece.device is Sentry turret) sentry = turret;
                    if (piece.device is Generator engine) generator = engine;
                    if (piece.device is ShotgunTrap gun) trap = gun;
                }
                yield return new WaitForSeconds(0.3f);
            }
            if (sentry == null || generator == null || trap == null)
            {
                Check(false, "defesas não chegaram ao convidado");
                yield break;
            }
            yield return new WaitForSeconds(2f);
            Check(generator.isRunning && generator.fuel.Value > 25f, $"quem entra depois vê o gerador ligado: {generator.fuel.Value:0.0} L");
            Check(sentry.shownGun.Value.definition != null && sentry.shownGun.Value.definition.id == "fuzil_ak" && sentry.shownGun.Value.extra != 0 && sentry.source == generator, $"vê a arma, os acessórios e a energia: {sentry.state}");
            Check(trap.rounds.Value == 4, $"vê os cartuchos da armadilha: {trap.rounds.Value}");
            bool fired = false;
            float widest = 0f;
            for (float left = 45f; left > 0f; left -= Time.deltaTime)
            {
                fired |= sentry.state == SentryState.Firing;
                widest = Mathf.Max(widest, Mathf.Abs(Mathf.DeltaAngle(0f, sentry.yawNow)));
                if (fired && left > 8f) left = 8f;
                yield return null;
            }
            Check(fired, $"convidado vê a sentinela atirando, giro até {widest:0} graus");
            yield return GuestHands(sentry, generator);
        }
    }
}
