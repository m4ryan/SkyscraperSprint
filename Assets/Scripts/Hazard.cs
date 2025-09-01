using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
public class Hazard : MonoBehaviour
{
    [Header("Sprites")]
    public Sprite[] hazardSprites;   // assign all your PNGs in the Inspector

    [Header("Lifetime")]
    public float despawnBelowY = -20f;
    public bool destroyOnDespawn = true;

    [Header("Spawn Jitter")]
    public float minTorque = -50f;
    public float maxTorque = 50f;
    public float minXImpulse = -1f;
    public float maxXImpulse = 1f;

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private BoxCollider2D bc;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        bc = GetComponent<BoxCollider2D>();

        bc.isTrigger = true;
    }

    void OnEnable()
    {
        // Pick a random sprite
        if (hazardSprites != null && hazardSprites.Length > 0) {
            sr.sprite = hazardSprites[Random.Range(0, hazardSprites.Length)];

            // Match Collider size/offset to the sprite
            if (bc != null && sr.sprite != null) {
                Bounds b = sr.sprite.bounds;
                bc.size = b.size * 0.9f;
                bc.offset = b.center;
            }
        }

        // Reset physics
        rb.velocity = Vector2.zero;
        rb.angularVelocity = 0f;

        if (!rb.freezeRotation)
            rb.AddTorque(Random.Range(minTorque, maxTorque), ForceMode2D.Force);

        rb.AddForce(new Vector2(Random.Range(minXImpulse, maxXImpulse), 0f),
                    ForceMode2D.Impulse);
    }

    void Update()
    {
        if (transform.position.y < despawnBelowY)
            Despawn();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            other.GetComponent<PlayerHitResponder>()?.TakeHit();
            gameObject.SetActive(false);
        }
    }

    private void Despawn()
    {
        if (destroyOnDespawn) Destroy(gameObject);
        else gameObject.SetActive(false);
    }
}
