using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MoveLevelPanel : MonoBehaviour
{
    public  GameObject SelectLevelPanel;


    public void MoveLeft() {
        SelectLevelPanel.GetComponent<RectTransform>().anchoredPosition += new Vector2(1000, 0);
        SoundManager.instance.PlayEffectSound();
    }

    public void MoveRight() {
        SelectLevelPanel.GetComponent<RectTransform>().anchoredPosition -= new Vector2(1000,0);
        SoundManager.instance.PlayEffectSound();
    }


}
