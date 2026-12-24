using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot7APARECE
    {
        static void SetMemory(string name, object value) => typeof(VultoMemory).GetProperty(name, BindingFlags.Static | BindingFlags.Public).GetSetMethod(true).Invoke(null, new[] { value });

        static void Rhythm()
        {
            int wrong = 0;
            var first = new int[31];
            for (int i = 0; i < 4000; i++)
            {
                ulong world = VultoMemory.Hash("mundo" + i + "|pessoa" + i * 7);
                int a = VultoMemory.DayOf(world, 0);
                int b = VultoMemory.DayOf(world, 1);
                int c = VultoMemory.DayOf(world, 2);
                int d = VultoMemory.DayOf(world, 3);
                int e = VultoMemory.DayOf(world, 4);
                if (a < 1 || a > 3 || b < 7 || b > 12 || c < 20 || c > 30 || d - c < 15 || d - c > 25 || e - d < 15 || e - d > 25) wrong++;
                first[a]++;
                first[b]++;
                first[c]++;
            }
            Check(wrong == 0, $"ritmo: 4000 mundos dentro das janelas; dia 1 a 3: {first[1]} {first[2]} {first[3]}; 7 a 12: {first[7]} {first[8]} {first[9]} {first[10]} {first[11]} {first[12]}");
            int same = 0;
            for (int i = 0; i < 2000; i++)
            {
                if (VultoMemory.DayOf(VultoMemory.Hash("mundo" + i + "|ana"), 1) == VultoMemory.DayOf(VultoMemory.Hash("mundo" + i + "|bia"), 1)) same++;
            }
            Check(same > 220 && same < 450, $"ritmo: duas pessoas no mesmo mundo coincidem {same} de 2000 vezes, como sorteio");
            ulong here = VultoMemory.Hash("teste|" + System.DateTime.UtcNow.Ticks);
            int day = VultoMemory.DayOf(here, 0);
            SetMemory("lastTicks", 0L);
            SetMemory("lastPlay", VultoMemory.playSeconds - 4000.0);
            Check(VultoMemory.IsDue(here, day) && VultoMemory.IsDue(here, day + 3) && !VultoMemory.IsDue(here, VultoMemory.DayOf(here, 1) - 1 > day + 3 ? day + 4 : 0), "ritmo: vale no dia sorteado e por mais 3 dias");
            SetMemory("lastTicks", System.DateTime.UtcNow.AddDays(-2).Ticks);
            Check(!VultoMemory.IsDue(here, day) && VultoMemory.IsDue(here, VultoMemory.DayOf(here, 1)), "ritmo: visto ha menos de 4 dias pula so a primeira janela");
            SetMemory("lastPlay", VultoMemory.playSeconds - 1800.0);
            Check(!VultoMemory.IsDue(here, VultoMemory.DayOf(here, 1)), "ritmo: nunca com menos de 60 minutos de jogo");
            SetMemory("lastPlay", VultoMemory.playSeconds - 4000.0);
            for (int i = 0; i < 12; i++) VultoMemory.Record(here, day, VultoKind.Ridge);
            SetMemory("lastPlay", VultoMemory.playSeconds - 4000.0);
            SetMemory("lastTicks", 0L);
            Check(!VultoMemory.IsDue(here, day) && VultoMemory.IsDue(here, VultoMemory.DayOf(here, 1)) && VultoMemory.IsDue(here, VultoMemory.DayOf(here, 2)), "ritmo: doze pedidos no mesmo dia gastam so a janela daquele dia");
            VultoMemory.Record(here, VultoMemory.DayOf(here, 0) + 4, VultoKind.Cave);
            SetMemory("lastPlay", VultoMemory.playSeconds - 4000.0);
            Check(!VultoMemory.IsDue(here, VultoMemory.DayOf(here, 1)) && VultoMemory.IsDue(here, VultoMemory.DayOf(here, 2)), "ritmo: pedido entre janelas gasta so a proxima");
            string path = Path.Combine(SaveFolders.root, "Perfil", "cenario-teste.dat");
            int before = VultoMemory.sightings;
            typeof(VultoMemory).GetMethod("ResetStatics", BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, null);
            VultoMemory.Load();
            Check(File.Exists(path) && VultoMemory.sightings == before && VultoMemory.lastKind == VultoKind.Cave && !VultoMemory.IsDue(here, VultoMemory.DayOf(here, 1)) && VultoMemory.AgeOf(VultoKind.Cave) == 0 && VultoMemory.AgeOf(VultoKind.Ridge) == 1 && VultoMemory.AgeOf(VultoKind.Scope) == 99, $"memoria: volta do arquivo ({new FileInfo(path).Length} bytes)");
            Twins(path, here, before);
        }

        static void SetDirector(string field, object value) => typeof(VultoDirector).GetField(field, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(VultoDirector.current, value);

        static void Forget() => typeof(VultoMemory).GetMethod("ResetStatics", BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, null);

        static void Twins(string path, ulong here, int before)
        {
            ulong other = VultoMemory.Hash("outro mundo");
            byte[] first = File.ReadAllBytes(path);
            VultoMemory.Record(other, 1, VultoKind.Window);
            byte[] second = File.ReadAllBytes(path);
            File.WriteAllBytes(path, first);
            Forget();
            VultoMemory.Load();
            VultoMemory.AddPlay(5.0);
            File.WriteAllBytes(path, second);
            VultoMemory.Save();
            Forget();
            VultoMemory.Load();
            Check(VultoMemory.sightings == before + 1 && VultoMemory.VisitsIn(other) == 1 && VultoMemory.VisitsIn(here) == 13, "memoria: duas copias abertas nao se apagam");
            byte[] whole = File.ReadAllBytes(path);
            using (new FileStream(path, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
            {
                Forget();
                VultoMemory.Load();
                VultoMemory.AddPlay(1.0);
                VultoMemory.Save();
            }
            Check(VultoMemory.unread && File.ReadAllBytes(path).Length == whole.Length, "memoria: arquivo preso nao e trocado por zeros");
            VultoMemory.Save();
            Check(!VultoMemory.unread && VultoMemory.sightings == before + 1, "memoria: solto o arquivo, le de novo e so entao grava");
            File.WriteAllBytes(path, new byte[] { 4, 0, 0, 0, 9 });
            Forget();
            VultoMemory.Load();
            Check(VultoMemory.sightings == before + 1, "memoria: arquivo cortado volta da copia");
        }

        static void Cost(VultoDirector director)
        {
            var step = (System.Action)System.Delegate.CreateDelegate(typeof(System.Action), director, typeof(VultoDirector).GetMethod("LateUpdate", BindingFlags.Instance | BindingFlags.NonPublic));
            const int turns = 200000;
            step();
            long bytes = System.GC.GetAllocatedBytesForCurrentThread();
            var watch = System.Diagnostics.Stopwatch.StartNew();
            for (int i = 0; i < turns; i++) step();
            double micros = watch.Elapsed.TotalMilliseconds * 1000.0 / turns;
            bytes = System.GC.GetAllocatedBytesForCurrentThread() - bytes;
            Check(micros < 3.0 && bytes < 4096, $"parado custa {micros:0.000} us por quadro e {bytes} bytes em {turns} quadros");
        }

        static IEnumerator Natural()
        {
            Rhythm();
            VultoDirector director = VultoDirector.current;
            Cost(director);
            VultoDirector.hurried = false;
            VultoDirector.rehearsed = true;
            ulong world = (ulong)typeof(VultoDirector).GetMethod("World", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(director, null);
            typeof(VultoMemory).GetMethod("ResetStatics", BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, null);
            string path = Path.Combine(SaveFolders.root, "Perfil", "cenario-teste.dat");
            if (File.Exists(path)) File.Delete(path);
            if (File.Exists(path + ".bak")) File.Delete(path + ".bak");
            VultoMemory.Load();
            SetMemory("sightings", (int)Number("-vultoVezes", 0));
            judge = new GameObject("[Juiz]").AddComponent<Judge>();
            judge.title = "natural";
            judge.filming = true;
            judge.filmEvery = 15;
            var outcome = new Outcome();
            judge.outcome = outcome;
            int day = VultoMemory.DayOf(world, 0);
            int before = VultoMemory.sightings;
            Say($"dia sorteado {day}, hoje {Game.world.day.Value}, chefe em {Game.world.daysUntilBoss}");
            Game.world.day.Value = day == 1 ? 1 : day - 1;
            float quiet = Time.time + 40f;
            bool early = false;
            while (day > 1 && Time.time < quiet)
            {
                early |= director.phase != "Idle";
                yield return null;
            }
            Check(!early, "natural: antes do dia sorteado nao procura");
            Game.world.day.Value = day;
            Clock(false, 0.05f);
            if (Has("-vultoDepressa"))
            {
                yield return null;
                VultoDirector.patience = 1.5f;
                SetDirector("entered", Mathf.Max(0.01f, Time.time - 170f));
                SetDirector("delayDay", day);
                SetDirector("delayUntil", Time.time + 15f);
            }
            float began = Time.time;
            pilot.StartCoroutine(Wander(pilot, player));
            float limit = Time.time + Number("-vultoLimite", 1500f);
            float killed = 0f;
            float started = -1f;
            float told = Time.time + 60f;
            while (VultoMemory.sightings == before && Time.time < limit)
            {
                if (started < 0f && director.phase != "Idle") started = Time.time - began;
                if (Time.time > killed)
                {
                    killed = Time.time + 6f;
                    Calm();
                    Game.world.day.Value = day;
                }
                if (Time.time > told)
                {
                    told = Time.time + 60f;
                    Say($"  {Time.time - began:0} s: {director.phase} {director.searching} humor '{director.mood}' contas {string.Join(" ", director.places.tally)} {director.places.refusal}");
                }
                yield return null;
            }
            wandering = false;
            yield return null;
            Check(VultoMemory.sightings == before + 1 && outcome.placed == 0, $"natural: comecou a procurar aos {started:0} s e foi visto aos {Time.time - began:0} s, tipo {VultoMemory.lastKind}, a {outcome.distance:0} m, posto {outcome.placed} px, saiu por {outcome.ending} com {outcome.removed} px");
            float after = Time.time + 120f;
            bool again = false;
            while (Time.time < after)
            {
                again |= director.phase != "Idle";
                yield return null;
            }
            Check(!again, "natural: depois de visto nao procura de novo");
        }
    }
}
