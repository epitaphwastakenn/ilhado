using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot5W
    {
        static readonly string[] abismoOrder = { "montante_geodo", "sabre_sineiro", "foice_lume", "lamina_juramento" };

        static IEnumerator AbismoNet(AutoPilot pilot, PlayerAgent player)
        {
            float limit = Time.time + 130f;
            PlayerAgent other = null;
            if (Game.isServer)
            {
                yield return Equip(player, "lamina_juramento");
                wantAim = true;
            }
            while (other == null && Time.time < limit)
            {
                foreach (PlayerAgent one in Game.players) if (one != null && one != player && one.IsSpawned && one.isIdentified && one.weapon != null) other = one;
                yield return null;
            }
            if (other == null)
            {
                Expect(false, "o outro jogador não chegou");
                yield break;
            }
            Vector3 feet = BuildRange(null, 60f);
            if (Game.isServer) yield return AbismoHost(player, other, feet);
            else yield return AbismoGuest(player, other, feet);
        }

        static IEnumerator AbismoHost(PlayerAgent player, PlayerAgent other, Vector3 feet)
        {
            player.vitals.godMode = true;
            other.vitals.godMode = true;
            Game.world.SetPvp(false);
            player.vitals.spawnProtection = 0f;
            other.vitals.spawnProtection = 0f;
            player.motor.Teleport(feet + new Vector3(5f, 0.1f, 2f), 270f);
            yield return new WaitForSeconds(7f);
            wantAim = false;
            var group = new List<Enemy>();
            foreach (string id in abismoOrder)
            {
                other.ServerTeleport(feet + new Vector3(0f, 0.1f, 0f), 0f);
                yield return new WaitForSeconds(0.6f);
                if (id == "sabre_sineiro") group.Add(Dummy("mumia", feet + new Vector3(0f, 0.1f, -3.2f), 60f));
                else if (id == "foice_lume") for (int i = -1; i <= 1; i++) group.Add(Dummy("mumia", feet + new Vector3(i * 1.4f, 0.1f, 3.4f), 60f));
                else group.Add(Dummy("mumia", feet + new Vector3(0f, 0.1f, 2f), 60f));
                if (id == "montante_geodo") group.Add(Dummy("mumia", feet + new Vector3(0f, 0.1f, 8f), 60f));
                if (id == "lamina_juramento") group.Add(Dummy("mumia", feet + new Vector3(1.6f, 0.1f, 4f), 60f));
                other.vitals.godMode = false;
                other.vitals.ServerReviveFull();
                other.vitals.ApplyDamage(new DamageInfo(30f, feet, Vector3.zero, DamageSource.Debug));
                other.vitals.godMode = true;
                float[] start = group.ConvertAll(one => one.health.Value).ToArray();
                float reach = Flat(group[0].transform.position - other.transform.position);
                other.inventory.ServerClear();
                DebugCheats.Give(other, id, 1);
                int warmest = 0;
                bool dizzy = false;
                bool worn = false;
                bool shielded = false;
                float closest = reach;
                float until = Time.time + 34f;
                while (Time.time < until && Game.players.Count > 1 && !(other.weapon.act.art != null && other.weapon.act.art == MeleeArts.Of(id) && other.weapon.act.guarding))
                {
                    warmest = Mathf.Max(warmest, other.weapon.bladeEmbers);
                    dizzy |= id == "sabre_sineiro" && group[0].isStaggered && other.weapon.act.index == 2;
                    closest = Mathf.Min(closest, Flat(group[0].transform.position - other.transform.position));
                    worn |= other.GetComponentInChildren<BladeSoul>() != null;
                    if (id != "sabre_sineiro") Freeze(group);
                    yield return null;
                }
                shielded = other.GetComponentInChildren<BladeShield>() != null;
                bool signalled = other.weapon.act.guarding;
                float first = start[0] - group[0].health.Value;
                float last = start[start.Length - 1] - group[group.Count - 1].health.Value;
                if (id == "montante_geodo") Expect(signalled && worn && warmest >= 3 && first > 150f && last > 30f, $"anfitrião: geodo do visitante chegou a {warmest} brasas, feriu {first:0} de perto e {last:0} a 8 m com a fenda");
                if (id == "sabre_sineiro") Expect(signalled && dizzy && first > 8f, $"anfitrião: badalada do visitante deixou tonto quem estava atrás={dizzy}, {first:0} de dano");
                if (id == "foice_lume") Expect(signalled && closest < reach - 0.6f && first > 60f, $"anfitrião: foice do visitante puxou de {reach:0.0} para {closest:0.0} m, {first:0} de dano");
                if (id == "lamina_juramento")
                {
                    other.vitals.godMode = false;
                    float full = other.vitals.health.Value;
                    group[0].Hurt(other, 20f, Vector3.back, DamageSource.Melee);
                    yield return null;
                    bool parried = Mathf.Approximately(full, other.vitals.health.Value);
                    bool blind = group[1].isStaggered;
                    yield return new WaitForSeconds(0.9f);
                    full = other.vitals.health.Value;
                    group[0].Hurt(other, 20f, Vector3.back, DamageSource.Bullet);
                    yield return null;
                    float shot = full - other.vitals.health.Value;
                    other.vitals.godMode = true;
                    player.motor.Teleport(other.transform.position - Vector3.forward * 1.1f, 0f);
                    yield return new WaitForSeconds(0.25f);
                    player.vitals.godMode = false;
                    player.vitals.ServerReviveFull();
                    full = player.vitals.health.Value;
                    group[0].Hurt(player, 20f, Vector3.back, DamageSource.Melee);
                    yield return null;
                    float covered = full - player.vitals.health.Value;
                    full = player.vitals.health.Value;
                    group[0].Hurt(player, 20f, Vector3.forward, DamageSource.Bullet);
                    yield return null;
                    float bare = full - player.vitals.health.Value;
                    player.vitals.godMode = true;
                    Expect(covered < 3f && bare > 15f, $"anfitrião: colado atrás do escudo do visitante levou {covered:0.0} de 20 da frente e {bare:0.0} de 20 vindo de trás");
                    Expect(signalled && shielded && parried && blind && Mathf.Abs(shot - 5f) < 0.6f, $"anfitrião: visitante aparou={parried}, clarão deixou o vizinho tonto={blind}, bala no escudo passou {shot:0.0} de 20, escudo visível={shielded}");
                }
                yield return new WaitForSeconds(1.5f);
                Sweep(group);
                yield return new WaitForSeconds(1f);
            }
            yield return new WaitForSeconds(3f);
        }

        static int Showing<T>() where T : Component
        {
            int count = 0;
            foreach (T one in Object.FindObjectsByType<T>(FindObjectsInactive.Exclude)) if (one.gameObject.activeInHierarchy) count++;
            return count;
        }

        static IEnumerator AbismoGuest(PlayerAgent player, PlayerAgent other, Vector3 feet)
        {
            float met = Time.time + 2.5f;
            bool dressed = false;
            while (Time.time < met)
            {
                dressed |= other.weapon.act.art != null && other.weapon.isGuarding && other.GetComponentInChildren<BladeSoul>() != null && other.GetComponentInChildren<BladeShield>() != null;
                yield return null;
            }
            Portrait(other, "anfitriao_guarda", new Vector3(-1.5f, 0.2f, 2.3f), 50f);
            yield return null;
            yield return null;
            Expect(dressed, "visitante vê a lâmina, o escudo e a guarda do anfitrião");
            var none = new List<Enemy>();
            foreach (string id in abismoOrder)
            {
                ushort index = Game.items.IndexOf(id);
                float limit = Time.time + 45f;
                while (Time.time < limit && player.inventory.model.Count(index) == 0) yield return null;
                yield return new WaitForSeconds(0.5f);
                int slot = player.inventory.model.Equipped(EquipSlot.Secondary).item == index ? 2 : player.inventory.model.Equipped(EquipSlot.Primary).item == index ? 1 : 3;
                if (slot == 3) player.inventory.RequestBindHotbarRpc(3, index);
                yield return new WaitForSeconds(0.3f);
                if (player.inventory.heldSlot.Value != slot) player.inventory.RequestSelectRpc((byte)slot);
                limit = Time.time + 4f;
                while (Time.time < limit && (player.weapon.heldItem == null || player.weapon.heldItem.id != id || player.weapon.drawProgress01 < 1f)) yield return null;
                MeleeAct act = player.weapon.act;
                if (act.art == null || player.weapon.heldItem.id != id)
                {
                    Expect(false, "visitante não conseguiu segurar " + id);
                    continue;
                }
                yield return new WaitForSeconds(0.8f);
                int seen = 0;
                if (id == "montante_geodo")
                {
                    yield return Click(player, 3, none);
                    yield return new WaitForSeconds(0.4f);
                    int warm = player.weapon.bladeEmbers;
                    wantFire = true;
                    GameInput.simulatedFireFrame = Time.frameCount + 1;
                    limit = Time.time + 3f;
                    while (Time.time < limit && !(act.charging && act.charge01 >= 1f)) yield return null;
                    wantFire = false;
                    limit = Time.time + 2.4f;
                    while (Time.time < limit)
                    {
                        seen = Mathf.Max(seen, Showing<GeodeSpire>());
                        yield return null;
                    }
                    Expect(warm >= 3 && seen >= 6 && player.weapon.bladeEmbers == 0, $"visitante: {warm} brasas acesas, viu {seen} cristais subirem e a luz ser gasta ({player.weapon.bladeEmbers})");
                }
                else if (id == "sabre_sineiro")
                {
                    for (int i = 0; i < 3; i++)
                    {
                        yield return Click(player, 1, none);
                        seen = Mathf.Max(seen, Showing<BladeSwell>());
                        if (i < 2) continue;
                    }
                    yield return Click(player, 3, none);
                    limit = Time.time + 1f;
                    while (Time.time < limit)
                    {
                        seen = Mathf.Max(seen, Showing<BladeSwell>());
                        yield return null;
                    }
                    Expect(seen >= 1, $"visitante: viu {seen} anéis do sino");
                }
                else if (id == "foice_lume")
                {
                    yield return Click(player, 3, none);
                    yield return new WaitForSeconds(0.6f);
                    Expect(player.GetComponentInChildren<BladeSoul>() != null, "visitante: foice acesa na mão");
                }
                yield return new WaitForSeconds(0.8f);
                wantAim = true;
                limit = Time.time + (id == "lamina_juramento" ? 3f : 1.2f);
                while (Time.time < limit)
                {
                    seen = Mathf.Max(seen, id == "lamina_juramento" ? Showing<BladeSwell>() : 0);
                    yield return null;
                }
                wantAim = false;
                if (id == "lamina_juramento") Expect(seen >= 1, $"visitante: viu o clarão do próprio escudo ({seen})");
                yield return new WaitForSeconds(1f);
            }
        }
    }
}
