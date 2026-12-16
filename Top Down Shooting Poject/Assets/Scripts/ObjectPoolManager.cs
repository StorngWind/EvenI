using UnityEngine;
using System.Collections.Generic;

public class ObjectPoolManager : MonoBehaviour
{
    // 풀링할 원본 프리팹 배열 (인스펙터에서 할당)
    [SerializeField] private GameObject[] prefabs;

    // 활성화된 오브젝트들이 배치될 부모 Transform
    [SerializeField] private Transform objectContainer;

    // 각 프리팹 인덱스별로 비활성 오브젝트를 대기시키는 큐(Queue) 배열
    private Queue<GameObject>[] pools;

    // 현재 풀에 반환되어 대기 중인 오브젝트를 추적하는 집합 (중복 반환 방지용)
    private readonly HashSet<GameObject> waiting = new();

    // 비활성화된 오브젝트들을 하이어라키에서 깔끔하게 모아둘 숨김 부모 오브젝트
    private Transform inactiveRoot;

    private void Awake()
    {
        // 프리팹 개수만큼 오브젝트 풀(Queue) 배열 초기화
        pools = new Queue<GameObject>[prefabs.Length];
        for (int i = 0; i < pools.Length; i++) pools[i] = new();

        // 비활성 오브젝트 보관용 부모 생성 및 비활성화 처리
        inactiveRoot = new GameObject("InactiveProjectiles").transform;
        inactiveRoot.SetParent(transform, false);
        inactiveRoot.gameObject.SetActive(false);
    }

    public GameObject GetObject(int index, Vector3 position, Quaternion rotation)
    {
        // 잘못된 프리팹 인덱스가 들어오면 예외 발생
        if (index < 0 || index >= pools.Length)
            throw new System.ArgumentOutOfRangeException(nameof(index));

        GameObject obj;

        // 해당 인덱스의 풀에 대기 중인 오브젝트가 있으면 꺼내서 재사용
        if (pools[index].Count > 0)
        {
            obj = pools[index].Dequeue();
            waiting.Remove(obj);
        }
        // 대기 중인 오브젝트가 없으면 새로 생성
        else
        {
            obj = Instantiate(prefabs[index], inactiveRoot);
            obj.SetActive(false);

            // 생성 시 한 번만 초기화 호출 및 반납용 콜백(ReturnObject) 등록
            obj.GetComponent<IPoolable>().Initialize(o => ReturnObject(index, o));
        }

        // 활성화 부모 아래로 이동 및 위치/회전 설정
        obj.transform.SetParent(objectContainer, false);
        obj.transform.SetPositionAndRotation(position, rotation);

        // 오브젝트 스폰 시점 초기화 로직 실행 후 활성화
        obj.GetComponent<IPoolable>().OnSpawn();
        obj.SetActive(true);

        return obj;
    }

    private void ReturnObject(int index, GameObject obj)
    {
        // 이미 대기 목록(waiting)에 들어있는 오브젝트라면 중복 반납 무시
        if (!waiting.Add(obj)) return;

        // 오브젝트를 비활성화하고 보관용 부모 아래로 이동시킨 뒤 풀(Queue)에 다시 삽입
        obj.SetActive(false);
        obj.transform.SetParent(inactiveRoot, false);
        pools[index].Enqueue(obj);
    }
}