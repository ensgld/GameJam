using UnityEngine;

// CoinPickup: a coin that the player collects by touching it. It plays a sound and
// disappears. Needs a Collider 2D with Is Trigger on the same GameObject, which
// sits on the Interactables layer: it meets only the Player layer.
public class CoinPickup : MonoBehaviour
{
    [SerializeField] AudioClip coinPickupSFX; // SFX: ses efekti
    [SerializeField] float sfxVolume = 0.5f;  // 0 sessiz, 1 tam ses

    bool wasCollected; // Coin bir kez alındıysa true olur: ikinci çağrıyı engeller

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return; // Sadece oyuncu coin toplayabilir
        if (wasCollected) return;                // İkinci collider geldiyse hemen çık

        PlayerMovement player = other.GetComponent<PlayerMovement>();
        if (player == null || !player.IsAlive()) return; // Dead players cannot collect coins

        wasCollected = true;

        if (coinPickupSFX != null)
        {
            AudioSource.PlayClipAtPoint(coinPickupSFX, Camera.main.transform.position, sfxVolume);
        }

        Destroy(gameObject); // Coin gider, oyuncu kalır
    }
}