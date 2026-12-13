using UnityEngine;

// 진주마다 서로 다른 속도/위상으로 위아래, 좌우로 흔들리게 한다.
// 기존 PearlOrbit 애니메이션 위에 더해지는 움직임이다.
public class Final_PearlWander : MonoBehaviour
{
    public float amplitude = 0.25f;   // 흔들림 크기
    public float speed = 0.8f;        // 흔들림 속도
    public float twinkleSpeed = 3f;   // 반짝임 속도

    Vector3 basePos;
    float seedX, seedY, seedZ;
    Material mat;

    void Start()
    {
        basePos = transform.localPosition;
        seedX = Random.Range(0f, 100f);
        seedY = Random.Range(0f, 100f);
        seedZ = Random.Range(0f, 100f);
        mat = GetComponent<Renderer>().material;
    }

    void LateUpdate()
    {
        float t = Time.time * speed;
        Vector3 offset = new Vector3(
            Mathf.PerlinNoise(seedX, t) - 0.5f,
            Mathf.PerlinNoise(seedY, t) - 0.5f,
            Mathf.PerlinNoise(seedZ, t) - 0.5f) * 2f * amplitude;
        transform.localPosition = basePos + offset;

        // 반짝임: 림 색 밝기를 시간에 따라 깜빡임
        if (mat != null && mat.HasProperty("_RimColor"))
        {
            float pulse = 0.6f + 0.4f * Mathf.Sin(Time.time * twinkleSpeed + seedX);
            Color rim = new Color(1f, 0.8f, 0.95f) * (1f + pulse * 2f);
            mat.SetColor("_RimColor", rim);
        }
    }
}