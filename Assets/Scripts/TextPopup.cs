using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TextPopup : MonoBehaviour
{
    public static TextPopup Create(Vector3 pos, float amount)
    {
        Transform dpTransform = Instantiate(GameEngine.gameEngine.TextPopup, pos, Quaternion.identity);

        TextPopup damage = dpTransform.GetComponent<TextPopup>();
        damage.Setup(amount);

        return damage;
    }
    private TextMeshPro textMesh;
    private float disappearTimer = 1f;
    private Color textColor;
    private static int sortOrder;
    void Awake()
    {
        textMesh = transform.GetComponent<TextMeshPro>();
    }
    public void Setup(float meterReq)
    {
        textMesh.SetText(meterReq.ToString()+"%");
            //textMesh.fontSize = 8;
            textColor = Color.red;
        
        textMesh.color = textColor;
        //disappearTimer = 1f;
        sortOrder++;
        textMesh.sortingOrder = sortOrder;
        textMesh.transform.DOShakePosition(.25f, 0.5f, 50, 90);
        textMesh.DOColor(Color.white, 0.5f).SetDelay(0.25f);
        //transform.DOScale(.25f, 1).SetDelay(0.5f);
        //float moveYSpeed = 10f;
        //transform.DOLocalMoveX(transform.localPosition.x - 2, 0.5f);
        //transform.DOLocalMoveY(transform.localPosition.y + moveYSpeed, 1).SetDelay(1);
        textMesh.DOFade(0, 0.5f).SetDelay(0.5f);
        Destroy(this.gameObject, 1f);
    }
}
