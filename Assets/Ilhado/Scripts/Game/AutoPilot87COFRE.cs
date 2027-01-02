using System.Collections;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot87COFRE
    {
        static AutoPilot pilot;
        static PlayerAgent me;
        static int passed;
        static int failed;

        static SecretVault net => SecretVault.instance;
        static MafiaVault door => net != null ? net.vaultDoor : null;

        public static void Register()
        {
            passed = 0;
            failed = 0;
            Mode("cofre87", Alone, false);
            Mode("cofreVolta87", Back, false);
            Mode("cofreRede87", Pair, true);
            Mode("cofreTarde87", Late, true);
        }

        static void Mode(string flag, System.Func<IEnumerator> run, bool shared)
        {
            AutoPilot.RegisterMode(flag, (owner, player, t) =>
            {
                if (t < 2f || !owner.Once(flag)) return;
                pilot = owner;
                me = player;
                owner.Once("timeout");
                owner.StartCoroutine(run());
            });
            if (shared) AutoPilot.ShareMode(flag);
        }

        static void Check(bool ok, string text)
        {
            if (ok) passed++;
            else failed++;
            pilot.Note((ok ? "OK    " : "FALHA ") + text);
        }

        static WaitForSecondsRealtime Wait(float seconds) => new WaitForSecondsRealtime(seconds);

        static IEnumerator Until(System.Func<bool> ready, float seconds)
        {
            for (float since = Time.realtimeSinceStartup; !ready() && Time.realtimeSinceStartup - since < seconds;) yield return null;
        }

        static IEnumerator End(string name)
        {
            pilot.Note($"resultado {name}: {passed} OK, {failed} falhas");
            yield return Wait(0.5f);
            pilot.Leave();
        }

        static Vector3 At(float x, float y, float z) => door.transform.TransformPoint(new Vector3(x, y, z));

        static bool Blocked() => Physics.Linecast(At(0f, 1.2f, 3f), At(0f, 1.2f, -2.2f), Layers.worldMask, QueryTriggerInteraction.Ignore);

        static void Stand(Vector3 spot, Vector3 look)
        {
            Vector3 way = look - spot;
            me.motor.Teleport(spot, Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg);
        }

        static void Shoot(string name) => pilot.DroneShot(name, At(-2.6f, 1.75f, 5.2f), At(0.2f, 1.2f, 0f), 62f, 200f);

        static IEnumerator Shut()
        {
            net.vaultOpen.Value = false;
            net.vaultTurn.Value = 0f;
            yield return Wait(6.5f);
        }

        static IEnumerator Alone()
        {
            yield return Until(() => door != null, 20f);
            Check(door != null, "porta do cofre montada no gancho");
            if (door == null)
            {
                yield return End("cofre");
                yield break;
            }
            me.vitals.godMode = true;
            Stand(At(-0.6f, 0.1f, 2.1f), At(0f, 0f, 0f));
            yield return Wait(2f);
            Check(Mathf.Abs(me.transform.position.y - At(0f, 0f, 0f).y) < 0.5f, $"pé no piso da antessala: {me.transform.position.y - At(0f, 0f, 0f).y:0.00}");
            Check(Blocked(), "fechada: ninguém passa");
            Check(door.GetPrompt(me) != null && door.CanInteract(me), "aviso: " + door.GetPrompt(me));
            Shoot("porta_fechada");
            door.holdForTest = true;
            door.Interact(me);
            float since = Time.time;
            yield return Wait(8f);
            float eight = net.vaultTurn.Value;
            Check(eight > 0.25f && eight < 0.4f, $"8 s segurando: {eight * 100f:0}%, aviso {door.GetPrompt(me)}");
            Shoot("porta_girando");
            door.holdForTest = false;
            yield return Wait(4f);
            Check(net.vaultTurn.Value < eight + 0.04f && !door.isOpen, $"soltou e parou: {net.vaultTurn.Value * 100f:0}%");
            door.holdForTest = true;
            door.Interact(me);
            yield return Until(() => door.isOpen, 30f);
            Check(door.isOpen, $"segredo cedeu em {Time.time - since:0} s");
            yield return Wait(3.2f);
            Shoot("porta_abrindo");
            yield return Wait(4.5f);
            door.holdForTest = false;
            Check(!Blocked() && door.openness > 0.99f, "aberta: passagem livre");
            Shoot("porta_aberta");
            Stand(At(0f, 0.15f, -0.9f), At(0f, 0f, -5f));
            yield return Wait(1.2f);
            Check(Mathf.Abs(me.transform.position.y - At(0f, 0f, 0f).y) < 0.5f, "de pé na soleira redonda");
            pilot.DroneShot("cofre_dentro", At(0f, 1.75f, -2.2f), At(0f, 0.9f, -9f), 72f, 200f);
            bool saved = Game.save != null && Game.save.SaveSilently();
            Check(saved, "mundo gravado com a porta aberta");
            Stand(At(-1.8f, 0.1f, 5f), At(0f, 0f, 0f));
            yield return Shut();
            Check(!door.isOpen && Blocked(), "fechou de novo para a prova");
            DamageSystem.Explode(At(0f, 1f, 0.9f), 3f, 20f, 120f, default);
            yield return Wait(0.5f);
            Check(!door.isOpen, "uma granada não abre");
            DamageSystem.Explode(At(0f, 1f, 0.6f), 3.5f, 20f, 650f, default);
            yield return Wait(0.5f);
            Check(door.isOpen, "C4 na porta abre");
            yield return Shut();
            ItemDefinition key = Game.items.Find(MafiaRules.vaultKeyId);
            if (key == null) pilot.Note("AVISO chave_cofre ainda não existe nesta build");
            else
            {
                DebugCheats.Give(me, MafiaRules.vaultKeyId, 1);
                Stand(At(-0.6f, 0.1f, 2.1f), At(0f, 0f, 0f));
                yield return Wait(0.8f);
                pilot.Note("aviso com chave: " + door.GetPrompt(me));
                door.Interact(me);
                yield return Wait(0.8f);
                Check(door.isOpen && me.inventory.ServerCount(Game.items.IndexOf(MafiaRules.vaultKeyId)) == 0, "chave abre e é gasta");
            }
            if (!door.isOpen) net.vaultOpen.Value = true;
            yield return Wait(1f);
            yield return Garden();
            Check(Game.save != null && Game.save.SaveSilently(), "mundo gravado para a volta");
            yield return End("cofre");
        }

        static IEnumerator Garden()
        {
            Vector3[] spots = { new Vector3(4.6f, 0f, -7.1f), new Vector3(-2.4f, 0f, 9.4f), new Vector3(-27f, 0f, -2f), new Vector3(-19.4f, 0f, -17f), new Vector3(-23.4f, 0f, -24f), new Vector3(-25.4f, 0f, -42f), new Vector3(-24.4f, 0f, -52f) };
            for (int i = 0; i < spots.Length; i++)
            {
                Vector3 high = At(spots[i].x, 7.2f, spots[i].z);
                me.motor.Teleport(high, 0f);
                yield return Wait(2.2f);
                float level = me.transform.position.y - At(0f, 0f, 0f).y;
                Check(level > 4.4f && level < 7f, $"chão por cima do subsolo, ponto {i}: pé a {level:0.00} m do piso de baixo");
                pilot.DroneShot("jardim_" + i, At(spots[i].x - 6f, 8f, spots[i].z - 6f), At(spots[i].x, 5f, spots[i].z), 70f, 300f);
            }
        }

        static IEnumerator Back()
        {
            yield return Until(() => door != null, 30f);
            yield return Wait(1.5f);
            Check(door != null && net.vaultOpen.Value && door.isOpen && door.openness > 0.99f, "mundo recarregado: porta continua aberta");
            if (door != null) Check(!Blocked(), "mundo recarregado: passagem livre");
            if (door != null) Shoot("porta_depois_de_carregar");
            yield return End("volta");
        }

        static IEnumerator Pair()
        {
            yield return Until(() => door != null, 30f);
            Check(door != null && !door.isOpen, "porta montada e fechada");
            if (door == null)
            {
                yield return End("rede");
                yield break;
            }
            if (Game.isServer)
            {
                me.vitals.godMode = true;
                yield return Until(() => Game.players.Count > 1, 60f);
                for (int i = 0; i < Game.players.Count; i++) if (Game.players[i] != me) Game.players[i].vitals.godMode = true;
                yield return Until(() => net.vaultTurn.Value > 0.2f, 60f);
                Check(net.vaultTurn.Value > 0.2f, "servidor conta o giro do convidado");
                yield return Until(() => door.isOpen, 45f);
                Check(door.isOpen, "anfitrião vê a porta que o convidado abriu");
                yield return Wait(8f);
                yield return End("rede anfitrião");
                yield break;
            }
            Stand(At(-0.6f, 0.1f, 2.1f), At(0f, 0f, 0f));
            yield return Wait(3f);
            door.holdForTest = true;
            door.Interact(me);
            yield return Until(() => door.isOpen, 45f);
            Check(door.isOpen, "convidado abriu no segredo");
            yield return Wait(6.5f);
            Check(!Blocked(), "passagem livre para o convidado");
            yield return End("rede convidado");
        }

        static IEnumerator Late()
        {
            yield return Until(() => door != null, 30f);
            if (Game.isServer)
            {
                net.vaultOpen.Value = true;
                yield return Until(() => Game.players.Count > 1, 90f);
                yield return Wait(14f);
                Check(door != null && door.isOpen, "anfitrião abriu antes");
                yield return End("tarde anfitrião");
                yield break;
            }
            yield return Wait(1f);
            Check(door != null && door.isOpen && door.openness > 0.99f && !Blocked(), "quem entra depois já vê aberto");
            yield return End("tarde convidado");
        }
    }
}
