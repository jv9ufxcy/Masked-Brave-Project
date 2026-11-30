using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using TMPro;
using DG.Tweening;
using System;

public class BattleSystem : MonoBehaviour
{
    public UnityEvent OnBattleStarted;
    public UnityEvent OnBattleEnded;

    [SerializeField] private TextMeshProUGUI numOfEnemies, battleFightText;
    [SerializeField] private RectTransform enemyCounter;
    [SerializeField] private Vector2 restingLocation, startingLocation, midScreen;
    private Image enemyIcon;
    [SerializeField] private string battleStartText = "TATAKAE!", battleEndText = "FINISH!", battleStartAudio = "Enemy/Spawn", battleEndAudio = "Cutscene/Sword Brandish";
    [SerializeField] private int spawnIndex;
    public int activeWaveCount;
    [SerializeField] private float activeWaveTime = 2;
    private enum State { Idle, Active, Conclusion }
    [SerializeField] private State battleState;
    [SerializeField] Wave[] waveArray;
    [SerializeField] GameObject collTrigger;
    [SerializeField] GameObject[] bossDoors;
    private enum BattleStyle { Enemies, Floors };
    [SerializeField] private BattleStyle battleStyle;
    private List<Wave> activeWaveList;
    private List<EnemySpawn> enemySpawnList= new List<EnemySpawn>();
    private AudioManager audioManager;
    private MusicManager musicManager;
    //[FMODUnity.EventRef(MigrateTo = "<fieldname>")]
    public FMODUnity.EventReference battleTheme, stageTheme;
    // Start is called before the first frame update

    void Start()
    {
        battleFightText.DOColor(Color.clear, 0);
        startingLocation = enemyCounter.anchoredPosition;
        restingLocation.y = startingLocation.y;
        midScreen.y = startingLocation.y;
        numOfEnemies.color = Color.clear;
        enemyIcon = enemyCounter.GetComponentInChildren<Image>();
        battleState = State.Idle;
        activeWaveList = new List<Wave>();

        audioManager = AudioManager.instance;
        musicManager = MusicManager.instance;

        stageTheme = musicManager.stageTheme;

        activeWaveTime = waveArray[activeWaveCount].timer;
    }
    private int enemyNum()
    {
        return enemySpawnList.Count;
    }
    private void OnEnable()
    {
        
    }
    // Update is called once per frame
    void Update()
    {
        switch (battleState)
        {
            case State.Idle:
                
                break;
            case State.Active:
                if(activeWaveCount < waveArray.Length)
                {
                    Wave wave = waveArray[activeWaveCount];
                    wave.spawnFXIndex = spawnIndex;
                    if (activeWaveTime == wave.timer)
                    {
                        CheckNumOfEnemies();
                        switch (battleStyle)
                        {
                            case BattleStyle.Enemies:
                                if (!wave.bossBattle)
                                    wave.SpawnPortals(wave);
                                break;
                            case BattleStyle.Floors:
                                wave.SpawnPortals(wave);
                                break;
                            default:
                                break;
                        }
                        
                    }
                    if (activeWaveTime > 0f)
                        activeWaveTime -= Time.deltaTime;
                    else
                    {
                        if (!wave.alreadySpawned)
                        {
                            SpawnWave(wave);
                            wave.active=true;
                            wave.alreadySpawned = true;
                        }
                        TestBattleOver();
                    }
                    if (wave.IsWaveOver()&&wave.active)
                    {
                        OnWaveEnd?.Invoke();
                        wave.active = false;
                        activeWaveTime = waveArray[activeWaveCount].timer;
                        activeWaveCount++;
                    }
                }
                else
                {
                    TestBattleOver();
                }
                enemySpawnList.RemoveAll(e => !e.IsAlive());
                break;
            default:
                break;
        }
    }
    public delegate void WaveEnd();
    public event WaveEnd OnWaveEnd;
    public void StartBattle()
    {
        if (battleState == State.Idle)
        {
            BossDoors(true);
            if (EnemySpawner.spawnerInstance != null)
            {
                EnemySpawner.spawnerInstance.SetEnemyRoom(true);
            }
            activeWaveTime = waveArray[activeWaveCount].timer;
            activeWaveCount = 0;
            foreach (Wave wave in waveArray)
            {
                wave.alreadySpawned = false;
                wave.listAlreadyChecked = false;
                foreach (EnemySpawn enemy in wave.enemySpawnArray)
                {
                    enemy.RespawnPrep();
                }
            }

            GameEngine.gameEngine.mainCharacter.StartStateFromScript(217);//120 frames ambushed state just like the timer in the battle system is set to 2 seconds

            if (Mission.instance != null)
            {
                Mission.instance.RewardChainKillTimer(4);
            }
            StartBattleUI();
            audioManager.PlaySound(battleStartAudio);
            if (EnemySpawner.spawnerInstance)
                EnemySpawner.spawnerInstance.SetEnemyRoom(true);

            musicManager.StartBGM(battleTheme);

            battleState = State.Active;
            OnBattleStarted.Invoke();
        }
    }

    private void BossDoors(bool active)
    {
        if (bossDoors!=null)
        {
            foreach (GameObject door in bossDoors)
            {
                door.SetActive(active);
            }
        }
    }

    public void RestartBattle()
    {
        CleanTransforms();
        if (collTrigger)
            collTrigger.SetActive(true);
        BossDoors(false);
        battleState = State.Idle;
        activeWaveTime = waveArray[activeWaveCount].timer;
        enemySpawnList.Clear();
    }
    public void FailBattle()
    {
        battleState = State.Idle;
        HideUI(0);
        foreach (EnemySpawn enemy in enemySpawnList)
        {
            enemy.DeSpawn();
        }
        RestartBattle();
        if (EnemySpawner.spawnerInstance != null)
            EnemySpawner.spawnerInstance.SetEnemyRoom(false);
    }
    private void CleanTransforms()
    {
        battleFightText.transform.DOComplete();
        enemyCounter.DOComplete();
        numOfEnemies.transform.DOComplete();
        enemyIcon.transform.DOComplete();
    }

    private void StartBattleUI()
    {
        CleanTransforms();

        battleFightText.text = battleStartText;
        battleFightText.transform.DOScale(8, 0f);
        battleFightText.DOColor(Color.white, 0.25f);
        battleFightText.transform.DOScale(1, .5f);

        enemyCounter.DOAnchorPos(midScreen, 0.5f).SetDelay(.5f);
        numOfEnemies.transform.DOScale(2, 0.25f).SetDelay(.5f);

        enemyIcon.DOColor(Color.white, 0f).SetDelay(.5f);
        numOfEnemies.DOColor(Color.white, 0f).SetDelay(.5f);

        enemyCounter.DOAnchorPos(restingLocation, .5f).SetDelay(1f);
        numOfEnemies.transform.DOScale(1, .5f).SetDelay(1f);


        battleFightText.transform.DOScale(8, .25f).SetDelay(2f);
        battleFightText.DOColor(Color.clear, 0.25f).SetDelay(2f);
    }
    private void EndBattleUI()
    {
        BossDoors(false);
        CleanTransforms();

        battleFightText.text = battleEndText;
        //Show Text UI
        battleFightText.DOColor(Color.white, 0.5f);
        battleFightText.transform.DOScale(1, 0.5f);
        float lengthAnim = 1f;
        numOfEnemies.transform.DOScale(2f, lengthAnim);
        numOfEnemies.DOColor(Color.clear, lengthAnim);

        enemyIcon.DOColor(Color.clear, lengthAnim);
        //Hide UI
        HideUI(lengthAnim);
    }

    private void HideUI(float delay)
    {
        battleFightText.transform.DOScale(8, .25f).SetDelay(delay);
        battleFightText.DOColor(Color.clear, 0.25f).SetDelay(delay);

        enemyCounter.DOAnchorPos(startingLocation, 0).SetDelay(delay);
        numOfEnemies.transform.DOScale(1, .5f);
        battleFightText.transform.DOScale(1, 0).SetDelay(delay);
    }

    private void CheckNumOfEnemies()
    {
        foreach (Wave wave in waveArray)
        {
            if (!wave.listAlreadyChecked)
            {
                List<EnemySpawn> waveSpawnEnemyList = new List<EnemySpawn>();
                if (wave.enemySpawnContainer != null)
                {
                    foreach (Transform transform in wave.enemySpawnContainer)
                    {
                        EnemySpawn enemySpawn = transform.GetComponent<EnemySpawn>();
                        if (enemySpawn != null)
                        {
                            waveSpawnEnemyList.Add(enemySpawn);
                        }
                    }
                    wave.enemySpawnArray=waveSpawnEnemyList.ToArray();
                }
                //if (wave.enemySpawnArray != null)
                //    waveSpawnEnemyList.AddRange(wave.enemySpawnArray);

                foreach (EnemySpawn enemySpawn in waveSpawnEnemyList)
                {
                    enemySpawnList.Add(enemySpawn);
                }
            }
            wave.listAlreadyChecked = true;
        }
    }

    private void SpawnWave(Wave wave)
    {
        List<EnemySpawn> waveSpawnEnemyList = new List<EnemySpawn>();
        if (wave.enemySpawnContainer != null)
        {
            foreach (Transform transform in wave.enemySpawnContainer)
            {
                EnemySpawn enemySpawn = transform.GetComponent<EnemySpawn>();
                if (enemySpawn != null)
                    waveSpawnEnemyList.Add(enemySpawn);
            }
        }
        //if (wave.enemySpawnArray != null)
        //    waveSpawnEnemyList.AddRange(wave.enemySpawnArray);

        foreach (EnemySpawn enemySpawn in waveSpawnEnemyList)
        {
            if (wave.bossBattle)
            {
                enemySpawn.Spawn(1);
                enemyCounter.DOAnchorPos(startingLocation, 0).SetDelay(1f);
            }
            else
            {
                enemySpawn.Spawn(0);
                MusicManager.instance.ResumeMusic(battleTheme);
            }
        }
    }
    private void TestBattleOver()
    {
        switch (battleStyle)
        {
            case BattleStyle.Enemies:
                numOfEnemies.text = "x " + enemyNum();
                break;
            case BattleStyle.Floors:
                numOfEnemies.text = "# " + activeWaveCount;
                break;
            default:
                break;
        }
        
        if (battleState==State.Active&&IsBattleOver())
        {
            EndBattle();
            OnBattleEnded.Invoke();
        }
    }

    public void EndBattle()
    {
        GameEngine.gameEngine.mainCharacter.SetInvulCooldown(120);
        audioManager.PlaySound(battleEndAudio);
        musicManager.StartBGM(stageTheme);
        enemySpawnList.Clear();
        switch (battleStyle)
        {
            case BattleStyle.Enemies:
                numOfEnemies.text = "x " + enemyNum();
                break;
            case BattleStyle.Floors:
                numOfEnemies.text = "# " + activeWaveCount;
                break;
            default:
                break;
        }
        EndBattleUI();
        battleState = State.Conclusion;

        EnemySpawner.spawnerInstance.SetEnemyRoom(false);
    }
    private bool IsBattleOver()
    {
        foreach (Wave wave in waveArray)
        {
            if (wave.IsWaveOver())
            {

            }
            else
                return false;
        }
        return true;
        
    }
    [System.Serializable]
    private class Wave
    {
        public Transform enemySpawnContainer;
        public EnemySpawn[] enemySpawnArray;
        public float timer=2f;
        public bool alreadySpawned=false;
        public bool listAlreadyChecked=false;
        public bool bossBattle = false;
        public int spawnFXIndex;
        [HideInInspector]public bool active;
        public void SpawnPortals(Wave wave)
        {
            if (spawnFXIndex > 0)
            {
                foreach (EnemySpawn enemySpawn in wave.enemySpawnArray)
                {
                    GameEngine.GlobalPrefab(spawnFXIndex, enemySpawn.gameObject, -1, -1);
                }
            }
        }
        public bool IsWaveOver()
        {
            foreach (EnemySpawn enemySpawn in enemySpawnArray)
            {
                if (enemySpawn.IsAlive())
                {
                    return false;
                }
            }
            return true;
        }
    }
}
