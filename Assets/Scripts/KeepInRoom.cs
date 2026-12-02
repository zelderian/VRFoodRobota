using UnityEngine;

/// <summary>
/// Страва, яку можна брати.
///  - тіло гравця (Character Controller) не штовхає її під час ходьби;
///  - якщо страва вилетіла за межі кафе (зали чи кухні), вона повертається на своє місце.
/// </summary>
public class KeepInRoom : MonoBehaviour
{
    [SerializeField] float minY = -1f;                                // нижче підлоги - значить випала
    [SerializeField] Vector2 minXZ = new Vector2(-4.5f, -4f);        // межі зали й кухні
    [SerializeField] Vector2 maxXZ = new Vector2(10.6f, 4f);

    Vector3 startPos;
    Quaternion startRot;
    Rigidbody rb;

    void Start()
    {
        startPos = transform.position;
        startRot = transform.rotation;
        rb = GetComponent<Rigidbody>();

        var player = FindAnyObjectByType<CharacterController>();
        if (player != null)
            foreach (var c in GetComponentsInChildren<Collider>())
                Physics.IgnoreCollision(player, c);
    }

    void Update()
    {
        Vector3 p = transform.position;
        bool outside = p.x < minXZ.x || p.x > maxXZ.x || p.z < minXZ.y || p.z > maxXZ.y;
        if (p.y < minY || outside)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.position = startPos;
            rb.rotation = startRot;
            transform.SetPositionAndRotation(startPos, startRot);
        }
    }
}
