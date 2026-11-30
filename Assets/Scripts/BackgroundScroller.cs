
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
        public float segmentLength = 32f;

        [Header("Recycling")]
        public float recycleDistanceBehindDragon = 15f;
        public float gapBetweenChunks = 0f;
    }

    [Header("References")]
    [SerializeField] private Transform dragon;

    [Header("Background Layers")]
    [SerializeField]
    private List<BackgroundLayer> layers =
        new List<BackgroundLayer>();

    // =========================================
    // DRAGON ASSIGNMENT
    // =========================================

    public void SetDragon(Transform dragonTransform)
    {
        if (dragonTransform == null)
        {
            Debug.LogError(
                "BackgroundScroller: Cannot assign null dragon!",
                this
            );
            return;
        }

        dragon = dragonTransform;

        Debug.Log("BackgroundScroller: Dragon assigned.");
    }

    public void ClearDragon()
    {
        dragon = null;
    }

    // =========================================
    // UPDATE
    // =========================================

    private void Update()
    {
        if (dragon == null)
            return;

        foreach (BackgroundLayer layer in layers)
        {
            ScrollLayer(layer);
        }
    }

    // =========================================
    // SCROLL LAYER
    // =========================================

    private void ScrollLayer(BackgroundLayer layer)
    {
        if (layer.segments == null ||
            layer.segments.Length < 2 ||
            layer.segmentLength <= 0f)
            return;

        float movement =
            layer.moveSpeed * Time.deltaTime;

        // Move all chunks towards negative Z.
        foreach (Transform segment in layer.segments)
        {
            if (segment == null)
                continue;

            segment.position += Vector3.back * movement;
        }

        float recycleThreshold =
            dragon.position.z -
            layer.recycleDistanceBehindDragon;

        // Recycle chunks that passed behind the dragon.
        foreach (Transform segment in layer.segments)
        {
            if (segment == null)
                continue;

            float chunkBackZ =
                segment.position.z - layer.segmentLength * 0.5f;

            if (chunkBackZ > recycleThreshold)
                continue;

            // Find the furthest chunk in front.
            float furthestFrontZ = float.MinValue;

            foreach (Transform other in layer.segments)
            {
                if (other == null || other == segment)
                    continue;

                float otherFrontZ =
                    other.position.z + layer.segmentLength * 0.5f;

                furthestFrontZ = Mathf.Max(
                    furthestFrontZ,
                    otherFrontZ
                );
            }

            // Move the recycled chunk to the front.
            Vector3 newPosition = segment.position;

            newPosition.z =
                furthestFrontZ +
                layer.segmentLength * 0.5f +
                layer.gapBetweenChunks;

            segment.position = newPosition;
        }
    }
}
