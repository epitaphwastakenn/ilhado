using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot5W
    {
        static bool Near(float value, float wanted, float slack = 0.6f) => Mathf.Abs(value - wanted) <= slack;

        static IEnumerator Refill(PlayerAgent player)
        {
            float limit = Time.time + 16f;
            while (player.weapon.energy01 < 1f && Time.time < limit) yield return null;
        }

        static IEnumerator Tap(PlayerAgent player)
        {
            wantFire = false;
            yield return Trigger(player);
        }

        static IEnumerator HoldFor(PlayerAgent player, float seconds)
        {
            yield return Weave(player, seconds);
            yield return Release(player);
        }

        static IEnumerator MagicProof(AutoPilot pilot, PlayerAgent player)
        {
            string only = Option("-so", "lume queda vazio besta arcabuz sentinela");
            yield return Hall(player);
            Listen(player);
            SetClock(false, 0.5f);
            Game.enemies.ServerKillAll(hall, 200f);
            foreach (string gun in new[] { "cajado_lume", "grimorio_queda", "cetro_vazio", "besta_pesada", "arcabuz_cristal" })
            {
                WeaponDefinition weapon = Game.items.Find(gun).weapon;
                pilot.Note($"{gun}: dano {weapon.damage * weapon.pellets:0}, estouro {weapon.explosionDamage:0}, corpo a corpo entre jogadores {PvpDamage.BodyDamage(weapon):0.0}, estouro entre jogadores {weapon.explosionDamage * PvpDamage.multiplier * weapon.pvpScale:0.0}");
            }
            if (only.Contains("lume")) yield return ProveLume(player);
            if (only.Contains("queda")) yield return ProveFall(player);
            if (only.Contains("besta")) yield return ProveQuarrel(player);
            if (only.Contains("arcabuz")) yield return ProveShards(player);
            if (only.Contains("sentinela")) ProveSentry();
            if (!only.Contains("vazio")) yield break;
            inHall = false;
            yield return Stage(player);
            yield return ProveVoid(player);
        }

        static IEnumerator ProveLume(PlayerAgent player)
        {
            yield return Equip(player, "cajado_lume");
            WeaponController weapon = player.weapon;
            WeaponDefinition staff = weapon.heldWeapon;
            AimPlate plate = AimPlate.Create("Alvo", hall + new Vector3(0f, 1.6f, 22f), new Vector3(0.8f, 1.8f, 0.5f), Color.red);
            Physics.SyncTransforms();
            yield return Face(player, plate.transform.position, 0.7f);
            Expect(weapon.castsLeft == 16 && weapon.energy01 >= 1f, $"cajado cheio: {weapon.castsLeft} usos");
            yield return Tap(player);
            yield return new WaitForSeconds(0.8f);
            Expect(plate.hits == 1 && Near(plate.total, staff.damage), $"toque acerta {plate.hits} vez a 22 m, {plate.total:0.0} de dano");
            yield return Refill(player);
            plate.Clear();
            yield return HoldFor(player, 1.05f);
            yield return new WaitForSeconds(1f);
            Expect(plate.hits == 4 && Near(plate.total, staff.damage * (1f + 3f * staff.chargeDamage.x), 1.5f), $"toque mais tres segurando: {plate.hits} acertos, {plate.total:0.0} de dano");
            yield return Refill(player);
            plate.Clear();
            Vector3 beside = plate.transform.position + new Vector3(1.6f, 0.3f, 0f);
            yield return Face(player, beside, 0.7f);
            yield return Tap(player);
            yield return new WaitForSeconds(0.8f);
            int bent = plate.hits;
            plate.Clear();
            yield return Face(player, plate.transform.position + new Vector3(5.4f, 0f, 0f), 0.7f);
            yield return Tap(player);
            yield return new WaitForSeconds(0.8f);
            Expect(bent == 1 && plate.hits == 0, $"curva atras do alvo a 1,6 m da mira ({bent} acerto) e ignora a 5,4 m ({plate.hits})");
            Slab("Biombo", hall + new Vector3(0f, 1.5f, 12f), new Vector3(3f, 3f, 0.3f), Swatch.CastleStoneLight);
            Physics.SyncTransforms();
            plate.Clear();
            yield return Refill(player);
            yield return Face(player, hall + new Vector3(0f, 1.6f, 12f), 0.7f);
            yield return HoldFor(player, 1.05f);
            yield return new WaitForSeconds(1f);
            Expect(plate.hits == 0, $"parede segura os lumes: {plate.hits} acertos atras dela");
            Object.Destroy(GameObject.Find("Biombo"));
            yield return Refill(player);
            int before = shots;
            float began = Time.time;
            while (weapon.castsLeft > 0 && Time.time < began + 14f) yield return Tap(player);
            int spent = shots - before;
            float took = Time.time - began;
            yield return null;
            before = shots;
            yield return Trigger(player, 0.3f);
            Expect(spent >= 16 && spent <= 17 && shots == before, $"esvazia em {spent} toques ({took:0.0} s) e nao sai mais nada");
            float empty = Time.time;
            yield return Refill(player);
            Expect(Near(Time.time - empty, 1f / staff.energyRate + staff.energyRest - 0.3f, 0.7f), $"enche sozinho em {Time.time - empty:0.0} s");
            yield return Equip(player, "fuzil_ak");
            yield return new WaitForSeconds(0.3f);
            plate.Clear();
            Object.Destroy(plate.gameObject);
        }

        static IEnumerator ProveFall(PlayerAgent player)
        {
            yield return Equip(player, "grimorio_queda");
            WeaponDefinition tome = player.weapon.heldWeapon;
            yield return Refill(player);
            AimPlate middle = AimPlate.Create("Meio", hall + new Vector3(0f, 0.9f, 14f), new Vector3(0.6f, 1.8f, 0.5f), Color.red);
            AimPlate edge = AimPlate.Create("Beira", hall + new Vector3(3.4f, 0.9f, 14f), new Vector3(0.6f, 1.8f, 0.5f), Color.yellow);
            AimPlate away = AimPlate.Create("Fora", hall + new Vector3(-5.6f, 0.9f, 14f), new Vector3(0.6f, 1.8f, 0.5f), Color.green);
            Physics.SyncTransforms();
            yield return Face(player, hall + new Vector3(0f, 0.02f, 13.7f), 0.8f);
            yield return HoldFor(player, 0.5f);
            float cast = Time.time;
            while (middle.hits == 0 && Time.time < cast + 3f) yield return null;
            float took = Time.time - cast;
            yield return new WaitForSeconds(0.3f);
            Expect(middle.hits == 1 && middle.total > tome.damage * 0.85f, $"queda no meio: {middle.total:0.0} de dano em {took:0.00} s");
            Expect(edge.hits == 1 && edge.total < middle.total * 0.75f && away.hits == 0, $"beira do circulo leva {edge.total:0.0} e fora dele {away.total:0.0}");
            BuildPiece wall = Game.building != null ? Game.building.catalog.Find("parede_madeira") : null;
            StructurePiece piece = wall != null ? Game.building.ServerSpawnFor(wall, hall + new Vector3(0f, 0f, 19f), Quaternion.identity, player) : null;
            yield return new WaitForSeconds(0.4f);
            if (piece != null)
            {
                float whole = piece.health.Value;
                yield return Refill(player);
                yield return Face(player, hall + new Vector3(0f, 0.02f, 17.4f), 0.8f);
                yield return HoldFor(player, 0.4f);
                yield return new WaitForSeconds(1.6f);
                Expect(piece != null && Near(piece.health.Value, whole, 0.01f), $"parede de madeira do lado da queda fica com {(piece != null ? piece.health.Value : 0f):0} de {whole:0}");
            }
            else pilot.Note("sem peca de construcao para o teste");
            if (piece != null && piece.IsSpawned) piece.NetworkObject.Despawn(true);
            yield return null;
            foreach (AimPlate plate in new[] { middle, edge, away }) Object.Destroy(plate.gameObject);
        }

        static IEnumerator ProveVoid(PlayerAgent player)
        {
            yield return Equip(player, "cetro_vazio");
            WeaponDefinition sceptre = player.weapon.heldWeapon;
            yield return Refill(player);
            var cast = new List<Enemy>();
            yield return Crowd("mumia", cast, new Vector2(4f, 16f), new Vector2(-4f, 16f), new Vector2(0f, 20f), new Vector2(0.4f, 15.4f));
            var from = new float[cast.Count];
            var life = new float[cast.Count];
            Vector3 center = Spot(0f, 1.2f, 15.6f);
            int solid = ~(Layers.enemyMask | Layers.playerMask);
            var hidden = new bool[cast.Count];
            int open = 0;
            for (int i = 0; i < cast.Count; i++)
            {
                from[i] = Vector3.Distance(cast[i].center, center);
                life[i] = cast[i].health.Value;
            }
            yield return Face(player, cast.Count > 3 ? cast[3].center : center, 0.8f);
            yield return HoldFor(player, 0.6f);
            float limit = Time.time + 3f;
            while (Game.projectiles.activePits == 0 && Time.time < limit) yield return null;
            float opened = Time.time;
            var shown = Object.FindAnyObjectByType<MagicPit>();
            Vector3 heart = shown != null ? shown.transform.position : cast.Count > 3 ? cast[3].center : center;
            pilot.Note($"poco a {Vector3.Distance(heart, center):0.0} m do meio, {heart.y - Game.terrain.GetHeight(heart.x, heart.z):0.0} m acima do chao");
            for (int i = 0; i < cast.Count; i++)
            {
                Vector3 way = heart - cast[i].center;
                Vector3 low = cast[i].transform.position + Vector3.up * 0.55f;
                hidden[i] = Physics.SphereCast(cast[i].center, 0.3f, way.normalized, out RaycastHit block, way.magnitude, solid, QueryTriggerInteraction.Ignore) || Physics.SphereCast(low, 0.3f, way.normalized, out block, way.magnitude, solid, QueryTriggerInteraction.Ignore);
                if (hidden[i]) pilot.Note($"entre o bicho {i} e o poco: {block.collider.name} a {block.distance:0.0} m");
                open += hidden[i] ? 0 : 1;
            }
            yield return new WaitForSeconds(MagicRules.voidSeconds - 0.15f);
            float worst = 0f;
            var note = new System.Text.StringBuilder();
            for (int i = 0; i < cast.Count; i++)
            {
                float now = cast[i] != null ? Vector3.Distance(cast[i].center, center) : 0f;
                note.Append($" {from[i]:0.0}->{now:0.0}{(hidden[i] ? " (atras de cobertura)" : "")}");
                if (!hidden[i]) worst = Mathf.Max(worst, now);
            }
            Expect(cast.Count == 4 && open >= 3 && worst < 3f, $"poco puxa:{note} m");
            yield return new WaitForSeconds(0.4f);
            note.Clear();
            bool all = true;
            for (int i = 0; i < cast.Count; i++)
            {
                float lost = life[i] - (cast[i] != null && cast[i].IsSpawned ? Mathf.Max(0f, cast[i].health.Value) : 0f);
                note.Append($" {lost:0}");
                all &= hidden[i] || lost >= Mathf.Min(life[i], sceptre.damage * 0.5f) - 1f;
            }
            Expect(all && Game.projectiles.activePits == 0, $"fecha em {Time.time - opened:0.0} s, tirou{note} de vida (dano {sceptre.damage:0})");
            yield return Refill(player);
            yield return Face(player, Spot(0f, 9f, 34f), 0.8f);
            yield return HoldFor(player, 0.6f);
            yield return new WaitForSeconds(0.35f);
            Press(player);
            float asked = Time.time;
            while (Game.projectiles.activePits == 0 && Time.time < asked + 2f) yield return null;
            Expect(Time.time - asked < 0.35f, $"segundo toque abre no ar em {Time.time - asked:0.00} s");
            yield return new WaitForSeconds(2f);
            Game.enemies.ServerKillAll(stagePosition, 200f);
        }

        static IEnumerator ProveQuarrel(PlayerAgent player)
        {
            yield return Equip(player, "besta_pesada");
            WeaponDefinition bow = player.weapon.heldWeapon;
            DebugCheats.Give(player, "virote_lume", 12);
            AimPlate plate = AimPlate.Create("Alvo", hall + new Vector3(0f, 1.6f, 20f), new Vector3(0.8f, 1.8f, 0.5f), Color.red);
            AimPlate mate = AimPlate.Create("Vizinho", hall + new Vector3(2.2f, 1.6f, 20f), new Vector3(0.8f, 1.8f, 0.5f), Color.yellow);
            Physics.SyncTransforms();
            wantAim = true;
            yield return Face(player, plate.transform.position, 1f);
            yield return Trigger(player);
            wantAim = false;
            yield return new WaitForSeconds(0.35f);
            float direct = plate.total;
            int early = mate.hits;
            yield return new WaitForSeconds(0.8f);
            Expect(Near(direct, bow.damage) && early == 0, $"virote crava: {direct:0.0} de dano e o vizinho ainda inteiro");
            Expect(plate.total > direct + bow.explosionDamage * 0.8f && mate.hits == 1, $"luz abre depois: mais {plate.total - direct:0.0} no alvo e {mate.total:0.0} no vizinho a 2,2 m");
            Object.Destroy(plate.gameObject);
            Object.Destroy(mate.gameObject);
        }

        static IEnumerator ProveShards(PlayerAgent player)
        {
            yield return Equip(player, "arcabuz_cristal");
            WeaponDefinition gun = player.weapon.heldWeapon;
            DebugCheats.Give(player, "estilhaco_geodo", 20);
            AimPlate plate = AimPlate.Create("Alvo", hall + new Vector3(0f, 1.6f, 6f), new Vector3(3f, 3f, 0.4f), Color.red);
            Physics.SyncTransforms();
            yield return Face(player, plate.transform.position, 0.8f);
            yield return Trigger(player);
            yield return new WaitForSeconds(0.4f);
            Expect(plate.hits == gun.pellets && Near(plate.total, gun.damage * gun.pellets, 1f), $"disparo perto: {plate.hits} estilhacos, {plate.total:0.0} de dano");
            plate.transform.position = hall + new Vector3(-6.4f, 1.6f, 14f);
            plate.transform.localScale = new Vector3(0.4f, 4f, 6f);
            Physics.SyncTransforms();
            Slab("Quina", hall + new Vector3(-1f, 2f, 3.2f), new Vector3(2f, 4f, 0.4f), Swatch.CastleStoneLight);
            Physics.SyncTransforms();
            plate.Clear();
            yield return Face(player, hall + new Vector3(9.9f, 1.6f, 5.5f), 0.8f);
            for (int i = 0; i < 2; i++)
            {
                yield return Trigger(player, 6f);
                yield return new WaitForSeconds(0.6f);
                yield return Face(player, hall + new Vector3(9.9f, 1.6f, 5.5f), 0.8f);
            }
            Expect(plate.hits > 0, $"estilhacos quicam na parede e voltam: {plate.hits} acertos na chapa do outro lado, {plate.total:0.0} de dano");
            Object.Destroy(GameObject.Find("Quina"));
            Object.Destroy(plate.gameObject);
        }

        static void ProveSentry()
        {
            BuildPiece kind = Game.building != null ? Game.building.catalog.Find(Defenses.sentryId) : null;
            StructurePiece piece = kind != null ? Game.building.ServerSpawnFor(kind, hall + new Vector3(4f, 0f, 2f), Quaternion.identity, Game.localPlayer) : null;
            Sentry sentry = piece != null ? piece.GetComponent<Sentry>() : null;
            if (sentry == null)
            {
                pilot.Note("sem sentinela para o teste");
                return;
            }
            int refused = 0;
            foreach (string id in magics) if (!sentry.Takes(Game.items.Find(id))) refused++;
            Expect(refused == 3 && sentry.Takes(Game.items.Find("arcabuz_cristal")) && sentry.Takes(Game.items.Find("besta_pesada")) && sentry.Takes(Game.items.Find("fuzil_ak")), $"sentinela recusa as {refused} armas magicas e aceita arcabuz, besta e fuzil: {sentry.refusal}");
        }
    }
}
