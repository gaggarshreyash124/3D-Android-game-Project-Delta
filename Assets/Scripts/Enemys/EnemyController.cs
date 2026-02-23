using UnityEngine;

public class EnemyController : MonoBehaviour,Idamagable
{
    public Rigidbody EnemyRbody;
    public Animator anim;
    public float AttackMovespeed = 2;
    public float MaxHealth = 100;
    public float CurrentHealth;

    public void TakeDamage(float Damage)
    {
        CurrentHealth -= Damage;
        Debug.Log(CurrentHealth);
    }
    void Update()
    {
        if (CurrentHealth <= 0 && !GameManager.Instance.PlayerTurn)
        {
           Destroy(this.gameObject,.5f);
        }
    }
    void BasicAttackButton()
    {
        StartCoroutine(GameManager.Instance.EnemyBasicAttacks(EnemyRbody,GameManager.Instance.AttackerPosition.position,CombatManager.instance.PlayerAttackPoint(),AttackMovespeed));
    }
     void HeavyAttackButton()
    {
        StartCoroutine(GameManager.Instance.EnemyHeavyAttack(EnemyRbody,GameManager.Instance.AttackerPosition.position,CombatManager.instance.PlayerAttackPoint(),AttackMovespeed,anim));
    }
    public int AttackVal()
    {
        return Random.Range(1,3);
    }

    public void Attack()
    {
        switch(AttackVal())
        {
            case 1:
                BasicAttackButton();
                break;
            case 2:
                HeavyAttackButton();
                break;
        }
    }
    void Start()
    {
        CurrentHealth = MaxHealth;
    }
    public void DebugMessage(string msg)
    {
        Debug.Log(msg);
    }
}
