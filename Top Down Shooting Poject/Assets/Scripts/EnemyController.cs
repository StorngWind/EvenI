using UnityEngine;

public class EnemyController : BaseController
{
    
    private EnemyManager EnemyManager;
    [SerializeField] private Transform Target; //공격할 대상

    [SerializeField] private float followRange = 15f;

    //적이 생성될때 초기화
    public void Init(EnemyManager enemyManager, Transform target)
    {
        this.Target = target;
        this.EnemyManager = enemyManager;
    }

    //타겟과의 거리계산
    protected float DistanceToTarget()
    {
        return Vector3.Distance(transform.position, Target.position);
    }

    //타겟과의 방향 계산
    protected Vector2 DirectionToTarget()
    {
        return (Target.position - transform.position).normalized;
    }
    //매프레임마다 적의 동작 판단 및 처리
    protected override void HandleAction()
    {
        base.HandleAction();

        if (weaponHandler == null || Target == null) //무기나 타켓이 없으면 행동 x
        {
            if (!movementDirection.Equals(Vector2.zero)) movementDirection = Vector2.zero;
            return;
        }

        float distance = DistanceToTarget();
        Vector2 direction = DirectionToTarget();

        isAttacking = false;
        movementDirection = Vector2.zero;
        if (distance <= followRange) // 타켓이 일정 거리 안에 있을때만 추적
        {
            lookDirection = direction;  //방향 돌리기

            if (distance <= weaponHandler.AttackRange) //공격 사거리 안으로 들어온경우
            {
                int layerMaskTarget = weaponHandler.target;

                //앞에 장애물이 있는지 확인후 대상이 맞는지 체크
                RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, weaponHandler.AttackRange * 1.5f,
                    (1 << LayerMask.NameToLayer("Level")) | layerMaskTarget);

                //공격 가능 대상이 정확히 맞았을때 공격
                if (hit.collider != null && layerMaskTarget == (layerMaskTarget | (1 << hit.collider.gameObject.layer)))
                {
                    isAttacking = true;
                }

                //범위 안이므로 정지
                movementDirection = Vector2.zero;
                return ;
            }

            //공격 범위가 아니므로 이동
            movementDirection = direction;
        }
        else
        {
            movementDirection = Vector2.zero;
        }
    }

    public override void Death()
    {
        base.Death();
        EnemyManager.RemoveEnemyOnDeath(this);
    }
}
