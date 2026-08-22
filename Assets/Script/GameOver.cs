using UnityEngine;

public class GameOver : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Kiểm tra vật va chạm có phải Player không
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("GAME OVER!");
        }
    }
}