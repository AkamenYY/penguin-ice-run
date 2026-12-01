using UnityEngine;

// Снежок пингвина (наследник Projectile): попал во врага — у врага −1 жизнь. Везде, куда попал, — облачко снега.
public class Snowball : Projectile
{
    protected override bool HitSomething(Collider other)
    {
        if (other.CompareTag("Player")) return false;   // сквозь себя

        Effects.Burst(Effects.S.hitFx, transform.position);   // частицы удара

        Enemy enemy = other.GetComponent<Enemy>();
        if (enemy != null) enemy.TakeHit();
        return true;   // попал во врага или в лёд — снежок исчезает
    }
}
