using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Ilhado
{
    public partial class WaterRunner
    {
        const float labHeight = 300f;

        readonly List<GameObject> lab = new List<GameObject>();

        void Slab(string name, Vector3 center, Vector3 size, Quaternion rotation)
        {
            GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.layer = Layers.world;
            box.transform.SetPositionAndRotation(center, rotation);
            box.transform.localScale = size;
            lab.Add(box);
        }

        IEnumerator PlaceLab(float x, float z)
        {
            Still();
            motor.Teleport(new Vector3(x, labHeight + 0.05f, z), 0f);
            yield return new WaitForSeconds(0.35f);
            player.vitals.ServerEat(0f, 0f, 0f, 1000f);
        }

        IEnumerator SlideTest()
        {
            Slab("Plano", new Vector3(0f, labHeight - 0.5f, 0f), new Vector3(60f, 1f, 260f), Quaternion.identity);
            Slab("Descida", new Vector3(80f, labHeight - 12.31f, 60f), new Vector3(20f, 1f, 160f), Quaternion.Euler(10f, 0f, 0f));
            Slab("Topo", new Vector3(80f, labHeight + 1.45f, -38f), new Vector3(20f, 1f, 40f), Quaternion.identity);
            Physics.SyncTransforms();
            if (player.cameraRig.isThirdPerson) GameInput.SimulatePress(GameButton.Perspective);
            yield return PlaceLab(0f, -120f);
            move = Vector2.up;
            sprint = true;
            yield return new WaitForSeconds(1.1f);
            float enter = Flat(motor.velocity);
            Vector3 from = player.transform.position;
            Camera view = player.cameraRig.worldCamera;
            float baseFov = view.fieldOfView;
            crouch = true;
            yield return new WaitUntil(() => motor.isSliding);
            float start = Time.time;
            float peak = 0f;
            float hold = 0f;
            float fov = 0f;
            float roll = 0f;
            float reached = -1f;
            float next = 0f;
            var profile = new StringBuilder("perfil (m/s a cada 0,25 s):");
            while (motor.isSliding && Time.time - start < 6f)
            {
                float speed = Flat(motor.velocity);
                float t = Time.time - start;
                peak = Mathf.Max(peak, speed);
                if (speed > motor.sprintSpeed * 1.2f)
                {
                    if (reached < 0f) reached = t;
                    hold = t;
                }
                fov = Mathf.Max(fov, view.fieldOfView);
                roll = Mathf.Max(roll, Mathf.Abs(Mathf.DeltaAngle(0f, view.transform.eulerAngles.z)));
                if (t >= next)
                {
                    profile.Append(' ').Append(speed.ToString("F1"));
                    next += 0.25f;
                }
                yield return null;
            }
            float took = Time.time - start;
            pilot.Note(profile.ToString());
            float distance = Vector3.Distance(from, player.transform.position);
            Check("deslize no plano da impulso", enter > 8f && peak > motor.sprintSpeed * 1.3f && peak < motor.sprintSpeed * 1.42f && reached < 0.3f, $"entrada {enter:F1}, pico {peak:F1} m/s ({peak / motor.sprintSpeed:F2}x a corrida) em {reached:F2} s");
            Check("impulso dura ~2,5 s", hold > 2.3f && hold < 2.95f && took < 3.6f, $"acima de 1,2x por {hold:F2} s, deslize inteiro {took:F2} s, {distance:F1} m");
            Check("camera reage", fov > baseFov + 5f && roll > 5f, $"campo de visao {baseFov:F0} -> {fov:F0}, inclinacao {roll:F1} graus");
            crouch = false;
            yield return new WaitForSeconds(0.2f);
            crouch = true;
            yield return new WaitForSeconds(0.25f);
            float second = Flat(motor.velocity);
            Check("sem impulso seguido", !motor.slideBoosted && second < motor.sprintSpeed * 1.05f, $"segundo deslize a {second:F1} m/s, impulso={motor.slideBoosted}");
            yield return JumpOut();
            yield return Chain();
            yield return Downhill();
            foreach (GameObject box in lab) Destroy(box);
            lab.Clear();
            yield return SlideShots();
        }

        IEnumerator JumpOut()
        {
            yield return PlaceLab(0f, -120f);
            yield return new WaitForSeconds(2.8f);
            move = Vector2.up;
            sprint = true;
            yield return new WaitForSeconds(1.1f);
            crouch = true;
            yield return new WaitForSeconds(0.7f);
            float before = Flat(motor.velocity);
            crouch = false;
            GameInput.SimulatePress(GameButton.Jump);
            yield return new WaitForSeconds(0.3f);
            float air = Flat(motor.velocity);
            bool flying = !motor.isGrounded;
            yield return new WaitUntil(() => motor.isGrounded);
            yield return new WaitForSeconds(0.12f);
            float landed = Flat(motor.velocity);
            yield return new WaitForSeconds(0.9f);
            float later = Flat(motor.velocity);
            Check("pular do deslize mantem o embalo", flying && air > before - 0.6f && landed > motor.sprintSpeed * 1.08f && later < motor.sprintSpeed * 1.05f, $"deslize {before:F1}, no ar {air:F1}, ao tocar o chao {landed:F1}, depois {later:F1} m/s");
        }

        IEnumerator Chain()
        {
            yield return PlaceLab(20f, -125f);
            yield return new WaitForSeconds(2.8f);
            move = Vector2.up;
            sprint = true;
            yield return new WaitForSeconds(0.6f);
            float start = Time.time;
            float travelled = 0f;
            float last = player.transform.position.z;
            int boosts = 0;
            bool was = false;
            while (Time.time - start < 18f)
            {
                crouch = motor.isSliding || Mathf.Repeat(Time.time, 0.3f) < 0.15f;
                if (motor.isSliding && motor.slideRush < 0.05f && motor.slideClock > 0.4f) GameInput.SimulatePress(GameButton.Jump);
                if (motor.slideBoosted && !was) boosts++;
                was = motor.slideBoosted;
                float z = player.transform.position.z;
                travelled += z - last;
                last = z;
                if (z > 118f)
                {
                    float yaw = motor.yaw;
                    Look(yaw + 180f, 0f);
                    Vector3 turned = player.transform.position;
                    motor.Teleport(new Vector3(20f, turned.y + 0.05f, -122f), 0f);
                    last = -122f;
                }
                yield return null;
            }
            float average = travelled / 18f;
            Check("nao da para emendar para sempre", average < 10f && boosts <= 5, $"18 s deslizando sempre que da: media {average:F1} m/s (corrida {motor.sprintSpeed:F1}), {boosts} impulsos, estamina no fim {player.vitals.currentStamina:F0}");
            Still();
        }

        IEnumerator Downhill()
        {
            Still();
            motor.Teleport(new Vector3(80f, labHeight + 2f, -52f), 0f);
            yield return new WaitForSeconds(3f);
            player.vitals.ServerEat(0f, 0f, 0f, 1000f);
            move = Vector2.up;
            sprint = true;
            yield return new WaitForSeconds(2.6f);
            crouch = true;
            float wait = Time.time + 2f;
            while (!motor.isSliding && Time.time < wait) yield return null;
            float start = Time.time;
            float peak = 0f;
            while (motor.isSliding && Time.time - start < 9f)
            {
                peak = Mathf.Max(peak, Flat(motor.velocity));
                yield return null;
            }
            float took = Time.time - start;
            Check("ladeira abaixo dura mais", took > 3.6f, $"10 graus: {took:F1} s, pico {peak:F1} m/s");
            Still();
        }

        IEnumerator SlideShots()
        {
            Clock(10f);
            Shore shore = FindShore(0, false);
            Vector3 along = Vector3.Cross(Vector3.up, shore.seaward);
            for (int view = 0; view < 2; view++)
            {
                yield return Stand(shore.edge - shore.seaward * 14f - along * 22f, YawOf(along), 4f, 2.8f);
                move = Vector2.up;
                sprint = true;
                yield return new WaitForSeconds(1f);
                crouch = true;
                yield return new WaitForSeconds(0.35f);
                for (int i = 0; i < 4; i++)
                {
                    yield return Shot($"s{view}{i}_deslize");
                    if (view == 1) yield return SideShot($"s2{i}_deslize_lado", 3.4f, 1.1f);
                    yield return new WaitForSeconds(0.45f);
                }
                Still();
                if (view == 0) GameInput.SimulatePress(GameButton.Perspective);
            }
            GameInput.SimulatePress(GameButton.Perspective);
            yield return null;
        }

        IEnumerator SideShot(string name, float distance, float height)
        {
            Vector3 center = player.transform.position + Vector3.up * height;
            Vector3 side = Quaternion.Euler(0f, motor.yaw + 78f, 0f) * Vector3.forward;
            yield return Drone(name, center + side * distance + Vector3.up * 0.25f, center, 55f, 900f);
        }

        IEnumerator SwimShots()
        {
            Clock(11f);
            if (player.cameraRig.isThirdPerson) GameInput.SimulatePress(GameButton.Perspective);
            Vector3 deep = DeepSpot(6.5f, 0);
            float yaw = YawOf(FindShore(0, false).seaward) + 90f;
            for (int view = 0; view < 2; view++)
            {
                bool side = view == 1;
                yield return Drop(deep, -1.2f, yaw);
                yield return new WaitForSeconds(2.4f);
                Look(yaw, 6f);
                yield return new WaitForSeconds(0.2f);
                yield return Shot($"n{view}0_boiando");
                if (side) yield return SideShot("n20_boiando_lado", 2.8f, 1.2f);
                move = Vector2.up;
                yield return new WaitForSeconds(1.2f);
                yield return Strip($"n{view}1_nado", side ? "n21_nado_lado" : null, 6, 1.25f);
                Look(yaw, 42f);
                yield return new WaitForSeconds(1.5f);
                yield return Shot($"n{view}2_descendo");
                if (side) yield return SideShot("n22_descendo_lado", 2.8f, 0.4f);
                Look(yaw, 4f);
                yield return new WaitForSeconds(0.9f);
                yield return Strip($"n{view}3_mergulho", side ? "n23_mergulho_lado" : null, 6, 0.4f);
                Still();
                yield return new WaitForSeconds(1.4f);
                yield return Shot($"n{view}4_parado_no_fundo");
                if (side) yield return SideShot("n24_parado_lado", 2.8f, 0.4f);
                Look(yaw, -48f);
                yield return new WaitForSeconds(0.6f);
                yield return Shot($"n{view}5_olhando_para_cima");
                if (!side) GameInput.SimulatePress(GameButton.Perspective);
                yield return null;
            }
            DebugCheats.Give(player, "machado", 1);
            yield return new WaitForSeconds(0.6f);
            pilot.EquipAll(player);
            yield return new WaitForSeconds(0.5f);
            GameInput.SimulatePress(GameButton.Hotbar1);
            yield return new WaitForSeconds(0.8f);
            yield return Drop(deep, -3f, yaw);
            Look(yaw, 10f);
            crouch = true;
            yield return new WaitForSeconds(1.2f);
            Still();
            yield return SideShot("n31_ferramenta_lado", 2.8f, 0.4f);
            GameInput.SimulatePress(GameButton.Perspective);
            yield return new WaitForSeconds(0.4f);
            yield return Shot("n30_ferramenta_na_mao");
            yield return new WaitForSeconds(0.2f);
        }

        IEnumerator Strip(string name, string side, int count, float height)
        {
            for (int i = 0; i < count; i++)
            {
                yield return Shot($"{name}_{i}");
                if (side != null) yield return SideShot($"{side}_{i}", 2.8f, height);
                yield return new WaitForSeconds(0.16f);
            }
        }

        IEnumerator PerfTest()
        {
            if (player.cameraRig.isThirdPerson) GameInput.SimulatePress(GameButton.Perspective);
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = -1;
            Clock(12f);
            Shore shore = FindShore(0, false);
            float sea = YawOf(shore.seaward);
            WaterSystem system = WaterSystem.instance;
            yield return Stand(shore.edge - shore.seaward * 6f, sea + 40f, 6f, 2f);
            yield return Measure("praia olhando o mar", true);
            system.surface.enabled = false;
            yield return Measure("praia sem a agua (referencia)", false);
            system.surface.enabled = true;
            yield return Stand(shore.edge - shore.seaward * 6f, sea + 180f, 2f, 2f);
            yield return Measure("praia olhando a mata", true);
            yield return Drop(DeepSpot(4f, 0), -3f, sea + 60f);
            crouch = true;
            yield return new WaitForSeconds(1.4f);
            crouch = false;
            Look(sea + 60f, 5f);
            yield return Measure("mergulhado", true);
            foreach (PoiInfo info in Game.pois.pois)
            {
                if (info.kind != PoiKind.Town) continue;
                yield return Stand(info.position + Vector3.right * info.radius * 0.6f, 270f, 4f, 2f);
                yield return Measure("cidade", true);
                break;
            }
        }

        IEnumerator Measure(string name, bool judged)
        {
            yield return new WaitForSeconds(0.6f);
            int frames = 0;
            float worst = 0f;
            float start = Time.realtimeSinceStartup;
            long memory = System.GC.GetTotalMemory(false);
            while (Time.realtimeSinceStartup - start < 3f)
            {
                yield return null;
                frames++;
                worst = Mathf.Max(worst, Time.unscaledDeltaTime);
            }
            float fps = frames / (Time.realtimeSinceStartup - start);
            string detail = $"{fps:F0} fps ({1000f / fps:F2} ms), pior quadro {worst * 1000f:F1} ms, memoria {(System.GC.GetTotalMemory(false) - memory) / 1024} KB em 3 s";
            if (judged) Check(name, fps > 200f, detail);
            else pilot.Note($"      {name}: {detail}");
        }
    }
}
