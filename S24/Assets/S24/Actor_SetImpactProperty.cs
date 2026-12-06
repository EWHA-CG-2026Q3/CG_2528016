using UnityEngine;

public class Actor_SetImpactProperty : MonoBehaviour
{
    [SerializeField] private Renderer targetRenderer;

    private MaterialPropertyBlock block;
    private static readonly int positionProperty = Shader.PropertyToID("_ImpactPosition");
    private static readonly int timeProperty = Shader.PropertyToID("_ImpactTime");

    private void Awake()
    {
        if (targetRenderer == null) targetRenderer = GetComponent<Renderer>();
        block = new MaterialPropertyBlock();

        // Play 직후에는 링이 생기지 않도록 아주 이른 시각을 넣음
        targetRenderer.GetPropertyBlock(block);
        block.SetFloat(timeProperty, -1000f);
        targetRenderer.SetPropertyBlock(block);
    }

    // 맞은 위치와 현재 시각을 셰이더에 전달
    public void Actor_SetImpact(Vector3 worldPoint)
    {
        targetRenderer.GetPropertyBlock(block);
        block.SetVector(positionProperty, worldPoint);
        block.SetFloat(timeProperty, Time.timeSinceLevelLoad);
        targetRenderer.SetPropertyBlock(block);
    }
}