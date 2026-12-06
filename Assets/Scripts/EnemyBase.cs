using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "EnemyBase", menuName = "Scriptable Objects/EnemyBase")]
public class EnemyBase : ScriptableObject
{
   
    [SerializeField] public Sprite Sprite;

    [SerializeField] EmoType type;

    public string Unitname;
    [SerializeField] public int Level;

    [SerializeField] public int health;
    [SerializeField] public int maxHealth;
    [SerializeField] public int damage;
    [SerializeField] public int defense;

    [SerializeField]
    public int anger = 0;
    public int sadness = 0;
    public int joy = 0;
    public int love = 0;
    public int fear = 0;
    public int surprise = 0;

    public enum EnemyAIType
    {
        Confusion,     
        Fury,
        Amusement,
        Boredom,
        Awe,
        Adoration,
        Disgust,
        Envy,
        Entrancement,
        Nostalgia,
        Ire,
        Frighten,
        FinalBoss
    }

    // Inside your EnemyBase class:
    [SerializeField] EnemyAIType aiType;
    public EnemyAIType AIType => aiType;

    [SerializeField] List<LearnableMove> learnableMoves;


    public enum EmoType
    {
        Anger,
        Sadness,
        Love,
        Joy,
        Fear,
        Surprise,
        None
    }

    public string Name
    {
        get { return Unitname; }
    }

    public Sprite BackSprite
    {
        get { return Sprite; }
    }

    public int MaxHp
    {
        get { return maxHealth; }
    }

    public int Damage
    {
        get { return damage; }
    }

    public int Defense
    { 
        get { return defense; } 
    }

    public EmoType Type
    {
        get { return type; }
    }

    public List<LearnableMove> LearnableMoves
    {
        get { return learnableMoves; }
    }

    public int Anger
    {
        get { return anger; }
    }

    public int Sadness
    {
        get { return sadness; }
    }

    public int Joy
    {
        get { return joy; }
    }

    public int Love
    {
        get { return love; }
    }

    public int Fear
    {
        get { return fear; }
    }
    public int Surprise
    {
        get { return surprise; }
    }

    [System.Serializable]
    public class LearnableMove
    {
        [SerializeField] MoveBase moveBase;
        [SerializeField] EmoType moveType;
        [SerializeField] int level;

        public MoveBase Base
        {
            get { return moveBase; }
        }

        public int Level
        {
            get { return level; }
        }

        public EmoType EmoType 
        { 
            get { return moveType; }
        }

    }
}
