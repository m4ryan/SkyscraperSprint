using UnityEngine;

public class BackgroundScroller : MonoBehaviour
{
    [System.Serializable]
    public class ParallaxLayer
    {
        public Transform layerTransform;
        [Tooltip("0 = static, 1 = moves with camera, <1 = slower (far away), >1 = faster (close)")]
        public float parallaxFactor = 0.5f;
    }

    [Header("Setup")]
    public ParallaxLayer[] layers;

    private Transform cam;             // Reference to the camera
    private Vector3 lastCamPos;        // Camera position last frame

    void Start()
    {
        // Find camera safely
        if (Camera.main != null)
        {
            cam = Camera.main.transform;
            lastCamPos = cam.position;
        }
        else
        {
            Debug.LogError("BackgroundScroller: No Camera tagged as 'MainCamera' found!");
        }
    }

    void LateUpdate()
    {
        if (cam == null) return; // don’t do anything if no camera

        // How far the camera moved since last frame
        Vector3 delta = cam.position - lastCamPos;

        // Move each layer
        foreach (var layer in layers)
        {
            if (layer.layerTransform != null)
            {
                // Move opposite to camera movement * factor
                layer.layerTransform.position += new Vector3(
                    delta.x * layer.parallaxFactor,
                    delta.y * layer.parallaxFactor,
                    0f
                );
            }
        }

        // Save position for next frame
        lastCamPos = cam.position;
    }
}
