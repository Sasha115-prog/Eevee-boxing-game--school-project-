using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    public bool isAttacking = false;

    public Health enemyHealth;
    public PlayerDodge playerDodge;

    private Vector3 normalScale;

    void Start()
    {
        normalScale = transform.localScale;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.J) && !isAttacking)
        {
            LightAttack();
        }

        if (Input.GetKeyDown(KeyCode.K) && !isAttacking)
        {
            HeavyAttack();
        }
    }

    void LightAttack()
    {
        isAttacking = true;

        transform.localScale = new Vector3(
            normalScale.x * 1.3f,
            normalScale.y,
            normalScale.z
        );

        float damage = 10f;

        if (playerDodge != null && playerDodge.UsePerfectDodgeBonus())
        {
            damage *= 2f;
        }

        Debug.Log("PLAYER LIGHT ATTACK! Damage: " + damage);

        if (enemyHealth != null)
        {
            enemyHealth.TakeDamage(damage);
        }

        Invoke(nameof(EndAttack), 0.4f);
    }

    void HeavyAttack()
    {
        isAttacking = true;

        transform.localScale = new Vector3(
            normalScale.x * 1.6f,
            normalScale.y,
            normalScale.z
        );

        float damage = 20f;

        if (playerDodge != null && playerDodge.UsePerfectDodgeBonus())
        {
            damage *= 2f;
        }

        Debug.Log("PLAYER HEAVY ATTACK! Damage: " + damage);

        if (enemyHealth != null)
        {
            enemyHealth.TakeDamage(damage);
        }

        Invoke(nameof(EndAttack), 0.8f);
    }

    void EndAttack()
    {
        isAttacking = false;

        transform.localScale = normalScale;

        Debug.Log("PLAYER returned to IDLE.");
    }
}