using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class OptionsMenuController : MonoBehaviour/*,IDataPersistence*/
{
    public static OptionsMenuController Instance
    {
        get
        {
            if (instance == null)
                instance = FindObjectOfType(typeof(OptionsMenuController)) as OptionsMenuController;
            return instance;
        }
        private set
        { instance = value; }
    }
    private static OptionsMenuController instance;
    public EventSystem eventSystem;
    private AudioManager audioManager;
    private string uiSelectSound = "UI/Select", uiCancelSound = "UI/Cancel", uiCursorSound = "UI/Move Cursor";
    private void OnEnable()
    {
        ApplyVideoOptions();
        SetAudioLevels();
    }
    private void Awake()
    {
        instance = this;
    }
    // Start is called before the first frame update
    void Start()
    {
        audioManager = AudioManager.instance;
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void PlaySelectSound(int sound)
    {
        if (audioManager != null)
        {
            switch (sound)
            {
                case 0:
                    audioManager.PlaySound(uiSelectSound);
                    break;
                case 1:
                    audioManager.PlaySound(uiCancelSound);
                    break;
                case 2:
                    audioManager.PlaySound(uiCursorSound);
                    break;
            }
        }
    }
    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
    [Header("Video Settings")]
    [SerializeField] private TextMeshProUGUI resDisplayText;
    [SerializeField] private Toggle fullScreenToggle, vSyncToggle, hpToggle;
    [SerializeField] private List<int> resolutionWidths;
    [SerializeField] private List<int> resolutionHeights;
    [SerializeField] private ResolutionController resolutionCon;
    private int resolutionIndex = 3;
    private int chosenWidth, chosenHeight;
    private bool isFullScreen, visibleHealth, isVSync;
    public void ApplyVideoOptions()//defaults
    {
        //GlobalVars.LoadOptions();

        isFullScreen = (Screen.fullScreen);
        fullScreenToggle.isOn = isFullScreen;
        //vSyncToggle.isOn = isVSync;
        //if (isVSync)
        //    QualitySettings.vSyncCount = 1;
        //else
        //    QualitySettings.vSyncCount = 0;
        hpToggle.isOn = visibleHealth;
        if (resolutionIndex < 0)
        {
            resolutionIndex = 3;
        }
        chosenWidth = resolutionWidths[resolutionIndex];
        chosenHeight = resolutionHeights[resolutionIndex];
        resolutionCon.DefaultSliderPos(resolutionIndex);
    }
    public void ToggleFullScreen()
    {
        isFullScreen = fullScreenToggle.isOn;
        PlaySelectSound(0);
        //if (!isFullScreen&&isVSync)
        //{
        //    ToggleVSync();
        //}
    }
    public void ToggleVSync()
    {
        isVSync = vSyncToggle.isOn;
        PlaySelectSound(0);
    }
    public void ToggleHP()
    {
        visibleHealth = hpToggle.isOn;
        PlaySelectSound(0);
    }
    private void DisplayChosenRes()
    {
        resDisplayText.text = chosenWidth + " x " + chosenHeight;
    }
    public void SetResolution(int index)
    {
        resolutionIndex = index;
        chosenWidth = resolutionWidths[resolutionIndex];
        chosenHeight = resolutionHeights[resolutionIndex];
        //Debug.Log(chosenWidth + " " + chosenHeight);
        DisplayChosenRes();//show what was set with the text
        PlaySelectSound(2);
    }
    public void Apply()
    {
        //GlobalVars.SaveOptions(isFullScreen, chosenWidth, chosenHeight, 1, 1, visibleHealth, isVSync);
        Screen.SetResolution(chosenWidth, chosenHeight, isFullScreen);
        for (int i = 0; i < audioControllers.Length; i++)
        {
            volumeMaster[i] = (audioControllers[i].vcaVolume * 10);
        }
        PlaySelectSound(0);
        //ReturnToLevelSelectMenu();
    }
    [Tooltip("Master, Music, SFX")]
    [SerializeField] private VCAController[] audioControllers;
    private float[] volumeMaster = new float [3] {5.0f, 5.0F, 5.0F };
    public void SetAudioLevels()
    {
        for (int i = 0; i < audioControllers.Length; i++)
        {
            audioControllers[i].SetSlider(volumeMaster[i]);
        }
    }
    public class OptionsProfile
    {
        //Options Menu
        //Video Settings
        public int resolutionIndex = 3;
        public bool isFullScreen = false;
        public bool isVSync = false;
        public bool visibleHealth = false;
        //AudioSettings
        public float[] masterVolume = new float[] { 5, 5, 5 };
    }
    public OptionsProfile Save()
    {
        return new OptionsProfile
        {
            resolutionIndex = this.resolutionIndex,

            isFullScreen = this.isFullScreen,
            isVSync = this.isVSync,
            visibleHealth = this.visibleHealth,

            masterVolume = this.volumeMaster,
        };
    }
    public void Load(OptionsProfile data)
    {
        this.resolutionIndex = data.resolutionIndex;
        this.isFullScreen = data.isFullScreen;
        this.isVSync = data.isVSync;
        this.visibleHealth = data.visibleHealth;
        ApplyVideoOptions();
        this.volumeMaster = data.masterVolume;
        SetAudioLevels();
    }
    //public void LoadData(GameData data)
    //{
    //    this.resolutionIndex = data.resolutionIndex;
    //    this.isFullScreen = data.isFullScreen;
    //    this.isVSync = data.isVSync;
    //    this.visibleHealth = data.visibleHealth;
    //    ApplyVideoOptions();
    //    this.volumeMaster = data.masterVolume;
    //    SetAudioLevels();
    //    //Debug.Log("Options loaded");
    //}

    //public void SaveData(GameData data)
    //{
    //    data.resolutionIndex = this.resolutionIndex;

    //    data.isFullScreen = this.isFullScreen;
    //    data.isVSync = this.isVSync;
    //    data.visibleHealth = this.visibleHealth;

    //    data.masterVolume = this.volumeMaster;
    //}
}
