using UnityEngine;

// Roof 크기 재기용 도우미: 붙인 오브젝트(와 자식들)의 월드 경계 상자를 Console에 출력함
public class S23_PrintBounds : MonoBehaviour
{
    [ContextMenu("Print Bounds")]
    void Print()
    {
        Bounds b = default;
        bool first = true;
        foreach (Renderer r in GetComponentsInChildren<Renderer>())
        {
            if (first) { b = r.bounds; first = false; }
            else b.Encapsulate(r.bounds);
        }
        Debug.Log("min " + b.min + "   max " + b.max + "   center " + b.center + "   size " + b.size);
    }
}
