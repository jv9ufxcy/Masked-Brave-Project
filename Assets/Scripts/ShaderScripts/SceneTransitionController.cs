using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SceneTransitionController : MonoBehaviour
{
    public static SceneTransitionController instance;

    public string SceneToLoad;
    private Image transitionImage;
    public float transitionSpeed = 2f;
    private bool shouldReveal;

    public enum LoadState { load, reload};
    private LoadState loadState;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            //DontDestroyOnLoad(instance);
        }
        else
        {
            Destroy(transform.root.gameObject);
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        transitionImage = GetComponent<Image>();
        shouldReveal = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (shouldReveal)
        {
            transitionImage.material.SetFloat("_Cutoff", Mathf.MoveTowards(transitionImage.material.GetFloat("_Cutoff"), 1.1f, transitionSpeed * Time.deltaTime));
        }
        else
        {
            transitionImage.material.SetFloat("_Cutoff", Mathf.MoveTowards(transitionImage.material.GetFloat("_Cutoff"), -0.1f, transitionSpeed * Time.deltaTime));
            if (transitionImage.material.GetFloat("_Cutoff") == -0.1f)
            {
                switch (loadState)
                {
                    case LoadState.load:
                        SceneManager.LoadScene(SceneToLoad);
                        break;
                    case LoadState.reload:
                        break;
                    default:
                        break;
                }
                
            }
        }
    }
    void OnApplicationQuit()
    {
        transitionImage.material.SetFloat("_Cutoff", -0.1f);
    }
    public string transitionAudioEvent = "Cutscene/Scene Transition";
    private void PlayTransitionAudio()
    {
        AudioManager.instance.PlaySound(transitionAudioEvent);
    }
    public void ReLoadScene(string sceneToLoad)
    {
        loadState = LoadState.reload;
        TransitionState(false);
    }
    public void LoadScene(string sceneToLoad)
    {
        loadState = LoadState.load;
        DataPersistenceManager.instance.SaveGame();
        SceneToLoad = sceneToLoad;
        TransitionState(false);
    }

    public void TransitionState(bool reveal)
    {
        shouldReveal = reveal;
        PlayTransitionAudio();
    }
}
