using System.IO;

namespace Ilhado.EditorTools
{
    public static class ClothItemModels
    {
        const string folder = "CORPO/";

        public static bool Has(string id) => File.Exists(BlenderModel.folder + "/" + folder + "chao_" + id + ".bytes");

        public static MeshKit Lying(string id) => Load("chao_" + id);

        public static MeshKit Hanging(string id) => Load("icone_" + id);

        static MeshKit Load(string name)
        {
            var kit = new MeshKit();
            BlenderModel.Load(folder + name).AddTo(kit);
            return kit;
        }
    }
}
