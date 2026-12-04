using UnityEngine;
using Unity.Cinemachine;

// 가상 카메라와 2D 박스 콜라이더가 반드시 존재하도록 강제
[RequireComponent(typeof(CinemachineVirtualCamera), typeof(BoxCollider2D))]
public class VirtualCameraConrtoller : MonoBehaviour
{
    [SerializeField] private int normalPriority = 5;  // 비활성(평상시) 카메라 우선순위
    [SerializeField] private int activePriority = 20; // 활성(플레이어 진입 시) 카메라 우선순위

    private CinemachineCamera virtualCamera; // 제어할 시네머신 카메라
    private int playerContacts;              // 영역 내 플레이어 콜라이더 접촉 수

    private void Awake()
    {
        virtualCamera = GetComponent<CinemachineCamera>();
        virtualCamera.Priority = normalPriority; // 시작 시 기본 우선순위로 설정
    }

    // 트리거 영역 진입 시 호출
    private void OnTriggerEnter2D(Collider2D other)
    {
        
        if (other.GetComponent<PlayerController>() == null) return;

        playerContacts++;
        virtualCamera.Priority = activePriority; // 우선순위를 높여 이 카메라로 화면 전환
    }

    // 트리거 영역 이탈 시 호출
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponent<PlayerController>() == null) return;

        // 접촉 카운트 감소 (0 미만 방지) 후 완전히 빠져나갔으면 원래 우선순위로 복구
        playerContacts = Mathf.Max(0, playerContacts - 1);
        if (playerContacts == 0) virtualCamera.Priority = normalPriority;
    }

    // 오브젝트 비활성화 시 상태 및 우선순위 초기화
    private void OnDisable()
    {
        playerContacts = 0;
        if (virtualCamera != null) virtualCamera.Priority = normalPriority;
    }
}