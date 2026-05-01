using UnityEngine;

public class GradientBackground : MonoBehaviour
{
    public Color topColor = new Color(0.05f, 0.05f, 0.2f);
    public Color bottomColor = new Color(0f, 0f, 0f);

    void Start()
    {
        Camera.main.clearFlags = CameraClearFlags.SolidColor;
        Camera.main.backgroundColor = bottomColor;

        // Gradient mesh banao
        MeshFilter mf = gameObject.AddComponent<MeshFilter>();
        MeshRenderer mr = gameObject.AddComponent<MeshRenderer>();

        Mesh mesh = new Mesh();
        mesh.vertices = new Vector3[]
        {
            new Vector3(-10, -6, 0),
            new Vector3(10, -6, 0),
            new Vector3(-10, 6, 0),
            new Vector3(10, 6, 0)
        };
        mesh.triangles = new int[] { 0, 2, 1, 2, 3, 1 };
        mesh.colors = new Color[]
        {
            bottomColor, bottomColor,
            topColor, topColor
        };

        mf.mesh = mesh;

        Material mat = new Material(Shader.Find("Sprites/Default"));
        mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        mr.material = mat;
    }
}