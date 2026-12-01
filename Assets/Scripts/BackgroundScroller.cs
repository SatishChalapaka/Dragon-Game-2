
using System;
using System.Collections.Generic;
using UnityEngine;

public class BackgroundScroller : MonoBehaviour
{
    [Serializable]
    private class BackgroundLayer
    {
        [Header("Chunks")]
        public Transform[] segments;

        [Header("Movement")]
        public float moveSpeed = 8f;

        [Header("Chunk Settings")]
        public float chunkSpacing = 48f;

        [Header("Recycling")]
        public float recycleZPosition = -48f;
    }

    [Header("Background Layers")]
    [SerializeField]
    private List<BackgroundLayer> layers =
        new List<BackgroundLayer>();

    // Compatibility with DragonPlayerSpawner.
    // Background movement does not depend on dragon position.

    public void SetDragon(Transform dragonTransform)
    {
        // Intentionally unused.
    }

    public void ClearDragon()
    {
        // Intentionally unused.
    }

    private void Update()
    {
        float deltaTime = Time.deltaTime;

        foreach (BackgroundLayer layer in layers)
        {
            ScrollLayer(layer, deltaTime);
        }
    }

    private void ScrollLayer(
        BackgroundLayer layer,
        float deltaTime)
    {
        if (layer.segments == null ||
            layer.segments.Length < 2 ||
            layer.chunkSpacing <= 0f)
            return;

        // Move every chunk backwards.
        foreach (Transform segment in layer.segments)
        {
            if (segment == null)
                continue;

            segment.position +=
                Vector3.back * layer.moveSpeed * deltaTime;
        }

        // Find the furthest chunk's pivot position.
        float furthestZ = float.MinValue;

        foreach (Transform segment in layer.segments)
        {
            if (segment != null)
            {
                furthestZ = Mathf.Max(
                    furthestZ,
                    segment.position.z
                );
            }
        }

        // Recycle chunks that pass the fixed Z threshold.
        foreach (Transform segment in layer.segments)
        {
            if (segment == null)
                continue;

            if (segment.position.z > layer.recycleZPosition)
                continue;

            // Move the chunk after the furthest chunk.
            furthestZ += layer.chunkSpacing;

            Vector3 position = segment.position;
            position.z = furthestZ;

            segment.position = position;
        }
    }
}
