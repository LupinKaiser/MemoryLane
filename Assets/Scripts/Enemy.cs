using System.Collections;
using System.Collections.Generic;
using System.Xml.Schema;
using UnityEngine;


public class Enemy
{
    public EnemyBase Base { get; set; }
    public int Level { get; set; }

    public int currentHP { get; set; }

    public int Damage { get; set; }

    public int Defense { get; set; }

    public int MaxHP { get; set; }

    public EnemyBase.EmoType EmoType { get; set; }

    public List<Move> Moves { get; set; }
    public bool IsFainted { get; internal set; }

    [SerializeField] BattleDialogBox dialogBox;

    static public int AngerCounter = 0;
    static public int SadnessCounter = 0;
    static public int JoyCounter = 0;
    static public int LoveCounter = 0;
    static public int FearCounter = 0;
    static public int SurpriseCounter = 0;

    bool hasBoosted = false;
    string LastPlayerMove = "None";
    int turnCount = 0;

    public Enemy(BattleDialogBox dialogBox)
    {
        this.dialogBox = dialogBox;
    }

    public Enemy(EnemyBase pBase, int pLevel)
    {
        Base = pBase;
        Level = pLevel;
        currentHP = pBase.health;
        MaxHP = pBase.maxHealth;
        Damage = pBase.Anger;
        Defense = pBase.defense;
        EmoType = pBase.Type;
        IsFainted = false;


        // Generate Moves
        Moves = new List<Move>();
        foreach (var move in Base.LearnableMoves)
        {
            Moves.Add(new Move(move.Base));
        }
    }

    public bool TakeDamage(Move move, Enemy attacker)
    {

        int rawDamage = Mathf.Max(0, attacker.Damage - Defense);
        if (move.Base.name == "Attack")
        {
            if(attacker.Base.name == "Player")
            {
                AngerCounter += 1;
                attacker.LastPlayerMove = "Attack";
            }
            if (move.Base.Type == EnemyBase.EmoType.Anger && EmoType == EnemyBase.EmoType.Fear)
            {
                //dialogBox.TypeDialog("Super effective");

                Debug.Log("Super Effective!");
               
                currentHP -= rawDamage * 2;
                AudioManager.Instance.Play(AudioManager.SoundType.TestSound);

            }
            else
            {
                currentHP -= rawDamage;
                AudioManager.Instance.Play(AudioManager.SoundType.TestSound);
            }
               
        }
        if (move.Base.name == "Boost")
        {
            if (attacker.Base.name == "Player")
            {
                JoyCounter += 1;
                attacker.LastPlayerMove = "Boost";
            }
            attacker.Damage += attacker.Base.Joy;
            AudioManager.Instance.Play(AudioManager.SoundType.TestSound);

        }
        if(move.Base.name == "Protect")
        {
            if (attacker.Base.name == "Player")
            {
                SadnessCounter += 1;
                attacker.LastPlayerMove = "Protect";
            }
            attacker.Defense += attacker.Base.Sadness;
            AudioManager.Instance.Play(AudioManager.SoundType.TestSound);

        }
        if (move.Base.name == "Weaken")
        {
            if (attacker.Base.name == "Player")
            {
                FearCounter += 1;
                attacker.LastPlayerMove = "Weaken";
            }
            Damage -= attacker.Base.Fear;
            AudioManager.Instance.Play(AudioManager.SoundType.TestSound);

        }
        if(move.Base.name == "Heal")
        {
            if (attacker.Base.name == "Player")
            {
                LoveCounter += 1;
                attacker.LastPlayerMove = "Heal";
            }
            attacker.currentHP = Mathf.Min(attacker.MaxHP, attacker.currentHP + attacker.Base.Love);
            Debug.Log(attacker.currentHP);
            AudioManager.Instance.Play(AudioManager.SoundType.TestSound);
        }
        if(move.Base.name == "Debuff")
        {
            if (attacker.Base.name == "Player")
            {
                SurpriseCounter += 1;
                attacker.LastPlayerMove = "Debuff";
            }
            Defense -= attacker.Base.Surprise;
            AudioManager.Instance.Play(AudioManager.SoundType.TestSound);

        }

        if (currentHP <= 0)
        {
            currentHP = 0;
            IsFainted = true;
            return true;
        }

        return false;
    }

    public Move ChooseMove(Enemy player)
    {
        switch (Base.AIType)
        {
            case EnemyBase.EnemyAIType.Fury:
                return FuryMoves();
            case EnemyBase.EnemyAIType.Amusement:
                return AmusementPattern();
            case EnemyBase.EnemyAIType.Boredom:
                return BoredomPattern();
            case EnemyBase.EnemyAIType.Awe:
                return AwePattern();
            case EnemyBase.EnemyAIType.Adoration:
                return AdorationPattern();
            case EnemyBase.EnemyAIType.Confusion:
                return ConfusionPattern();
            case EnemyBase.EnemyAIType.Disgust:
                return DisgustPattern();
            case EnemyBase.EnemyAIType.Envy:
                return EnvyPattern();
            case EnemyBase.EnemyAIType.Entrancement:
                return EntrancementPattern();
            case EnemyBase.EnemyAIType.Nostalgia:
                return GetRandomMove();
            case EnemyBase.EnemyAIType.Ire:
                return IrePattern();
            case EnemyBase.EnemyAIType.Frighten:
                return FrightenPattern();
            case EnemyBase.EnemyAIType.FinalBoss:
                return FinalBossPattern(player);
            default:
                return GetRandomMove();
        }
    }

    // Helper to safely find a move by name or fall back to a random move
    Move GetMoveByName(string moveName)
    {
        Move found = Moves.Find(m => m.Base.Name == moveName || m.Base.name == moveName);
        return found ?? GetRandomMove();
    }

    public Move GetRandomMove()
    {
        int r = Random.Range(0, Moves.Count);
        return Moves[r];
    }

    // Fury: Boost once, then Attack
    Move FuryMoves()
    {
        if (!hasBoosted)
        {
            Move boost = Moves.Find(m => m.Base.Name == "Boost" || m.Base.name == "Boost");
            if (boost != null)
            {
                hasBoosted = true;
                return boost;
            }
        }
        return GetMoveByName("Attack");
    }

    // Amusement: Boost twice, then Attack (Repeated)
    Move AmusementPattern()
    {
        int step = turnCount % 3;
        turnCount++;

        if (step == 0 || step == 1)
            return GetMoveByName("Boost");
        else
            return GetMoveByName("Attack");
    }

    // Boredom: Attack, then Protect (Repeated)
    Move BoredomPattern()
    {
        int step = turnCount % 2;
        turnCount++;

        return (step == 0) ? GetMoveByName("Attack") : GetMoveByName("Protect");
    }

    // Awe: Only uses Attack
    Move AwePattern()
    {
        return GetMoveByName("Attack");
    }

    // Adoration: Attack, then Heal twice (Repeated)
    Move AdorationPattern()
    {
        int step = turnCount % 3;
        turnCount++;

        if (step == 0)
            return GetMoveByName("Attack");
        else
            return GetMoveByName("Heal");
    }

    // Confusion: Debuff, then Weaken (Repeated)
    Move ConfusionPattern()
    {
        int step = turnCount % 2;
        turnCount++;

        return (step == 0) ? GetMoveByName("Debuff") : GetMoveByName("Weaken");
    }

    // Disgust: Protect, then Weaken (Repeated)
    Move DisgustPattern()
    {
        int step = turnCount % 2;
        turnCount++;

        return (step == 0) ? GetMoveByName("Protect") : GetMoveByName("Weaken");
    }

    // Envy: Attack, then Heal (Repeated)
    Move EnvyPattern()
    {
        int step = turnCount % 2;
        turnCount++;

        return (step == 0) ? GetMoveByName("Attack") : GetMoveByName("Heal");
    }

    // Entrancement: Debuff, then Attack (Repeated)
    Move EntrancementPattern()
    {
        int step = turnCount % 2;
        turnCount++;

        return (step == 0) ? GetMoveByName("Debuff") : GetMoveByName("Attack");
    }

    // Ire: Weaken once, then Attack for the rest of its turns
    Move IrePattern()
    {
        if (turnCount == 0)
        {
            turnCount++;
            return GetMoveByName("Weaken");
        }
        return GetMoveByName("Attack");
    }

    // Frighten: Only uses Weaken
    Move FrightenPattern()
    {
        return GetMoveByName("Weaken");
    }

    // Final Boss: 50% chance to mirror the player's last move, 50% chance for a random action
    Move FinalBossPattern(Enemy player)
    {
        string moveToMirror = (player != null && player.LastPlayerMove != "None")
            ? player.LastPlayerMove
            : LastPlayerMove;

        bool shouldMirror = Random.value > 0.5f;

        if (shouldMirror && moveToMirror != "None")
        {
            return GetMoveByName(moveToMirror);
        }

        return GetRandomMove();
    }
}

  

