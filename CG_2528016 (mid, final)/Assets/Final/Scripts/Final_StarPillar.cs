using System.Collections.Generic;
using UnityEngine;

// [기말] 코드 메시: 별 모양 기둥
// - 면마다 정점을 따로 만들어(정점 분할) 모서리가 각지게 보임
// - 삼각형 목록, UV를 코드로 만들고 RecalculateNormals()/RecalculateTangents()로 Normal Map이 보이게 함
// - points(별의 끝 개수), 반지름, 높이 등을 Inspector에 노출. 기본값 points=5에서 삼각형 40개
// 수업의 반복문 메시(원 위의 점을 각도로 만들기)와 다른 점: 안쪽/바깥쪽 반지름을 번갈아 써서 별 모양 단면을 만들고,
// 면마다 정점을 나누며 UV를 직접 계산하고 위쪽 크기를 줄이는 taper를 더함
[ExecuteAlways, RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class Final_StarPillar : MonoBehaviour
{
    [Header("모양")]
    [SerializeField, Range(3, 16)] private int points = 5;     // 별의 뾰족한 끝 개수 n
    [SerializeField] private float outerRadius = 0.5f;
    [SerializeField] private float innerRadius = 0.22f;
    [SerializeField] private float height = 1.2f;
    [SerializeField, Range(0.2f, 1.5f)] private float taper = 1f;   // 위쪽 크기 배율 (1이면 곧은 기둥)

    [Header("UV와 재질")]
    [SerializeField] private Vector2 uvTiling = new Vector2(1f, 1f);
    [SerializeField] private Material material;

    private Mesh mesh;
    private string builtKey;

    void OnEnable() { Build(); }
    void OnDisable() { Cleanup(); }
    void Update() { if (builtKey != MakeKey()) Build(); }

    string MakeKey()
    {
        return points + "_" + outerRadius + "_" + innerRadius + "_" + height + "_" + taper + "_" + uvTiling;
    }

    void Cleanup()
    {
        if (mesh != null)
        {
            if (Application.isPlaying) Destroy(mesh); else DestroyImmediate(mesh);
        }
        builtKey = null;
    }

    void Build()
    {
        Cleanup();
        int ringCount = points * 2;   // 바깥 점과 안쪽 점이 번갈아 2n개

        // 별 모양 고리의 점: 짝수 번째는 바깥, 홀수 번째는 안쪽 반지름
        Vector3[] bottom = new Vector3[ringCount];
        Vector3[] top = new Vector3[ringCount];
        for (int k = 0; k < ringCount; k++)
        {
            float angle = Mathf.PI * k / points;                 // 한 칸이 180°/n
            float r = (k % 2 == 0) ? outerRadius : innerRadius;
            bottom[k] = new Vector3(r * Mathf.Cos(angle), 0f, r * Mathf.Sin(angle));
            top[k] = new Vector3(r * taper * Mathf.Cos(angle), height, r * taper * Mathf.Sin(angle));
        }

        List<Vector3> v = new List<Vector3>();
        List<Vector2> uv = new List<Vector2>();
        List<int> t = new List<int>();

        // 옆면: 별의 변 하나마다 사각형(삼각형 2개), 정점 4개를 새로 만듦
        for (int k = 0; k < ringCount; k++)
        {
            int j = (k + 1) % ringCount;
            int start = v.Count;
            v.Add(bottom[k]); uv.Add(new Vector2(0f, 0f));
            v.Add(bottom[j]); uv.Add(new Vector2(uvTiling.x, 0f));
            v.Add(top[j]);    uv.Add(new Vector2(uvTiling.x, uvTiling.y));
            v.Add(top[k]);    uv.Add(new Vector2(0f, uvTiling.y));
            t.Add(start); t.Add(start + 2); t.Add(start + 3);
            t.Add(start); t.Add(start + 1); t.Add(start + 2);
        }

        // 위쪽 뚜껑과 아래쪽 뚜껑: 가운데에서 부채꼴로, 삼각형마다 정점을 새로 만듦
        for (int k = 0; k < ringCount; k++)
        {
            int j = (k + 1) % ringCount;

            int s = v.Count;                                   // 위쪽 (위를 향함)
            v.Add(new Vector3(0f, height, 0f)); v.Add(top[k]); v.Add(top[j]);
            for (int q = 0; q < 3; q++) uv.Add(PlanarUV(v[s + q]));
            t.Add(s); t.Add(s + 1); t.Add(s + 2);

            s = v.Count;                                       // 아래쪽 (아래를 향함)
            v.Add(Vector3.zero); v.Add(bottom[j]); v.Add(bottom[k]);
            for (int q = 0; q < 3; q++) uv.Add(PlanarUV(v[s + q]));
            t.Add(s); t.Add(s + 1); t.Add(s + 2);
        }

        mesh = new Mesh { name = "StarPillar", hideFlags = HideFlags.HideAndDontSave };
        mesh.SetVertices(v);
        mesh.SetUVs(0, uv);
        mesh.SetTriangles(t, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateTangents();     // Normal Map이 제대로 보이려면 필요
        mesh.RecalculateBounds();

        GetComponent<MeshFilter>().sharedMesh = mesh;
        if (material != null) GetComponent<MeshRenderer>().sharedMaterial = material;
        builtKey = MakeKey();
    }

    // 뚜껑의 UV: 위에서 내려다본 좌표(x, z)를 0~1로
    Vector2 PlanarUV(Vector3 p)
    {
        float size = Mathf.Max(outerRadius, 0.0001f) * 2f;
        return new Vector2((p.x / size + 0.5f) * uvTiling.x, (p.z / size + 0.5f) * uvTiling.y);
    }
}
