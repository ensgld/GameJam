using UnityEngine;
using UnityEngine.InputSystem; // InputValue sınıfını kullanabilmek için Input System namespace'ini ekliyoruz.
public class PauseControl : MonoBehaviour
{
    private bool isPaused = false; // Oyunun başında duraklatılmamış durumda
    void Start()
    {
        Time.timeScale = 1;
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.pKey.wasPressedThisFrame)
        {
            isPaused = !isPaused;
            Time.timeScale = isPaused ? 0 : 1;
        }
    }
}
