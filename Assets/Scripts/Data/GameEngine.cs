using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using DG.Tweening;
using System.Linq;


public class GameEngine : MonoBehaviour,IDataPersistence
{

    public CoreData coreDataObject;
    public static CoreData coreData;

    public static float hitStop;

    public static GameEngine gameEngine;

    public float deadZone = 0.2f;

    public List<string> unlockedSkillsList, localSkillsList;

    public CharacterObject mainCharacter;

    public int globalMovelistIndex, maxIndex=2;
    public int extraSpecialMeter;
    public UnityEvent OnFormChange;
    public Transform TextPopup;
    public MoveList CurrentMoveList()
    {
        return coreData.moveLists[globalMovelistIndex];
    }
    public void ChangeMovelist(int index)
    {
        globalMovelistIndex=index;
        if (globalMovelistIndex>coreData.moveLists.Count-1)
        {
            globalMovelistIndex = 0;
        }
        OnFormChange.Invoke();
    }
    public void ToggleMovelist()
    {
        globalMovelistIndex++;
        if (globalMovelistIndex>maxIndex)
        {
            globalMovelistIndex = 0;
        }
        OnFormChange.Invoke();
    }
    public void UnlockMove(string moveName)
    {
        if (!unlockedSkillsList.Contains(moveName))
        {
            unlockedSkillsList.Add(moveName);
        }
        if (!localSkillsList.Contains(moveName))
        {
            localSkillsList.Add(moveName);
        }
    }
    public void SetSpecialMeter(int extraMeter)
    {
        if (mainCharacter!=null)
            mainCharacter.UpgradeMeter(extraMeter);
    }
    private void Awake()
    {
        Application.targetFrameRate = 60;
        coreData = coreDataObject;
        gameEngine = this;
    }
    // Use this for initialization
    void Start ()
    {
        
        
    }
    public static void SetHitPause(float _pow)
    {
        if (_pow > hitStop)
        {
            hitStop = _pow;
        }
    }
	// Update is called once per frame
	void Update ()
    {
        if (hitStop>0)
        {
            hitStop--;
        }
	}
    public bool IsSkillUnlocked(string stateName)
    {
        return localSkillsList.Contains(stateName);
    }
    //private int unlockedLevels = 0;
    public void UnlockLevel(int level)
    {
        //unlockedLevels = level;
    }
    public void EndLevel()
    {
        Mission.instance.EndMission();
        Mission.instance.EndLevel();
    }
    public static void GlobalPrefabPosition(int _index, Vector3 _parentObj, int _state, int _ev)
    {
        GameObject nextPrefab = Instantiate(coreData.globalPrefabs[_index], _parentObj, Quaternion.identity);
        if (_state!=-1)
        {
            StateEvent thisEvent = coreData.characterStates[_state].events[_ev];

            nextPrefab.transform.localPosition += new Vector3(thisEvent.parameters[0].val, thisEvent.parameters[1].val, thisEvent.parameters[2].val);
            nextPrefab.transform.localRotation = Quaternion.Euler(new Vector3(thisEvent.parameters[3].val, thisEvent.parameters[4].val, thisEvent.parameters[5].val));
            nextPrefab.transform.localScale =Vector3.Scale(nextPrefab.transform.localScale, new Vector3(thisEvent.parameters[6].val, thisEvent.parameters[7].val, thisEvent.parameters[8].val));
            if (thisEvent.parameters[7].val>0)
            {
                nextPrefab.transform.SetParent(null);
            }
        }

        //foreach (Animator myAnimator in nextPrefab.transform.GetComponentsInChildren<Animator>())
        //{
        //    VFXControl[] behaviors = myAnimator.GetBehaviours<VFXCOntrol>();
        //    for (int i = 0; i < behaviors.Length; i++)
        //    {
        //        behaviors[i].vfxRoot = nextPrefab.transform;
        //    }
        //    if (_state != -1)
        //    {
        //        StateEvent thisEvent = coreData.characterStates[_state].events[_ev];
        //        myAnimator.speed *= thisEvent.parameters[9].val;
        //    }
        //}
    }
    public static void GlobalPrefab(int _index, GameObject _parentObj, int _state, int _ev)
    {
        GameObject nextPrefab = Instantiate(coreData.globalPrefabs[_index], _parentObj.transform.position, _parentObj.transform.rotation, _parentObj.transform);
        nextPrefab.transform.localScale = _parentObj.transform.localScale;
        if (_state!=-1)
        {
            StateEvent thisEvent = coreData.characterStates[_state].events[_ev];

            nextPrefab.transform.localPosition += new Vector3(thisEvent.parameters[0].val, thisEvent.parameters[1].val, thisEvent.parameters[2].val);
            nextPrefab.transform.localRotation = Quaternion.Euler(new Vector3(thisEvent.parameters[3].val, thisEvent.parameters[4].val, thisEvent.parameters[5].val));
            nextPrefab.transform.localScale =Vector3.Scale(nextPrefab.transform.localScale, new Vector3(thisEvent.parameters[6].val, thisEvent.parameters[7].val, thisEvent.parameters[8].val));
            if (thisEvent.parameters[7].val>0)
            {
                nextPrefab.transform.SetParent(null);
            }
        }
    }
    [SerializeField] private bool dontLoadSkillsInMenu = false;
    public void LoadData(GameData data)
    {
        if (!dontLoadSkillsInMenu)
        {
            this.unlockedSkillsList = data.unlockedSkillsData;
            localSkillsList = unlockedSkillsList.ToList();
            //this.unlockedLevels = data.levelUnlocked;
            foreach (string item in data.energyTanksCollected)
            {
                int _meter = 25;
                SetSpecialMeter(_meter);
            }
        }
    }

    public void SaveData(GameData data)
    {
        if (!dontLoadSkillsInMenu)
        {
            data.unlockedSkillsData = this.unlockedSkillsList;
            //data.levelUnlocked = this.unlockedLevels;
        }
    }

    public InputBuffer playerInputBuffer;
    //void OnGUI()
    //{
    //    int xSpace = 25;
    //    int ySpace = 15;
    //    //GUI.Label(new Rect(10, 10, 100, 20), "Hello World!");
    //    for (int i = 0; i < playerInputBuffer.buttonCommandCheck.Count; i++)
    //    {
    //    }
    //    for (int b = 0; b < playerInputBuffer.buffer.Count; b++)
    //    {
    //        //GUI.Label(new Rect(xSpace - 10f, b * ySpace, 100, 20), b.ToString() + ":");
    //        for (int i = 0; i < playerInputBuffer.buffer[b].rawInputs.Count; i++)
    //        {
    //            if (playerInputBuffer.buffer[b].rawInputs[i].used)
    //            { GUI.Label(new Rect(10f + (i * xSpace), 35f + (b * ySpace), 100, 20), playerInputBuffer.buffer[b].rawInputs[i].hold.ToString("0") + ">"); }
    //            else { GUI.Label(new Rect(10f + (i * xSpace), 35f + (b * ySpace), 100, 20), playerInputBuffer.buffer[b].rawInputs[i].hold.ToString("0")); }
    //        }
    //    }

    //    for (int m = 0; m < playerInputBuffer.motionCommandCheck.Count; m++)
    //    {
    //        GUI.Label(new Rect(500f - 25f, m * ySpace, 100, 20), playerInputBuffer.motionCommandCheck[m].ToString());
    //        GUI.Label(new Rect(500f, m * ySpace, 100, 20), coreData.motionCommands[m].name);

    //    }
    //    GUI.Label(new Rect(600f, 10f, 100, 20), CurrentMoveList().name.ToString());

    //}
}
