using System.Collections.Generic;
using System.Reflection;
using Unity.Netcode;
using UnityEngine;

namespace Ilhado
{
    public class AnimalMolds : MonoBehaviour
    {
        const uint firstHash = 0xFA110000u;
        const string wolfId = "lobo_mutante";

        bool done;

        public static void Boot()
        {
            if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-faunaMoldes") < 0) return;
            var holder = new GameObject("[Moldes de bicho]");
            holder.SetActive(false);
            DontDestroyOnLoad(holder);
            var runner = new GameObject("[Moldes]").AddComponent<AnimalMolds>();
            DontDestroyOnLoad(runner.gameObject);
            runner.shelf = holder.transform;
        }

        Transform shelf;

        void Update()
        {
            if (done || NetworkManager.Singleton == null || Game.data == null || Game.data.enemyPrefabs.Length == 0 || NetworkManager.Singleton.IsListening) return;
            done = true;
            AnimalSystem.allowStandIns = true;
            GameObject wolf = System.Array.Find(Game.data.enemyPrefabs, prefab => prefab != null && prefab.GetComponent<Enemy>().enemyId == wolfId);
            if (wolf == null) return;
            FieldInfo hash = typeof(NetworkObject).GetField("GlobalObjectIdHash", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
            var present = new HashSet<string>();
            foreach (GameObject prefab in Game.data.enemyPrefabs) if (prefab != null) present.Add(prefab.GetComponent<Enemy>().enemyId);
            var all = new List<GameObject>(Game.data.enemyPrefabs);
            uint number = 0;
            for (int i = 0; i < AnimalBook.all.Count; i++)
            {
                AnimalKind kind = AnimalBook.all[i];
                foreach (string id in new[] { kind.id, kind.young })
                {
                    number++;
                    if (string.IsNullOrEmpty(id) || !present.Add(id)) continue;
                    all.Add(Make(wolf, id, kind, id != kind.id, firstHash + number, hash));
                }
            }
            Game.data.enemyPrefabs = all.ToArray();
            Debug.Log($"[Moldes] {all.Count} criaturas registradas");
        }

        GameObject Make(GameObject wolf, string id, AnimalKind kind, bool young, uint number, FieldInfo hash)
        {
            GameObject mold = Instantiate(wolf, shelf);
            mold.name = "Molde_" + id;
            DestroyImmediate(mold.GetComponent<EnemyBehaviour>());
            float size = kind.length / 1.9f * (young ? 0.55f : 1f);
            mold.transform.localScale = Vector3.one * size;
            Enemy enemy = mold.GetComponent<Enemy>();
            enemy.enemyId = id;
            enemy.displayName = AnimalRoster.NameOf(id);
            enemy.maxHealth = kind.health * (young ? 0.45f : 1f);
            enemy.moveSpeed = kind.run;
            enemy.damage = young ? 0f : kind.damage;
            enemy.radius = Mathf.Clamp(Mathf.Min(kind.length * 0.22f, kind.height * 0.48f), 0.08f, 0.42f);
            enemy.height = kind.height * (young ? 0.55f : 1f);
            enemy.attackRange = kind.length * 0.5f + 0.75f;
            enemy.coinMin = enemy.coinMax = 0;
            enemy.lootTableId = null;
            enemy.aggroRange = enemy.leashRange = 0f;
            enemy.acceleration = Mathf.Max(9f, kind.run * 2.4f);
            var drops = new List<EnemyDrop>();
            if (kind.meat > 0) drops.Add(new EnemyDrop { itemId = AnimalBook.meatId, min = 1, max = kind.meat });
            if (kind.hide > 0) drops.Add(new EnemyDrop { itemId = AnimalBook.hideId, min = 1, max = kind.hide });
            if (!string.IsNullOrEmpty(kind.extra)) drops.Add(new EnemyDrop { itemId = kind.extra });
            enemy.drops = drops.ToArray();
            CharacterController frame = mold.GetComponent<CharacterController>();
            frame.radius = enemy.radius / size;
            frame.height = Mathf.Max(enemy.radius * 2f + 0.02f, enemy.height) / size;
            frame.center = Vector3.up * (frame.height * 0.5f);
            frame.stepOffset = Mathf.Min(0.4f, enemy.height * 0.4f);
            mold.GetComponent<EnemyAnimator>().idleVoice = false;
            var animal = (AnimalBehaviour)mold.AddComponent(AnimalRoster.TypeOf(kind));
            animal.standIn = true;
            hash.SetValue(mold.GetComponent<NetworkObject>(), number);
            NetworkManager.Singleton.AddNetworkPrefab(mold);
            return mold;
        }
    }
}
