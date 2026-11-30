using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[System.Serializable]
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

