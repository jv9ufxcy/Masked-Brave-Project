using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawn : MonoBehaviour, ISpawnable
{
    public LayerMask defaultLayer, hiddenLayer;
    private HealthManager enemyHealth;
    private CharacterObject character;
    private EnemySpawner eSpawner;
    public bool IsSpawned, isKilled = false;
    private Vector3 spawnPos;
    public int spawnFXIndex = 13;
    private Transform container;
    public enum SpawnState {Despawned, Spawned, Killed };
    public SpawnState currentState;
    public static EnemySpawn GetClosestEnemy(Vector3 position, float maxRange)
    {
        EnemySpawn closest = null;
        foreach (EnemySpawn enemy in enemyList)
        {
            if (enemy != null&&enemy.IsAlive()&&enemy.currentState==EnemySpawn.SpawnState.Spawned)
            {
                if (Vector3.Distance(position, enemy.transform.position) <= maxRange)
                {
                    if (closest == null)
                    {
                        closest = enemy;
                    }
                    else
                    {
                        if (Vector3.Distance(position, enemy.transform.position) < Vector3.Distance(position, closest.transform.position))
                        {
                            closest = enemy;
                        }
                    }
                }
            }
        }
        return closest;
    }
    private static List<EnemySpawn> enemyList = new List<EnemySpawn>();

    public Vector3 SpawnPos { get => spawnPos; set => spawnPos = value; }

    private void Awake()
    {
        enemyList.Add(this);
        character = GetComponent<CharacterObject>();
        enemyHealth = GetComponent<HealthManager>();
        SpawnPos = transform.position;
        container = transform.parent;

    }
    // Start is called before the first frame update
    void Start()
    {
        eSpawner = EnemySpawner.spawnerInstance;
        //if (defaultLayer == 0)
        //{
        //    defaultLayer = gameObject.layer;
        //}
        if (currentState != EnemySpawn.SpawnState.Spawned && !(character.controlType==CharacterObject.ControlType.PLAYER || character.controlType == CharacterObject.ControlType.OBJECT || character.controlType == CharacterObject.ControlType.DUMMY))
        {
            HideCharacter();
        }
        
    }

    private void HideCharacter()
    {
        character.character.gameObject.SetActive(false);
        gameObject.layer = (int)Mathf.Log(hiddenLayer.value, 2);
    }
    private void ShowCharacter()
    {
        character.character.gameObject.SetActive(true);
        gameObject.layer = (int)Mathf.Log(defaultLayer.value, 2);
    }
    public void ShowCharacterCutscene()
    {
        character.character.gameObject.SetActive(true);
        character.FacePlayer();
        character.OnObjectSpawn();
    }

    private void Update()
    {
        //if (!IsAlive()&&IsSpawned==true)
        //{
        //    IsSpawned = false;
        //}
    }
    public void RespawnPrep()
    {
        if (enemyHealth == null)
            enemyHealth = GetComponent<HealthManager>();
        enemyHealth.SetMaxHealth();
        enemyHealth.IsDead = false;
        enemyHealth.isDesperation = false;
        SpawnStateSwitch(1);
        Debug.Log("62: "+gameObject.name);
        //isKilled = false;
    }
    public void SpawnStateSwitch(int index)
    {
        switch (index)
        {
            case 0:
                currentState = SpawnState.Despawned;
                break;
            case 1:
                currentState = SpawnState.Spawned;
                break;
            case 2:
                currentState = SpawnState.Killed;
                break;
        }
        //Debug.Log("SpawnState: "+currentState.ToString());
    }
    public void Spawn(int type)
    {
        ShowCharacter();

        //if (enemyHealth==null)
        //    enemyHealth = GetComponent<HealthManager>();
        //if (character==null)
        //    character = GetComponent<CharacterObject>();
        enemyHealth.SetMaxHealth();
        enemyHealth.IsDead=false;
        IsSpawned = true;
        SpawnStateSwitch(1);
        switch (type)
        {
            case 0://Enemy
                character.OnEnemySpawn();
                break;
            case 1://Boss
                character.OnBossSpawn();
                enemyHealth.ShowHealth();
                break;
            case 2://Crate
                character.OnObjectSpawn();
                break;
            case 3://Dummy
                character.OnDummySpawn();
                break;
        }
        container = transform.parent;
        transform.SetParent(null);
        transform.position = SpawnPos;
    }
    public void Kill()
    {
        //if (eSpawner!=null)
        //{
        //    //eSpawner.RemoveEnemyFromList(this);
        //}
        SpawnStateSwitch(2);
        
        DeSpawn();
    }
    public void DeSpawn()
    {
        if (character != null)
        {
            character.OnDeSpawn();
            HideCharacter();
            enemyHealth.SetMaxHealth();
            enemyHealth.IsDead = true;
            enemyHealth.isDesperation = false;
        }
        //IsSpawned = false;
        if (currentState == SpawnState.Spawned)
        {
            SpawnStateSwitch(0);
        }
            //transform.SetParent(null);
            transform.position = SpawnPos;
        transform.SetParent(container);
    }
    public bool IsAlive()
    {
        return !enemyHealth.IsDead;
    }
}
