using UnityEngine;

[CreateAssetMenu(fileName = "PlayerData", menuName = "Scriptable Objects/PlayerData")]
public class PlayerData : ScriptableObject
{
    [Header("HealthSystem")]
    public float CurrentHealth;
    public float MaxHealth = 200;
    
    [Header("Movement Values")]
    public float moveSpeed = 5f;
    public float jumpForce = 5f;
    public float AttackMovespeed = 2;

    [Header("Physics Values")]
    public float airMultiplier;
     public float groundDrag = 5f;
    public float airDrag = 0f;

    [Header("Ground Check")]
    public LayerMask groundLayer;
    public float groundCheckRadius;
    public bool IsGrounded;

    [Header("Cam Sensitivity")]
    public float camSensitivity = 2f;

    [Header ("Combat Values")]
    public bool Incombat = false;
    public LayerMask EnemyLayer;
    public GameObject RockPrefab;

    public bool combatspawn;
}
