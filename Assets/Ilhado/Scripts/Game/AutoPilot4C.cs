using System.Collections;
using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

namespace Ilhado
{
    [NoAutoStaticsCleanup]
    public static class AutoPilot4C
    {
        static readonly string[] flags = { "stanceLab", "stanceShots", "stanceSync", "stanceSave" };
        static StanceRunner runner;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            runner = null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Register()
        {
            string[] args = System.Environment.GetCommandLineArgs();
            foreach (string flag in flags)
            {
                AutoPilot.RegisterMode(flag, Idle);
                if (System.Array.IndexOf(args, "-" + flag) < 0) continue;
                var holder = new GameObject("[StanceRunner]");
                Object.DontDestroyOnLoad(holder);
                runner = holder.AddComponent<StanceRunner>();
                runner.mode = flag;
            }
        }

        static void Idle(AutoPilot pilot, PlayerAgent player, float t)
        {
            if (runner != null) runner.Feed();
        }
    }

    [DefaultExecutionOrder(-60)]
    public class StanceRunner : MonoBehaviour
    {
        const float floorY = 300f;

        public string mode;

        readonly List<GameObject> lab = new List<GameObject>();
        AutoPilot pilot;
        PlayerAgent player;
        PlayerMotor motor;
        Vector2 move;
        bool sprint;
        bool crouch;
        bool fire;
        bool aim;
        float lean;
        int steps;
        int failures;
        int checks;
        bool started;
        bool driving;

        void Update()
        {
            if (!started)
            {
                if (Game.localPlayer == null || !Game.worldReady || Game.session == null || Game.session.state != SessionState.InGame) return;
                started = true;
                player = Game.localPlayer;
                motor = player.motor;
                pilot = FindAnyObjectByType<AutoPilot>();
                SfxPlayer.instance.played += CountStep;
                StartCoroutine(Run());
            }
            Feed();
        }

        public void Feed()
        {
            if (!driving) return;
            GameInput.simulatedMove = move;
            GameInput.simulatedSprint = sprint;
            GameInput.simulatedCrouch = crouch;
            GameInput.simulatedFire = fire;
            GameInput.simulatedAim = aim;
            GameInput.simulatedLean = lean;
        }

        void CountStep(SfxId id, AudioSource source)
        {
            if (id == SfxId.Footstep || id >= SfxId.StepWood && id <= SfxId.StepWater) steps++;
        }

        void Check(string name, bool ok, string detail)
        {
            checks++;
            if (!ok) failures++;
            pilot.Note($"{(ok ? "OK    " : "FALHA ")}{name}: {detail}");
        }

        IEnumerator Run()
        {
            yield return new WaitUntil(() => motor.isPlaced);
            yield return new WaitForSeconds(1f);
            driving = true;
            if (mode != "stanceShots") BuildLab();
            switch (mode)
            {
                case "stanceLab": yield return Lab(); break;
                case "stanceShots": yield return Shots(); break;
                case "stanceSync": yield return player.IsServer ? SyncHost() : SyncClient(); break;
                case "stanceSave": yield return SaveCheck(); break;
            }
            Still();
            driving = false;
            GameInput.ClearSimulation();
            pilot.Note($"RESULTADO {mode}: {checks - failures}/{checks} ok, falhas={failures}");
            if (player != null && player.IsServer) pilot.Leave();
        }

        void Still()
        {
            move = Vector2.zero;
            sprint = crouch = fire = aim = false;
            lean = 0f;
        }

        GameObject Box(string name, Vector3 center, Vector3 size, Quaternion rotation)
        {
            GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = name;
            box.layer = Layers.world;
            box.transform.SetPositionAndRotation(center, rotation);
            box.transform.localScale = size;
            lab.Add(box);
            return box;
        }

        void BuildLab()
        {
            Box("Piso", new Vector3(0f, floorY - 0.5f, 0f), new Vector3(120f, 1f, 160f), Quaternion.identity);
            Box("Parede", new Vector3(20.6f, floorY + 1.5f, 0f), new Vector3(0.2f, 3f, 8f), Quaternion.identity);
            Box("TetoBaixo", new Vector3(-20f, floorY + 0.8f + 0.1f, 0f), new Vector3(6f, 0.2f, 6f), Quaternion.identity);
            Box("TetoMedio", new Vector3(-30f, floorY + 1.5f + 0.1f, 0f), new Vector3(6f, 0.2f, 6f), Quaternion.identity);
            Ramp("Rampa20", new Vector3(0f, floorY, 80f), 20f, 70f);
            Ramp("Rampa10", new Vector3(30f, floorY, 80f), 10f, 60f);
            Vector3 foot = new Vector3(-45f, floorY, 0f);
            Quaternion tilt = Quaternion.Euler(60f, 0f, 0f);
            Box("Barranco", foot + Vector3.up * 1.5f + tilt * new Vector3(0f, -0.5f, 0f), new Vector3(8f, 1f, 3.6f), tilt);
            Box("Quina", new Vector3(10.9f, floorY + 1.5f, -36f), new Vector3(1.6f, 3f, 0.3f), Quaternion.identity);
            Physics.SyncTransforms();
        }

        void Ramp(string name, Vector3 top, float angle, float length)
        {
            Quaternion tilt = Quaternion.Euler(angle, 0f, 0f);
            Box(name, top + tilt * new Vector3(0f, -0.5f, length * 0.5f), new Vector3(12f, 1f, length), tilt);
        }

        IEnumerator Place(float x, float height, float z, float yaw)
        {
            Still();
            motor.Teleport(new Vector3(x, floorY + height, z), yaw);
            yield return null;
        }

        IEnumerator Grounded(float limit)
        {
            float end = Time.time + limit;
            yield return null;
            yield return null;
            while (!motor.isGrounded && Time.time < end) yield return null;
            yield return new WaitForSeconds(0.15f);
        }

        IEnumerator Heal()
        {
            player.vitals.ServerReviveFull();
            yield return null;
        }

        IEnumerator Lab()
        {
            Keys();
            yield return Falls();
            yield return Health();
            yield return Slides();
            yield return Prone();
            yield return Lean();
            yield return BrokenLeg();
            yield return Stealth();
        }

        static GameInput.Binding KeyOf(GameButton button)
        {
            foreach (GameInput.Binding binding in GameInput.Bindings) if (!binding.pad && binding.action.name == button.ToString()) return binding;
            return null;
        }

        void Keys()
        {
            var saved = new Dictionary<string, string>();
            foreach (GameInput.Binding binding in GameInput.Bindings) if (PlayerPrefs.HasKey(binding.key)) saved[binding.key] = PlayerPrefs.GetString(binding.key);
            try
            {
                GameInput.ResetBindings();
                GameInput.Binding interact = KeyOf(GameButton.Interact);
                GameInput.Binding flashlight = KeyOf(GameButton.Flashlight);
                GameInput.Binding reload = KeyOf(GameButton.Reload);
                GameInput.Binding rotate = KeyOf(GameButton.Rotate);
                GameInput.Binding leanLeft = KeyOf(GameButton.LeanLeft);
                interact.Set("<Keyboard>/f");
                flashlight.Set("<Keyboard>/e");
                bool repaired = GameInput.RepairBindings();
                Check("teclas salvas na 0.3.x", repaired && interact.path == "<Keyboard>/f" && flashlight.path == flashlight.defaultPath && !GameInput.RepairBindings(), $"interagir={interact.path} lanterna={flashlight.path}");
                flashlight.Set("<Keyboard>/r");
                reload.Set("<Keyboard>/f");
                GameInput.RepairBindings();
                Check("teclas salvas em cadeia", reload.path == reload.defaultPath && flashlight.path == flashlight.defaultPath, $"recarregar={reload.path} lanterna={flashlight.path}");
                GameInput.ResetBindings();
                GameInput.Rebind(rotate, "<Keyboard>/r");
                string moved = reload.path;
                Check("girar no R nao poe recarregar no Q", rotate.path == "<Keyboard>/r" && leanLeft.path == "<Keyboard>/q" && moved != "<Keyboard>/q" && moved != "<Keyboard>/r" && !GameInput.RepairBindings(), $"girar={rotate.path} inclinar={leanLeft.path} recarregar={moved}");
                string text = GameInput.FillKeys("{Group} {Rotate}");
                Check("textos com a tecla atual", text == GameInput.KeyLabel(GameButton.Group) + " " + GameInput.KeyLabel(GameButton.Rotate), text);
            }
            finally
            {
                GameInput.ResetBindings();
                foreach (GameInput.Binding binding in GameInput.Bindings) if (saved.TryGetValue(binding.key, out string path)) binding.Set(path);
                PlayerPrefs.Save();
                GameInput.TakeRepairNotice();
            }
        }

        IEnumerator Falls()
        {
            float[] heights = { 1f, 2f, 3f, 4f, 4.5f, 6f, 8f, 10f, 12f, 13f, 20f, 60f };
            foreach (float height in heights)
            {
                yield return Heal();
                yield return Place(0f, height, 0f, 0f);
                yield return Grounded(6f);
                float damage = player.vitals.maxHealth - player.vitals.health.Value;
                bool broken = player.vitals.isLegBroken;
                bool ok = height <= 4.5f ? damage < 0.01f && !broken : height >= 12.5f ? Mathf.Abs(damage - 25f) < 0.01f && broken : damage > 0f && damage <= 25f;
                Check($"queda {height} m", ok, $"medido={motor.lastFallHeight:F2} m dano={damage:F1} perna={(broken ? "quebrada" : "ok")}");
            }
            yield return Heal();
            yield return Place(0f, 0.05f, 0f, 0f);
            yield return Grounded(1f);
            GameInput.SimulatePress(GameButton.Jump);
            yield return new WaitForSeconds(0.2f);
            yield return Grounded(3f);
            Check("pulo no chao", player.vitals.health.Value >= player.vitals.maxHealth, $"vida={player.vitals.health.Value:F1} altura={motor.lastFallHeight:F2}");
            yield return Place(-45f, 3.4f, -1.6f, 0f);
            yield return new WaitForSeconds(0.1f);
            move = Vector2.up;
            yield return new WaitForSeconds(0.6f);
            Still();
            yield return new WaitForSeconds(1.2f);
            Check("barranco de 60 graus com 3 m", player.vitals.health.Value >= player.vitals.maxHealth, $"vida={player.vitals.health.Value:F1} altura medida={motor.lastFallHeight:F2}");
            yield return Place(0f, 0.05f, 0f, 0f);
            yield return Grounded(1f);
            motor.AddImpulse(new Vector3(8f, 38f, 0f));
            yield return new WaitForSeconds(0.5f);
            yield return Grounded(8f);
            float hit = player.vitals.maxHealth - player.vitals.health.Value;
            Check("arremesso de chefe (38 m/s para cima)", Mathf.Abs(hit - 25f) < 0.01f, $"altura={motor.lastFallHeight:F1} dano={hit:F1}");
        }

        IEnumerator Health()
        {
            yield return Heal();
            yield return Place(0f, 0.05f, 0f, 0f);
            PlayerVitals vitals = player.vitals;
            vitals.health.Value = 40f;
            float before = vitals.health.Value;
            yield return new WaitForSeconds(8f);
            float rate = (vitals.health.Value - before) / 8f;
            Check("regeneracao alimentado", rate > 0.15f && rate < 0.32f, $"{rate:F3} de vida por segundo (antes 1.0)");
            vitals.food.Value = 50f;
            yield return null;
            before = vitals.health.Value;
            yield return new WaitForSeconds(4f);
            Check("regeneracao com 50 de comida", vitals.health.Value <= before + 0.3f, $"ganhou {vitals.health.Value - before:F2} em 4 s");
            vitals.food.Value = 100f;
            vitals.ApplyDamage(new DamageInfo(5f, player.transform.position, Vector3.down, DamageSource.Fall));
            before = vitals.health.Value;
            yield return new WaitForSeconds(5f);
            Check("regeneracao 5 s depois do dano", vitals.health.Value <= before + 0.01f, $"ganhou {vitals.health.Value - before:F2}");
            DebugCheats.Give(player, "bandagem", 3);
            DebugCheats.Give(player, "kit_medico", 1);
            yield return new WaitForSeconds(0.3f);
            player.inventory.RequestBindHotbarRpc(4, Game.items.IndexOf(Game.items.Find("bandagem")));
            player.inventory.RequestBindHotbarRpc(5, Game.items.IndexOf(Game.items.Find("kit_medico")));
            yield return new WaitForSeconds(0.2f);
            yield return Use("bandagem", 4, 50f, 2f);
            vitals.ServerBreakLeg(30f);
            yield return null;
            bool broken = vitals.isLegBroken;
            yield return Use("kit_medico", 5, 100f, 2f);
            Check("kit medico conserta a perna", broken && !vitals.isLegBroken, $"antes={broken} depois={vitals.isLegBroken}");
            player.inventory.RequestSelectRpc(0);
        }

        IEnumerator Use(string id, byte slot, float heal, float seconds)
        {
            PlayerVitals vitals = player.vitals;
            yield return Place(0f, 0.05f, -70f, 0f);
            player.inventory.RequestSelectRpc(slot);
            yield return new WaitForSeconds(0.8f);
            vitals.health.Value = 5f;
            move = Vector2.up;
            sprint = !vitals.isLegBroken;
            yield return new WaitForSeconds(0.5f);
            fire = true;
            GameInput.simulatedFire = true;
            float start = Time.time;
            player.inventory.RequestUseRpc(player.inventory.heldLocation);
            float slowest = 100f;
            int sprintFrames = 0;
            int frames = 0;
            while (vitals.health.Value < 6f && Time.time - start < 7f)
            {
                yield return null;
                frames++;
                if (motor.isSprinting) sprintFrames++;
                slowest = Mathf.Min(slowest, Flat(motor.velocity));
            }
            float took = Time.time - start;
            float expected = Mathf.Min(vitals.maxHealth, 5f + heal);
            bool running = sprint ? sprintFrames >= frames - 3 && slowest > 7f : slowest > 3f;
            Check($"{id} usando em movimento", Mathf.Abs(vitals.health.Value - expected) < 0.6f && took < seconds + 0.25f && running, $"vida 5 -> {vitals.health.Value:F0} em {took:F2} s, velocidade minima={slowest:F1} m/s, correndo {sprintFrames}/{frames} quadros");
            Still();
        }

        IEnumerator Slides()
        {
            yield return Heal();
            yield return Place(0f, 0.05f, -60f, 0f);
            yield return Grounded(1f);
            move = Vector2.up;
            sprint = true;
            yield return new WaitForSeconds(1f);
            float enter = Flat(motor.velocity);
            yield return MeasureSlide("escorregar correndo", enter);
            Still();
            yield return new WaitForSeconds(1.6f);
            yield return Place(0f, 0.05f, -60f, 0f);
            yield return Grounded(1f);
            move = Vector2.up;
            yield return new WaitForSeconds(0.5f);
            GameInput.SimulatePress(GameButton.Jump);
            yield return new WaitForSeconds(0.3f);
            enter = Flat(motor.velocity);
            yield return MeasureSlide("escorregar ao cair de um pulo andando", enter);
            Still();
            yield return new WaitForSeconds(1.6f);
            yield return Place(0f, 0.05f, -75f, 0f);
            yield return Grounded(1f);
            move = Vector2.up;
            sprint = true;
            yield return new WaitForSeconds(0.8f);
            crouch = true;
            float top = 0f;
            float end = Time.time + 7f;
            float distanceStart = player.transform.position.z;
            while (Time.time < end)
            {
                if (motor.isSliding && motor.isGrounded) GameInput.SimulatePress(GameButton.Jump);
                top = Mathf.Max(top, Flat(motor.velocity));
                yield return null;
            }
            float average = (player.transform.position.z - distanceStart) / 7f;
            Check("escorregar e pular em sequencia", top < 11.6f && average < 10f, $"velocidade maxima={top:F1} media={average:F1} m/s (corrida=8.2)");
            Still();
            yield return new WaitForSeconds(1.6f);
            yield return Descent("descida de 20 graus", 0f, true);
            yield return Descent("descida de 10 graus", 30f, false);
            yield return Place(0f, 0.05f, 0f, 0f);
            yield return Grounded(1f);
            move = Vector2.up;
            crouch = true;
            yield return new WaitForSeconds(0.6f);
            Check("agachar andando nao escorrega no plano", !motor.isSliding && motor.isCrouching, $"escorregando={motor.isSliding} velocidade={Flat(motor.velocity):F1}");
            Still();
            yield return new WaitForSeconds(0.4f);
        }

        IEnumerator MeasureSlide(string name, float enter)
        {
            crouch = true;
            float wait = Time.time + 1f;
            while (!motor.isSliding && Time.time < wait) yield return null;
            if (!motor.isSliding)
            {
                Check(name, false, $"nao comecou, entrada={enter:F1} m/s");
                yield break;
            }
            float start = Time.time;
            Vector3 from = player.transform.position;
            float top = 0f;
            float lowEye = 9f;
            while (motor.isSliding && Time.time - start < 5f)
            {
                yield return null;
                top = Mathf.Max(top, Flat(motor.velocity));
                lowEye = Mathf.Min(lowEye, motor.currentEyeHeight);
            }
            float took = Time.time - start;
            float distance = Vector3.Distance(from, player.transform.position);
            Check(name, took > 0.3f && took < 3.6f && lowEye < 0.85f, $"entrada={enter:F1} pico={top:F1} m/s, durou {took:F2} s, {distance:F1} m, olho mais baixo={lowEye:F2}, depois agachado={motor.isCrouching}");
        }

        IEnumerator Descent(string name, float x, bool accelerates)
        {
            yield return Place(x, 0.05f, 74f, 0f);
            yield return Grounded(1f);
            move = Vector2.up;
            yield return new WaitForSeconds(1.7f);
            float enter = Flat(motor.velocity);
            crouch = true;
            yield return null;
            yield return null;
            yield return null;
            bool began = motor.isSliding;
            float after = 0f;
            float start = Time.time;
            while (motor.isSliding && Time.time - start < 3f)
            {
                yield return null;
                after = Mathf.Max(after, Flat(motor.velocity));
            }
            float took = Time.time - start;
            bool ok = accelerates ? began && after > enter + 2f && after <= motor.slideMaxSpeed + 0.05f && took > 2.5f : !began || took < 3f;
            Check(name, ok, $"entrada={enter:F1} pico={after:F1} m/s em {took:F2} s, comecou={began}");
            Still();
            yield return Heal();
        }

        IEnumerator Prone()
        {
            yield return Heal();
            yield return Place(0f, 0.05f, -40f, 0f);
            yield return Grounded(1f);
            move = Vector2.up;
            steps = 0;
            yield return new WaitForSeconds(4f);
            int walked = steps;
            move = Vector2.zero;
            yield return new WaitForSeconds(0.3f);
            GameInput.SimulatePress(GameButton.Prone);
            yield return new WaitForSeconds(1f);
            var body = player.GetComponent<CharacterController>();
            Check("deitar", motor.isProne && body.height < 0.6f && motor.currentEyeHeight < 0.4f, $"altura={body.height:F2} raio={body.radius:F2} olho={motor.currentEyeHeight:F2} olho a frente={motor.eyeOffset.z:F2}");
            float aimed = motor.pitch;
            motor.AddRecoil(4f, 0f);
            yield return new WaitForSeconds(0.6f);
            Check("recuo deitado sem corte duplo", Mathf.Abs(aimed - motor.pitch - 4f) < 0.1f, $"pedido=4.00 aplicado={aimed - motor.pitch:F2} graus");
            motor.AddRecoil(-4f, 0f);
            yield return new WaitForSeconds(0.6f);
            steps = 0;
            move = Vector2.up;
            sprint = true;
            float from = player.transform.position.z;
            yield return new WaitForSeconds(4f);
            float speed = (player.transform.position.z - from) / 4f;
            Check("rastejar sem som", steps == 0 && walked >= 7 && speed > 1f && speed < 1.6f, $"passos rastejando={steps}, andando={walked}, velocidade={speed:F2} m/s");
            Still();
            GameInput.SimulatePress(GameButton.Prone);
            yield return new WaitForSeconds(0.8f);
            Check("levantar", !motor.isProne && !motor.isCrouching && body.height > 1.79f, $"altura={body.height:F2}");
            yield return CeilingTest("teto de 0.8 m", -20f, true);
            yield return CeilingTest("teto de 1.5 m", -30f, false);
            yield return HeadTest();
        }

        IEnumerator CeilingTest(string name, float x, bool stays)
        {
            yield return Place(x, 0.05f, -6f, 0f);
            yield return Grounded(1f);
            GameInput.SimulatePress(GameButton.Prone);
            yield return new WaitForSeconds(0.8f);
            move = Vector2.up;
            yield return new WaitForSeconds(4.4f);
            move = Vector2.zero;
            float z = player.transform.position.z;
            GameInput.SimulatePress(GameButton.Jump);
            yield return new WaitForSeconds(0.8f);
            var body = player.GetComponent<CharacterController>();
            bool ok = stays ? motor.isProne : motor.isCrouching && body.height > 1.25f && body.height < 1.35f;
            Check(name, ok && Mathf.Abs(z) < 2.5f, $"z={z:F1} deitado={motor.isProne} agachado={motor.isCrouching} altura={body.height:F2}");
        }

        IEnumerator HeadTest()
        {
            yield return Place(0f, 0.05f, 0f, 0f);
            yield return Grounded(1f);
            GameInput.SimulatePress(GameButton.Prone);
            yield return new WaitForSeconds(1.2f);
            Physics.SyncTransforms();
            Vector3 feet = player.transform.position;
            bool legs = HitsMe(feet + new Vector3(3f, 0.16f, -0.9f), Vector3.left, out Vector3 legPoint);
            bool head = HitsMe(feet + new Vector3(3f, 0.4f, 0.27f), Vector3.left, out Vector3 headPoint);
            bool above = HitsMe(feet + new Vector3(3f, 1f, 0f), Vector3.left, out Vector3 none);
            bool legHead = DamageSystem.IsHeadshot(player.vitals, legPoint);
            bool headHead = DamageSystem.IsHeadshot(player.vitals, headPoint);
            Check("acertos deitado", legs && head && !above && !legHead && headHead, $"pernas={legs} (cabeca={legHead}) cabeca={head} (cabeca={headHead}) a 1 m do chao={above}");
            GameInput.SimulatePress(GameButton.Prone);
            yield return new WaitForSeconds(0.8f);
            lean = 1f;
            yield return new WaitForSeconds(0.6f);
            Physics.SyncTransforms();
            feet = player.transform.position;
            bool leaned = HitsMe(feet + new Vector3(0.5f, 1.55f, 3f), Vector3.back, out Vector3 leanPoint);
            Check("acertos inclinado", leaned && DamageSystem.IsHeadshot(player.vitals, leanPoint), $"cabeca 0.5 m para o lado: acertou={leaned} cabeca={leaned && DamageSystem.IsHeadshot(player.vitals, leanPoint)}");
            lean = 0f;
            yield return new WaitForSeconds(0.5f);
            Physics.SyncTransforms();
            bool still = HitsMe(player.transform.position + new Vector3(0.5f, 1.55f, 3f), Vector3.back, out none);
            Check("sem inclinar", !still, $"acertou ao lado da cabeca={still}");
            feet = player.transform.position;
            string heads = "";
            bool all = true;
            foreach (float height in new[] { 1.5f, 1.65f, 1.78f })
            {
                bool struck = HitsMe(feet + new Vector3(3f, height, 0f), Vector3.left, out Vector3 point) && DamageSystem.IsHeadshot(player.vitals, point);
                all &= struck;
                heads += $"{height:F2}={struck} ";
            }
            bool chest = HitsMe(feet + new Vector3(3f, 1.1f, 0f), Vector3.left, out Vector3 chestPoint) && !DamageSystem.IsHeadshot(player.vitals, chestPoint);
            bool over = HitsMe(feet + new Vector3(3f, 1.95f, 0f), Vector3.left, out none);
            Check("acertos em pe", all && chest && !over, $"cabeca a {heads}peito={chest} a 1.95 m={over}");
            bool floor = Physics.CheckBox(feet + Vector3.down * 0.1f, new Vector3(1f, 0.15f, 1f), Quaternion.identity, Layers.playerMask, QueryTriggerInteraction.Ignore);
            Check("piso sob os pes fica livre", !floor, $"corpo entra na caixa do piso={floor}");
            float ahead = Vector3.Distance(player.cameraRig.AimPoint(30f), player.eyePosition);
            Check("mira ignora o proprio corpo", ahead > 3f, $"ponto de mira a {ahead:F1} m");
            crouch = true;
            yield return new WaitForSeconds(0.8f);
            Physics.SyncTransforms();
            feet = player.transform.position;
            bool low = HitsMe(feet + new Vector3(3f, 1.25f, 0f), Vector3.left, out Vector3 lowPoint) && DamageSystem.IsHeadshot(player.vitals, lowPoint);
            over = HitsMe(feet + new Vector3(3f, 1.5f, 0f), Vector3.left, out none);
            Check("acertos agachado", low && !over, $"cabeca a 1.25 m={low} a 1.50 m={over}");
            crouch = false;
            yield return new WaitForSeconds(0.5f);
        }

        bool HitsMe(Vector3 origin, Vector3 direction, out Vector3 point)
        {
            point = Vector3.zero;
            if (!Physics.Raycast(origin, direction, out RaycastHit hit, 8f, Layers.playerMask, QueryTriggerInteraction.Ignore)) return false;
            point = hit.point;
            return hit.collider.GetComponentInParent<PlayerAgent>() == player;
        }

        IEnumerator Lean()
        {
            PlayerCameraRig rig = player.cameraRig;
            rig.SetThirdPerson(false);
            foreach (float side in new[] { -1f, 1f })
            {
                yield return Place(0f, 0.05f, 0f, 0f);
                yield return Grounded(1f);
                lean = side;
                yield return new WaitForSeconds(0.7f);
                yield return new WaitForEndOfFrame();
                Vector3 local = rig.worldCamera.transform.position - player.transform.position;
                float roll = Mathf.DeltaAngle(0f, rig.worldCamera.transform.eulerAngles.z);
                float gap = Vector3.Distance(player.eyePosition, rig.worldCamera.transform.position);
                Check($"inclinar {(side < 0f ? "Q" : "E")}", Mathf.Abs(local.x - side * 0.45f) < 0.03f && Mathf.Abs(roll + side * 12f) < 1f && gap < 0.03f, $"camera x={local.x:F2} y={local.y:F2} giro={roll:F1} olho do tiro a {gap:F3} m da camera");
                crouch = true;
                yield return new WaitForSeconds(0.5f);
                yield return new WaitForEndOfFrame();
                local = rig.worldCamera.transform.position - player.transform.position;
                Check("inclinar agachado", motor.isCrouching && Mathf.Abs(local.x - side * 0.45f) < 0.03f, $"camera x={local.x:F2} y={local.y:F2}");
            }
            yield return Place(20f, 0.05f, 0f, 0f);
            yield return Grounded(1f);
            lean = 1f;
            yield return new WaitForSeconds(0.7f);
            yield return new WaitForEndOfFrame();
            float x = rig.worldCamera.transform.position.x;
            Check("inclinar contra a parede", x < 20.5f - 0.14f, $"parede em x=20.50, camera parou em x={x:F2}");
            yield return Place(0f, 0.05f, 0f, 0f);
            yield return Grounded(1f);
            move = Vector2.up;
            sprint = true;
            lean = 1f;
            yield return new WaitForSeconds(0.8f);
            Check("correndo nao inclina", Mathf.Abs(motor.lean) < 0.02f && motor.isSprinting, $"inclinacao={motor.lean:F2}");
            Still();
            rig.SetThirdPerson(true);
            yield return Place(0f, 0.05f, 0f, 0f);
            yield return new WaitForSeconds(0.6f);
            yield return new WaitForEndOfFrame();
            float right = rig.worldCamera.transform.position.x - player.transform.position.x;
            lean = -1f;
            yield return new WaitForSeconds(0.7f);
            yield return new WaitForEndOfFrame();
            float left = rig.worldCamera.transform.position.x - player.transform.position.x;
            lean = 0f;
            yield return new WaitForSeconds(0.7f);
            yield return new WaitForEndOfFrame();
            float kept = rig.worldCamera.transform.position.x - player.transform.position.x;
            lean = 1f;
            yield return new WaitForSeconds(0.7f);
            yield return new WaitForEndOfFrame();
            float wide = rig.worldCamera.transform.position.x - player.transform.position.x;
            Check("ombro em terceira pessoa", right > 0.4f && left < -0.6f && kept < -0.4f && wide > 0.7f, $"padrao={right:F2} Q={left:F2} soltou Q={kept:F2} E={wide:F2}");
            Still();
            rig.SetThirdPerson(false);
            yield return CornerShot();
        }

        IEnumerator CornerShot()
        {
            pilot.GiveKit(player);
            yield return new WaitForSeconds(0.5f);
            pilot.EquipAll(player);
            yield return new WaitForSeconds(0.5f);
            GameInput.SimulatePress(GameButton.Hotbar1);
            GameObject dummy = Box("Alvo", new Vector3(10f, floorY + 1.55f, -30f), new Vector3(0.5f, 0.5f, 0.3f), Quaternion.identity);
            yield return Place(10.42f, 0.05f, -37f, 0f);
            yield return Grounded(1f);
            yield return new WaitForSeconds(1.2f);
            for (int i = 0; i < 2; i++)
            {
                lean = i == 0 ? 0f : -1f;
                aim = true;
                yield return new WaitForSeconds(0.8f);
                Physics.SyncTransforms();
                Vector3 eye = player.eyePosition;
                bool clear = Physics.Raycast(eye, Vector3.forward, out RaycastHit hit, 20f, Layers.shootMask, QueryTriggerInteraction.Ignore) && hit.collider.gameObject == dummy;
                int before = player.weapon.ammoInMagazine;
                int held = player.inventory.heldStack.data;
                fire = true;
                yield return new WaitForSeconds(0.12f);
                fire = false;
                yield return new WaitForSeconds(0.4f);
                int accepted = held - player.inventory.heldStack.data;
                Check(i == 0 ? "atras da quina sem inclinar" : "atras da quina inclinado", clear == (i == 1) && accepted > 0, $"linha de tiro livre={clear} olho x={eye.x - 10f:F2} tiros aceitos pelo servidor={accepted} (pente {before})");
            }
            Still();
            player.inventory.RequestSelectRpc(0);
            player.vitals.godMode = false;
        }

        IEnumerator BrokenLeg()
        {
            yield return Heal();
            yield return Place(0f, 14f, -60f, 0f);
            yield return Grounded(5f);
            float remaining = player.vitals.brokenLegRemaining;
            move = Vector2.up;
            sprint = true;
            yield return new WaitForSeconds(1f);
            float speed = Flat(motor.velocity);
            bool sprinting = motor.isSprinting;
            crouch = true;
            yield return new WaitForSeconds(0.3f);
            bool sliding = motor.isSliding;
            Still();
            yield return new WaitForSeconds(0.4f);
            Check("perna quebrada", remaining > 28f && !sprinting && !sliding && speed < 4.2f, $"restam {remaining:F1} s, correndo={sprinting}, escorregando={sliding}, velocidade={speed:F1}");
            GameInput.SimulatePress(GameButton.Prone);
            yield return new WaitForSeconds(0.9f);
            GameInput.SimulatePress(GameButton.Prone);
            yield return new WaitForSeconds(0.5f);
            GameInput.SimulatePress(GameButton.Jump);
            yield return new WaitForSeconds(0.5f);
            crouch = true;
            yield return new WaitForSeconds(0.5f);
            crouch = false;
            bool stuck = motor.isProne;
            float waited = Time.time;
            while (player.vitals.isLegBroken && Time.time - waited < 35f) yield return null;
            float total = Time.time - waited;
            GameInput.SimulatePress(GameButton.Prone);
            yield return new WaitForSeconds(0.9f);
            Check("deitado com a perna quebrada", stuck && !motor.isProne, $"continuou deitado={stuck}, sarou depois de mais {total:F1} s e levantou={!motor.isProne}");
        }

        IEnumerator Stealth()
        {
            Vector3 spot = FlatSpot();
            player.vitals.godMode = true;
            foreach (int pose in new[] { 0, 1, 2 })
            {
                Still();
                motor.Teleport(spot, 0f);
                yield return new WaitForSeconds(0.6f);
                if (pose == 1) crouch = true;
                if (pose == 2) GameInput.SimulatePress(GameButton.Prone);
                yield return new WaitForSeconds(1f);
                float noticed = -1f;
                foreach (float distance in new[] { 24f, 18f, 12f, 8f, 5f, 3f })
                {
                    Vector3 at = spot + Vector3.forward * distance;
                    Enemy enemy = null;
                    for (int attempt = 0; attempt < 40; attempt++)
                    {
                        enemy = Game.enemies.ServerSpawn("pirata", at, 5f);
                        if (enemy == null || Vector3.Angle(enemy.facing, Vector3.back) < 25f) break;
                        enemy.NetworkObject.Despawn(true);
                    }
                    if (enemy == null) continue;
                    enemy.moveSpeed = enemy.lungeSpeed = enemy.patrolRadius = 0f;
                    float limit = Time.time + 3f;
                    while (Time.time < limit && enemy.target == null) yield return null;
                    bool seen = enemy.target != null;
                    enemy.NetworkObject.Despawn(true);
                    yield return null;
                    if (!seen) continue;
                    noticed = distance;
                    break;
                }
                bool ok = pose == 0 ? noticed >= 18f : pose == 1 ? noticed >= 8f && noticed <= 18f : noticed >= 5f && noticed <= 12f;
                Check("percepcao do inimigo " + (pose == 0 ? "em pe" : pose == 1 ? "agachado" : "deitado"), ok, $"notado a {noticed} m");
            }
            Still();
            player.vitals.godMode = false;
        }

        Vector3 FlatSpot()
        {
            var random = new System.Random(5);
            Vector3 best = player.transform.position;
            float bestScore = float.MaxValue;
            for (int i = 0; i < 600; i++)
            {
                float angle = (float)random.NextDouble() * Mathf.PI * 2f;
                float distance = Game.terrain.islandRadius * (0.2f + 0.55f * (float)random.NextDouble());
                var point = new Vector3(Mathf.Cos(angle) * distance, 0f, Mathf.Sin(angle) * distance);
                float center = Game.terrain.GetHeight(point.x, point.z);
                if (center < Game.terrain.seaLevel + 1.5f || Game.pois.IsSafeZone(point)) continue;
                float score = 0f;
                for (int k = 0; k < 12; k++)
                {
                    Vector3 offset = Quaternion.Euler(0f, k * 30f, 0f) * Vector3.forward * (k % 2 == 0 ? 5f : 12f);
                    score = Mathf.Max(score, Mathf.Abs(Game.terrain.GetHeight(point.x + offset.x, point.z + offset.z) - center));
                }
                if (score >= bestScore || Physics.CheckSphere(new Vector3(point.x, center + 3.2f, point.z), 3f, Layers.groundMask)) continue;
                bestScore = score;
                best = new Vector3(point.x, center + 0.1f, point.z);
            }
            return best;
        }

        Vector3 SlopeSpot(out float yaw)
        {
            var random = new System.Random(9);
            yaw = 0f;
            Vector3 best = player.transform.position;
            float bestScore = float.MaxValue;
            for (int i = 0; i < 1500; i++)
            {
                float angle = (float)random.NextDouble() * Mathf.PI * 2f;
                float distance = Game.terrain.islandRadius * (0.15f + 0.6f * (float)random.NextDouble());
                var point = new Vector3(Mathf.Cos(angle) * distance, 0f, Mathf.Sin(angle) * distance);
                float center = Game.terrain.GetHeight(point.x, point.z);
                if (center < Game.terrain.seaLevel + 3f) continue;
                var fall = new Vector3(Game.terrain.GetHeight(point.x - 3f, point.z) - Game.terrain.GetHeight(point.x + 3f, point.z), 0f, Game.terrain.GetHeight(point.x, point.z - 3f) - Game.terrain.GetHeight(point.x, point.z + 3f));
                float slope = Mathf.Atan(fall.magnitude / 6f) * Mathf.Rad2Deg;
                Vector3 down = fall.sqrMagnitude > 0.001f ? fall.normalized : Vector3.forward;
                float later = Mathf.Atan((center - Game.terrain.GetHeight(point.x + down.x * 14f, point.z + down.z * 14f)) / 14f) * Mathf.Rad2Deg;
                float score = Mathf.Abs(slope - 22f) + Mathf.Abs(later - 22f);
                if (score >= bestScore || Physics.CheckSphere(new Vector3(point.x, center + 4.2f, point.z), 4f, Layers.groundMask)) continue;
                bestScore = score;
                best = new Vector3(point.x, center + 0.2f, point.z);
                yaw = Mathf.Atan2(down.x, down.z) * Mathf.Rad2Deg;
            }
            return best;
        }

        void Drone(string name, float angle, float distance, float height, float look)
        {
            Transform body = player.transform;
            Vector3 position = body.position + Quaternion.Euler(0f, angle, 0f) * body.forward * distance;
            position.y = Mathf.Max(body.position.y + height, position.y - 100f);
            if (Game.terrain != null) position.y = Mathf.Max(position.y, Game.terrain.GetHeight(position.x, position.z) + 0.35f);
            player.model.SetFirstPersonMode(false);
            pilot.DroneShot(name, position, body.position + Vector3.up * look, 46f, 300f);
            player.model.SetFirstPersonMode(!player.cameraRig.isThirdPerson);
        }

        IEnumerator Select(byte slot)
        {
            player.inventory.RequestSelectRpc(slot);
            yield return new WaitForSeconds(1.1f);
        }

        IEnumerator Shots()
        {
            player.vitals.godMode = true;
            PlayerCameraRig rig = player.cameraRig;
            rig.SetThirdPerson(false);
            Vector3 spot = FlatSpot();
            motor.Teleport(spot, 20f);
            DebugCheats.Give(player, "machado", 1);
            DebugCheats.Give(player, "bandagem", 2);
            yield return new WaitForSeconds(0.6f);
            player.inventory.RequestBindHotbarRpc(8, Game.items.IndexOf(Game.items.Find("machado")));
            player.inventory.RequestBindHotbarRpc(7, Game.items.IndexOf(Game.items.Find("bandagem")));
            yield return Select(0);
            yield return PunchShots("a01_soco_esquerdo", false);
            yield return PunchShots("a02_soco_direito", true);
            DebugCheats.Give(player, "jaqueta", 1);
            yield return new WaitForSeconds(0.3f);
            pilot.EquipAll(player);
            yield return new WaitForSeconds(0.5f);
            yield return PunchShots("a03_soco_manga", false);
            pilot.GiveKit(player);
            yield return new WaitForSeconds(0.5f);
            pilot.EquipAll(player);
            yield return new WaitForSeconds(0.5f);
            yield return Select(1);
            pilot.Shot("a04_fuzil");
            yield return new WaitForSeconds(0.2f);
            yield return Select(2);
            pilot.Shot("a05_pistola");
            yield return new WaitForSeconds(0.2f);
            yield return Select(8);
            pilot.Shot("a06_machado");
            yield return new WaitForSeconds(0.2f);
            yield return Select(7);
            pilot.Shot("a07_bandagem");
            yield return new WaitForSeconds(0.2f);
            yield return Select(1);
            lean = -1f;
            yield return new WaitForSeconds(0.6f);
            pilot.Shot("b01_inclina_q");
            Drone("b01_inclina_q_3p", 0f, 2.8f, 1.2f, 0.95f);
            Drone("b01_inclina_q_3p_costas", 180f, 2.8f, 1.2f, 0.95f);
            yield return null;
            lean = 1f;
            yield return new WaitForSeconds(0.8f);
            pilot.Shot("b02_inclina_e");
            Drone("b02_inclina_e_3p", 0f, 2.8f, 1.2f, 0.95f);
            crouch = true;
            yield return new WaitForSeconds(0.6f);
            Drone("b03_inclina_agachado_3p", 0f, 2.8f, 1f, 0.7f);
            Still();
            yield return new WaitForSeconds(0.5f);
            rig.SetThirdPerson(true);
            yield return new WaitForSeconds(0.4f);
            pilot.Shot("b04_ombro_direito");
            yield return null;
            lean = -1f;
            yield return new WaitForSeconds(0.7f);
            pilot.Shot("b05_ombro_esquerdo");
            yield return null;
            Still();
            yield return new WaitForSeconds(0.4f);
            GameInput.SimulatePress(GameButton.Prone);
            yield return new WaitForSeconds(0.2f);
            Drone("c00_deitando", 80f, 3.2f, 0.9f, 0.5f);
            yield return new WaitForSeconds(1.2f);
            pilot.Shot("c01_deitado_3p");
            ProneSet("c02_deitado_fuzil");
            yield return null;
            rig.SetThirdPerson(false);
            yield return new WaitForSeconds(0.3f);
            pilot.Shot("c03_deitado_1p");
            yield return new WaitForSeconds(0.2f);
            aim = true;
            yield return new WaitForSeconds(0.6f);
            pilot.Shot("c04_deitado_mira");
            Drone("c04_deitado_mira_3p", 60f, 2.6f, 0.7f, 0.3f);
            aim = false;
            yield return Select(2);
            ProneSet("c05_deitado_pistola");
            yield return Select(8);
            ProneSet("c06_deitado_machado");
            yield return Select(0);
            ProneSet("c07_deitado_vazio");
            move = Vector2.up;
            yield return new WaitForSeconds(0.9f);
            Drone("c08_rastejando_a", 70f, 2.8f, 0.9f, 0.25f);
            yield return new WaitForSeconds(0.33f);
            Drone("c08_rastejando_b", 70f, 2.8f, 0.9f, 0.25f);
            Still();
            GameInput.SimulatePress(GameButton.Prone);
            yield return new WaitForSeconds(1f);
            yield return Select(1);
            Vector3 slope = SlopeSpot(out float yaw);
            motor.Teleport(slope, yaw + 180f);
            yield return Grounded(2f);
            GameInput.SimulatePress(GameButton.Prone);
            yield return new WaitForSeconds(1.4f);
            pilot.Note($"deitado na ladeira: folga corrigida={motor.groundGap:F2} m, modelo desceu {player.model.transform.localPosition.y:F2}");
            Drone("d01_deitado_ladeira_subindo", 90f, 3.4f, 0.6f, 0.3f);
            pilot.Shot("d01_deitado_ladeira_1p");
            yield return null;
            motor.Teleport(slope, yaw + 90f);
            yield return Grounded(2f);
            GameInput.SimulatePress(GameButton.Prone);
            yield return new WaitForSeconds(1.4f);
            Drone("d02_deitado_ladeira_lado", 0f, 3.4f, 0.8f, 0.3f);
            motor.Teleport(slope, yaw);
            yield return Grounded(2f);
            move = Vector2.up;
            yield return new WaitForSeconds(0.45f);
            crouch = true;
            yield return new WaitForSeconds(0.55f);
            pilot.Note($"folga no deslize={motor.groundGap:F2}, modelo desceu {player.model.transform.localPosition.y:F2}");
            pilot.Note($"descida real: escorregando={motor.isSliding} velocidade={Flat(motor.velocity):F1}");
            pilot.Shot("e01_escorregando_1p");
            Drone("e01_escorregando_lado", 85f, 3.4f, 0.9f, 0.5f);
            yield return null;
            Drone("e01_escorregando_frente", 20f, 3.6f, 0.9f, 0.5f);
            Still();
            yield return new WaitForSeconds(1.6f);
            motor.Teleport(spot, 20f);
            yield return Grounded(2f);
            move = Vector2.up;
            sprint = true;
            yield return new WaitForSeconds(0.7f);
            crouch = true;
            yield return new WaitForSeconds(0.3f);
            pilot.Note($"plano real: escorregando={motor.isSliding} velocidade={Flat(motor.velocity):F1}");
            pilot.Shot("e02_escorregando_plano_1p");
            Drone("e02_escorregando_plano", 80f, 3.2f, 0.9f, 0.5f);
            Still();
            yield return new WaitForSeconds(1f);
            yield return Select(0);
            motor.Teleport(spot, 20f);
            yield return Grounded(2f);
            player.vitals.godMode = false;
            player.vitals.ServerReviveFull();
            motor.Teleport(spot + Vector3.up * 14f, 20f);
            yield return Grounded(5f);
            pilot.Shot("f01_perna_quebrada");
            yield return null;
            move = Vector2.up;
            yield return new WaitForSeconds(0.7f);
            for (int i = 0; i < 4; i++)
            {
                Drone("f02_mancando_" + i, 70f, 2.8f, 1.1f, 0.9f);
                yield return new WaitForSeconds(0.14f);
            }
            Still();
            pilot.Note($"perna quebrada resta {player.vitals.brokenLegRemaining:F1} s, vida={player.vitals.health.Value:F0}");
            Game.ui.OpenSettings();
            Game.ui.settings.ShowBindings(true);
            yield return new WaitForSeconds(0.6f);
            pilot.Note("teclas: " + BindingList());
            Game.ui.CloseAll();
            yield return new WaitForSeconds(0.3f);
        }

        static string BindingList()
        {
            var text = new System.Text.StringBuilder();
            foreach (GameInput.Binding binding in GameInput.Bindings) if (!binding.pad) text.Append(binding.label).Append('=').Append(binding.display).Append("; ");
            return text.ToString();
        }

        void ProneSet(string name)
        {
            Drone(name + "_frente", 35f, 2.5f, 0.8f, 0.25f);
            Drone(name + "_lado", 90f, 3f, 0.7f, 0.2f);
        }

        IEnumerator PunchShots(string name, bool right)
        {
            float[] offsets = { 0.04f, 0.09f, 0.14f, 0.2f, 0.28f };
            float start = Time.time;
            fire = !right;
            aim = right;
            while (player.weapon.swingProgress01 <= 0f && Time.time - start < 1f) yield return null;
            start = Time.time;
            for (int i = 0; i < offsets.Length; i++)
            {
                while (Time.time - start < offsets[i]) yield return null;
                fire = aim = false;
                pilot.Shot(name + "_" + i);
                yield return null;
            }
            yield return new WaitForSeconds(0.7f);
        }

        IEnumerator SyncHost()
        {
            float start = Time.time;
            PlayerAgent other = null;
            while (other == null && Time.time - start < 100f)
            {
                if (player.vitals.brokenLegRemaining < 15f) player.vitals.ServerBreakLeg(30f);
                foreach (PlayerAgent candidate in Game.players) if (candidate != player && candidate.transform.position.y > floorY - 20f) other = candidate;
                yield return null;
            }
            if (other == null)
            {
                Check("cliente entrou", false, "ninguem entrou");
                yield break;
            }
            var seen = new HashSet<string>();
            var body = other.GetComponent<CharacterController>();
            float end = Time.time + 26f;
            float leanMin = 0f;
            float leanMax = 0f;
            float eyeMin = 0f;
            float eyeMax = 0f;
            float proneHeight = 9f;
            float slideHeight = 9f;
            float lowEye = 9f;
            float health = 100f;
            bool broken = false;
            bool headOk = false;
            int standHits = 0;
            int standMisses = 0;
            int standOver = 0;
            while (Time.time < end && other != null)
            {
                PlayerMotor remote = other.motor;
                Vector3 side = Quaternion.Inverse(other.transform.rotation) * (other.eyePosition - other.transform.position);
                leanMin = Mathf.Min(leanMin, remote.lean);
                leanMax = Mathf.Max(leanMax, remote.lean);
                if (!remote.isProne)
                {
                    eyeMin = Mathf.Min(eyeMin, side.x);
                    eyeMax = Mathf.Max(eyeMax, side.x);
                }
                if (remote.isProne)
                {
                    proneHeight = Mathf.Min(proneHeight, body.height);
                    lowEye = Mathf.Min(lowEye, side.y);
                    Physics.SyncTransforms();
                    Vector3 target = remote.HeadCenter();
                    if (Physics.Raycast(target + other.transform.right * 3f, -other.transform.right, out RaycastHit hit, 4f, Layers.playerMask, QueryTriggerInteraction.Ignore) && hit.collider.GetComponentInParent<PlayerAgent>() == other) headOk |= DamageSystem.IsHeadshot(other.vitals, hit.point);
                }
                if (remote.isGrounded && !remote.isProne && !remote.isSliding && !remote.isCrouching && Mathf.Abs(remote.lean) < 0.05f && body.enabled)
                {
                    Physics.SyncTransforms();
                    if (HitsBody(other, 1.75f, out Vector3 top) && DamageSystem.IsHeadshot(other.vitals, top)) standHits++;
                    else standMisses++;
                    if (HitsBody(other, 1.95f, out _)) standOver++;
                }
                if (remote.isSliding) slideHeight = Mathf.Min(slideHeight, body.height);
                health = Mathf.Min(health, other.vitals.health.Value);
                broken |= other.vitals.isLegBroken;
                yield return null;
            }
            Check("servidor ve inclinacao", leanMin < -0.9f && leanMax > 0.9f && eyeMin < -0.4f && eyeMax > 0.4f, $"inclinacao {leanMin:F2}..{leanMax:F2}, olho no servidor {eyeMin:F2}..{eyeMax:F2} m");
            Check("servidor ve deitado", proneHeight < 0.6f && headOk, $"capsula={proneHeight:F2} olho={lowEye:F2} tiro na cabeca deitado={headOk}");
            Check("tiro na testa em pe", standHits > 20 && standMisses <= 3 && standOver == 0, $"a 1.75 m acertou {standHits} quadros e errou {standMisses}, a 1.95 m acertou {standOver}");
            Check("servidor ve deslize", slideHeight < 1.1f, $"capsula minima={slideHeight:F2}");
            Check("queda do cliente", Mathf.Abs(health - 75f) < 1f && broken, $"vida minima={health:F0} perna quebrada={broken}");
        }

        static bool HitsBody(PlayerAgent target, float height, out Vector3 point)
        {
            Transform root = target.transform;
            bool struck = Physics.Raycast(root.position + Vector3.up * height + root.right * 3f, -root.right, out RaycastHit hit, 4f, Layers.playerMask, QueryTriggerInteraction.Ignore) && hit.collider.GetComponentInParent<PlayerAgent>() == target;
            point = hit.point;
            return struck;
        }

        IEnumerator SyncClient()
        {
            yield return new WaitForSeconds(1f);
            PlayerAgent host = null;
            foreach (PlayerAgent candidate in Game.players) if (candidate != player) host = candidate;
            float wait = Time.time + 2f;
            while (host != null && !host.vitals.isLegBroken && Time.time < wait) yield return null;
            Check("cliente ve perna quebrada do anfitriao", host != null && host.vitals.isLegBroken, host != null ? $"restam {host.vitals.brokenLegRemaining:F1} s" : "sem anfitriao");
            yield return Place(0f, 0.05f, 0f, 0f);
            yield return Grounded(1f);
            lean = -1f;
            yield return new WaitForSeconds(1.2f);
            lean = 1f;
            yield return new WaitForSeconds(1.2f);
            Still();
            move = Vector2.up;
            sprint = true;
            yield return new WaitForSeconds(0.9f);
            crouch = true;
            yield return new WaitForSeconds(0.2f);
            Check("cliente escorrega", motor.isSliding, $"velocidade={Flat(motor.velocity):F1}");
            yield return new WaitForSeconds(1.2f);
            Still();
            yield return Place(0f, 0.05f, 0f, 0f);
            yield return Grounded(1f);
            GameInput.SimulatePress(GameButton.Prone);
            yield return new WaitForSeconds(2f);
            Check("cliente deita", motor.isProne, $"olho={motor.currentEyeHeight:F2}");
            GameInput.SimulatePress(GameButton.Prone);
            yield return new WaitForSeconds(0.8f);
            yield return Place(0f, 14f, 0f, 0f);
            yield return Grounded(5f);
            yield return new WaitForSeconds(0.5f);
            Check("cliente quebra a perna", player.vitals.isLegBroken && Mathf.Abs(player.vitals.health.Value - 75f) < 1f, $"vida={player.vitals.health.Value:F0} restam={player.vitals.brokenLegRemaining:F1}");
        }

        IEnumerator SaveCheck()
        {
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-loadWorld") >= 0)
            {
                Check("perna quebrada depois de carregar o mundo", player.vitals.isLegBroken && motor.isLimping, $"restam={player.vitals.brokenLegRemaining:F1} s, vida={player.vitals.health.Value:F0}");
                yield break;
            }
            yield return Heal();
            yield return Place(0f, 14f, -60f, 0f);
            yield return Grounded(5f);
            yield return new WaitForSeconds(1f);
            Check("perna quebrada antes de salvar", player.vitals.isLegBroken, $"restam={player.vitals.brokenLegRemaining:F1} s");
            Check("mundo salvo", Game.save.SaveSilently(), Game.save.savesFolder);
        }

        static float Flat(Vector3 velocity) => new Vector2(velocity.x, velocity.z).magnitude;
    }
}
