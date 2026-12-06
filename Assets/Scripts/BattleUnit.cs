using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BattleUnit : MonoBehaviour
{
    [SerializeField] EnemyBase _base;
    [SerializeField] int level;
    [SerializeField] bool isPlayerUnit;

   
    public Enemy Enemy;

    // Call this for the player (uses Inspector values)
    public void Setup()
    {
        Enemy = new Enemy(_base, level);
        // Set sprite/UI here as you normally do
    }

    // Overload: Call this for enemies pulled from your pool
    public void Setup(EnemyBase enemyBase, int enemyLevel)
    {
        _base = enemyBase;
        level = enemyLevel;
        Setup();
    }
}
