using UnityEngine;

public class SpellCaster : MonoBehaviour
{
    [Header("Fireball")]
    public Transform firePoint;
    public Projectile projectilePrefab;
    public float cooldown = 0.35f;

    [Header("Camera Aim")]
    public Camera aimCamera;
    public float aimRange = 100f;

    [Header("Inferno Wave")]
    public InfernoWave infernoWavePrefab;
    public int burstDamage = 50;
    public float burstCooldown = 5f;

    private float nextFireTime;
    private float nextBurstTime;

    void Start()
    {
        if (aimCamera == null)
            aimCamera = Camera.main;
    }

    void Update()
    {
        if (Input.GetMouseButton(0) && Time.time >= nextFireTime)
        {
            CastFireball();
            nextFireTime = Time.time + cooldown;
        }

        if (Input.GetKeyDown(KeyCode.E) && Time.time >= nextBurstTime)
        {
            CastInfernoWave();
            nextBurstTime = Time.time + burstCooldown;
        }
    }

    void CastFireball()
    {
        if (firePoint == null || projectilePrefab == null || aimCamera == null)
            return;

        Vector3 direction = GetAimDirection();

        Projectile proj = Instantiate(
            projectilePrefab,
            firePoint.position,
            Quaternion.LookRotation(direction)
        );

        proj.Launch(direction);

        PlayerAnimatorController anim = GetComponent<PlayerAnimatorController>();
        if (anim != null)
            anim.PlayAttack1();
    }

    void CastInfernoWave()
    {
        if (infernoWavePrefab == null || firePoint == null || aimCamera == null)
            return;

        Vector3 direction = aimCamera.transform.forward;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            direction = transform.forward;

        direction.Normalize();

        Vector3 spawnPos = firePoint.position + direction * 1.5f;
        spawnPos.y += 0.8f;

        InfernoWave wave = Instantiate(
            infernoWavePrefab,
            spawnPos,
            Quaternion.LookRotation(direction)
        );

        wave.damage = burstDamage;
        wave.Launch(direction);

        PlayerAnimatorController anim = GetComponent<PlayerAnimatorController>();
        if (anim != null)
            anim.PlayAttack2();

        Debug.Log("Inferno Wave cast!");
    }

    Vector3 GetAimDirection()
    {
        Ray ray = aimCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

        RaycastHit[] hits = Physics.RaycastAll(ray, aimRange);
        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

        foreach (RaycastHit hit in hits)
        {
            if (hit.transform.root == transform.root)
                continue;

            return (hit.point - firePoint.position).normalized;
        }

        return ray.direction.normalized;
    }
}