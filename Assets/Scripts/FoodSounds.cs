using UnityEngine;

/// <summary>
/// Звуки страви: "поп" при захопленні (з події Select Entered XR Grab Interactable)
/// і глухий удар, коли кинута страва падає на стіл чи підлогу.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class FoodSounds : MonoBehaviour
{
    [SerializeField] AudioClip grabClip;
    [SerializeField] AudioClip dropClip;
    [SerializeField] float minImpactSpeed = 1f;   // слабкі дотики не озвучуємо

    AudioSource source;

    void Awake()
    {
        source = GetComponent<AudioSource>();
    }

    public void PlayGrab()
    {
        source.PlayOneShot(grabClip);
    }

    void OnCollisionEnter(Collision collision)
    {
        float speed = collision.relativeVelocity.magnitude;
        if (speed > minImpactSpeed)
            source.PlayOneShot(dropClip, Mathf.Clamp01(speed / 5f));   // сильніший удар - гучніше
    }
}
