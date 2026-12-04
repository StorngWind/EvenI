using UnityEngine;
using Unity.Cinemachine;

[RequireComponent(typeof(CinemachineImpulseSource))]
public class CameraShake : MonoBehaviour
{
    private CinemachineBasicMultiChannelPerlin perlin; // 시네머신 노이즈(흔들림) 컴포넌트
    private float remaining;                            // 남은 흔들림 지속 시간

    private void Awake()
    {
        perlin = GetComponent<CinemachineBasicMultiChannelPerlin>();
        StopShake(); // 초기 상태는 흔들림 정지
    }

    // 카메라 흔들림 시작 (지속시간, 세기, 빈도)
    public void ShakeCamera(float duration, float amplitude, float frequency)
    {
        // 이미 더 긴 시간 동안 흔들리고 있다면 무시
        if (remaining > duration)
        {
            return;
        }

        remaining = duration;
        perlin.AmplitudeGain = amplitude; // 흔들림 세기 설정
        perlin.FrequencyGain = frequency; // 흔들림 속도(빈도) 설정
    }

    private void Update()
    {
        if (remaining <= 0) return;

        // 남은 시간 차감 후 종료 시 흔들림 멈춤
        remaining -= Time.deltaTime;
        if (remaining <= 0)
        {
            StopShake();
        }
    }

    // 카메라 흔들림 즉시 정지 및 초기화
    public void StopShake()
    {
        remaining = 0;
        perlin.AmplitudeGain = 0;
        perlin.FrequencyGain = 0;
    }

    // 오브젝트 비활성화 시 흔들림 강제 종료
    private void OnDisable()
    {
        if (perlin != null)
        {
            StopShake();
        }
    }
}