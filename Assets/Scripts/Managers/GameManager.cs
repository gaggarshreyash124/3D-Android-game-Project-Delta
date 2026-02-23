using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    //Position Variables
    public Transform EnemyPos1;
    public Transform EnemyPos2;
    public Transform EnemyPos3;
    public Transform EnemyPos4;
    Transform[] EnemyPositions;
    public Transform PlayerPos;
    public bool Enemy1Alive;
    public bool Enemy2Alive;
    public bool Enemy3Alive;
    public bool Enemy4Alive;
    [SerializeField] LayerMask EnemyLayer;
    //Target Variables
    public Transform currentTarget;
    public Transform AttackerPosition;
    EnemyController currentTargetScript;
    Dictionary<Transform, EnemyController> EnemyData = new Dictionary<Transform, EnemyController>();
    public PlayerController playerscript;
    public GameObject Enemy1;
    public bool turnended;
    public bool PlayerTurn;
    public bool EnemyTurn;
    public bool PlayerDead;
    public bool Win;
    public bool Lose;
    public GameObject PlayerCombatUI;
    public GameObject[] EnemySelectorButtons;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }
    void Start()
    {
        EnemyPositions = new Transform[] { EnemyPos1, EnemyPos2, EnemyPos3, EnemyPos4 };


    }



    void Update()
    {
        if (turnended && PlayerTurn)
        {
            PlayerTurn = false;
            turnended = false;
            EnemyTurn = true;
            PlayerCombatUI.SetActive(false);
            CheckWincodition();
            StartCoroutine(DelayedEnemyTurn());
        }
        else if (turnended && EnemyTurn)
        {
            turnended = false;
            EnemyTurn = false;
            PlayerTurn = true;
            CheckDeadEnemys();
            PlayerCombatUI.SetActive(true);
            CheckWincodition();
            if (EnemyData[currentTarget] == null && Win == false && Lose == false)
            {
                SetCombatTarget(GetRandomAliveTarget());
            }
        }
    }

    private IEnumerator DelayedEnemyTurn()
    {
        yield return new WaitForSeconds(1f);
        EnemyAttackerSelector();
    }
    public void CheckWincodition()
    {

        if (!Enemy1Alive && !Enemy2Alive && !Enemy3Alive && !Enemy4Alive)
        {
            SceneManager.LoadScene("Win");
        }
        else if (PlayerDead)
        {
            SceneManager.LoadScene("Lose");
        }
    }
    void FixedUpdate()
    {
        Vector3 Bounds = new Vector3(1, 1, 1);
        Collider[][] enemyOverlaps = new Collider[EnemyPositions.Length][];

        for (int i = 0; i < EnemyPositions.Length; i++)
        {
            enemyOverlaps[i] = Physics.OverlapBox(EnemyPositions[i].position, Bounds, Quaternion.identity, EnemyLayer);
            bool isHitting = enemyOverlaps[i].Length > 0;
            if (isHitting && enemyOverlaps[i][0].TryGetComponent(out EnemyController enemy))
            {
                EnemyData[EnemyPositions[i]] = enemy;
            }
        }

    }
    public void startCombat(Rigidbody playerposition)
    {
        PlayerDead = false;
        Win = false;
        Lose = false;
        Enemy1Alive = true;
        Enemy2Alive = true;
        Enemy3Alive = true;
        Enemy4Alive = true;
        PlayerTurn = true;
        PlayerCombatUI.SetActive(true);
        playerposition.linearVelocity = new Vector3(0, 0, 0);
        playerposition.MovePosition(PlayerPos.position);

        for (int i = 0; i < EnemyPositions.Length; i++)
        {
            Instantiate(Enemy1, EnemyPositions[i].position, Quaternion.identity);
        }
        currentTarget = EnemyPositions[0];
        StartCoroutine(SetTargetDelayed(0.5f));
    }

    private IEnumerator SetTargetDelayed(float delay)
    {
        yield return new WaitForSeconds(delay);
        currentTargetScript = EnemyData[EnemyPositions[0]];
    }
    public void EnemyAttackerSelector()
    {
        int randomNumber = Random.Range(1, 5);
        AttackerPosition = null;

        switch (randomNumber)
        {
            case 1:
            if (!Enemy1Alive) break;
            AttackerPosition = EnemyPositions[0];
            break;
            case 2:
            if (!Enemy2Alive) break;
            AttackerPosition = EnemyPositions[1];
            break;
            case 3:
            if (!Enemy3Alive) break;
            AttackerPosition = EnemyPositions[2];
            break;
            case 4:
            if (!Enemy4Alive) break;
            AttackerPosition = EnemyPositions[3];
            break;
        }

        if (AttackerPosition == null)
        {
            EnemyAttackerSelector();
            return;
        }

        Vector3 bounds = new Vector3(1f, 1f, 1f);
        Collider[] hits = Physics.OverlapBox(AttackerPosition.position, bounds, Quaternion.identity, EnemyLayer);

        foreach (Collider col in hits)
        {
            if (col.TryGetComponent(out EnemyController enemy))
            {
            enemy.Attack();
            return;
            }
        }
        CheckDeadEnemys();
        CheckWincodition();
        StartCoroutine(DelayedEnemyTurn());
    }
    public void SetCombatTarget(Transform newTarget)
    {
        if (newTarget == null) return;

        currentTarget = newTarget;
        currentTargetScript = EnemyData[newTarget];
        Debug.Log($"Target Set: {currentTarget.name}");
    }
    private Transform GetRandomAliveTarget()
    {
        List<Transform> aliveTargets = new List<Transform>();

        if (Enemy1Alive) aliveTargets.Add(EnemyPositions[0]);
        if (Enemy2Alive) aliveTargets.Add(EnemyPositions[1]);
        if (Enemy3Alive) aliveTargets.Add(EnemyPositions[2]);
        if (Enemy4Alive) aliveTargets.Add(EnemyPositions[3]);

        return aliveTargets.Count > 0 ? aliveTargets[Random.Range(0, aliveTargets.Count)] : null;
    }
    public IEnumerator BasicAttacks(Rigidbody Rbody, Vector3 Attacker, Vector3 Target, float AttackMovespeed)
    {
        Debug.Log("performed");
        yield return CombatManager.instance.MoveOverTime(Rbody, Attacker, Target, AttackMovespeed);
        currentTargetScript.TakeDamage(10f);
        yield return new WaitForSeconds(.2f);
        yield return CombatManager.instance.MoveOverTime(Rbody, Target, Attacker, AttackMovespeed);
        turnended = true;
    }

    public IEnumerator RockSmash(Rigidbody Rbody, Vector3 Attacker, Vector3 Target, float AttackMovespeed, Animator Anim)
    {
        yield return CombatManager.instance.MoveOverTime(Rbody, Attacker, Target, AttackMovespeed);
        yield return new WaitForSeconds(.2f);
        yield return CombatManager.instance.MoveOverTime(Rbody, Target, Target + Vector3.up * 10, AttackMovespeed);
        Anim.SetTrigger("RockSmash");
        yield return new WaitForSeconds(.7f);
        currentTargetScript.TakeDamage(35f);
        yield return CombatManager.instance.MoveOverTime(Rbody, Target + Vector3.up * 10, Target, AttackMovespeed);
        yield return new WaitForSeconds(.2f);
        yield return CombatManager.instance.MoveOverTime(Rbody, Target, Attacker, AttackMovespeed);
        turnended = true;
    }
    public IEnumerator HeavyAttack(Rigidbody Rbody, Vector3 Attacker, Vector3 Target, float AttackMovespeed, Animator Anim)
    {
        yield return CombatManager.instance.MoveOverTime(Rbody, Attacker, Target, AttackMovespeed);
        yield return new WaitForSeconds(.2f);
        Anim.SetTrigger("Heavy");
        yield return new WaitForSeconds(.1f);
        currentTargetScript.TakeDamage(5f);
        yield return new WaitForSeconds(.1f);
        currentTargetScript.TakeDamage(7f);
        yield return new WaitForSeconds(.1f);
        currentTargetScript.TakeDamage(12f);
        yield return new WaitForSeconds(1.5f);
        yield return CombatManager.instance.MoveOverTime(Rbody, Target, Attacker, AttackMovespeed);
        turnended = true;
    }
    public void CheckDeadEnemys()
    {
        if (EnemyData[EnemyPos1] == null && Enemy1Alive)
        {
            Enemy1Alive = false;
            EnemySelectorButtons[0].SetActive(false);
            Debug.Log("Enemy1 Dead");
            
        }
        if (EnemyData[EnemyPos2] == null && Enemy2Alive)
        {
            Enemy2Alive = false;
            Debug.Log("Enemy2 Dead");
            EnemySelectorButtons[1].SetActive(false);
            
        }
        if (EnemyData[EnemyPos3] == null && Enemy3Alive)
        {
            Enemy3Alive = false;
            Debug.Log("Enemy3 Dead");
            EnemySelectorButtons[2].SetActive(false);
            
        }
        if (EnemyData[EnemyPos4] == null && Enemy4Alive)
        {
            Enemy4Alive = false;
            Debug.Log("Enemy4 Dead");
            EnemySelectorButtons[3].SetActive(false);
            
        }
    }
    public IEnumerator EnemyBasicAttacks(Rigidbody Rbody, Vector3 Attacker, Vector3 Target, float AttackMovespeed)
    {
        Debug.Log("performed");
        yield return CombatManager.instance.MoveOverTime(Rbody, Attacker, Target, AttackMovespeed);
        playerscript.TakeDamage(10f);
        yield return new WaitForSeconds(.2f);
        yield return CombatManager.instance.MoveOverTime(Rbody, Target, Attacker, AttackMovespeed);
        turnended = true;
    }
    public IEnumerator EnemyHeavyAttack(Rigidbody Rbody, Vector3 Attacker, Vector3 Target, float AttackMovespeed, Animator Anim)
    {
        yield return CombatManager.instance.MoveOverTime(Rbody, Attacker, Target, AttackMovespeed);
        yield return new WaitForSeconds(.2f);
        Anim.SetTrigger("Heavy");
        yield return new WaitForSeconds(.1f);
        playerscript.TakeDamage(5f);
        yield return new WaitForSeconds(.1f);
        playerscript.TakeDamage(7f);
        yield return new WaitForSeconds(.1f);
        playerscript.TakeDamage(12f);
        yield return new WaitForSeconds(1.5f);
        yield return CombatManager.instance.MoveOverTime(Rbody, Target, Attacker, AttackMovespeed);
        turnended = true;
    }


}
public interface Idamagable
{
    public void TakeDamage(float Damage);
}