using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class Trigger_OnClickPoint : MonoBehaviour
{
    public UnityEvent<Vector3> OnClick;
    private Collider myCollider;

    private void Awake()
    {
        myCollider = GetComponent<Collider>();
    }

    private void Update()
    {
        // 포인터가 없거나, 이번 프레임에 누르지 않았으면 처리하지 않음
        if (Pointer.current == null || !Pointer.current.press.wasPressedThisFrame) return;

        // 포인터의 화면 좌표에서 카메라가 보는 방향으로 광선을 만듦
        Ray ray = Camera.main.ScreenPointToRay(Pointer.current.position.ReadValue());

        // 광선이 처음 맞은 물체를 찾음
        if (!Physics.Raycast(ray, out RaycastHit hit, 1000f)) return;

        // 처음 맞은 물체가 이 오브젝트일 때만 반응
        if (hit.collider != myCollider) return;

        // 클릭한 지점(월드 좌표)을 이벤트로 보냄
        OnClick?.Invoke(hit.point);
    }
}