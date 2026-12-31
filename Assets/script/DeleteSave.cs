using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeleteSave : MonoBehaviour {
    public bool Delete;


    public void Awake() {

        if (Delete == true) {
            PlayerPrefs.DeleteAll();
            Delete = false;
        }
    }

}
