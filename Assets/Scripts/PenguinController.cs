using UnityEngine;
using UnityEngine.InputSystem;

// Управление пингвином: PlayerInput (Send Messages) вызывает OnMove / OnJump / OnFire.
// Скорость и прыжок — в ассете Player_Stats.
public class PenguinController : MonoBehaviour
{
    public PlayerStats stats;      // ДАННЫЕ игрока
    public Animator anim;          // анимации модели: Idle / Run / Jump / Wave
    public AudioClip jumpClip;     // звук прыжка

    Rigidbody rb;
    Vector2 move;              // куда жмут стик (x — влево/вправо, y — вперёд/назад)
    bool grounded;             // стоим на льду?
    MovingPlatform platform;   // плывущая льдина под ногами
    float fallSpeed;           // самая большая скорость падения в этом прыжке (для пыли при приземлении)

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void OnMove(InputValue value)
    {
        move = value.Get<Vector2>();
    }

    public void OnJump()
    {
        if (!grounded) return;   // прыгаем только со льда
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, stats.jumpSpeed, rb.linearVelocity.z);
        AudioManager.Play(jumpClip);
    }

    public void OnFire()
    {
        anim.SetTrigger("Wave");          // взмах крылом
        GetComponent<Thrower>().Throw();  // снежок
    }

    void FixedUpdate()
    {
        // под ногами есть лёд? (маленькая сфера у ног)
        Collider[] under = Physics.OverlapSphere(transform.position + Vector3.up * 0.2f, 0.3f,
                                                 Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        bool wasGrounded = grounded;
        grounded = under.Length > 0 && rb.linearVelocity.y < 0.5f;

        // ПЫЛЬ: только что приземлились после быстрого падения → облачко снега у ног
        if (!grounded) fallSpeed = Mathf.Max(fallSpeed, -rb.linearVelocity.y);
        else
        {
            if (!wasGrounded && fallSpeed > Effects.S.landingSpeed) Effects.Burst(Effects.S.dustFx, transform.position);
            fallSpeed = 0f;
        }
        platform = grounded ? under[0].GetComponent<MovingPlatform>() : null;

        // направление относительно камеры: «вверх» на стике = туда, куда смотрит камера
        Transform cam = Camera.main.transform;
        Vector3 forward = cam.forward; forward.y = 0f; forward.Normalize();
        Vector3 right = cam.right; right.y = 0f; right.Normalize();
        Vector3 dir = forward * move.y + right * move.x;
        if (GameManager.I.Ending) dir = Vector3.zero;   // смерть / победа — стоим

        Vector3 vel = dir * stats.moveSpeed;
        if (platform != null) vel += platform.Velocity;   // едем вместе с паромом
        rb.linearVelocity = new Vector3(vel.x, rb.linearVelocity.y, vel.z);

        if (dir != Vector3.zero) rb.MoveRotation(Quaternion.LookRotation(dir));
    }

    void Update()
    {
        anim.SetBool("Run", move != Vector2.zero);
        anim.SetBool("Grounded", grounded);
        if (transform.position.y < -2.5f) GameManager.I.Restart();   // упал в воду
    }
}
