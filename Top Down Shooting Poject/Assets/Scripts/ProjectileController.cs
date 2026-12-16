using UnityEngine;
using System;

public class ProjectileController : MonoBehaviour, IPoolable
{
    // 지형 충돌 판정용 레이어
    [SerializeField] private LayerMask levelCollisionLayer;

    // 발사에 사용된 무기 정보 참조
    private RangeWeaponHandler rangeWeaponHandler;

    private float currentDuration; // 현재까지 살아있는 시간
    private Vector2 direction; // 발사 방향
    private bool isReady;   // 발사 준비 완료 여부
    private Transform pivot;  // 총알의 시각 회전을 위한 피벗

    // 물리 이동 및 스프라이트 렌더링용 컴포넌트 참조
    private Rigidbody2D _rigidbody;
    private SpriteRenderer spriteRenderer;

    public bool fxOnDestroy = true; // 충돌 시 이펙트 여부

    // 피격 이펙트 생성을 담당하는 매니저 참조
    private ProjectileManager projectileManager;

    // 수명 종료 또는 충돌 시 오브젝트 풀로 반납하기 위한 콜백
    private Action<GameObject> returnToPool;

    // 풀에서 최초 생성될 때 반납 콜백을 등록하고 컴포넌트를 캐싱
    public void Initialize(Action<GameObject> returnToPool)
    {
        this.returnToPool = returnToPool;
        CacheComponents();
    }

    private void Awake()
    {
        CacheComponents();
    }

    // 자식 및 자신의 핵심 컴포넌트들을 찾아 변수에 캐싱
    private void CacheComponents()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        _rigidbody = GetComponent<Rigidbody2D>();
        pivot = transform.GetChild(0); // 피벗 오브젝트(스프라이트 회전용)
    }

    // 풀에서 꺼내져 재사용될 때마다 상태 및 물리 수치를 초기값으로 리셋
    public void OnSpawn()
    {
        CacheComponents();
        isReady = false;
        currentDuration = 0;
        direction = Vector2.zero;
        _rigidbody.linearVelocity = Vector2.zero;
        _rigidbody.angularVelocity = 0f;
        pivot.localRotation = Quaternion.identity;
        spriteRenderer.color = Color.white;
    }

    private void Update()
    {
        // 발사 설정(Init)이 완료되기 전에는 동작하지 않음
        if (!isReady)
        {
            return;
        }

        currentDuration += Time.deltaTime; // 생존 시간 누적

        if (currentDuration > rangeWeaponHandler.Duration) // 생존 시간이 끝나면 파괴(풀 반납)
        {
            DestroyProjectile(transform.position, false);
            return;
        }

        // 물리 이동 처리 (방향 * 속도)
        _rigidbody.linearVelocity = direction * rangeWeaponHandler.Speed;
    }

    // 투사체 비활성화 및 오브젝트 풀 반납 처리
    private void DestroyProjectile(Vector3 position, bool createFx)
    {
        // 이미 파괴 처리되었거나 준비되지 않은 상태면 중복 실행 방지
        if (!isReady) { return; }
        isReady = false;

        // 반납 전 물리 속도 정지
        _rigidbody.linearVelocity = Vector2.zero;

        // 이펙트 생성 옵션이 켜져 있으면 충돌 지점에 파티클 출력
        if (createFx)
        {
            projectileManager.CreateImpactParticlesAtPosition(position, rangeWeaponHandler);
        }

        // 오브젝트 풀로 자신 반환
        returnToPool(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!isReady) { return; }

        // 지형 충돌 시 약간 앞 위치에 이펙트 생성 후 파괴
        if (levelCollisionLayer.value == (levelCollisionLayer.value | (1 << collision.gameObject.layer)))
        {
            DestroyProjectile(collision.ClosestPoint(transform.position) - direction * .16f, fxOnDestroy);
        }
        // 공격 대상 레이어에 충돌했을 경우
        else if (rangeWeaponHandler.target.value == (rangeWeaponHandler.target.value | (1 << collision.gameObject.layer)))
        {
            // 대상의 체력 관리 컴포넌트를 가져와 무기 공격력만큼 체력 감소
            ResourceController resourceController = collision.GetComponent<ResourceController>();
            if (resourceController != null)
            {
                resourceController.ChangeHealth(-rangeWeaponHandler.Power);

                // 무기에 넉백 옵션이 활성화되어 있으면 대상에게 넉백 적용
                if (rangeWeaponHandler.IsOnKnockback)
                {
                    BaseController controller = collision.GetComponent<BaseController>();
                    if (controller != null)
                    {
                        controller.ApplyKnockback(transform, rangeWeaponHandler.KnockbackPower, rangeWeaponHandler.KnockbackTime);
                    }
                }
            }

            // 충돌 지점에 이펙트 생성 후 투사체 반납
            DestroyProjectile(collision.ClosestPoint(transform.position), fxOnDestroy);
        }
    }

    // 발사 직후 외부(무기 핸들러 등)에서 방향, 무기 스탯, 매니저를 주입해 발사 개시
    public void Init(Vector2 direction, RangeWeaponHandler weaponHandler, ProjectileManager projectileManager)
    {
        this.projectileManager = projectileManager;
        rangeWeaponHandler = weaponHandler;
        this.direction = direction;
        currentDuration = 0;

        // 무기 설정에 따른 투사체 색상 적용
        spriteRenderer.color = weaponHandler.ProjectileColor;

        // 발사 방향에 맞춰 오브젝트의 오른쪽 축(전방) 회전 설정
        transform.right = this.direction;

        // X축 진행 방향에 따라 스프라이트 위아래 반전 (좌측 발사 시 뒤집힘 보정)
        if (this.direction.x < 0)
        {
            pivot.localRotation = Quaternion.Euler(180, 0, 0);
        }
        else
        {
            pivot.localRotation = Quaternion.Euler(0, 0, 0);
        }

        // 모든 초기화가 끝났으므로 이동 및 충돌 판정 활성화
        isReady = true;
    }
}