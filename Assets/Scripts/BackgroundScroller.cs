
using System;
using System.Collections.Generic;
using UnityEngine;

public class BackgroundScroller : MonoBehaviour
{
    [Serializable]
    private class BackgroundLayer
    {
        public Transform[] segments;

        public float moveSpeed = 8f;
        public float segmentLength = 32f;
    }

    [Header("References")]
    [SerializeField] private Transform dragon;

    [Header("Background Layers")]
    [SerializeField] private List<BackgroundLayer> layers =
        new List<BackgroundLayer>();

    // =========================================
    // RUNTIME DRAGON ASSIGNMENT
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

        Debug.Log(
            "BackgroundScroller: Dragon assigned: " + dragon.name
        );
    }

    public void ClearDragon()
    {
        dragon = null;

        Debug.Log("BackgroundScroller: Dragon reference cleared.");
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
    // SCROLL BACKGROUND
    // =========================================

    private void ScrollLayer(BackgroundLayer layer)
    {
        if (layer.segments == null ||
            layer.segments.Length < 2 ||
            layer.segmentLength <= 0f)
            return;

        float movement =
            layer.moveSpeed * Time.deltaTime;

        // Move all segments towards negative Z.
        foreach (Transform segment in layer.segments)
        {
            if (segment == null)
                continue;

            segment.position += Vector3.back * movement;
        }

        // Find the furthest segment ahead.
        float furthestZ = float.MinValue;

        foreach (Transform segment in layer.segments)
        {
            if (segment == null)
                continue;

            furthestZ = Mathf.Max(
                furthestZ,
                segment.position.z
            );
        }

        // Recycle segments behind the dragon.
        float recycleThreshold =
            dragon.position.z - layer.segmentLength;

        foreach (Transform segment in layer.segments)
        {
            if (segment == null)
                continue;

            if (segment.position.z <= recycleThreshold)
            {
                Vector3 position = segment.position;

                furthestZ += layer.segmentLength;

                position.z = furthestZ;

                segment.position = position;
            }
        }
    }
}
