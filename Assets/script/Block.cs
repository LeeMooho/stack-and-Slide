using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Block : MonoBehaviour {
    bool MoveOk;
    public GameObject target;
    public GameObject preTarget;
    bool left_Move2;
    public bool BlockRotation;
    bool DownOk;
    string type;
    public bool CheckValidOk;
    stage stage1;
    GhostBlock ghostBlock;
    ControlBlock controlBlock;
    float distanceY;
    bool UpOk;

    private void Awake() {
        ghostBlock = GameObject.FindGameObjectWithTag("GhostBlock").GetComponent<GhostBlock>();
        controlBlock = GameObject.Find("ControlBlock").GetComponent<ControlBlock>();
        CheckValidOk = false;
        DownOk = true;
    }
    void Update() {
        if (Input.GetMouseButtonDown(0)) {
            target = GameObject.FindGameObjectWithTag("Block");
            CheckValidOk = false;
        } else if (target == null) {
            target = GameObject.FindGameObjectWithTag("Block");
            CheckValidOk = false;
        } else if (target.gameObject.tag == "OnFixedBlock") {
            target = GameObject.FindGameObjectWithTag("Block");
            CheckValidOk = false;

        }

            ControlBlock(type);


    }

    


    public void ControlBlock(string type) {
        if (target!=null && target.tag == "Block") {
            
            if (Input.GetKeyDown(KeyCode.LeftArrow) == true || controlBlock.LeftArrow == true) {
                BlockRotation = true;
                target.transform.parent.Translate(Vector3.right*0.5f, Space.World);
                SoundManager.instance.PlayClickSound();
                controlBlock.LeftArrow = false;
            }

            if (Input.GetKeyDown(KeyCode.RightArrow) == true || controlBlock.RightArrow == true) {
                BlockRotation = true;
                target.transform.parent.Translate(Vector3.left * 0.5f, Space.World);
                SoundManager.instance.PlayClickSound();
                controlBlock.RightArrow = false;
            }

            if (Input.GetKeyDown(KeyCode.UpArrow) == true || controlBlock.UpArrow == true) {
                BlockRotation = true;
                target.transform.parent.Translate(Vector3.back * 0.5f, Space.World);
                SoundManager.instance.PlayClickSound();
                controlBlock.UpArrow = false;
            }

            if (Input.GetKeyDown(KeyCode.DownArrow) == true || controlBlock.DownArrow == true) {
                BlockRotation = true;
                target.transform.parent.Translate(Vector3.forward * 0.5f, Space.World);
                SoundManager.instance.PlayClickSound();
                controlBlock.DownArrow = false;
            }

            if (Input.GetKeyDown(KeyCode.Z) == true || controlBlock.XRotation == true) {
                BlockRotation = true;
                target.transform.parent.Rotate(new Vector3(90, 0, 0), Space.World);
                SoundManager.instance.PlayClickSound();
                controlBlock.XRotation = false;

            }

            if (Input.GetKeyDown(KeyCode.X) == true || controlBlock.YRotation == true) {
                BlockRotation = true;
                target.transform.parent.Rotate(new Vector3(0, 90, 0), Space.World);
                SoundManager.instance.PlayClickSound();
                controlBlock.YRotation = false;
            }

            if (Input.GetKeyDown(KeyCode.C) == true || controlBlock.ZRotation == true) {
                BlockRotation = true;
                target.transform.parent.Rotate(new Vector3(0, 0, 90), Space.World);
                SoundManager.instance.PlayClickSound();
                controlBlock.ZRotation = false;
            }

            if (DownOk==true && (Input.GetKey(KeyCode.A) == true || controlBlock.DownMove == true)) {
                BlockRotation = true;
                CheckValidOk = true;
                UpOk = true;
                target.transform.parent.Translate(Vector3.down * 0.5f, Space.World);
                SoundManager.instance.PlayClickSound();
                controlBlock.DownMove = false;
                if (CheckValidOk == true) {
                    CheckValid();
                    CheckValidOk = false;
                }

                CheckValidOk = false;
                DownOk = false;
                Invoke("DownOkFun",0.2f);
            }

            if (Input.GetKeyDown(KeyCode.S) == true || controlBlock.UpMove == true) {
                BlockRotation = true;
                target.transform.parent.Translate(Vector3.up * 0.5f, Space.World);
                SoundManager.instance.PlayClickSound();
                controlBlock.UpMove = false;
            }
            
        }


    }

    public void CheckValid() {
        ghostBlock = GameObject.FindGameObjectWithTag("GhostBlock").GetComponent<GhostBlock>();
        distanceY = GameObject.FindGameObjectWithTag("GhostBlock").GetComponent<GhostBlock>().distanceY-ghostBlock.AdjustY.y;
        if (CheckValidOk == true) {
            if (distanceY <= 0.5f) {
                MoveOk = false;
                Debug.Log("Chekc");
                target.gameObject.tag = "OnFixedBlock";
                target.transform.parent.Translate(new Vector3(0, -distanceY, 0), Space.World);
                BlockRotation = false;
                target.gameObject.tag = "FixedBlock";
                //Destroy(this);
                Invoke("DestroyThis", 0.2f);
            }
        }
    }



    void OnTriggerStay(Collider other) {
        if (other.gameObject.tag == "Floor" || other.gameObject.tag == "FixedBlock") {
            
            if (target != null) { 
                    target.gameObject.tag = "FixedBlock";
                Debug.Log(other.gameObject.tag);
            }
            BlockUp();
        }
    }

    private void BlockUp() {
        if (UpOk == true) {
            transform.parent.Translate(Vector3.up * 0.5f, Space.World);
            UpOk = false;
            //this.gameObject.tag = "FixedBlock";
            Debug.Log("BlockUp");
            Invoke("DestroyThis", 0.2f);
            //CheckValidOk = false;
            // Destroy(this);
        }
    }

    void DownOkFun() {

        DownOk = true;
    }


    void DestroyThis() {
        if(this.gameObject.tag == "FixedBlock") {
            Destroy(this);
        }
    }

}


