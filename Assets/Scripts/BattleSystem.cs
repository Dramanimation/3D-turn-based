using System.Collections;
using UnityEditor;
using UnityEngine;

public enum BattleState { START, PLAYERTURN, ENEMYTURN, WON, LOST}

public class BattleSystem : MonoBehaviour
{

    public GameObject playerPrefab;
    public GameObject enemyPrefab;

    public Transform playerBattleStation;
    public Transform enemyBattleStation;

    CharSet playerCharSet;
    CharSet enemyCharSet;
        

    public BattleState state;

     void Start(){

        state = BattleState.START;
        StartCoroutine(SetupBattle());
    }

    IEnumerator SetupBattle()
    {
        //GO stands for Game Object  (group of components make a game object)
        GameObject playerGO = Instantiate(playerPrefab, playerBattleStation);
        playerCharSet = playerGO.GetComponent<CharSet>();

        GameObject enemyGO = Instantiate(enemyPrefab, enemyBattleStation);
        enemyCharSet = enemyGO.GetComponent<CharSet>();

        Debug.Log("Battle Started");

        yield return new WaitForSeconds(2f);

        PlayerTurn(); 
    }

    void PlayerTurn()
    {
        state = BattleState.PLAYERTURN;
        Debug.Log("player turn");

        //if button press x then PlayerATTACK

    }

    public void OnAttackButton()
    {
        if (state != BattleState.PLAYERTURN)
            return;

        StartCoroutine(PlayerAttack());

    }

    public void OnFleeButton()
    {
        Debug.Log("You are NOT a man... lady boy");
        EnemyTurn();
    }

    public void OnHealButton()
    {
        Debug.Log("before heal: " + playerCharSet.currHp);
        playerCharSet.currHp += 5;
        Debug.Log("after heal: " + playerCharSet.currHp);

        if (playerCharSet.currHp > playerCharSet.maxHp)
        {
            playerCharSet.currHp = playerCharSet.maxHp;
        }
        Debug.Log("Final hp: " + playerCharSet.currHp);

        EnemyTurn();
    }

    IEnumerator PlayerAttack()
    {
        //dmg enemy
        bool isDead = enemyCharSet.TakeDmg(playerCharSet.dmg);

        Debug.Log("Attack was successful");

         yield return new WaitForSeconds(.2f);

        //check if enemy dead
        if (isDead)
        {
            state = BattleState.WON;
            Debug.Log("YOU WON!!!");
        }
        else
        {
            //change state on what happened
            EnemyTurn();
        }
    }

    void EnemyTurn()
    {
         state = BattleState.ENEMYTURN;

        Debug.Log("enemy turn");

        bool isDead = playerCharSet.TakeDmg(enemyCharSet.dmg);
        Debug.Log("enemy ATTACKS!");
        if (isDead)
        {
            Debug.Log("YOU LOST");
            state = BattleState.LOST;
        }
        else
        {
            //change state on what happened
            PlayerTurn();
        }
    }
}
