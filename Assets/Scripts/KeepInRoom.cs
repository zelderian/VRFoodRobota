using UnityEngine;

/// <summary>
/// ЛР7: страва, яку можна брати.
///  - тіло гравця (Character Controller) не штовхає її під час ходьби;
///  - якщо страва вилетіла за межі кафе, вона повертається на своє місце.
/// </summary>
public class KeepInRoom : MonoBehaviour
{
    public float minY = -1f;          // нижче підлоги - значить випала
    public float maxDistance = 6f;    // далі від центру кафе - вилетіла крізь стіну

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
        if (p.y < minY || new Vector2(p.x, p.z).magnitude > maxDistance)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.position = startPos;
            rb.rotation = startRot;
            transform.SetPositionAndRotation(startPos, startRot);
        }
    }
}
