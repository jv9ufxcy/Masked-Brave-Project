using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class LoadOptionsMenu : MonoBehaviour
{
    [SerializeField]private OptionsMenuController optionsMenu;
    [SerializeField] private Transform parentObj;
    private void Awake()
    {
        
        
    }
    // Start is called before the first frame update
    void Start()
    {
        if (optionsMenu == null)
        {
            optionsMenu = GetComponentInParent<OptionsMenuController>();
        }
        if (optionsMenu != null)
        {
            Debug.Log("Options Loaded");
            LoadSettings();
            optionsMenu.ApplyVideoOptions();
            parentObj = optionsMenu.gameObject.transform;
            transform.SetParent(optionsMenu.transform);
        }
        else
            transform.SetParent(parentObj);
        if (gameObject.activeInHierarchy)
        {
            gameObject.SetActive(false);
        }
    }

    private void OnEnable()
    {
        if (optionsMenu != null)
        {
            Debug.Log("Options Loaded");
            LoadSettings();
            optionsMenu.ApplyVideoOptions();
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
    public void SaveSettings()
    {
        OptionsMenuController.OptionsProfile saveOptions = OptionsMenuController.Instance.Save();
        string json = JsonUtility.ToJson(saveOptions);
        string path = Application.dataPath +"/settings.ini";
        File.WriteAllText(path, json);
    }
    public void LoadSettings() 
    {
        string path = Application.dataPath + "/settings.ini";
        Debug.Log(path);
        if (!File.Exists(path))
        {
            SaveSettings();
        }
        string json = File.ReadAllText(path);
        OptionsMenuController.OptionsProfile profile = JsonUtility.FromJson<OptionsMenuController.OptionsProfile>(json);
        OptionsMenuController.Instance.Load(profile);
    }
}
