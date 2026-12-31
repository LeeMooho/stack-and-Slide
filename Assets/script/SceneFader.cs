using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SceneFader : MonoBehaviour
{
    public Image img;
    public AnimationCurve curve;

    void Start() {
        StartCoroutine(FadeIn());
    }


    IEnumerator FadeIn() {

        float t = 1f;

        while (t > 0f) {
            t -= Time.deltaTime;
            float a = curve.Evaluate(t);
                img.color = new Color(0, 0, 0, a);
            yield return 0;
        }
    }


    IEnumerator Fadeout() {

        float t = 0f;

        while (t < 1f) {
            t -= Time.deltaTime;
            float a = curve.Evaluate(t);
            img.color = new Color(0, 0, 0, a);
            yield return 0;
        }
    }



}
