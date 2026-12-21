using System.Collections;          // IEnumerator için gerekli
using UnityEngine;
using UnityEngine.SceneManagement; // SceneManager için gerekli

public class LevelExit : MonoBehaviour
{
    [SerializeField] float levelLoadDelay = 1f; // Gerçek zamanlı bekleme süresi (saniye)

    bool isLeaving; // Oyuncu kapıdan çıkıyorsa true olur, kapının iki kez tetiklenmesini önler

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return; // Sadece oyuncu kapıyı açabilir
        if (isLeaving) return;                   // İkinci collider veya tekrar girişi yoksay

        isLeaving = true;
        StartCoroutine(LoadNextLevel());         // Coroutine'i başlat ve bu kareyi bitir
    }

    IEnumerator LoadNextLevel()
    {
        // levelLoadDelay kadar bekle; bu sırada oyun normal çalışmaya devam eder
        yield return new WaitForSecondsRealtime(levelLoadDelay);

        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentSceneIndex + 1);
    }
}