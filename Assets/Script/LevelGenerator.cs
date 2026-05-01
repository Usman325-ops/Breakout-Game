using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    public Vector2Int size;
    public Vector2 offset;
    public GameObject brickPrefab;

    public Color[] rowColors = new Color[]
    {
        new Color(1f, 0.28f, 0.36f),
        new Color(1f, 0.42f, 0.21f),
        new Color(1f, 0.83f, 0.16f),
        new Color(0.18f, 0.84f, 0.45f),
        new Color(0.12f, 0.56f, 1f)
    };

    void Start()
    {
        int brickCount = 0;

        for (int i = 0; i < size.x; i++)
        {
            for (int j = 0; j < size.y; j++)
            {
                GameObject newBrick = Instantiate(brickPrefab, transform);
                newBrick.transform.position = transform.position +
                    new Vector3((float)((size.x - 1) * 0.5f - i) * offset.x,
                                j * offset.y, 0);

                SpriteRenderer sr = newBrick.GetComponent<SpriteRenderer>();
                if (sr != null && j < rowColors.Length)
                {
                    sr.color = rowColors[j];
                }

                brickCount++;
            }
        }

        // Sab bricks banne ke baad GameManager ko batao
        GameManager.Instance.SetTotalBricks(brickCount);
    }
}