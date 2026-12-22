using UnityEngine;
using TMPro;

public class LevelTimer : MonoBehaviour
{

    [SerializeField] private float levelTime = 60f; // Toplam süre
    [SerializeField] private TextMeshProUGUI timerText; // Süreyi göstermek için UI Text
    private float leftTime; // Kalan süre bilgisi
    private bool timeIsUp; // Sadece süre dolduğunda bir kez çalışması için bool değişkeni
    private PlayerMovement player; // PlayerMovement scriptine erişim için referans
    void Start()
    {
        leftTime = levelTime;
        timeIsUp = false;
        player = FindAnyObjectByType<PlayerMovement>(); // PlayerMovement scriptine erişim
    }

    // Update is called once per frame
    void Update()
    {
        if (timeIsUp) return;

        leftTime -= Time.deltaTime;
        timerText.text = Mathf.CeilToInt(leftTime).ToString() + "s";

        if (leftTime <= 0)
        {
            leftTime = 0;
            timeIsUp = true;
            player.KillPlayer(); // Oyuncuyu öldürmek için KillPlayer metodunu çağır
            timerText.text = "Süre doldu!";
            // Süre dolduğunda yapılacak işlemler
        }
    }
}
