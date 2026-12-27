using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using static DaftAppleGames.MoreAquariums.MoreAquariumsPlugin;

namespace DaftAppleGames.MoreAquariums
{
    /// <summary>
    /// Configures a room aquarium whose glass takes the shape of an in-game prefab
    /// </summary>
    public class GlassAquariumConfigurator : RoomAquariumConfigurator
    {
        [BoxGroup("Glass Model")]
        [Tooltip("The in-game prefab that gives the glass its shape.")]
        [SerializeField]
        private TechType glassSourceTechType = TechType.Peeper;

        [BoxGroup("Glass Model")]
        [Tooltip("Optional. Use the renderer with this name, instead of the most detailed one.")]
        [SerializeField]
        private string glassSourceRendererName;

        [BoxGroup("Glass Model")]
        [Tooltip("Receives the glass mesh. Its position marks the centre of the glass. Must be a child of the new aquarium model.")]
        [Required]
        [SerializeField]
        private MeshFilter glassMeshFilter;

        [BoxGroup("Glass Model")]
        [Tooltip("Length of the longest side of the glass, in metres.")]
        [MinValue(0.01f)]
        [SerializeField]
        private float glassModelLength = 2.0f;

        private const string CyclopsSceneName = "cyclops";

        private GameObject glassSourcePrefab;

        /// <summary>
        /// Loads the in-game prefab that gives the glass its shape
        /// </summary>
        internal override IEnumerator LoadGameAssetsAsync()
        {
            // The game keeps the Cyclops in its own scene, so it can't be loaded by TechType
            if (glassSourceTechType == TechType.Cyclops)
            {
                yield return LoadCyclopsPrefabAsync();
                yield break;
            }

            CoroutineTask<GameObject> prefabTask =
                CraftData.GetPrefabForTechTypeAsync(glassSourceTechType);
            yield return prefabTask;
            glassSourcePrefab = prefabTask.GetResult();
        }

        /// <summary>
        /// Loads the Cyclops from its scene, or uses the copy that the game has already loaded
        /// </summary>
        private IEnumerator LoadCyclopsPrefabAsync()
        {
            LightmappedPrefabs scenePrefabs = LightmappedPrefabs.main;
            if (!scenePrefabs)
            {
                yield break;
            }

            if (!scenePrefabs.GetScenePrefab(CyclopsSceneName))
            {
                scenePrefabs.RequestScenePrefab(CyclopsSceneName, null);
            }

            // The game object can be destroyed while waiting, if the player quits to the menu
            while (scenePrefabs && !scenePrefabs.GetScenePrefab(CyclopsSceneName) && scenePrefabs.IsWaitingOnLoads())
            {
                yield return null;
            }

            if (scenePrefabs)
            {
                glassSourcePrefab = scenePrefabs.GetScenePrefab(CyclopsSceneName);
            }
        }

        /// <summary>
        /// Replaces the model, then fills in the glass mesh and fits the swim volumes to it
        /// </summary>
        protected override void ConfigureMeshes(GameObject vanillaAquariumGo, GameObject aquariumModel,
            Dictionary<GameObject, GameObject> instantiatedObjects)
        {
            base.ConfigureMeshes(vanillaAquariumGo, aquariumModel, instantiatedObjects);

            if (!glassSourcePrefab)
            {
                ModDebugLog.LogError($"Could not load a prefab for '{glassSourceTechType}'. The aquarium will have no glass.");
                return;
            }

            Mesh glassMesh = FindGlassMesh();
            if (!glassMesh)
            {
                ModDebugLog.LogError($"Could not find a mesh on '{glassSourcePrefab.name}'. The aquarium will have no glass.");
                return;
            }

            GameObject glassGo = glassMeshFilter
                ? FindInstantiatedObject(glassMeshFilter.gameObject, instantiatedObjects)
                : null;
            if (!glassGo)
            {
                ModDebugLog.LogError("The glass Mesh Filter is missing, or is not a child of the new aquarium model.");
                return;
            }

            AlignMovementColliders(vanillaAquariumGo.transform, glassGo.transform);
            ApplyGlassMesh(glassGo, glassMesh);
        }

        /// <summary>
        /// Applies the mesh to the glass, scaled to the configured length and centred on the authored position
        /// </summary>
        private void ApplyGlassMesh(GameObject glassGo, Mesh glassMesh)
        {
            glassGo.GetComponent<MeshFilter>().sharedMesh = glassMesh;

            // Each part of the mesh needs its own material slot
            MeshRenderer glassRenderer = glassGo.GetComponent<MeshRenderer>();
            Material[] glassMaterials = new Material[glassMesh.subMeshCount];
            for (int materialIndex = 0; materialIndex < glassMaterials.Length; materialIndex++)
            {
                glassMaterials[materialIndex] = glassRenderer.sharedMaterial;
            }

            glassRenderer.sharedMaterials = glassMaterials;

            // Raw mesh sizes and pivots vary a lot between prefabs, so work from the mesh bounds
            Bounds meshBounds = glassMesh.bounds;
            float longestSide = Mathf.Max(meshBounds.size.x, meshBounds.size.y, meshBounds.size.z);
            Transform glassTransform = glassGo.transform;
            float glassScale = glassModelLength / longestSide / glassTransform.parent.lossyScale.x;
            glassTransform.localScale = Vector3.one * glassScale;
            glassTransform.localPosition -= glassTransform.localRotation * (meshBounds.center * glassScale);

            ModDebugLog.LogDebug($"Applied glass mesh '{glassMesh.name}' at scale {glassScale}.");
        }

        /// <summary>
        /// Fits the movement colliders to the glass. They are authored for glass that is 1 unit long.
        /// </summary>
        private void AlignMovementColliders(Transform aquariumTransform, Transform glassTransform)
        {
            Vector3 glassPosition = aquariumTransform.InverseTransformPoint(glassTransform.position);
            Quaternion glassRotation = Quaternion.Inverse(aquariumTransform.rotation) * glassTransform.rotation;
            foreach (GameObject movementColliderObject in movementColliderObjects)
            {
                movementColliderObject.transform.localPosition = glassPosition;
                movementColliderObject.transform.localRotation = glassRotation;
                movementColliderObject.transform.localScale = Vector3.one * glassModelLength;
            }
        }

        /// <summary>
        /// Finds the named mesh, or the most detailed mesh, on the source prefab
        /// </summary>
        private Mesh FindGlassMesh()
        {
            Mesh glassMesh = null;
            foreach (Renderer sourceRenderer in GetSourceRenderers())
            {
                Mesh sourceMesh = GetRendererMesh(sourceRenderer);
                if (!sourceMesh)
                {
                    continue;
                }

                if (!string.IsNullOrEmpty(glassSourceRendererName))
                {
                    if (sourceRenderer.name == glassSourceRendererName)
                    {
                        return sourceMesh;
                    }

                    continue;
                }

                if (!glassMesh || sourceMesh.vertexCount > glassMesh.vertexCount)
                {
                    glassMesh = sourceMesh;
                }
            }

            return glassMesh;
        }

        /// <summary>
        /// Returns the renderers that can provide the glass mesh
        /// </summary>
        private Renderer[] GetSourceRenderers()
        {
            // The first LOD holds the most detailed version of the model
            LODGroup lodGroup = glassSourcePrefab.GetComponentInChildren<LODGroup>(true);
            if (lodGroup && lodGroup.lodCount > 0 && string.IsNullOrEmpty(glassSourceRendererName))
            {
                return lodGroup.GetLODs()[0].renderers;
            }

            return glassSourcePrefab.GetComponentsInChildren<Renderer>(true);
        }

        /// <summary>
        /// Returns the mesh drawn by a skinned or static renderer
        /// </summary>
        private static Mesh GetRendererMesh(Renderer sourceRenderer)
        {
            if (sourceRenderer is SkinnedMeshRenderer skinnedMeshRenderer)
            {
                return skinnedMeshRenderer.sharedMesh;
            }

            if (sourceRenderer is MeshRenderer &&
                sourceRenderer.TryGetComponent(out MeshFilter sourceMeshFilter))
            {
                return sourceMeshFilter.sharedMesh;
            }

            return null;
        }
    }
}
