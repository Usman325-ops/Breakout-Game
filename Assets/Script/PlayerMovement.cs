using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5;
    public float maxX = 7.5f;

    float movementHorizontal;

    void Update()
    {
        movementHorizontal = 0f;

        // ========== PC Controls ==========
        movementHorizontal = Input.GetAxis("Horizontal");

        // ========== Mobile Touch Controls ==========
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            float screenCenter = Screen.width / 2f;

            // Left side touch = left move
            // Right side touch = right move
            if (touch.position.x < screenCenter)
                movementHorizontal = -1f;
            else
                movementHorizontal = 1f;
        }

        // ========== Movement ==========
        if ((movementHorizontal > 0 && transform.position.x < maxX) ||
            (movementHorizontal < 0 && transform.position.x > -maxX))
        {
            transform.position += Vector3.right *
                movementHorizontal * speed * Time.deltaTime;
        }
    }
}