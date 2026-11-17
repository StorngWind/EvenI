using UnityEngine;

public class ProjectileManager : MonoBehaviour
{
    private static ProjectileManager instance;
    public static ProjectileManager Instance { get { return instance; } }

    //발사할 투사체 프리팹 배열
    [SerializeField] private GameObject[] projectilePrefabs;

    //총알 충돌시 사용할 파티클 시스템
    [SerializeField] private ParticleSystem impactParticleSystem; 
    [SerializeField] private Transform projectileContainer;

    private void Awake()
    {
        instance = this;
    }
    
    public void ShootBullet(RangeWeaponHandler rangeWeaponHandler, Vector2 startPosition, Vector2 direction)
    {
        //해당 무기에서 사용할 투사체 프리팹 가져오기
        GameObject origin = projectilePrefabs[rangeWeaponHandler.BulletIndex];
        //지정된 위치에 투사체 생성
        GameObject obj = Instantiate(origin, startPosition, Quaternion.identity, projectileContainer);

        //투사체 초기 정보 전달 방향,무기데이터
        ProjectileController projectileController = obj.GetComponent<ProjectileController>();
        projectileController.Init(direction, rangeWeaponHandler, this);
    }

    //총알 충돌시 해당 위치에 이펙트 파티클 생성 함수
    public void CreateImpactParticlesAtPosition(Vector3 position, RangeWeaponHandler weaponHandler)
    {
        //파티클 위치를 충돌 지점으로 이동
        impactParticleSystem.transform.position = position;
        //버스트 설정 : 파편 수를 총알 크기에 따라 조절
        ParticleSystem.EmissionModule em = impactParticleSystem.emission;
        em.SetBurst(0, new ParticleSystem.Burst(0, Mathf.Ceil(weaponHandler.BulletSize * 5)));
        //총알 크기에 따라 파편 속도 증가
        ParticleSystem.MainModule mainModule = impactParticleSystem.main;
        mainModule.startSpeedMultiplier = weaponHandler.BulletSize + 10f;
        impactParticleSystem.Play();
    }
}

