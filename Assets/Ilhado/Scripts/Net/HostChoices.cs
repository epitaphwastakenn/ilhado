using System.Collections.Generic;
using UnityEngine;

namespace Ilhado
{
    public sealed class HostChoices
    {
        readonly WorldSave save;

        public int deadzoneSlot { get; private set; } = -1;
        public int deadzoneAnnexes { get; private set; } = -1;
        public int annexPlan { get; private set; }
        public int zoneRamp { get; private set; } = -1;

        public HostChoices(WorldSave save)
        {
            this.save = save;
            if (save == null) return;
            deadzoneSlot = save.deadzoneSlot;
            deadzoneAnnexes = save.deadzoneAnnexes;
            zoneRamp = save.zoneRamp;
        }

        public int ChooseRamp(IReadOnlyList<int> lengths)
        {
            if (zoneRamp == -1) zoneRamp = PoiDeadZone.FreeRamp(lengths, save);
            return zoneRamp;
        }

        public int ChooseDeadzone(IReadOnlyList<Vector3> spots)
        {
            if (deadzoneSlot == -1) deadzoneSlot = PoiDeadZone.FreeSlot(spots, save);
            return deadzoneSlot;
        }

        public int ChooseAnnexes(IReadOnlyList<DeadzoneDistrict> spots)
        {
            annexPlan = PoiDeadZone.PlanMark(spots);
            if (deadzoneAnnexes == -1 || save == null || save.deadzonePlan != annexPlan) deadzoneAnnexes = PoiDeadZone.FreeAnnexes(spots, save);
            return deadzoneAnnexes;
        }
    }
}
