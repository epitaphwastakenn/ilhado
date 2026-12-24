using UnityEngine;

namespace Ilhado
{
    public class DefenseBox : StorageBox
    {
        DefenseDevice device;
        float pressed = -1f;

        DefenseDevice owner
        {
            get
            {
                if (device == null) device = GetComponent<DefenseDevice>();
                return device;
            }
        }

        protected override bool canRest => pressed < 0f && base.canRest;

        public override bool Accepts(ItemDefinition item) => owner == null || owner.Takes(item);

        public override string refusal => owner != null ? owner.refusal : base.refusal;

        public override string GetPrompt(PlayerAgent viewer) => owner == null || !CanAccess(viewer) ? base.GetPrompt(viewer) : owner.Prompt(viewer);

        public override void Interact(PlayerAgent viewer)
        {
            if (owner == null || !owner.switches || !CanAccess(viewer)) base.Interact(viewer);
            else
            {
                pressed = Time.time;
                Stir();
            }
        }

        protected override void Update()
        {
            base.Update();
            if (pressed < 0f) return;
            PlayerAgent viewer = Game.localPlayer;
            if (!IsSpawned || viewer == null || !viewer.isAlive || !CanAccess(viewer) || UiFocus.gameplayBlocked || DistanceTo(viewer) > openRange + 1f)
            {
                pressed = -1f;
                return;
            }
            if (!GameInput.RawHeld(GameButton.Interact))
            {
                pressed = -1f;
                base.Interact(viewer);
                return;
            }
            if (Time.time - pressed < DefenseDevice.holdTime) return;
            pressed = -1f;
            owner.AskSwitch();
        }
    }
}
