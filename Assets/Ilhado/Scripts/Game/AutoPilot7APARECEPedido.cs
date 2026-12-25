using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot7APARECE
    {
        static IEnumerator Orders()
        {
            VultoDirector director = VultoDirector.current;
            VultoDirector.hurried = false;
            judge = new GameObject("[Juiz]").AddComponent<Judge>();
            judge.filming = Has("-vultoGrava");
            judge.filmEvery = 4;
            int rounds = (int)Number("-vultoLugares", 10);
            float limit = Number("-vultoLimite", 180f);
            VultoKind wanted = System.Enum.TryParse(Text("-vultoTipo", "Any"), out VultoKind parsed) ? parsed : VultoKind.Any;
            while (Time.time < 12f) yield return null;
            var split = new SortedDictionary<string, int>();
            foreach (string manner in Text("-vultoModo", "parado,anda").Split(','))
            {
                var times = new List<float>();
                int lost = 0;
                int dirty = 0;
                for (int i = 0; i < rounds; i++)
                {
                    var seat = new Seat { label = manner, feet = Game.pois.RandomSpawnPoint(), yaw = Between(0f, 360f) };
                    if (i % 3 == 2) seat = seats[random.Next(seats.Count)];
                    var outcome = new Outcome();
                    bool chase = manner == "persegue";
                    var moods = new SortedDictionary<string, float>();
                    judge.title = $"pedido_{manner}_{i:00}";
                    yield return Sit(seat);
                    judge.outcome = outcome;
                    director.chatty = chase;
                    director.diary = string.Empty;
                    System.Array.Clear(director.places.tally, 0, 8);
                    VultoState state = VultoState.None;
                    VultoKind got = VultoKind.Any;
                    float began = Time.time;
                    VultoDirector.Force(wanted, value => state = value);
                    float nextTurn = 0f;
                    float walkUntil = 0f;
                    float restUntil = 0f;
                    float speed = 90f;
                    float killed = 0f;
                    while (state == VultoState.Waiting && Time.time < began + limit || director.isBusy)
                    {
                        if (manner != "parado" && Time.time > restUntil && Time.time > walkUntil)
                        {
                            if (wantMove.y > 0f) restUntil = Time.time + Between(1f, 4f);
                            else walkUntil = Time.time + Between(2f, 6f);
                            wantMove = wantMove.y > 0f ? Vector2.zero : Vector2.up;
                        }
                        if (Time.time > nextTurn)
                        {
                            nextTurn = Time.time + Between(0.7f, 2.6f);
                            goalYaw = yaw + Between(-1f, 1f) * (wantMove.y > 0f ? 40f : 120f);
                            goalPitch = Between(-6f, 9f);
                            speed = Between(40f, 210f);
                        }
                        if (Time.time > killed)
                        {
                            killed = Time.time + 6f;
                            Calm();
                        }
                        if (wantMove.y > 0f && Shore()) nextTurn = Time.time + 1f;
                        if (chase && director.isBusy && director.figure != null)
                        {
                            Vector3 way = director.figure.transform.position + Vector3.up * 1.2f - Eye().transform.position;
                            goalYaw = Yaw(way);
                            goalPitch = Mathf.Asin(way.normalized.y) * Mathf.Rad2Deg;
                            speed = 400f;
                            wantMove = Vector2.up;
                            nextTurn = Time.time + 0.3f;
                            walkUntil = Time.time + 1f;
                        }
                        Aim(speed);
                        if (director.isBusy) got = director.act.kind;
                        string mood = director.mood.Length == 0 ? "calmo" : director.mood;
                        moods.TryGetValue(mood, out float held);
                        moods[mood] = held + Time.deltaTime;
                        yield return null;
                    }
                    wantMove = Vector2.zero;
                    float spent = Time.time - began;
                    bool happened = state == VultoState.Happened;
                    if (happened)
                    {
                        times.Add(spent);
                        split.TryGetValue(got.ToString(), out int had);
                        split[got.ToString()] = had + 1;
                    }
                    else lost++;
                    if (outcome.placed > 0 || outcome.removed > 0 && outcome.ending != "recuo" && outcome.ending != "clarao") dirty++;
                    var text = new System.Text.StringBuilder();
                    foreach (KeyValuePair<string, float> pair in moods) text.Append($" {pair.Key}={pair.Value:0}s");
                    Say($"  {manner} {i:00} {seat.label}: {(happened ? "aconteceu" : "nada")} em {spent:0.0} s, {got}, a {outcome.distance:0} m, posto {outcome.placed} px, visto {outcome.seenFrames} quadros, maximo {outcome.most} px, mais perto {outcome.nearest:0} m, saiu por {outcome.ending} com {outcome.removed} px, somado {director.regarded:0.00} s, lente {director.lastShare:0.00} e {director.lastPixels} px; humor{text}; contas {string.Join(" ", director.places.tally)}; lente cheia {director.eye.crowded} vazia {director.eye.blank} falha {director.eye.broken}, {director.places.refusal}, eu em {player.transform.position}");
                    if (chase && outcome.nearest < 12f) Say("    diario:" + director.diary);
                    VultoDirector.Cancel();
                    yield return null;
                    judge.outcome = null;
                }
                times.Sort();
                float sum = 0f;
                foreach (float time in times) sum += time;
                Say($"RESUMO pedido {wanted} {manner}: aconteceu {times.Count}/{rounds}, media {(times.Count > 0 ? sum / times.Count : 0f):0.0} s, metade ate {(times.Count > 0 ? times[times.Count / 2] : 0f):0.0} s, pior {(times.Count > 0 ? times[times.Count - 1] : 0f):0.0} s, sujos {dirty}");
                Check(lost == 0 && dirty == 0, $"pedido {manner}: todos aconteceram, sem pixel na entrada nem na saida (faltaram {lost}, sujos {dirty})");
            }
            var shares = new System.Text.StringBuilder();
            foreach (KeyValuePair<string, int> pair in split) shares.Append($" {pair.Key}={pair.Value}");
            Say($"DIVISAO:{shares}");
        }
    }
}
