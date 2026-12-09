using UnityEngine;
using UnityEngine.Pool;

// Бросок снежка. Снежки берутся из ПУЛА (ObjectPool): после попадания снежок не уничтожается,
// а выключается и ждёт следующего броска. Нет Instantiate/Destroy в бою — нет мусора для GC.
// Перезарядка и скорость снежка — в ассете Player_Stats.
public class Thrower : MonoBehaviour
{
    public PlayerStats stats;   // ДАННЫЕ игрока
    public Projectile snowballPrefab;
    public AudioClip throwClip;
    public bool usePool = true; // false — старый способ (Instantiate/Destroy), для сравнения в Profiler

    float nextThrow;            // время, когда можно кинуть снова
    ObjectPool<Projectile> pool;

    void Awake()
    {
        pool = new ObjectPool<Projectile>(
            CreateBall,                              // пул пуст — делаем новый снежок
            ball => ball.gameObject.SetActive(true),  // взяли из пула
            ball => ball.gameObject.SetActive(false), // вернули в пул
            ball => Destroy(ball.gameObject),         // лишний (больше maxSize) — удаляем
            true, 10, 30);                            // проверка двойного возврата, старт 10, максимум 30
    }

    Projectile CreateBall()
    {
        Projectile ball = Instantiate(snowballPrefab);
        ball.release = pool.Release;   // снежок сам вернётся в пул после попадания или через lifeTime
        return ball;
    }

    public void Throw()
    {
        if (Time.time < nextThrow) return;   // ещё перезарядка
        nextThrow = Time.time + stats.throwCooldown;

        Vector3 pos = transform.position + transform.forward * 0.8f + Vector3.up * 0.7f;   // перед пингвином
        Projectile ball;
        if (usePool)
        {
            ball = pool.Get();
            ball.transform.SetPositionAndRotation(pos, transform.rotation);   // повёрнут как пингвин
        }
        else ball = Instantiate(snowballPrefab, pos, transform.rotation);

        ball.speed = stats.snowballSpeed;
        if (usePool) ball.Launch();
        AudioManager.Play(throwClip);
    }
}
