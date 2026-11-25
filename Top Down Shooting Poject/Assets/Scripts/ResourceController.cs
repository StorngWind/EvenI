using UnityEngine;
using System;
public class ResourceController : MonoBehaviour
{
    [SerializeField] private float healthChangeDelay = .5f; //피해 후 무적시간

    private BaseController baseController;
    private StatHandler statHandler;
    private AnimationHandler animationHandler;

    private float timeSinceLastChange = float.MaxValue; //마지막 체력 변경 이후 시간

    public float CurrentHealth { get; private set; } //현재 체력
    public float MaxHealth => statHandler.Health; //최대 체력은 StatHandler에서 가져옴


    public AudioClip damageClip;

    private Action<float, float> OnChangeHealth;

    private void Awake()
    {
        statHandler = GetComponent<StatHandler>();
        animationHandler = GetComponent<AnimationHandler>();
        baseController = GetComponent<BaseController>();
    }

    private void Start()
    {
        CurrentHealth = statHandler.Health;
        OnChangeHealth?.Invoke(CurrentHealth, MaxHealth);
    }

    private void Update()
    {
        //아직 무적 상태라면 시간 누적
        if (timeSinceLastChange < healthChangeDelay)
        {
            timeSinceLastChange += Time.deltaTime; 
            
            //무적 시간 종료시 애니메이션에도 알림
            if (timeSinceLastChange >= healthChangeDelay)
            {
                animationHandler.InvincibilityEnd();
            }
        }

    }

    //체력 변경 함수 피해 or 회복
    public bool ChangeHealth(float change)
    {
        // 변화가 없거나 무적상태일 시 무시
        if (CurrentHealth <= 0 || change == 0 || timeSinceLastChange < healthChangeDelay)
        {
            return false;
        }

        timeSinceLastChange = 0f; //다시 무적 시작

        // 체력 적용하기
        CurrentHealth += change;
        CurrentHealth = CurrentHealth > MaxHealth ? MaxHealth : CurrentHealth;
        CurrentHealth = CurrentHealth < 0 ? 0 : CurrentHealth;

        OnChangeHealth?.Invoke(CurrentHealth, MaxHealth);

        //데미지일 경우 (음수)
        if (change < 0)
        {
            animationHandler.Damage(); //맞는 애니메이션

            if (damageClip)
                SoundManager.PlayClip(damageClip);
        }

        //체력이 0이하라면 사망
        if (CurrentHealth <= 0f)
        {
            Death();
        }
        return true;
    }

    private void Death()
    {
        baseController.Death();
    }

    public void AddHealthChangeEvent(Action <float, float> action)
    {
        OnChangeHealth += action;
    }

    public void RemoveHealthChangeEvent(Action<float, float> action)
    {
        OnChangeHealth -= action;
    }
}
