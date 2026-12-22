using System.Collections;
using UnityEngine;

public class RisingWater : MonoBehaviour
{
    [SerializeField] float riseSpeed = 0.8f;   // Saniyede yükselme hızı
    [SerializeField] float startDelay = 1.5f;  // Bölüm açılınca bekleme süresi
    [SerializeField] float maxY = 25f;         // Suyun duracağı en üst Y değeri

    void Start()
    {
        StartCoroutine(RiseWater());
    }

    IEnumerator RiseWater()
    {
        yield return new WaitForSeconds(startDelay);

        while (transform.position.y < maxY)
        {
            transform.position += Vector3.up * riseSpeed * Time.deltaTime;
            yield return null;
        }
    }
}