using UnityEngine;

//캐릭터의 기본 능력치를 저장하고 관리하는 클래스
public class StatHandler : MonoBehaviour
{
    //1부터 100사이 값만 허용
    [Range(1, 100)][SerializeField] private int health = 100;

    //외부에서 접근 가능한 프로퍼티 (값 변경시 자동으로 0~100 제한)
    public int Health
    {
        get => health;
        set => health = Mathf.Clamp(value, 0, 100);
    }

    [Range(1f, 20f)][SerializeField] private float speed = 2.4f;
    public float Speed
    {
        get => speed;
        set => speed = Mathf.Clamp(value, 0, 20);
    }
}
