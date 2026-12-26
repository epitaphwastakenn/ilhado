using UnityEngine;
using static Ilhado.EditorTools.StorageShapes;

namespace Ilhado.EditorTools
{
    public static partial class StorageModels
    {
        public static StorageModel HeavyCabinet()
        {
            BlenderModel source = BlenderModel.Load("BASE/armario_reforcado");
            var model = new StorageModel(1.52f, 2.13f, 0.8f);
            Place(source.Part("Corpo"), model.body);
            Place(source.Part("Brilho"), model.glow);
            Place(source.Part("Conteudo"), model.fill);
            StorageModel.Part second = Swing(model, source.Part("PortaEsquerda"), 0.5f, 1f);
            StorageModel.Part first = Swing(model, source.Part("PortaDireita"), 0.36f, 0.92f);
            Fitting(model, source.Part("Volante"), first, V(0f, 0f, 200f), Vector3.zero, 0f, 0.36f);
            Fitting(model, source.Part("TravaCima"), first, Vector3.zero, V(0f, -0.09f, 0f), 0.08f, 0.34f);
            Fitting(model, source.Part("TravaBaixo"), first, Vector3.zero, V(0f, 0.09f, 0f), 0.08f, 0.34f);
            return model;
        }

        static void Place(BlenderPart part, MeshKit kit) => part.AddTo(kit, part.pivot);

        static StorageModel.Part Swing(StorageModel model, BlenderPart part, float start, float end)
        {
            StorageModel.Part door = model.Hinge(part.name, part.pivot, V(0f, part.pivot.x > 0f ? 116f : -116f, 0f), start, end);
            part.AddTo(door.kit, Vector3.zero);
            return door;
        }

        static void Fitting(
            StorageModel model,
            BlenderPart part,
            StorageModel.Part door,
            Vector3 openEuler,
            Vector3 openOffset,
            float start,
            float end
        )
        {
            StorageModel.Part piece = model.Hinge(part.name, part.pivot - door.pivot, openEuler, start, end, door);
            piece.openOffset = openOffset;
            part.AddTo(piece.kit, Vector3.zero);
        }
    }
}
