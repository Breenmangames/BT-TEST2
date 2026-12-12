using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    
    private EnemyController[] enemies;

    
    public EnemyStructure[] allEnemies;
    
    
    private List<int> enemyIndexes;

    BoxCollider boxCollider;

    [Header("Main AI Loop - Settings")]
    private Coroutine AI_Loop_Coroutine;

    public int aliveEnemyCount;
    void Start()
    {
        enemies = GetComponentsInChildren<EnemyController>();
        
        boxCollider = GetComponent<BoxCollider>();

        allEnemies = new EnemyStructure[enemies.Length];

        for (int i = 0; i < allEnemies.Length; i++)
        {
            allEnemies[i].enemyScript = enemies[i];
            allEnemies[i].enemyAvailability = true;
        }

        StartAI();
    }

    public void StartAI()
    {
        AI_Loop_Coroutine = StartCoroutine(AI_Loop(null));
    }

    IEnumerator AI_Loop(EnemyController enemy)
    {
        while (AliveEnemyCount() > 0)
        {
            yield return new WaitForSeconds(Random.Range(.5f, 1.5f));

            EnemyController attackingEnemy = RandomEnemyExcludingOne(enemy);

            if (attackingEnemy == null)
                attackingEnemy = RandomEnemy();

            if (!IsAvailable(attackingEnemy))
                continue;

            yield return new WaitUntil(() => !IsAvailable(attackingEnemy) || !attackingEnemy.IsRetreating());
            if (!IsAvailable(attackingEnemy))
                continue;

            yield return new WaitUntil(() => !IsAvailable(attackingEnemy) || !attackingEnemy.IsLockedTarget());
            if (!IsAvailable(attackingEnemy))
                continue;

            yield return new WaitUntil(() => !IsAvailable(attackingEnemy) || !attackingEnemy.IsStunned());
            if (!IsAvailable(attackingEnemy))
                continue;

            attackingEnemy.SetAttack();
            yield return new WaitUntil(() => !IsAvailable(attackingEnemy) || !attackingEnemy.IsPreparingAttack());

            if (!IsAvailable(attackingEnemy))
                continue;

            attackingEnemy.SetRetreat();
            enemy = attackingEnemy;
            yield return new WaitForSeconds(Random.Range(0, .5f));
        }
    }

    bool IsAvailable(EnemyController enemy)
    {
        return enemy != null && enemy.isActiveAndEnabled;
    }

    public EnemyController RandomEnemy()
    {
        enemyIndexes = new List<int>();

        for (int i = 0; i < allEnemies.Length; i++)
        {
            if (allEnemies[i].enemyAvailability)
                enemyIndexes.Add(i);
        }

        if (enemyIndexes.Count == 0)
            return null;

        EnemyController randomEnemy;
        int randomIndex = Random.Range(0, enemyIndexes.Count);
        randomEnemy = allEnemies[enemyIndexes[randomIndex]].enemyScript;

        return randomEnemy;
    }

    public EnemyController RandomEnemyExcludingOne(EnemyController exclude)
    {
        enemyIndexes = new List<int>();

        for (int i = 0; i < allEnemies.Length; i++)
        {
            if (allEnemies[i].enemyAvailability && allEnemies[i].enemyScript != exclude)
                enemyIndexes.Add(i);
        }

        if (enemyIndexes.Count == 0)
            return null;

        EnemyController randomEnemy;
        int randomIndex = Random.Range(0, enemyIndexes.Count);
        randomEnemy = allEnemies[enemyIndexes[randomIndex]].enemyScript;

        return randomEnemy;
    }

    public int AvailableEnemyCount()
    {
        int count = 0;
        for (int i = 0; i < allEnemies.Length; i++)
        {
            if (allEnemies[i].enemyAvailability)
                count++;
        }
        return count;
    }

    public bool AnEnemyIsPreparingAttack()
    {
        foreach (EnemyStructure enemyStruct in allEnemies)
        {
            if (enemyStruct.enemyScript.IsPreparingAttack())
            {
                return true;
            }
        }
        return false;
    }


    public int AliveEnemyCount()
    {
        int count = 0;
        for (int i = 0; i < allEnemies.Length; i++)
        {

            if (allEnemies[i].enemyScript != null && allEnemies[i].enemyScript.isActiveAndEnabled)
            {
                count++;
            }
            if (allEnemies[i].enemyScript.isActiveAndEnabled)
            {
                count++;
            }
        }
      
        aliveEnemyCount = count;
        return count;
    }

    public void SetEnemyAvailiability(EnemyController enemy, bool state)
    {
        for (int i = 0; i < allEnemies.Length; i++)
        {
            if (allEnemies[i].enemyScript == enemy)
                allEnemies[i].enemyAvailability = state;
        }

        if (FindFirstObjectByType<EnemyDetector>().CurrentTarget() == enemy)
            FindFirstObjectByType<EnemyDetector>().SetCurrentTarget(null);
    }


}

