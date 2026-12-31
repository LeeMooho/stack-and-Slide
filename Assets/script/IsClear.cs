using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class IsClear : MonoBehaviour {
    public GameObject[] Stage100;
    public GameObject[] Stage200;
    public GameObject[] Stage300;
    public GameObject[] Stage400;
    public GameObject[] Stage500;

    int SumBeginner;
    int SumEasy;
    int SumNormal;
    int SumHard;
    int SumExtreme;

    public Text ClearBeginner;
    public Text ClearEasy;
    public Text ClearNormal;
    public Text ClearHard;
    public Text ClearExtreme;

    void FixedUpdate() {
        SetClear();
    }


    public void SetClear() {

        int SumBeginner = 0;
        int SumEasy = 0;
        int SumNormal = 0;
        int SumHard = 0;
        int SumExtreme = 0;

        for (int i = 0; i < Stage100.Length; i++) {
            if (PlayerPrefs.GetInt("" + (101 + i)) == 1) {
                Stage100[i].SetActive(true);
                SumBeginner++;
            }
        }
        for (int i = 0; i < Stage200.Length; i++) {
            if (PlayerPrefs.GetInt("" + (201 + i)) == 1) {
                Stage200[i].SetActive(true);
                SumEasy++;
            }
        }
        for (int i = 0; i < Stage300.Length; i++) {
            if (PlayerPrefs.GetInt("" + (301 + i)) == 1) {
                Stage300[i].SetActive(true);
                SumNormal++;
            }
        }
        for (int i = 0; i < Stage400.Length; i++) {
            if (PlayerPrefs.GetInt("" + (401 + i)) == 1) {
                Stage400[i].SetActive(true);
                SumHard++;
            }
        }
        for (int i = 0; i < Stage500.Length; i++) {
            if (PlayerPrefs.GetInt("" + (501 + i)) == 1) {
                Stage500[i].SetActive(true);
                SumExtreme++;
            }
        }


        ClearBeginner.text = "Clear Stage [ " + SumBeginner + "/"+ Stage100.Length + " ]";
        ClearEasy.text = "Clear Stage [ " + SumEasy + "/" + Stage200.Length + " ]";
        ClearNormal.text = "Clear Stage [ " + SumNormal + "/" + Stage300.Length + " ]";
        ClearHard.text = "Clear Stage [ " + SumHard + "/" + Stage400.Length + " ]";
        ClearExtreme.text = "Clear Stage [ " + SumExtreme + "/" + Stage500.Length + " ]";
    }
}


