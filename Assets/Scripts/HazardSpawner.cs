using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HazardSpawner : MonoBehaviour
{
    [Header("Hazards")]
    [Tooltip("Hazard Prefabs")]
    [SerializeField] private GameObject[] hazardPrefabs;

    [Header("Hierarchy")]
    [Tooltip("All spawned hazards will be parented under this transform.")]
    [SerializeField] private Transform hazardsContainer;

    [Header("Spawn Bounds (Horizontal)")]
    [SerializeField] private Transform leftBound;
    [SerializeField] private Transform rightBound;
    [SerializeField] private float cameraTopPadding = 1.5f;

    [Header("Spawn Rate")]
    public float baseInterval = 0.8f;
    [Range(0f, 1f)]
    [SerializeField] private float intervalJitter = 0.35f;

    [Header("Rotation")]
    [SerializeField] private bool randomRotation = true;

    private float nextSpawnTime;
    private Camera cam;

    private void Awake()
    {
        cam = Camera.main;
        if (hazardPrefabs == null || hazardPrefabs.Length == 0)
        {
            Debug.LogWarning("[HazardSpawner] No hazardPrefabs assigned.");
        }

        // Auto-create a tidy container if none assigned
        if (hazardsContainer == null)
        {
            var go = GameObject.Find("[HazardsRuntime]") ?? new GameObject("[HazardsRuntime]");
            hazardsContainer = go.transform;
        }
    }

    private void OnEnable()
    {
        ScheduleNext();
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Time.time >= nextSpawnTime)
        {
            SpawnOne();
            ScheduleNext();
        }
    }

    private void ScheduleNext()
    {
        // Next delay = baseInterval * random factor around 1.0 (e.g., 1.0 ± 0.35)
        float factor = Random.Range(1f - intervalJitter, 1f + intervalJitter);
        nextSpawnTime = Time.time + Mathf.Max(0.01f, baseInterval * factor);
    }

    private void SpawnOne()
    {
        if (hazardPrefabs == null || hazardPrefabs.Length == 0) return;

        // Determine horizontal bounds and spawn height
        float xMin, xMax, y;

        if (leftBound != null && rightBound != null)
        {
            xMin = Mathf.Min(leftBound.position.x, rightBound.position.x);
            xMax = Mathf.Max(leftBound.position.x, rightBound.position.x);
            // Spawn at this spawner’s Y if you place it at the top line
            y = transform.position.y;
        }
        else
        {
            // Fallback to camera bounds
            float halfWidth = cam.orthographicSize * cam.aspect;
            xMin = cam.transform.position.x - halfWidth;
            xMax = cam.transform.position.x + halfWidth;
            y = cam.transform.position.y + cam.orthographicSize + cameraTopPadding;
        }

        float x = Random.Range(xMin, xMax);
        Quaternion rot = randomRotation
            ? Quaternion.Euler(0f, 0f, Random.Range(0f, 360f))
            : Quaternion.identity;

        var prefab = hazardPrefabs[Random.Range(0, hazardPrefabs.Length)];
        Instantiate(prefab, new Vector3(x, y, 0f), rot, hazardsContainer);
    }

    // Draw gizmos so you can see spawn bounds in the Scene view
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;

        if (leftBound != null && rightBound != null)
        {
            Vector3 a = leftBound.position;
            Vector3 b = rightBound.position;
            Gizmos.DrawLine(a, b);
            Gizmos.DrawSphere(a, 0.1f);
            Gizmos.DrawSphere(b, 0.1f);
        }
        else if (Camera.main != null)
        {
            float halfWidth = Camera.main.orthographicSize * Camera.main.aspect;
            float y = Camera.main.transform.position.y + Camera.main.orthographicSize + cameraTopPadding;
            Vector3 l = new Vector3(Camera.main.transform.position.x - halfWidth, y, 0f);
            Vector3 r = new Vector3(Camera.main.transform.position.x + halfWidth, y, 0f);
            Gizmos.DrawLine(l, r);
            Gizmos.DrawSphere(l, 0.1f);
            Gizmos.DrawSphere(r, 0.1f);
        }
    }
}
