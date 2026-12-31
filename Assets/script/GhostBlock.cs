using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GhostBlock : MonoBehaviour {
    GameObject cBlock;
    Vector3 maxY;
    Block block;
    stage stage1;

    public float distanceY;
    RaycastHit hit;
    int layerMask;
    bool OnInsideY;
    bool TargetOn;
    bool GhostBlockOn;
    public Vector3 AdjustY;
    public Vector3 pre_AdjustY;
    bool BlockRotation;

    void Awake() {
        int layerMask = (-1) - (1 << LayerMask.NameToLayer("Block"));
        OnInsideY = false;

        stage1 = GameObject.Find("Stage").GetComponent<stage>();

    }

    public void BlockGeneration() {

        block = GameObject.FindWithTag("Block").GetComponent<Block>();
        block.BlockRotation = GameObject.FindWithTag("Block").GetComponent<Block>().BlockRotation;
        block.target = GameObject.FindWithTag("Block").GetComponent<Block>().target;
        Debug.Log("sdf");
        GhostBlockOn = true;
    }


    void OnTriggerStay(Collider other) {
        if (other.gameObject.tag == "OnFixedBlock") {
            Destroy(this.gameObject);
        }


        if (other.gameObject.tag == "FixedBlock" || other.gameObject.tag == "Floor") {
            OnInsideY = true;
            AdjustY += new Vector3(0, 0.01f, 0);
            if (cBlock != null) {
                transform.parent.position = cBlock.transform.parent.position - maxY + AdjustY;
            }
        }

    }

    void OnTriggerExit(Collider other) { 
        if (other.gameObject.tag == "FixedBlock" || other.gameObject.tag == "Floor") {
            OnInsideY = false;
            pre_AdjustY = AdjustY;
        }

}


    void Update() {
        if (GhostBlockOn == true) {
            cBlock = GameObject.FindGameObjectWithTag("Block");
            if (cBlock == null) {
                {
                    GhostBlockOn = false;
                    Destroy(this.gameObject);
                    Destroy(this);

                }
            }
        }


        if (block.BlockRotation == true) {
            AdjustY = new Vector3(0,0,0);
            pre_AdjustY = new Vector3(0, 0, 0);
            block.BlockRotation = false;
        }

        if (cBlock != null) {
            if (Physics.Raycast(cBlock.transform.position, new Vector3(0, 1, 0) * (-1), out hit, 20)) {
                if (hit.collider.gameObject.tag == "Floor" || hit.collider.gameObject.tag == "FixedBlock") {
                    distanceY = hit.distance;
                    maxY = new Vector3(0, distanceY, 0);
                }
            }
            if (cBlock != null) {
                transform.parent.rotation = cBlock.transform.parent.rotation;
            }



            if (OnInsideY != true) {
                
                transform.parent.position = cBlock.transform.parent.position + pre_AdjustY - maxY;
                

            }
            if (OnInsideY == true) {
                //transform.parent.position = cBlock.transform.parent.position - maxY + pre_AdjustY;
                
                //AdjustY = new Vector3(0, 0, 0);
            }

            //FixedY = false;

        }
    }



}



