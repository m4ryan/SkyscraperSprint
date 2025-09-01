using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraFollow2D : MonoBehaviour
{
    [Header("Target")]
    public Transform target; 
    public Vector2 offset = Vector2.zero;
    public bool followX = true;
    public bool followY = true;

    [Header("Smoothing")]
    [Range(0.01f, 1f)] public float smoothTime = 0.15f;
    public float maxSpeed = Mathf.Infinity;

    [Header("Dead Zone (world units)")]
    public float deadZoneX = 0f;
    public float deadZoneY = 0f;

    [Header("Look-Ahead")]
    public float lookAheadDistance = 0.5f;
    public float lookAheadReturnSpeed = 4f;
    public float lookAheadMoveThreshold = 0.1f;

    [Header("Bounds (world)")]
    public bool useBounds = false;
    public Vector2 minBounds; 
    public Vector2 maxBounds; 
    public BoxCollider2D boundsCollider;

    [Header("Pixel Perfect")]
    public bool pixelSnap = false;
    public float pixelsPerUnit = 32f;

    // internals
    Camera _cam;
    Rigidbody2D _targetRb;
    Vector3 _velocity;
    float _lookAheadX;
    float _lastTargetX;

    void Awake()
    {
        _cam = GetComponent<Camera>();
        CacheTargetRb();
        if (boundsCollider) PullBoundsFromCollider();
        if (target) _lastTargetX = target.position.x;
    }

    void OnValidate()
    {
        if (pixelsPerUnit <= 0f) pixelsPerUnit = 32f;
        if (boundsCollider) PullBoundsFromCollider();
    }

    void CacheTargetRb()
    {
        _targetRb = target ? target.GetComponent<Rigidbody2D>() : null;
    }

    void PullBoundsFromCollider()
    {
        var b = boundsCollider.bounds;
        minBounds = b.min;
        maxBounds = b.max;
        useBounds = true;
    }

    void LateUpdate()
    {
        if (!target) return;
        if (_targetRb == null) CacheTargetRb();

        Vector3 camPos = transform.position;

        // Base desired position (center on target + offset)
        Vector3 desired = new Vector3(
            followX ? target.position.x : camPos.x,
            followY ? target.position.y : camPos.y,
            camPos.z
        );
        desired += (Vector3)offset;

        // Dead zone 
        if (deadZoneX > 0f)
        {
            float dx = desired.x - camPos.x;
            if (Mathf.Abs(dx) <= deadZoneX) desired.x = camPos.x;
            else desired.x -= Mathf.Sign(dx) * deadZoneX;
        }
        if (deadZoneY > 0f)
        {
            float dy = desired.y - camPos.y;
            if (Mathf.Abs(dy) <= deadZoneY) desired.y = camPos.y;
            else desired.y -= Mathf.Sign(dy) * deadZoneY;
        }

        // Look-ahead
        float velX = _targetRb ? _targetRb.velocity.x
                               : (target.position.x - _lastTargetX) / Mathf.Max(Time.deltaTime, 0.0001f);
        bool moving = Mathf.Abs(velX) > lookAheadMoveThreshold;
        if (moving)
            _lookAheadX = Mathf.Lerp(_lookAheadX, Mathf.Sign(velX) * lookAheadDistance, Time.deltaTime * 5f);
        else
            _lookAheadX = Mathf.MoveTowards(_lookAheadX, 0f, lookAheadReturnSpeed * Time.deltaTime);
        _lastTargetX = target.position.x;

        desired.x += _lookAheadX;

        // Clamp to world bounds
        if (useBounds)
        {
            float vert = _cam.orthographicSize;
            float horz = vert * _cam.aspect;

            float minX = minBounds.x + horz;
            float maxX = maxBounds.x - horz;
            float minY = minBounds.y + vert;
            float maxY = maxBounds.y - vert;

            if (followX) desired.x = Mathf.Clamp(desired.x, minX, maxX);
            if (followY) desired.y = Mathf.Clamp(desired.y, minY, maxY);
        }

        // Smoothly move camera
        var smoothed = Vector3.SmoothDamp(camPos, desired, ref _velocity, smoothTime, maxSpeed, Time.deltaTime);

        // Pixel snap
        if (pixelSnap)
        {
            float unit = 1f / pixelsPerUnit;
            smoothed.x = Mathf.Round(smoothed.x / unit) * unit;
            smoothed.y = Mathf.Round(smoothed.y / unit) * unit;
        }

        transform.position = smoothed;
    }

#if UNITY_EDITOR
    void OnDrawGizmosSelected()
    {
        // Dead zone (yellow)
        Gizmos.color = Color.yellow;
        var c = transform.position;
        Gizmos.DrawWireCube(new Vector3(c.x, c.y, 0f),
                            new Vector3(deadZoneX * 2f, deadZoneY * 2f, 0.001f));

        // Bounds (cyan)
        if (useBounds)
        {
            Gizmos.color = Color.cyan;
            Vector3 p1 = new Vector3(minBounds.x, minBounds.y, 0);
            Vector3 p2 = new Vector3(maxBounds.x, minBounds.y, 0);
            Vector3 p3 = new Vector3(maxBounds.x, maxBounds.y, 0);
            Vector3 p4 = new Vector3(minBounds.x, maxBounds.y, 0);
            Gizmos.DrawLine(p1, p2); Gizmos.DrawLine(p2, p3);
            Gizmos.DrawLine(p3, p4); Gizmos.DrawLine(p4, p1);
        }
    }
#endif
}
