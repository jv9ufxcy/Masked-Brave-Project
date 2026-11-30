using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RespawnPlayer : MonoBehaviour
{
    private GameManager gm;
    private void Start()
    {
        gm = GameManager.instance;
        transform.position = gm.lastCheckpointPos;
    }
    public void Respawn()
    {
        if (Mission.instance != null)
            Mission.instance.OnPlayerContinue();
        StartCoroutine(RespawnWait());
    }
    private IEnumerator RespawnWait()
    {
        yield return new WaitForSeconds(2f);
        SceneTransitionController.instance.ReLoadScene(SceneManager.GetActiveScene().name);
        yield return new WaitForSeconds(1f);
        if (Checkpoint.currentlyActiveCheckpoint == null)
        {
            transform.position = gm.startingCheckpointPos;
            
            CameraController.instance.ChangeActiveCamera(0);
        }
        else
        {
            transform.position = gm.lastCheckpointPos;
            //SceneTransitionController.instance.LoadScene(SceneManager.GetActiveScene().name);
        }
        if(EnemySpawner.spawnerInstance)
            EnemySpawner.spawnerInstance.SetEnemyRoom(false);
        yield return new WaitForSeconds(1f);
        SceneTransitionController.instance.TransitionState(true);//fade in
        Mission.instance.StartMission();
        yield return new WaitForSeconds(1f);
    }
}
