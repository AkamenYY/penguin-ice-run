using UnityEngine;

// БАЗОВЫЙ класс всех снарядов. Наследники: Snowball, BossShot, Icicle.
// Скорость задаёт тот, кто создал снаряд (из своих данных: PlayerStats, EnemyStats, BossStats, ItemValues).
[RequireComponent(typeof(Rigidbody))]
public abstract class Projectile : MonoBehaviour
{
    public float speed;      // ставит стрелок сразу после Instantiate
    public float lifeTime;   // через сколько секунд снаряд исчезает (в префабе)

    public System.Action<Projectile> release;   // ПУЛ: куда вернуть снаряд. null — снаряд не из пула, просто Destroy

    protected Rigidbody rb;
    float dieAt;                                  // когда снаряд исчезает

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    protected virtual void Start()
    {
        if (release == null) Launch();   // снаряд не из пула — летит сразу. Снаряд из пула запускает Thrower
    }

    // полёт: скорость вперёд и таймер жизни. Для пула вызывается при каждом новом броске
    public void Launch()
    {
        rb.position = transform.position;
        rb.linearVelocity = transform.forward * speed;
        rb.angularVelocity = Vector3.zero;
        dieAt = Time.time + lifeTime;
    }

    void Update()
    {
        if (Time.time >= dieAt) Finish();   // время жизни вышло
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.isTrigger) return;                 // рыбки, порталы и т.п. не мешают
        if (HitSomething(other)) Finish();
    }

    // снаряд закончил: из пула — вернуть в пул (без new/Destroy, без мусора для GC), иначе — Destroy
    protected void Finish()
    {
        if (!gameObject.activeSelf) return;   // уже вернули в пул в этом кадре
        if (release != null) release(this);
        else Destroy(gameObject);
    }

    // true = снаряд исчезает
    protected abstract bool HitSomething(Collider other);
}
