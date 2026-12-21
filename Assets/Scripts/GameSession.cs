using System.Collections;          // IEnumerator için gerekli
using UnityEngine;
using UnityEngine.SceneManagement; // SceneManager için gerekli

public class GameSession : MonoBehaviour
{
    [SerializeField] int playerLives = 3;   // Oyun başlangıcındaki can sayısı
    [SerializeField] float deathDelay = 1f; // Yeniden yükleme öncesi düşme/bekleme süresi

    void Awake()
    {
        int numGameSessions = FindObjectsByType<GameSession>(FindObjectsSortMode.None).Length;

        if (numGameSessions > 1)
        {
            Destroy(gameObject);
        }
        else
        {
            DontDestroyOnLoad(gameObject);
        }
    }

    public void ProcessPlayerDeath()
    {
        StartCoroutine(RestartAfterDelay());
    }

    IEnumerator RestartAfterDelay()
    {
        // Ölüm animasyonu ve fırlama hareketi için kısa bir süre bekle
        yield return new WaitForSecondsRealtime(deathDelay);

        if (playerLives > 1)
        {
            TakeLife();         // Hâlâ can var: 1 can eksilt ve aynı bölümü yeniden başlat
        }
        else
        {
            ResetGameSession(); // Son candı: Level1'den 3 yeni canla başla
        }
    }

    void TakeLife()
    {
        playerLives--;
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentSceneIndex);
    }

    void ResetGameSession()
    {
        SceneManager.LoadScene(0);
        Destroy(gameObject);
    }
}