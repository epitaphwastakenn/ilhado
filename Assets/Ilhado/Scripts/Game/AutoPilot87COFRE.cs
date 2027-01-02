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

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            passed = 0;
            failed = 0;
            Mode("cofre87", Alone, false);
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
            Check(Game.terrain.GetHeight(door.center.x, door.center.z) > door.center.y, "jardim por cima do cofre");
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
            Check(saved && Game.save.current != null && Game.save.current.mafiaVault, "aberto fica salvo no mundo");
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
            yield return End("cofre");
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
