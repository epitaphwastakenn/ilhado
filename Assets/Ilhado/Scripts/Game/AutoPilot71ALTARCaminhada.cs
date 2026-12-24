using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public static partial class AutoPilot71ALTAR
    {
        const float dummyStep = 1f / 60f;

        struct Pose
        {
            public string name;
            public float height;
            public float eye;
            public float speed;
            public bool jumps;
        }

        static readonly Pose[] poses =
        {
            new Pose { name = "em pé", height = 1.8f, eye = 1.6f, speed = 5.2f },
            new Pose { name = "correndo e pulando", height = 1.8f, eye = 1.6f, speed = 8.2f, jumps = true },
            new Pose { name = "agachado", height = 1.3f, eye = 1.12f, speed = 2.8f },
            new Pose { name = "deitado", height = 0.56f, eye = 0.36f, speed = 1.35f }
        };

        sealed class Dummy
        {
            public CharacterController body;
            public bool grounded;
            float fall;
            Vector3 thrown;

            public Vector3 feet => body.transform.position;

            public void Place(Vector3 point)
            {
                body.enabled = false;
                body.transform.position = point;
                body.enabled = true;
                Physics.SyncTransforms();
                fall = 0f;
                thrown = Vector3.zero;
                grounded = false;
            }

            public void Shape(Pose pose)
            {
                body.radius = Mathf.Min(0.35f, pose.height * 0.5f - 0.005f);
                body.height = pose.height;
                body.center = new Vector3(0f, pose.height * 0.5f, 0f);
                body.stepOffset = pose.height < 1.25f ? 0.3f : 0.45f;
            }

            public void Throw(Vector3 way, float lift)
            {
                thrown = way;
                fall = lift;
                grounded = false;
            }

            public void Step(Vector3 planar, bool jump)
            {
                bool jumped = jump && grounded;
                if (jumped) fall = Mathf.Sqrt(2f * 26f * 1.25f);
                else if (grounded) fall = -2f;
                else fall = Mathf.Max(fall - 26f * dummyStep, -50f);
                bool was = grounded;
                thrown *= Mathf.Exp(-2.6f * dummyStep);
                CollisionFlags flags = body.Move((planar + thrown + Vector3.up * fall) * dummyStep);
                grounded = (flags & CollisionFlags.Below) != 0;
                if (!grounded && was && !jumped) Snap();
                if ((flags & CollisionFlags.Above) != 0 && fall > 0f) fall = 0f;
            }

            void Snap()
            {
                Vector3 origin = feet + Vector3.up * (body.radius + 0.05f);
                if (!Physics.SphereCast(origin, body.radius * 0.95f, Vector3.down, out RaycastHit hit, 0.5f, Layers.groundMask, QueryTriggerInteraction.Ignore)) return;
                if (hit.normal.y < Mathf.Cos(body.slopeLimit * Mathf.Deg2Rad)) return;
                grounded = (body.Move(Vector3.down * (hit.distance + body.skinWidth)) & CollisionFlags.Below) != 0;
            }
        }

        sealed class Tally
        {
            public int tries;
            public int stuck;
            public int inside;
            public int lens;
            public int hops;
            public readonly List<string> places = new List<string>();
        }

        static Dummy NewDummy()
        {
            var holder = new GameObject("Boneco") { layer = Layers.player };
            CharacterController source = player.GetComponent<CharacterController>();
            var dummy = new Dummy { body = holder.AddComponent<CharacterController>() };
            dummy.body.slopeLimit = source.slopeLimit;
            dummy.body.skinWidth = source.skinWidth;
            dummy.body.minMoveDistance = source.minMoveDistance;
            Physics.IgnoreCollision(source, dummy.body, true);
            return dummy;
        }

        static float Planar(Vector3 a, Vector3 b) => new Vector2(a.x - b.x, a.z - b.z).magnitude;

        static bool Escapes(Dummy dummy, Pose pose, Vector3 from, bool jump)
        {
            Vector3 away = from - altar.transform.position;
            float first = Yaw(away);
            float needed = Mathf.Min(2.2f, pose.speed * 0.9f);
            for (int i = 0; i < 16; i++)
            {
                float turn = first + (i % 2 == 0 ? 1f : -1f) * ((i + 1) / 2) * 22.5f;
                Vector3 way = Quaternion.Euler(0f, turn, 0f) * Vector3.forward * pose.speed;
                dummy.Place(from);
                for (int s = 0; s < 96; s++)
                {
                    dummy.Step(way, jump);
                    if (Planar(dummy.feet, from) >= needed) return true;
                }
            }
            return false;
        }

        static void Judge(Dummy dummy, Pose pose, Tally tally, string how)
        {
            tally.tries++;
            for (int s = 0; s < 240 && !dummy.grounded; s++) dummy.Step(Vector3.zero, false);
            Vector3 end = dummy.feet;
            Vector3 local = Quaternion.Inverse(altar.transform.rotation) * (end - altar.transform.position);
            if (new Vector2(local.x, local.z).magnitude > 9f) return;
            bool inside = Buried(end + Vector3.up * pose.height * 0.5f);
            bool lens = LensBuried(end + Vector3.up * pose.eye);
            bool stuck = !Escapes(dummy, pose, end, false);
            if (stuck && pose.height > 1.25f && Escapes(dummy, pose, end, true))
            {
                stuck = false;
                tally.hops++;
            }
            if (inside) tally.inside++;
            if (lens) tally.lens++;
            if (stuck) tally.stuck++;
            if ((inside || lens || stuck) && tally.places.Count < 6) tally.places.Add($"{how} ({local.x:0.0} {local.y:0.0} {local.z:0.0}){(stuck ? " preso" : string.Empty)}{(inside ? " dentro" : string.Empty)}{(lens ? " câmera" : string.Empty)}");
        }

        static IEnumerator Walk()
        {
            int limit = Mathf.Min(int.Parse(Option("altarQuantos", "5")), ChallengeAltar.all.Count);
            Dummy dummy = null;
            var total = new Tally();
            float turnEvery = Time.realtimeSinceStartup;
            for (int index = 0; index < limit; index++)
            {
                yield return Visit(index);
                if (dummy == null) dummy = NewDummy();
                player.motor.Teleport(Floor(Local(60f, 20f, 0f)) + Vector3.up * 0.1f, 0f);
                yield return new WaitForSeconds(0.3f);
                Describe(index);
                foreach (Pose pose in poses)
                {
                    var tally = new Tally();
                    dummy.Shape(pose);
                    var random = new System.Random(index * 31 + 5);
                    for (int kind = 0; kind < 3; kind++)
                    {
                        int count = kind == 0 ? 180 : kind == 1 ? 110 : 80;
                        for (int i = 0; i < count; i++)
                        {
                            if (kind == 0) Press(dummy, pose, random, i * 360f / count);
                            else if (kind == 1) Drop(dummy, pose, random);
                            else Hurl(dummy, pose, random);
                            Judge(dummy, pose, tally, kind == 0 ? "andando" : kind == 1 ? "caindo" : "arremessado");
                            if (Time.realtimeSinceStartup - turnEvery < 0.1f) continue;
                            yield return null;
                            turnEvery = Time.realtimeSinceStartup;
                        }
                    }
                    total.tries += tally.tries;
                    total.stuck += tally.stuck;
                    total.inside += tally.inside;
                    total.lens += tally.lens;
                    Tell($"altar {index} {pose.name}: {tally.tries} tentativas, {tally.stuck} preso, {tally.inside} dentro da pedra, {tally.lens} câmera na pedra, {tally.hops} só sai pulando");
                    foreach (string place in tally.places) Tell("   " + place);
                }
            }
            if (dummy != null) Object.Destroy(dummy.body.gameObject);
            Check(total.stuck == 0, $"{total.stuck} lugares presos em {total.tries} tentativas");
            Check(total.inside == 0, $"{total.inside} vezes dentro da pedra");
            Check(total.lens == 0, $"{total.lens} vezes com a câmera dentro da pedra");
            yield return Real();
        }

        static IEnumerator Real()
        {
            yield return Visit(0);
            int tries = int.Parse(Option("altarReal", "14"));
            int stuck = 0;
            int buried = 0;
            Time.timeScale = 2f;
            for (int stance = 0; stance < 4; stance++)
            {
                for (int i = 0; i < tries; i++)
                {
                    float angle = i * 360f / tries + stance * 11f;
                    bool thrown = stance == 3;
                    Vector3 start = Floor(Local(angle, thrown ? 3.1f : stance == 2 ? 5.6f : 7f, 0f)) + Vector3.up * 0.15f;
                    Vector3 goal = Local(i % 3 * 120f + (i % 5 - 2) * 12f, 3.85f, 0f);
                    player.motor.Teleport(start, Yaw(goal - start));
                    yield return new WaitForSeconds(0.25f);
                    if (stance == 2) GameInput.SimulatePress(GameButton.Prone);
                    if (thrown) player.motor.ServerKnock((goal - start).normalized * 14f + Vector3.up * 7f);
                    GameInput.simulatedCrouch = stance == 1;
                    steer = Vector2.up;
                    float until = Time.time + (stance == 2 ? 3.6f : stance == 1 ? 2.4f : 1.8f);
                    while (Time.time < until)
                    {
                        if (stance == 0 && i % 2 == 0 && player.motor.isGrounded) GameInput.SimulatePress(GameButton.Jump);
                        yield return null;
                    }
                    Vector3 end = player.transform.position;
                    if (LensBuried(player.cameraRig.worldCamera.transform.position)) buried++;
                    bool free = false;
                    float needed = stance == 2 ? 0.7f : 1.3f;
                    float away = Yaw(end - altar.transform.position) - Yaw(goal - start);
                    for (int k = 0; k < 8 && !free; k++)
                    {
                        float turn = (away + (k % 2 == 0 ? 1f : -1f) * ((k + 1) / 2) * 45f) * Mathf.Deg2Rad;
                        steer = new Vector2(Mathf.Sin(turn), Mathf.Cos(turn));
                        yield return new WaitForSeconds(stance == 2 ? 0.9f : 0.7f);
                        free = Planar(player.transform.position, end) > needed;
                    }
                    steer = Vector2.zero;
                    GameInput.simulatedCrouch = false;
                    if (free) continue;
                    stuck++;
                    Vector3 local = Quaternion.Inverse(altar.transform.rotation) * (end - altar.transform.position);
                    Tell($"   jogador real postura {stance} preso em ({local.x:0.0} {local.y:0.0} {local.z:0.0})");
                }
            }
            Time.timeScale = 1f;
            Check(stuck == 0, $"jogador de verdade: {stuck} presos em {tries * 4} empurrões (em pé, agachado, deitado, arremessado)");
            Check(buried == 0, $"jogador de verdade: câmera dentro da pedra {buried} vezes");
        }

        static void Describe(int index)
        {
            Vector3 middle = altar.transform.position;
            float low = float.MaxValue;
            float high = float.MinValue;
            for (int i = 0; i < 24; i++)
            {
                Vector3 at = Local(i * 15f, 5.3f, 0f);
                float ground = Game.terrain.GetHeight(at.x, at.z) - middle.y;
                low = Mathf.Min(low, ground);
                high = Mathf.Max(high, ground);
            }
            Tell($"altar {index} {altar.guardianId}: terreno de {low:0.00} a {high:0.00} em volta da base, {shells.Count} malhas");
        }

        static void Press(Dummy dummy, Pose pose, System.Random random, float angle)
        {
            Vector3 start = Local(angle, 7.6f, 0f);
            start = Floor(start) + Vector3.up * 0.15f;
            Vector3 goal = Local((float)random.NextDouble() * 360f, Mathf.Sqrt((float)random.NextDouble()) * 5.2f, 0f);
            dummy.Place(start);
            float walked = 0f;
            float reach = Planar(start, goal) + 1.4f;
            int steps = Mathf.CeilToInt(Mathf.Min(6f, reach / pose.speed) / dummyStep);
            for (int s = 0; s < steps; s++)
            {
                Vector3 way = goal - dummy.feet;
                way.y = 0f;
                if (way.magnitude < 0.15f) break;
                float wiggle = Mathf.Sin(s * 0.13f + angle) * 35f;
                dummy.Step(Quaternion.Euler(0f, wiggle, 0f) * way.normalized * pose.speed, pose.jumps && s % 22 == 0);
                walked += pose.speed * dummyStep;
            }
        }

        static void Drop(Dummy dummy, Pose pose, System.Random random)
        {
            Vector3 over = Local((float)random.NextDouble() * 360f, Mathf.Sqrt((float)random.NextDouble()) * 5.6f, 11.5f);
            dummy.Place(over);
            for (int s = 0; s < 300 && !dummy.grounded; s++) dummy.Step(Vector3.zero, false);
        }

        static void Hurl(Dummy dummy, Pose pose, System.Random random)
        {
            float angle = (float)random.NextDouble() * 360f;
            Vector3 start = Vector3.zero;
            for (int i = 0; i < 30; i++)
            {
                start = Floor(Local(angle, 1.7f + (float)random.NextDouble() * 5f, 0f)) + Vector3.up * 0.3f;
                if (!Buried(start + Vector3.up * 0.5f)) break;
                angle += 17f;
            }
            dummy.Place(start);
            Vector3 way = Quaternion.Euler(0f, (float)random.NextDouble() * 360f, 0f) * Vector3.forward;
            dummy.Throw(way * 14f, 3f + (float)random.NextDouble() * 4f);
            for (int s = 0; s < 150; s++) dummy.Step(Vector3.zero, false);
        }
    }
}
