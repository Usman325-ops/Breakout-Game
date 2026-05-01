using UnityEngine;

public class StarBackground : MonoBehaviour
{
    public int starCount = 150;  // zyada stars
    public float minSize = 0.03f;
    public float maxSize = 0.12f; // bade stars
    public float minSpeed = 0.05f;
    public float maxSpeed = 0.3f;

    private GameObject[] stars;
    private float[] speeds;

    void Start()
    {
        stars = new GameObject[starCount];
        speeds = new float[starCount];

        for (int i = 0; i < starCount; i++)
        {
            GameObject star = new GameObject("Star" + i);
            star.transform.parent = transform;

            SpriteRenderer sr = star.AddComponent<SpriteRenderer>();
            sr.sprite = CreateCircleSprite();
            sr.sortingOrder = 10; // 👈 Sab ke upar

            float size = Random.Range(minSize, maxSize);
            star.transform.localScale = new Vector3(size, size, 1f);

            float x = Random.Range(-9f, 9f);
            float y = Random.Range(-6f, 6f);
            star.transform.position = new Vector3(x, y, -1f);

            // Bright white aur blue stars
            float brightness = Random.Range(0.8f, 1f); // 👈 Zyada bright
            int colorType = Random.Range(0, 3);
            if (colorType == 0)
                sr.color = new Color(1f, 1f, 1f, brightness); // White
            else if (colorType == 1)
                sr.color = new Color(0.7f, 0.8f, 1f, brightness); // Light blue
            else
                sr.color = new Color(1f, 1f, 0.7f, brightness); // Light yellow

            speeds[i] = Random.Range(minSpeed, maxSpeed);
            stars[i] = star;
        }
    }

    void Update()
    {
        for (int i = 0; i < starCount; i++)
        {
            if (stars[i] == null) continue;

            // Twinkle effect
            SpriteRenderer sr = stars[i].GetComponent<SpriteRenderer>();
            float twinkle = 0.6f + Mathf.Abs(
                Mathf.Sin(Time.time * speeds[i] * 3f + i)) * 0.4f;
            Color c = sr.color;
            sr.color = new Color(c.r, c.g, c.b, twinkle); // 👈 Chamakna

            // Neeche girna
            stars[i].transform.position +=
                Vector3.down * speeds[i] * Time.deltaTime;

            if (stars[i].transform.position.y < -6f)
            {
                stars[i].transform.position = new Vector3(
                    Random.Range(-9f, 9f), 6f, -1f);
            }
        }
    }

    Sprite CreateCircleSprite()
    {
        Texture2D tex = new Texture2D(32, 32);
        Color[] colors = new Color[32 * 32];
        Vector2 center = new Vector2(16, 16);

        for (int y = 0; y < 32; y++)
        {
            for (int x = 0; x < 32; x++)
            {
                float dist = Vector2.Distance(
                    new Vector2(x, y), center);
                if (dist < 8f)
                    colors[y * 32 + x] = Color.white;
                else if (dist < 14f)
                    colors[y * 32 + x] = new Color(
                        1f, 1f, 1f, 1f - (dist - 8f) / 6f);
                else
                    colors[y * 32 + x] = Color.clear;
            }
        }

        tex.SetPixels(colors);
        tex.Apply();

        return Sprite.Create(tex,
            new Rect(0, 0, 32, 32),
            new Vector2(0.5f, 0.5f));
    }
}