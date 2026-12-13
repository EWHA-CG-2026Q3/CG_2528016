using UnityEngine;

// [기말] ⑥ 곡면 메시: 베지어 곡선을 축(Y) 둘레로 돌린 회전 곡면 (드레스 갓, 꽃병 모양)
// 수업(S23)의 bilinear patch는 네 모서리를 (u, v)로 섞어 면을 만들었지만, 여기서는
//   1) 단면 곡선: 3차 베지어 곡선 B(t) = (1-t)^3 P0 + 3(1-t)^2 t P1 + 3(1-t) t^2 P2 + t^3 P3 (제어점은 (반지름, 높이))
//   2) 그 곡선을 Y축 둘레로 각도 φ만큼 돌려 정점 = (r cosφ, y, r sinφ)
//   3) 둘레 방향으로 sin 물결(waveCount, waveAmplitude)을 더해 꽃잎 같은 가장자리
// 제어점을 움직이면 면이 바로 바뀜(Inspector 값 또는 Scene 뷰에서 확인). 제어점은 아래(P0)에서 위(P3) 순서로 둘 것.
[ExecuteAlways, RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class Final_LatheSurface : MonoBehaviour
{
    [Header("단면 곡선의 제어점 (x=반지름, y=높이)")]
    [SerializeField] private Vector2 p0 = new Vector2(0.05f, 0f);
    [SerializeField] private Vector2 p1 = new Vector2(0.9f, 0.25f);
    [SerializeField] private Vector2 p2 = new Vector2(0.15f, 0.8f);
    [SerializeField] private Vector2 p3 = new Vector2(0.55f, 1.0f);

    [Header("분할")]
    [SerializeField, Range(4, 64)] private int profileSamples = 24;   // 곡선을 몇 칸으로
    [SerializeField, Range(6, 96)] private int slices = 36;          // 둘레를 몇 칸으로

    [Header("꽃잎 물결")]
    [SerializeField, Range(0f, 0.5f)] private float waveAmplitude = 0.08f;
    [SerializeField, Range(1, 12)] private int waveCount = 6;

    [SerializeField] private Material material;   // 안쪽도 보이게 Render Face를 Both로

    private Mesh mesh;
    private string builtKey;

    void OnEnable() { Build(); }
    void OnDisable() { Cleanup(); }
    void Update() { if (builtKey != MakeKey()) Build(); }

    string MakeKey()
    {
        return p0 + "" + p1 + p2 + p3 + "_" + profileSamples + "_" + slices + "_" + waveAmplitude + "_" + waveCount;
    }

    void Cleanup()
    {
        if (mesh != null)
        {
            if (Application.isPlaying) Destroy(mesh); else DestroyImmediate(mesh);
        }
        builtKey = null;
    }

    Vector2 Bezier(float t)
    {
        float u = 1f - t;
        return u * u * u * p0 + 3f * u * u * t * p1 + 3f * u * t * t * p2 + t * t * t * p3;
    }

    void Build()
    {
        Cleanup();
        int rows = profileSamples + 1;
        int cols = slices + 1;          // 이음매 때문에 한 줄 더 (UV가 0~1로 이어지게)

        Vector3[] vertices = new Vector3[rows * cols];
        Vector2[] uv = new Vector2[vertices.Length];

        for (int i = 0; i < rows; i++)
        {
            float t = (float)i / profileSamples;
            Vector2 c = Bezier(t);                       // c.x = 반지름, c.y = 높이
            for (int j = 0; j < cols; j++)
            {
                float phi = 2f * Mathf.PI * j / slices;
                float r = c.x * (1f + waveAmplitude * Mathf.Sin(waveCount * phi));
                int index = i * cols + j;
                vertices[index] = new Vector3(r * Mathf.Cos(phi), c.y, r * Mathf.Sin(phi));
                uv[index] = new Vector2((float)j / slices, t);
            }
        }

        int[] triangles = new int[profileSamples * slices * 6];
        int n = 0;
        for (int i = 0; i < profileSamples; i++)
        {
            for (int j = 0; j < slices; j++)
            {
                int a = i * cols + j, b = a + 1, c2 = a + cols, d = c2 + 1;
                triangles[n++] = a; triangles[n++] = d; triangles[n++] = c2;
                triangles[n++] = a; triangles[n++] = b; triangles[n++] = d;
            }
        }

        mesh = new Mesh { name = "LatheSurface", hideFlags = HideFlags.HideAndDontSave };
        mesh.vertices = vertices;
        mesh.uv = uv;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();

        // 이음매(첫 열과 마지막 열)의 법선을 맞춰 선이 안 보이게
        Vector3[] normals = mesh.normals;
        for (int i = 0; i < rows; i++)
        {
            int first = i * cols, last = i * cols + slices;
            Vector3 avg = (normals[first] + normals[last]).normalized;
            normals[first] = avg;
            normals[last] = avg;
        }
        mesh.normals = normals;
        mesh.RecalculateTangents();
        mesh.RecalculateBounds();

        GetComponent<MeshFilter>().sharedMesh = mesh;
        if (material != null) GetComponent<MeshRenderer>().sharedMaterial = material;
        builtKey = MakeKey();
    }
}
