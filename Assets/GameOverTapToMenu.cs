using UnityEngine;
using UnityEngine.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class GameOverTapToMenu : MonoBehaviour
{
    [Tooltip("Exact name of the menu scene")]
    public string menuSceneName = "MainMenu";

    [Tooltip("Seconds before a tap is accepted, so the score isn't skipped by accident")]
    public float inputDelay = 1f;

    float shownAt;

    void OnEnable()
    {
        shownAt = Time.unscaledTime;
    }

    void Update()
    {
        if (Time.unscaledTime - shownAt < inputDelay) return;

        if (AnyTap())
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(menuSceneName);
        }
    }

    bool AnyTap()
    {
#if ENABLE_INPUT_SYSTEM
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) return true;
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame) return true;
        if (Keyboard.current != null && Keyboard.current.anyKey.wasPressedThisFrame) return true;
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
        if (Input.GetMouseButtonDown(0)) return true;
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == UnityEngine.TouchPhase.Began) return true;
#endif
        return false;
    }
}