using System.Collections;
using UnityEngine;

namespace Ilhado
{
    public partial class FireView
    {
        const float speck = 0.002f;

        bool warmed;

        IEnumerator Warm()
        {
            FireLibrary library = FireLibrary.instance;
            if (warmed || library == null) yield break;
            warmed = true;
            while (Game.localPlayer == null || Game.localPlayer.cameraRig == null || Game.localPlayer.cameraRig.worldCamera == null) yield return null;
            yield return null;
            Transform view = Game.localPlayer.cameraRig.worldCamera.transform;
            ParticleSystem[] emitters = { tall, wide, smoke, embers, ash, haze };
            for (int i = 0; i < emitters.Length; i++)
            {
                if (emitters[i] != null) emitters[i].Emit(new ParticleSystem.EmitParams { position = view.position + view.forward * 3f, startLifetime = 0.2f, startSize = speck, applyShapeToPosition = false }, 1);
            }
            yield return null;
            GameObject[] templates = { library.blastSmall, library.blastLarge, library.blastHeavy, library.blastWater, library.scorch, library.bomb, library.plane };
            for (int i = 0; i < templates.Length; i++)
            {
                if (templates[i] == null) continue;
                GameObject sample = Pools.Spawn(templates[i], view.position + view.forward * 3f, Quaternion.identity);
                sample.transform.localScale = Vector3.one * speck;
                if (sample.TryGetComponent(out ExplosionFx effect)) effect.Sample();
                yield return null;
                yield return null;
                Pools.Despawn(sample);
            }
            yield return WarmGround(library);
        }

        IEnumerator WarmGround(FireLibrary library)
        {
            TerrainGenerator terrain = Game.terrain;
            Vector3 feet = Game.localPlayer.transform.position;
            GroundCircle circle = library.strikeCircle != null ? Pools.Spawn(library.strikeCircle, feet, Quaternion.identity).GetComponent<GroundCircle>() : null;
            if (circle != null)
            {
                circle.Place(feet, 3f);
                circle.Paint(Color.clear, 0f, 0f, 0f, 0f);
            }
            GameObject tile = null;
            Mesh mesh = null;
            if (library.groundTile != null && groundMaterial != null)
            {
                mesh = new Mesh { name = "AquecimentoDoChao" };
                float size = terrain.burnTileSize;
                if (terrain.FillBurnTile(Mathf.FloorToInt((feet.x - terrain.groundOrigin) / size), Mathf.FloorToInt((feet.z - terrain.groundOrigin) / size), mesh, meshPoints, meshNormals, meshIndices))
                {
                    tile = Pools.Spawn(library.groundTile, Vector3.zero, Quaternion.identity);
                    tile.GetComponent<MeshFilter>().sharedMesh = mesh;
                    tile.GetComponent<MeshRenderer>().sharedMaterial = groundMaterial;
                }
            }
            yield return null;
            yield return null;
            if (circle != null) Pools.Despawn(circle.gameObject);
            if (tile != null) Pools.Despawn(tile);
            if (mesh != null) Destroy(mesh);
        }
    }
}
