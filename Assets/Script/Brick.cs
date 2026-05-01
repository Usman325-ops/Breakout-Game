using UnityEngine;

public class Brick : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (GameManager.Instance != null)
            GameManager.Instance.BrickDestroyed();
        Destroy(gameObject);
    }
}