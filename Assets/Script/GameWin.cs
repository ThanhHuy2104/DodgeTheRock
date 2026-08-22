using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro; // nếu dùng TextMeshPro

public class GameWin : MonoBehaviour
{
    public TextMeshProUGUI winText;   // kéo object WinText vào đây
    public float winTime = 15f;       // sống sót bao nhiêu giây thì thắng
    public float restartDelay = 3f;   // sau khi hiện WIN, đợi bao lâu rồi restart

    private float timer = 0f;
    private bool hasWon = false;

    void Update()
    {
        if (hasWon) return;

        timer += Time.deltaTime;

        if (timer >= winTime)
        {
            Win();
        }
    }

    void Win()
    {
        hasWon = true;
        winText.gameObject.SetActive(true); // hiện chữ WIN
        Invoke(nameof(RestartGame), restartDelay); // đợi rồi restart
    }

    void RestartGame()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
    }
}