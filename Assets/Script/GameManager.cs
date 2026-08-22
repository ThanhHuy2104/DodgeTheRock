using UnityEngine;

public class GameManager : MonoBehaviour
{
    // Thời gian người chơi phải sống sót
    public float gameTime = 10f;

    void Update()
    {
        // Mỗi frame giảm thời gian
        gameTime -= Time.deltaTime;

        // Nếu thời gian <= 0
        if (gameTime <= 0)
        {
            Debug.Log("YOU WIN!");
        }
    }
}