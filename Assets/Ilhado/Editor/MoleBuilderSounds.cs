using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Ilhado.EditorTools
{
    public static partial class MoleBuilder
    {
        const string soundFolder = "Assets/Resources/FieldAudio/";

        static AudioClip[] Clips(SfxId id)
        {
            var list = new List<AudioClip>();
            foreach (string guid in AssetDatabase.FindAssets("t:AudioClip", new[] { soundFolder + id })) list.Add(AssetDatabase.LoadAssetAtPath<AudioClip>(AssetDatabase.GUIDToAssetPath(guid)));
            if (list.Count == 0) throw new System.InvalidOperationException("Som ausente em " + soundFolder + id);
            list.Sort((a, b) => string.CompareOrdinal(a.name, b.name));
            return list.ToArray();
        }

        static AudioClip Clip(SfxId id) => Clips(id)[0];

        static void Sounds(MoleLibrary library)
        {
            library.rumble = Clip(SfxId.MoleRumble);
            library.bore = Clip(SfxId.MoleBore);
            library.engine = Clip(SfxId.MoleEngine);
            library.crushLoop = Clip(SfxId.MoleCrush);
            library.alarm = Clip(SfxId.MoleAlarm);
            library.breachBoom = Clip(SfxId.MoleBreach);
            library.overload = Clip(SfxId.MoleOverload);
            library.detonate = Clip(SfxId.MoleBlast);
            library.detonateFar = Clip(SfxId.MoleBlastFar);
            library.shutdown = Clip(SfxId.MoleStop);
            library.crumble = Clips(SfxId.MoleCrumble);
            library.clang = Clips(SfxId.MoleClang);
            library.crack = Clips(SfxId.MoleCrack);
            library.claw = Clips(SfxId.MoleClaw);
            library.stress = Clips(SfxId.MoleStress);
            library.steam = Clips(SfxId.MoleSteam);
            library.debris = Clips(SfxId.MoleDebris);
        }
    }
}
