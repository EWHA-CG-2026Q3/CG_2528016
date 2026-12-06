using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// 클릭하면 그 자리에, 드래그하면 길을 따라 물웅덩이 데칼을 찍는 스크립트.
// 빈 오브젝트에 붙이고 Decal Prefab 칸에 Decal_Puddle 프리팹을 넣으면 됨.
// 수업의 Trigger_OnClickSurface / Trigger_OnDragSurface / Actor_SpawnDecal 세 개를 한 파일로 합친 것.
public class S25_PuddleSpawner : MonoBehaviour
{
    [SerializeField] private GameObject decalPrefab;
    [SerializeField] private Camera targetCamera;            // 비우면 Camera.main
    [SerializeField] private LayerMask groundMask = ~0;      // 클릭을 받을 바닥 레이어
    [SerializeField] private float spacing = 0.15f;          // 드래그 중 이만큼 움직일 때마다 하나씩 찍음
    [SerializeField] private bool alignToPath = true;        // 드래그 방향으로 데칼을 돌림
    [SerializeField, Range(0f, 0.5f)] private float randomSize = 0.25f;  // 크기를 조금씩 다르게
    [SerializeField] private int maxPuddles = 80;            // 이보다 많으면 오래된 것부터 지움

    private readonly Queue<GameObject> spawned = new Queue<GameObject>();
    private Transform container;
    private Vector3 lastPoint;
    private bool hasLast;

    void Awake()
    {
        if (targetCamera == null) targetCamera = Camera.main;
        container = new GameObject("Puddles").transform;
    }

    void Update()
    {
        if (decalPrefab == null || targetCamera == null) return;

        bool held; Vector2 screenPos;
        ReadPointer(out held, out screenPos);

        if (!held) { hasLast = false; return; }

        Ray ray = targetCamera.ScreenPointToRay(screenPos);
        if (!Physics.Raycast(ray, out RaycastHit hit, 1000f, groundMask)) return;

        if (!hasLast)                                   // 누른 순간: 하나 찍음 (클릭)
        {
            Spawn(hit.point, hit.normal, Vector3.zero);
            lastPoint = hit.point;
            hasLast = true;
        }
        else if (Vector3.Distance(hit.point, lastPoint) >= spacing)   // 끄는 중: 간격마다 하나씩 (드래그)
        {
            Spawn(hit.point, hit.normal, hit.point - lastPoint);
            lastPoint = hit.point;
        }
    }

    // 마우스 왼쪽 버튼이 눌려 있는지와 화면 위치. SceneWalker가 마우스를 고정(Locked)하면 화면 가운데를 조준점으로 씀
    void ReadPointer(out bool held, out Vector2 pos)
    {
#if ENABLE_INPUT_SYSTEM
        Mouse mouse = Mouse.current;
        held = mouse != null && mouse.leftButton.isPressed;
        pos = mouse != null ? mouse.position.ReadValue() : Vector2.zero;
#else
        held = Input.GetMouseButton(0);
        pos = Input.mousePosition;
#endif
        if (Cursor.lockState == CursorLockMode.Locked)
            pos = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
    }

    void Spawn(Vector3 point, Vector3 normal, Vector3 pathDir)
    {
        // 데칼 프로젝터는 자기 +Z 방향으로 투사하므로, 바닥 법선의 반대(아래)를 바라보게 함
        Vector3 up = Vector3.ProjectOnPlane(pathDir, normal);
        if (!alignToPath || up.sqrMagnitude < 0.0001f)
            up = Vector3.ProjectOnPlane(Random.insideUnitSphere, normal);   // 클릭은 무작위 방향
        if (up.sqrMagnitude < 0.0001f) up = Vector3.ProjectOnPlane(Vector3.right, normal);

        Quaternion rot = Quaternion.LookRotation(-normal, up.normalized);
        GameObject go = Instantiate(decalPrefab, point, rot, container);

        DecalProjector projector = go.GetComponent<DecalProjector>();
        if (projector != null)
        {
            float s = 1f + Random.Range(-randomSize, randomSize);
            projector.size = new Vector3(projector.size.x * s, projector.size.y * s, projector.size.z);
        }

        spawned.Enqueue(go);
        while (spawned.Count > maxPuddles) Destroy(spawned.Dequeue());
    }
}
