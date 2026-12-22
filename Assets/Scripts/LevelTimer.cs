using UnityEngine;
using TMPro;

public class LevelTimer : MonoBehaviour
{

    [SerializeField] private float levelTime = 60f; // Toplam süre
    [SerializeField] private TextMeshProUGUI timerText; // Süreyi göstermek için UI Text
    private float leftTime; // Kalan süre bilgisi
    private bool timeIsUp; // Sadece süre dolduğunda bir kez çalışması için bool değişkeni

    void Start()
    {
        leftTime = levelTime;
        timeIsUp = false;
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
            Debug.Log("Süre doldu!");
            timerText.text = "Süre doldu!";
            // Süre dolduğunda yapılacak işlemler
        }
    }
}
