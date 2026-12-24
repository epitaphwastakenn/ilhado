using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot6AUDIO
    {
        static readonly Dictionary<SfxId, int> tally = new Dictionary<SfxId, int>();
        static float netStart = -1f;
        static int netLines;

        static void Tally(SfxId id, AudioSource source)
        {
            tally.TryGetValue(id, out int count);
            tally[id] = count + 1;
        }

        static int Heard(SfxId id) => tally.TryGetValue(id, out int count) ? count : 0;

        static void RunMore(AutoPilot runner, PlayerAgent agent, float t)
        {
            if (!runner.Once("som6b")) return;
            pilot = runner;
            player = agent;
            runner.StartCoroutine(More());
        }

        static bool DeepSpot(out CaveLayout cave, out Vector3 deep)
        {
            cave = null;
            deep = Vector3.zero;
            float best = 0f;
            TerrainGenerator terrain = Game.terrain;
            foreach (CaveLayout layout in terrain.caves)
            {
                foreach (CaveTunnel tunnel in layout.tunnels)
                {
                    foreach (Vector3 point in tunnel.points)
                    {
                        float depth = layout.Depth(point.x, point.z);
                        float cover = terrain.SurfaceHeight(point.x, point.z) - point.y;
                        if (depth < 20f || depth > 48f || cover < 7f || cover > 24f || depth <= best) continue;
                        best = depth;
                        deep = point;
                        cave = layout;
                    }
                }
            }
            return cave != null;
        }

        static IEnumerator More()
        {
            player.vitals.godMode = true;
            yield return new WaitForSeconds(1.5f);
            GameSettings.sessionAmbience = 0f;
            tally.Clear();
            SfxPlayer.instance.played += Tally;
            Vector3 home = player.transform.position;
            SoundSpace.Listen();
            Vector3 ahead = SoundSpace.ear + Vector3.forward * 12f;
            GameObject wall = Block(SoundSpace.ear + Vector3.forward * 6f, new Vector3(40f, 40f, 5f));
            SoundSpace.Resolve(ahead, 350f, out SoundSpace.Heard far);
            SoundSpace.Resolve(ahead, 40f, out SoundSpace.Heard near);
            Object.DestroyImmediate(wall);
            Check("som de longo alcance atravessa morro", far.gain > near.gain * 1.4f && far.cutoff > near.cutoff * 1.5f, $"trovão={far.gain:F2}/{far.cutoff:F0}Hz passo={near.gain:F2}/{near.cutoff:F0}Hz");
            BuildPiece piece = Game.building.catalog.Find("parede_metal");
            Vector3 spot = player.transform.position + Vector3.forward * 4f;
            spot.y = Game.terrain.GetHeight(spot.x, spot.z);
            StructurePiece built = Game.building.ServerSpawn(piece, new StructureSave { pieceId = "parede_metal", position = spot, rotation = Quaternion.identity, ownerName = player.displayName }, true);
            yield return new WaitForSeconds(1f);
            built.ServerSetLevel(1);
            built.ServerPlayUpgraded();
            yield return new WaitForSeconds(1f);
            Check("melhorar metal", Heard(SfxId.UpgradeMetal) == 1 && Heard(SfxId.HammerHit) == 0, $"chapa rebitada={Heard(SfxId.UpgradeMetal)}");
            built.ServerDestroy(false);
            InventoryModel model = player.inventory.model;
            ushort mod = Game.items.IndexOf("mod_calibre");
            model.Page(InventoryPage.Hands).items.Clear();
            model.equipment[(int)EquipSlot.Mod1] = new ItemStack(mod, 1);
            model.Page(InventoryPage.Hands).Place(0, 0, false, new ItemStack(mod, 1));
            int before = Heard(SfxId.LevelUp);
            player.inventory.RequestMoveRpc(ItemLocation.AtPage(InventoryPage.Hands, 0, 0), ItemLocation.AtEquip(EquipSlot.Mod1), 1);
            yield return new WaitForSeconds(0.6f);
            Check("juntar melhorias", Heard(SfxId.ModMerge) == 1 && Heard(SfxId.LevelUp) == before, $"junção={Heard(SfxId.ModMerge)} nível={ItemLevels.Level(model.equipment[(int)EquipSlot.Mod1])}");
            if (!DeepSpot(out CaveLayout cave, out Vector3 deep)) Check("caverna", false, "nenhuma serve");
            else yield return Under(cave, deep);
            yield return Go(home);
            SfxPlayer.instance.played -= Tally;
            pilot.Note($"RESULTADO som6b: {checks - failures}/{checks} ok, falhas={failures}");
            pilot.Leave();
        }

        static IEnumerator Under(CaveLayout cave, Vector3 deep)
        {
            TerrainGenerator terrain = Game.terrain;
            var above = new Vector3(deep.x, terrain.SurfaceHeight(deep.x, deep.z) + 0.1f, deep.z);
            CaveMouth mouth = cave.mouths[0];
            foreach (CaveMouth candidate in cave.mouths) if (Vector3.Distance(candidate.position, deep) < Vector3.Distance(mouth.position, deep)) mouth = candidate;
            var outward = new Vector3(mouth.outward.x, 0f, mouth.outward.y);
            Vector3 porch = mouth.position + outward * 6f;
            porch.y = terrain.SurfaceHeight(porch.x, porch.z) + 0.1f;
            var blaze = new GameObject("Fogo de teste");
            blaze.transform.position = deep + Vector3.up;
            AudioSource fire = blaze.AddComponent<AudioSource>();
            fire.clip = FireAudio.Crackle();
            fire.loop = true;
            fire.spatialBlend = 1f;
            fire.rolloffMode = AudioRolloffMode.Linear;
            fire.minDistance = 3f;
            fire.maxDistance = 42f;
            var muffle = blaze.AddComponent<SoundMuffle>();
            fire.Play();
            yield return Go(above);
            float straight = Vector3.Distance(SoundSpace.ear, blaze.transform.position);
            Check("fogo na caverna, morro em cima", muffle.gain < 0.05f, $"ganho={muffle.gain:F2} a {straight:F0} m em linha reta");
            Vector3 inside = Vector3.zero;
            float nearest = float.MaxValue;
            foreach (Vector3 point in cave.tunnels[mouth.tunnel].points)
            {
                float gap = Mathf.Abs(cave.Depth(point.x, point.z) - 10f);
                if (gap >= nearest) continue;
                nearest = gap;
                inside = point;
            }
            blaze.transform.position = inside + Vector3.up;
            yield return Go(porch);
            Check("fogo perto da boca, ouvido de fora", muffle.gain > 0.15f, $"ganho={muffle.gain:F2} a {Vector3.Distance(SoundSpace.ear, blaze.transform.position):F0} m");
            Object.Destroy(blaze);
            SoundSpace.Resolve(deep + Vector3.up, 400f, out SoundSpace.Heard path);
            SoundLoop loop = SoundLoop.Attach(null, SfxId.EngineDrive, path.distance + 4f);
            loop.transform.position = deep + Vector3.up;
            loop.Play();
            yield return new WaitForSeconds(1.2f);
            bool heard = loop.output != null && loop.output.isPlaying;
            player.ServerTeleport(above, 0f);
            float closest = float.MaxValue;
            float until = Time.time + 1.6f;
            while (Time.time < until)
            {
                if (loop.output.isPlaying && loop.output.volume > 0.002f) closest = Mathf.Min(closest, Vector3.Distance(loop.output.transform.position, loop.transform.position));
                yield return null;
            }
            Check("laço some sem saltar para baixo dos pés", heard && closest > 3f && !loop.output.isPlaying, $"tocava={heard} parou={!loop.output.isPlaying} alto-falante ficou a {closest:F0} m da fonte");
            Object.Destroy(loop.gameObject);
        }

        static void Report(SfxId id, AudioSource source)
        {
            if (netLines++ > 260) return;
            float away = source.spatialBlend < 0.5f ? 0f : Vector3.Distance(SoundSpace.ear, source.transform.position);
            pilot.Note($"[{Time.time - netStart:F1}] som {id} a {away:F0} m volume {source.volume:F2}");
        }

        static void Told(string text, Color color) => pilot.Note($"[{Time.time - netStart:F1}] aviso {text}");

        static void RunNet(AutoPilot runner, PlayerAgent agent, float t)
        {
            pilot = runner;
            player = agent;
            if (!Game.isServer)
            {
                if (!runner.Once("som6rede")) return;
                netStart = Time.time;
                SfxPlayer.instance.played += Report;
                GameEvents.notified += Told;
                return;
            }
            PlayerAgent guest = Game.players.Find(item => item != null && item != agent);
            if (guest != null && runner.Once("som6rede")) runner.StartCoroutine(Host(guest));
        }

        static IEnumerator Host(PlayerAgent guest)
        {
            player.vitals.godMode = true;
            netStart = Time.time;
            Vector3 meeting = player.transform.position + Vector3.right * 3f;
            float limit = Time.time + 120f;
            while (Time.time < limit && (guest == null || Vector3.Distance(guest.transform.position, player.transform.position) > 8f))
            {
                guest = Game.players.Find(item => item != null && item != player);
                if (guest != null) guest.ServerTeleport(meeting, 0f);
                yield return new WaitForSeconds(2f);
            }
            if (guest == null) yield break;
            guest.vitals.godMode = true;
            pilot.Note($"[{Time.time - netStart:F1}] convidado chegou");
            yield return new WaitForSeconds(3f);
            for (int round = 0; round < 2; round++)
            {
                ChallengeAltar altar = ChallengeAltar.all[round];
                Vector3 spot = altar.transform.position + (round == 0 ? Vector3.right * 14f : Vector3.right * 260f * (altar.transform.position.x > 0f ? -1f : 1f));
                spot.y = Game.terrain.GetHeight(spot.x, spot.z) + 1f;
                guest.ServerTeleport(spot, 0f);
                player.ServerTeleport(altar.transform.position + Vector3.forward * 12f + Vector3.up * 2f, 0f);
                yield return new WaitForSeconds(3f);
                pilot.Note($"[{Time.time - netStart:F1}] altar {round} com o convidado a {Vector3.Distance(guest.transform.position, altar.transform.position):F0} m");
                AltarSystem.instance.forcedRoll = 0.5f;
                AltarSystem.instance.ServerActivate(altar, player);
                yield return new WaitForSeconds(altar.summonTime + 2f);
                IReadOnlyList<Enemy> list = Game.enemies.active;
                var giants = new List<Enemy>();
                for (int i = 0; i < list.Count; i++) if (list[i] != null && list[i].isAlive && list[i].isChampion) giants.Add(list[i]);
                foreach (Enemy giant in giants) giant.ApplyDamage(new DamageInfo(99999f, giant.center, Vector3.forward, DamageSource.Bullet).WithAttacker(AttackerKind.Player, player.OwnerClientId, 0));
                pilot.Note($"[{Time.time - netStart:F1}] {giants.Count} gigantes mortos");
                yield return new WaitForSeconds(3f);
                pilot.Note($"[{Time.time - netStart:F1}] fase {altar.phase}");
                Vector3 ground = player.transform.position + Vector3.forward * 4f;
                ground.y = Game.terrain.GetHeight(ground.x, ground.z);
                StructurePiece built = Game.building.ServerSpawn(Game.building.catalog.Find("parede_metal"), new StructureSave { pieceId = "parede_metal", position = ground, rotation = Quaternion.identity, ownerName = player.displayName }, true);
                yield return new WaitForSeconds(1f);
                built.ServerSetLevel(1);
                built.ServerPlayUpgraded();
                yield return new WaitForSeconds(1.5f);
                pilot.Note($"[{Time.time - netStart:F1}] parede derrubada");
                built.ServerDestroy(false);
                yield return new WaitForSeconds(2f);
            }
            pilot.Note("fim");
        }
    }
}
