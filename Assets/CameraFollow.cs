using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    public Transform player;              // assign your player here

    [Header("Settings")]
    public float followSpeed = 5f;        // how fast camera moves
    public float yOffset = 2f;            // keep player a little below center

    private float minY;                   // lowest camera position

    void Start()
    {
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }

        minY = transform.position.y;
    }

    void LateUpdate()
    {
        if (player == null) return;

        // target position (only vertical follow)
        Vector3 targetPos = transform.position;
        targetPos.y = player.position.y + yOffset;

        // prevent camera from going below start
        targetPos.y = Mathf.Max(minY, targetPos.y);

        // smooth follow
        transform.position = Vector3.Lerp(transform.position, targetPos, followSpeed * Time.deltaTime);
    }
}
