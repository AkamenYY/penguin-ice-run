using UnityEngine;

// Камера третьего лица: плавно летит сзади-сверху за пингвином и смотрит чуть вперёд.
// Тряска экрана: CameraFollow.Shake(сила) — на сильных ударах.
public class CameraFollow : MonoBehaviour
{
    public static CameraFollow I;

    public Transform target;                              // пингвин
    public Vector3 offset = new Vector3(0f, 5.5f, -7.5f); // насколько сзади и сверху
    public float lookAhead = 3f;                          // смотрим на 3 м вперёд пингвина

    float shakeLeft;       // сколько ещё трясти, сек
    float shakeStrength;   // сила тряски, м

    void Awake()
    {
        I = this;
    }

    void LateUpdate()
    {
        Vector3 focus = target.position;
        if (focus.y < 0f) focus.y = 0f;   // упал в воду — камера под воду не ныряет

        transform.position = Vector3.Lerp(transform.position, focus + offset, 6f * Time.deltaTime);   // плавно догоняем
        transform.LookAt(focus + Vector3.up + Vector3.forward * lookAhead);

        // тряска: случайный сдвиг, который затухает к концу. unscaled — трясёт и во время стоп-кадра
        if (shakeLeft > 0f)
        {
            shakeLeft -= Time.unscaledDeltaTime;
            transform.position += Random.insideUnitSphere * shakeStrength * (shakeLeft / Effects.S.shakeTime);
        }
    }

    public static void Shake(float strength)
    {
        if (I == null || !Effects.On) return;
        I.shakeStrength = Mathf.Max(I.shakeLeft > 0f ? I.shakeStrength : 0f, strength);   // сильная тряска не заменяется слабой
        I.shakeLeft = Effects.S.shakeTime;
    }
}
