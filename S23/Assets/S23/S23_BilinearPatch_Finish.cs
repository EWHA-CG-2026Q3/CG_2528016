using UnityEngine;

// 네 모서리(corner00~11)로 둘러싸인 면을 bilinear patch로 만드는 스크립트 (S23 슬라이드의 BuildMesh)
// 모서리를 움직이면 면이 바로 따라 바뀜. 수업 레포의 같은 이름 파일이 있으면 그것만 쓰고 이 파일은 넣지 말 것.
[ExecuteAlways, RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class S23_BilinearPatch_Finish : MonoBehaviour
{
    [Header("네 모서리 (Transform)")]
    public Transform corner00;
    public Transform corner10;
    public Transform corner01;
    public Transform corner11;

    [Header("격자를 몇 칸으로 나눌지")]
    [Range(1, 20)] public int uSegments = 10;
    [Range(1, 20)] public int vSegments = 10;

    private Mesh mesh;

    void OnEnable() { BuildMesh(); }

    void OnDisable()
    {
        if (mesh != null)
        {
            if (Application.isPlaying) Destroy(mesh); else DestroyImmediate(mesh);
        }
    }

    void LateUpdate() { BuildMesh(); }   // 모서리가 움직여도 면이 따라오게 매 프레임 다시 만듦

    void BuildMesh()
    {
        if (corner00 == null || corner10 == null || corner01 == null || corner11 == null) return;

        if (mesh == null)
        {
            mesh = new Mesh { name = "BilinearPatch", hideFlags = HideFlags.HideAndDontSave };
            GetComponent<MeshFilter>().sharedMesh = mesh;
        }

        int uCount = uSegments + 1;   // 칸 수보다 점 수가 하나 더 많음
        int vCount = vSegments + 1;

        Vector3[] vertices = new Vector3[uCount * vCount];
        Vector2[] uv = new Vector2[vertices.Length];

        for (int j = 0; j < vCount; j++)
        {
            float v = (float)j / vSegments;
            for (int i = 0; i < uCount; i++)
            {
                float u = (float)i / uSegments;
                int index = j * uCount + i;

                Vector3 worldPos =
                    (1 - u) * (1 - v) * corner00.position +
                    u * (1 - v) * corner10.position +
                    (1 - u) * v * corner01.position +
                    u * v * corner11.position;

                vertices[index] = transform.InverseTransformPoint(worldPos);
                uv[index] = new Vector2(u, v);
            }
        }

        int[] triangles = new int[uSegments * vSegments * 6];
        int t = 0;
        for (int j = 0; j < vSegments; j++)
        {
            for (int i = 0; i < uSegments; i++)
            {
                int a = j * uCount + i, b = a + 1, c = a + uCount, d = c + 1;
                triangles[t++] = a; triangles[t++] = c; triangles[t++] = b;
                triangles[t++] = b; triangles[t++] = c; triangles[t++] = d;
            }
        }

        mesh.Clear();
        mesh.vertices = vertices;
        mesh.uv = uv;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
    }
}
