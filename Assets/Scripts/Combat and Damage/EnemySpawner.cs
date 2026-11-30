using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public Transform enemyContainer;
    public EnemySpawn[] enemies;
    public List<EnemySpawn> soloEnemies = new List<EnemySpawn>();
    public List<EnemySpawn> killedEnemies = new List<EnemySpawn>();
    public Vector2 rand = new Vector2(0, 2);
    public Transform playerChar;
    private bool battleOn = false;
    public static EnemySpawner spawnerInstance;

    private void Awake()
    {
        if (spawnerInstance == null)
        {
            spawnerInstance = this;
            //DontDestroyOnLoad(spawnerInstance);
        }
        else
        {
            Destroy(gameObject);
            //Debug.LogError("More than one EnemyManager in the scene.");
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(SetPlayerCoRoutine());
        
    }
    private void FixedUpdate()
    {
        if (playerChar!=null)
        {
            this.transform.position = playerChar.transform.position;
        }
    }
    private IEnumerator SetPlayerCoRoutine()
    {
        yield return new WaitForFixedUpdate();
        SetPlayer();
    }
    public void SetPlayer()
    {
        playerChar = Camera.main.transform;
        AddEnemiesToList();
    }
    private void AddEnemiesToList()
    {
        foreach (Transform transform in enemyContainer)
        {
            EnemySpawn enemySpawn = transform.GetComponent<EnemySpawn>();
            if (enemySpawn != null)
                soloEnemies.Add(enemySpawn);
        }
    }
    public void RemoveEnemyFromList(EnemySpawn e)
    {
        if (soloEnemies.Contains(e))
        {
            soloEnemies.Remove(e);
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy")&&!battleOn)
        {
            EnemySpawn E = collision.gameObject.GetComponent<EnemySpawn>();
            if (soloEnemies.Contains(E)&&E.currentState == EnemySpawn.SpawnState.Despawned&&!killedEnemies.Contains(E))
            {
                if (!E.IsSpawned)
                {
                    SpawnEnemy(E);
                    //Debug.Log("Spawned: " + E.name);
                }
                else
                {
                    //ReturnEnemyAlive();
                    StartCoroutine(RespawnEvent(E));
                    //Debug.Log("ReSpawned: " + E.name);
                }
            }
        }
    }

    
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            EnemySpawn E = collision.gameObject.GetComponent<EnemySpawn>();
            if (soloEnemies.Contains(E))
            {
                DeSpawnEnemy(E);
                if (E.currentState==EnemySpawn.SpawnState.Killed&&!killedEnemies.Contains(E))
                {
                    killedEnemies.Add(E);
                    E.SpawnStateSwitch(2);
                }
                else
                    E.SpawnStateSwitch(0);
                //respawn = true;
            }
        }
    }
    public void ClearKillList(List<EnemySpawn> checkpointEnemies)
    {
        killedEnemies = new List<EnemySpawn>(checkpointEnemies);
        ReturnEnemyAlive();
    }
    public void SpawnEnemy(EnemySpawn enemy)
    {
        enemy.Spawn(0);
    }
    private void ReturnEnemyAlive()
    {
        foreach (EnemySpawn enemy in soloEnemies)
        {
            
            if (!killedEnemies.Contains(enemy))//if enemy was not saved in checkpoint, and was killed, revive them
            {
                
                if (enemy.currentState==EnemySpawn.SpawnState.Killed)
                {
                    enemy.RespawnPrep();
                }
                else
                    DeSpawnEnemy(enemy);

            }
            
        }
    }

    //bool respawn = false;
    private IEnumerator RespawnEvent(EnemySpawn enemy)
    {
        GameEngine.GlobalPrefabPosition(enemy.spawnFXIndex, enemy.SpawnPos, -1, -1);
        yield return new WaitForSeconds(1);
        enemy.Spawn(0);
    }

    public void DeSpawnEnemy(EnemySpawn enemy)
    {
        enemy.DeSpawn();
    }
    public void SetEnemyRoom(bool isInBattle)
    {
        battleOn = isInBattle;
        foreach (EnemySpawn enemy in soloEnemies)
        {
            enemy.DeSpawn();
        }
    }
}
