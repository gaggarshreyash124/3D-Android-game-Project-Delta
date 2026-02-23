using System.Collections;
using Unity.Cinemachine;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Playables;

public class PlayerController : MonoBehaviour,Idamagable
{
#region Defined
    Rigidbody Rbody;
    PlayerInputHandler Inputs;
    Animator anim;
#endregion
    public PlayerData Data;
    public Transform GroundCheckPosition;
    public Transform AttackPoint;
    public CinemachineCamera FollowCam;
    public CinemachineCamera TurnBasedCam;
    public int Keys;

    public GameObject KeyUI;
    public GameObject DoorUI;
    public GameObject PlayerMoveUI;
    public PlayableDirector startbattle;
    bool TouchedGround()
    {
        return Physics.CheckSphere(GroundCheckPosition.position,Data.groundCheckRadius,Data.groundLayer);
    }
    bool TouchedEnemy()
    {
        return Physics.CheckSphere(AttackPoint.position,3,Data.EnemyLayer);
    }

#region Unity Functions
    void Awake()
    {
        Rbody = GetComponent<Rigidbody>();
        Inputs = GetComponent<PlayerInputHandler>();
        anim = GetComponent<Animator>();
        Data.combatspawn = false;
        Data.Incombat = false;
    }

    void Start()
    {

        Data.CurrentHealth = Data.MaxHealth;
    }

    void Update()
    {
        if (TouchedGround() && !Data.IsGrounded)
        {
            Data.IsGrounded = true;
        }
        else if (!TouchedGround() && Data.IsGrounded)
        {
            Data.IsGrounded = false;
        }
        
        CombatManager.instance.HandleTargetSelection(Inputs.SetTarget);
    }
    public void CombatMode()
    {
            Data.Incombat = true;
            GameManager.Instance.startCombat(this.Rbody);
            FollowCam.Priority = 0;
            TurnBasedCam.Priority = 1;
            Rbody.useGravity = false;
            PlayerMoveUI.SetActive(false);
    }
    void FixedUpdate()
    {
        if (!Data.Incombat)
        {
            HandleMovement();
            ApplyDrag();
            LimitSpeed();
        }
    }
#endregion
    private void HandleMovement()
    {
        Vector2 input = Inputs.MoveInput;
        if (input.sqrMagnitude < 0.01f) return;

        Vector3 camForward = FollowCam.transform.forward;
        Vector3 camRight = FollowCam.transform.right;

        camForward.y = 0f;
        camRight.y = 0f;

        camForward.Normalize();
        camRight.Normalize();

        Vector3 moveDir = camForward * input.y + camRight * input.x;

        float multiplier = Data.IsGrounded ? 1f : Data.airMultiplier;

        Rbody.AddForce(moveDir * Data.moveSpeed * 10f * multiplier, ForceMode.Force);

        Quaternion targetRotation = Quaternion.LookRotation(moveDir);
        Rbody.MoveRotation(
            Quaternion.Slerp(Rbody.rotation, targetRotation, 10f * Time.fixedDeltaTime)
        );
    }

    private void LimitSpeed()
    {
        Vector3 flatVelocity = new Vector3(Rbody.linearVelocity.x, 0f, Rbody.linearVelocity.z);

        if (flatVelocity.magnitude <= Data.moveSpeed) return;

        Vector3 limited = flatVelocity.normalized * Data.moveSpeed;

        Rbody.linearVelocity = new Vector3( limited.x, Rbody.linearVelocity.y, limited.z);
    }

    private void ApplyDrag()
    {
        Rbody.linearDamping = Data.IsGrounded ? Data.groundDrag : Data.airDrag;
    }

    public void BasicAttackButton()
    {
        StartCoroutine(GameManager.Instance.BasicAttacks(Rbody,GameManager.Instance.PlayerPos.position,CombatManager.instance.EnemyAttackPoint(),Data.AttackMovespeed));
    }
    public void RockSmashButton()
    {
        StartCoroutine(GameManager.Instance.RockSmash(Rbody,GameManager.Instance.PlayerPos.position,CombatManager.instance.EnemyAttackPoint(),Data.AttackMovespeed,anim));
    }
    
    public void HeavyAttackButton()
    {
        StartCoroutine(GameManager.Instance.HeavyAttack(Rbody,GameManager.Instance.PlayerPos.position,CombatManager.instance.EnemyAttackPoint(),Data.AttackMovespeed,anim));
    }
    public void SpwanRock()
    {
        Instantiate(Data.RockPrefab,transform.position + Vector3.forward * 2,quaternion.identity);
    }

   public void TakeDamage(float Damage)
    {
        Data.CurrentHealth -= Damage;
        Debug.Log(Data.CurrentHealth);
        if (Data.CurrentHealth <= 0)
        {
            Debug.Log("Dead");
            GameManager.Instance.PlayerDead = true;
        }
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Keys"))
        {
            KeyUI.SetActive(true);
            Keys++;
            Destroy(other.gameObject);
        }
        if (other.gameObject.CompareTag("Door"))
        {
            if (Keys == 3)
            {
                Destroy(other.gameObject);
                startbattle.Play();
            }
            else if(Keys != 3)
            {
                DoorUI.SetActive(true);
            }
        }
    }
}
