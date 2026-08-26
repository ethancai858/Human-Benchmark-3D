using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

public class StackedBlockVisual : MonoBehaviour
{
    private const float OutlineScale = 1.003f;

    private readonly List<GameObject> visualBlocks = new List<GameObject>();
    private Renderer sourceRenderer;
    private Mesh blockMesh;
    private Material blockMaterial;
    private Material outlineMaterial;
    private float displayedHeight = -1f;

    private static Mesh outlineMesh;

    public void Initialize(Renderer renderer, float height)
    {
        sourceRenderer = renderer;
        blockMesh = GetComponent<MeshFilter>().sharedMesh;
        blockMaterial = renderer.material;
        outlineMaterial = new Material(blockMaterial)
        {
            color = blockMaterial.color.grayscale < 0.5f ? Color.white : Color.black
        };

        sourceRenderer.enabled = false;
        SetHeight(height);
    }

    public void SetHeight(float height)
    {
        if (sourceRenderer == null || Mathf.Approximately(displayedHeight, height))
        {
            return;
        }

        displayedHeight = height;
        ClearVisuals();

        int blockCount = height < 0.5f ? 1 : Mathf.RoundToInt(height);
        float localBlockHeight = height < 0.5f ? 1f : 1f / blockCount;

        for (int i = 0; i < blockCount; i++)
        {
            GameObject visualBlock = new GameObject($"Block {i + 1}");
            visualBlock.transform.SetParent(transform, false);
            visualBlock.transform.localPosition = new Vector3(
                0f,
                height < 0.5f ? 0f : ((i + 0.5f) / blockCount) - 0.5f,
                0f);
            visualBlock.transform.localScale = new Vector3(1f, localBlockHeight, 1f);

            MeshFilter meshFilter = visualBlock.AddComponent<MeshFilter>();
            meshFilter.sharedMesh = blockMesh;

            MeshRenderer meshRenderer = visualBlock.AddComponent<MeshRenderer>();
            meshRenderer.sharedMaterial = blockMaterial;
            meshRenderer.shadowCastingMode = sourceRenderer.shadowCastingMode;
            meshRenderer.receiveShadows = sourceRenderer.receiveShadows;

            AddOutline(visualBlock.transform);
            visualBlocks.Add(visualBlock);
        }
    }

    private void AddOutline(Transform visualBlock)
    {
        GameObject outline = new GameObject("Outline");
        outline.transform.SetParent(visualBlock, false);
        outline.transform.localScale = Vector3.one * OutlineScale;

        MeshFilter meshFilter = outline.AddComponent<MeshFilter>();
        meshFilter.sharedMesh = GetOutlineMesh();

        MeshRenderer meshRenderer = outline.AddComponent<MeshRenderer>();
        meshRenderer.sharedMaterial = outlineMaterial;
        meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
        meshRenderer.receiveShadows = false;
    }

    private void ClearVisuals()
    {
        foreach (GameObject visualBlock in visualBlocks)
        {
            visualBlock.SetActive(false);
            Destroy(visualBlock);
        }

        visualBlocks.Clear();
    }

    private static Mesh GetOutlineMesh()
    {
        if (outlineMesh != null)
        {
            return outlineMesh;
        }

        outlineMesh = new Mesh { name = "Block Outline" };
        outlineMesh.vertices = new[]
        {
            new Vector3(-0.5f, -0.5f, -0.5f),
            new Vector3( 0.5f, -0.5f, -0.5f),
            new Vector3( 0.5f, -0.5f,  0.5f),
            new Vector3(-0.5f, -0.5f,  0.5f),
            new Vector3(-0.5f,  0.5f, -0.5f),
            new Vector3( 0.5f,  0.5f, -0.5f),
            new Vector3( 0.5f,  0.5f,  0.5f),
            new Vector3(-0.5f,  0.5f,  0.5f)
        };
        outlineMesh.SetIndices(new[]
        {
            0, 1, 1, 2, 2, 3, 3, 0,
            4, 5, 5, 6, 6, 7, 7, 4,
            0, 4, 1, 5, 2, 6, 3, 7
        }, MeshTopology.Lines, 0);
        outlineMesh.RecalculateBounds();
        return outlineMesh;
    }

    private void OnDestroy()
    {
        if (outlineMaterial != null)
        {
            Destroy(outlineMaterial);
        }
    }
}
