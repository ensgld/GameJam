using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelExit : MonoBehaviour
{
    [SerializeField] float levelLoadDelay = 1f;

    bool isLeaving;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (isLeaving) return;

        PlayerMovement player = other.GetComponent<PlayerMovement>();
        if (player == null || !player.IsAlive()) return; // Dead players cannot trigger the exit door

        isLeaving = true;
        StartCoroutine(LoadNextLevel(player));
    }

    IEnumerator LoadNextLevel(PlayerMovement player)
    {
        yield return new WaitForSecondsRealtime(levelLoadDelay);

        if (player == null || !player.IsAlive()) yield break; // Cancel transition if player died during the delay

        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        int nextSceneIndex = currentSceneIndex + 1;

        if (nextSceneIndex == SceneManager.sceneCountInBuildSettings)
        {
            nextSceneIndex = 0; // Son bölümden sonra Level1'e (0) dön
        }

        SceneManager.LoadScene(nextSceneIndex);
    }
}