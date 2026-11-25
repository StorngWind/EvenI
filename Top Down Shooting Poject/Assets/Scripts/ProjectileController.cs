using UnityEngine;

public class ProjectileController : MonoBehaviour
{
    //지형 충돌 판정용 레이어
    [SerializeField] private LayerMask levelCollisionLayer; 

    //발사에 사용된 무기 정보 참조
    private RangeWeaponHandler rangeWeaponHandler;

    private float currentDuration; //현재까지 살아있는 시간
    private Vector2 direction; //발사 방향
    private bool isReady;   //발사 준비 완료 여부
    private Transform pivot;  //총알의 시각 회전을 위한 피벗

    private Rigidbody2D _rigidbody;
    private SpriteRenderer spriteRenderer;

    public bool fxOnDestroy = true; //충돌시 이펙트 여부

    private ProjectileManager projectileManager;

    private void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        _rigidbody = GetComponent<Rigidbody2D>();
        pivot = transform.GetChild(0); //피벗 오브젝트(스트라이트 회전용)
    }

    private void Update()
    {
        if (!isReady) {
            return;
                }

        currentDuration += Time.deltaTime; //생존시간 누적

        if(currentDuration > rangeWeaponHandler.Duration) //생존시간이 끝나면 파괴
        {
            DestroyProjectile(transform.position, false);
            return;
        }
        //물리이동 처리 (방향 * 속도)
        _rigidbody.linearVelocity = direction * rangeWeaponHandler.Speed;
    }

    //투사체 파괴
    private void DestroyProjectile(Vector3 position, bool createFx)
    {
        if(!isReady) { return; }
        isReady = false;

        _rigidbody.linearVelocity = Vector2.zero;

        if (createFx)
        {
            projectileManager.CreateImpactParticlesAtPosition(position, rangeWeaponHandler);
        }

        Destroy(this.gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!isReady) { return; }
        //지형 충돌 시 약간 앞 위치에 이펙트 생성 후 파괴
        if (levelCollisionLayer.value == (levelCollisionLayer.value | (1 << collision.gameObject.layer)))
        {
            DestroyProjectile(collision.ClosestPoint(transform.position) - direction * .16f, fxOnDestroy);
        }
        //공격 대상 레이어에 충돌했을 경우
        else if (rangeWeaponHandler.target.value == (rangeWeaponHandler.target.value | (1 << collision.gameObject.layer)))
        {
            ResourceController resourceController = collision.GetComponent<ResourceController>();
            if (resourceController != null)
            {
                resourceController.ChangeHealth(-rangeWeaponHandler.Power);
                if (rangeWeaponHandler.IsOnKnockback)
                {
                    BaseController controller = collision.GetComponent<BaseController>();
                    if (controller != null)
                    {
                        controller.ApplyKnockback(transform, rangeWeaponHandler.KnockbackPower, rangeWeaponHandler.KnockbackTime);
                    }
                }
            }

            DestroyProjectile(collision.ClosestPoint(transform.position), fxOnDestroy);
        }
    }

    public void Init(Vector2 direction, RangeWeaponHandler weaponHandler, ProjectileManager projectileManager)
    {

        this.projectileManager = projectileManager;

        rangeWeaponHandler = weaponHandler;

        this.direction = direction;
        currentDuration = 0;

        //크기와 색상 적용
        spriteRenderer.color = weaponHandler.ProjectileColor;

        //회전 방향설정
        transform.right = this.direction;

        //x방향에 따라 스프라이트 위아래 반전
        if(this.direction.x < 0)
        {
            pivot.localRotation = Quaternion.Euler(180, 0, 0);
        } else
        {
            pivot.localRotation = Quaternion.Euler(0, 0, 0);
        }

        isReady = true;
    }
}
