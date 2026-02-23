using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class CombatManager
{
    public static CombatManager instance = new CombatManager();
    private float lastTargetSetTime;
    private float targetSetCooldown = 1.5f;
    public bool hitplayer = false;
    public IEnumerator MoveOverTime(Rigidbody rb, Vector3 from, Vector3 to, float speed)
    {
        float elapsed = 0f;

        while (elapsed < 1f)
        {
            elapsed += Time.deltaTime * speed;
            rb.MovePosition(Vector3.Lerp(from, to, elapsed));
            yield return null;
        }
        rb.MovePosition(to);
    }
    public void HandleTargetSelection(Vector2 SelectionInput)
    {
        if (Time.time - lastTargetSetTime < targetSetCooldown) return;

        

        if (SelectionInput == Vector2.up)
            SetTarget(GameManager.Instance.EnemyPos1);

        else if (SelectionInput == Vector2.down)
            SetTarget(GameManager.Instance.EnemyPos2);

        else if (SelectionInput == Vector2.left)
            SetTarget(GameManager.Instance.EnemyPos3);

        else if (SelectionInput == Vector2.right)
            SetTarget(GameManager.Instance.EnemyPos4);
    }
    public void SetTarget(Transform target) 
    {
        GameManager.Instance.SetCombatTarget(target);
        lastTargetSetTime = Time.time;
    }
    
    public Vector3 EnemyAttackPoint()
    {
        return new Vector3( GameManager.Instance.currentTarget.position.x, GameManager.Instance.currentTarget.position.y, GameManager.Instance.currentTarget.position.z - 2f);
    }

    public Vector3 PlayerAttackPoint()
    {
        return new Vector3( GameManager.Instance.PlayerPos.position.x, GameManager.Instance.PlayerPos.position.y, GameManager.Instance.PlayerPos.position.z + 2f);
    }
}
