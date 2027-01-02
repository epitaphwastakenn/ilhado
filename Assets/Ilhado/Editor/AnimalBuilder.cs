using UnityEditor;

namespace Ilhado.EditorTools
{
    public static class AnimalBuilder
    {
        [MenuItem("Ilhado/Montar Bichos")]
        public static void Run() => EnemyBuilder.RunFauna();
    }
}
