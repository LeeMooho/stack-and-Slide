using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEngine.UI;

public class stage : MonoBehaviour {
    public GameObject[] floor;
    public GameObject[] wall;
    public GameObject[] frontwall;
    public RectTransform[] Location;
    public GameObject playUI;
    public GameObject mainMenu;
    public GameObject FailMenu;
    public GameObject ClearMenu;
    public GameObject PauseMenu;
    public GameObject SlideButton;
    public GameObject AllWall;

    public GameObject A1Image;
    public GameObject A2Image;
    public GameObject IImage;
    public GameObject OImage;
    public GameObject PImage;
    public GameObject TImage;
    public GameObject ZImage;

    public GameObject A1Block;
    public GameObject A2Block;
    public GameObject IBlock;
    public GameObject OBlock;
    public GameObject PBlock;
    public GameObject TBlock;
    public GameObject ZBlock;
    Vector3 Origin = new Vector3(5, 9, 5);
    Vector3 GhostOrigin = new Vector3(5, 2, 5);

    public GameObject GhostA1Block;
    public GameObject GhostA2Block;
    public GameObject GhostIBlock;
    public GameObject GhostOBlock;
    public GameObject GhostPBlock;
    public GameObject GhostTBlock;
    public GameObject GhostZBlock;

    GameObject pre_Block;
    public GameObject pre_GhostBlock;

    public Text A1Text;
    public Text A2Text;
    public Text IText;
    public Text OText;
    public Text PText;
    public Text TText;
    public Text ZText;
    public Text StageText;

    public Color[] originalFloorColor;
    public Color[] originalWallColor;
    public Color[] originalFrontWallColor;

    int A1Number;
    int A2Number;
    int INumber;
    int ONumber;
    int PNumber;
    int TNumber;
    int ZNumber;
    
    bool OnPlay;
    bool Fail;
    bool Clear;



    int[] stage_Floor;
    int[] stage_Wall;
    int[] stage_FrontWall;


    stage stage1;
    Block block;
    StageManager stageManager;
    MeshRenderer mesh;
    GhostBlock ghostBlock;
    Material mat;
    CameraMove cameraMove;


    public RaycastHit hit;
    public float maxDistance = 10;



    void Awake() {
        playUI.SetActive(false);
        mainMenu.SetActive(true);
        SlideButton.SetActive(false); 
        SaveFloorColor();
        AllWall.SetActive(false);
        stageManager = GameObject.Find("StageManager").GetComponent<StageManager>();
        stageManager.ResetStage();
        CallVari();
    }

    private void Start() {
    }

    void leftBlock() {

        SoundManager.instance.PlayEffectSound();
        for (int y = 0; y < 7; y++) {
            if (A1Number > 0) {
                A1Image.SetActive(true);
                A1Image.transform.position = Location[y].transform.position;
                A1Text.text = "" + A1Number;
                y++;
            }
            else if (A1Number == 0) {
                A1Image.SetActive(false);
            }
            if (A2Number > 0) {
                A2Image.SetActive(true);
                A2Image.transform.position = Location[y].transform.position;
                A2Text.text = "" + A2Number;
                y++;
            } else if (A2Number == 0) {
                A2Image.SetActive(false);
            }
            if (INumber > 0) {
                IImage.SetActive(true);
                IImage.transform.position = Location[y].transform.position;
                IText.text = "" + INumber;
                y++;
            } else if (INumber == 0) {
                IImage.SetActive(false);
            }
            if (ZNumber > 0) {
                ZImage.SetActive(true);
                ZImage.transform.position = Location[y].transform.position;
                ZText.text = "" + ZNumber;
                y++;
            } else if (ZNumber == 0) {
                ZImage.SetActive(false);
            }
            if (ONumber > 0) {
                OImage.SetActive(true);
                OImage.transform.position = Location[y].transform.position;
                OText.text = "" + ONumber;
                y++;
            } else if (ONumber == 0) {
                OImage.SetActive(false);
            }
            if (PNumber > 0) {
                PImage.SetActive(true);
                PImage.transform.position = Location[y].transform.position;
                PText.text = "" + PNumber;
                y++;
            } else if (PNumber == 0) {
                PImage.SetActive(false);
            }
            if (TNumber > 0) {
                TImage.SetActive(true);
                TImage.transform.position = Location[y].transform.position;
                TText.text = "" + TNumber;
                y++;
            } else if (TNumber == 0) {
                TImage.SetActive(false);
            }



            return;

        }



    }


    private void Update() {
        OnSlideButton();
    }

    void OnSlideButton() {
        int SumLeftBlock=A1Number+A2Number+INumber+ONumber+PNumber+TNumber+ZNumber;
        
        if (SumLeftBlock ==0 && GameObject.FindGameObjectWithTag("Block") == false && OnPlay==true) {
            SlideButton.SetActive(true);
        }
    }

    public void SelectStage(int A) {
        GameObject.Find("StageManager").SendMessage("stage" + A);
        PreReady();
        OnPlay = true;
    }

    void PreReady() {
        playUI.SetActive(true);
        mainMenu.SetActive(false);
        AllWall.SetActive(true);
        CallVari();
        OnPlay = true;
        Fail = false;
        Clear = false;
        ResetFloorColor();
        FloorColor();
        leftBlock();
        
        StageText.text = "Stage" + stageManager.StageLevel;
        GameObject.Find("CamController").SendMessage("SetPos");
        SoundManager.instance.PlayEffectSound();
    }

    void SaveFloorColor() {
        for (int i = 0; i < 64; i++) {
            originalWallColor[i] = wall[i].GetComponent<MeshRenderer>().material.color;
            originalFrontWallColor[i] = frontwall[i].GetComponent<MeshRenderer>().material.color;
            
            originalFloorColor[i] = floor[i].GetComponent<MeshRenderer>().material.color;
        }
    }

    void ResetFloorColor() {

        for (int i = 0; i < 64; i++) {

            floor[i].GetComponent<MeshRenderer>().material.color = originalFloorColor[i];
            wall[i].GetComponent<MeshRenderer>().material.color = originalWallColor[i];
            frontwall[i].GetComponent<MeshRenderer>().material.color = originalFrontWallColor[i];
        }
    }

    void FloorColor() {
        
            for (int i = 0; i < 64; i++) {
                if (stage_Floor[i] == 1) {
                    floor[i].GetComponent<MeshRenderer>().material.color = new Color(0, 0, 0);
                }

                if (stage_Wall[i] == 1) {
                    wall[i].GetComponent<MeshRenderer>().material.color = new Color(0, 0, 0);
                }

                if (stage_FrontWall[i] == 1) {
                    frontwall[i].GetComponent<MeshRenderer>().material.color = new Color(0, 0, 0);
                }

            
        }
    }



    public void GenerateBlock(int A) {
        SoundManager.instance.PlayEffectSound();
        if (GameObject.FindGameObjectWithTag("Block") ==false) {
            switch (A) {
                case 1:
                    pre_GhostBlock = Instantiate(GhostA1Block, GhostOrigin, Quaternion.identity);
                    pre_Block = Instantiate(A1Block, Origin, Quaternion.identity);
                    ghostBlock = GameObject.FindGameObjectWithTag("GhostBlock").GetComponent<GhostBlock>();
                    ghostBlock.BlockGeneration();
                    A1Number--;
                    leftBlock();
                    break;

                case 2:
                    pre_GhostBlock = Instantiate(GhostA2Block, GhostOrigin, Quaternion.identity);
                    pre_Block = Instantiate(A2Block, Origin, Quaternion.identity);
                    ghostBlock = GameObject.FindGameObjectWithTag("GhostBlock").GetComponent<GhostBlock>();
                    ghostBlock.BlockGeneration();
                    A2Number--;
                    leftBlock();
                    break;

                case 3:
                    pre_GhostBlock = Instantiate(GhostIBlock, GhostOrigin, Quaternion.identity);
                    pre_Block = Instantiate(IBlock, Origin, Quaternion.identity);
                    ghostBlock = GameObject.FindGameObjectWithTag("GhostBlock").GetComponent<GhostBlock>();
                    ghostBlock.BlockGeneration();
                    INumber--;
                    leftBlock();
                    break;

                case 4:
                    pre_GhostBlock = Instantiate(GhostOBlock, GhostOrigin, Quaternion.identity);
                    pre_Block = Instantiate(OBlock, Origin, Quaternion.identity);
                    ghostBlock = GameObject.FindGameObjectWithTag("GhostBlock").GetComponent<GhostBlock>();
                    ghostBlock.BlockGeneration();
                    ONumber--;
                    leftBlock();
                    break;

                case 5:
                    pre_GhostBlock = Instantiate(GhostPBlock, GhostOrigin, Quaternion.identity);
                    pre_Block = Instantiate(PBlock, Origin, Quaternion.identity);
                    ghostBlock = GameObject.FindGameObjectWithTag("GhostBlock").GetComponent<GhostBlock>();
                    ghostBlock.BlockGeneration();
                    PNumber--;
                    leftBlock();
                    break;

                case 6:
                    pre_GhostBlock = Instantiate(GhostTBlock, GhostOrigin, Quaternion.identity);
                    pre_Block = Instantiate(TBlock, Origin, Quaternion.identity);
                    ghostBlock = GameObject.FindGameObjectWithTag("GhostBlock").GetComponent<GhostBlock>();
                    ghostBlock.BlockGeneration();
                    TNumber--;
                    leftBlock();
                    break;

                case 7:
                    pre_GhostBlock = Instantiate(GhostZBlock, GhostOrigin, Quaternion.identity);
                    pre_Block = Instantiate(ZBlock, Origin, Quaternion.identity);
                    ghostBlock = GameObject.FindGameObjectWithTag("GhostBlock").GetComponent<GhostBlock>();
                    ghostBlock.BlockGeneration();
                    ZNumber--;
                    leftBlock();
                    break;
            }
        }
    }


   
      


    public void Slide() {
        SoundManager.instance.PlayEffectSound();
        int WallSlide=0;
        int FrontSlide=0;
        int FloorSlide=0;

        for (int i = 0; i < 64; i++) {
            if (stage_Floor[i] == 1) {
                Physics.Raycast(floor[i].transform.position, new Vector3(0, 1, 0), out hit, maxDistance); {
                    if (hit.collider == null) {
                        FloorSlide += 1;
                        Debug.Log("바닥 있어야 할 것이 없음");
                    }
                }
            } 
            else if (stage_Floor[i] == 0) {
                if (Physics.Raycast(floor[i].transform.position, new Vector3(0, 1, 0), out hit, maxDistance)) {
                    if (hit.collider.gameObject.tag == "FixedBlock" || hit.collider.gameObject.tag == "OnFixedBlock") {
                        Debug.Log("바닥 없어야 할 것이 있음");
                        FloorSlide += 1;
                    }
                }
            }
        }




        for (int t = 0; t < 64; t++) {

            if (stage_Wall[t] == 1) {
                Physics.Raycast(wall[t].GetComponent<Transform>().position, new Vector3(0, 0, 1), out hit, maxDistance);
                if (hit.collider == null) {
                WallSlide += 1;
                Debug.Log("벽 있어야 할 것이 없음");
                }

                
            }else if (stage_Wall[t] == 0) {
                if (Physics.Raycast(wall[t].transform.position, new Vector3(0, 0, 1), out hit, maxDistance)) {
                    if (hit.collider.gameObject.tag == "FixedBlock" || hit.collider.gameObject.tag == "OnFixedBlock") {
                        Debug.Log("벽 없어야 할 것이 있음");
                        WallSlide += 1;
                    }
                }
            }
        }
    

    
        for (int j = 0; j< 64; j++) {
            if (stage_FrontWall[j] == 1) {
                Physics.Raycast(frontwall[j].transform.position, new Vector3(1, 0, 0), out hit, maxDistance); {
                    if (hit.collider == null) {
                        Debug.Log("앞벽 있어야 할 것이 없음");
                        FrontSlide += 1;
                    }


                }
            } else if (stage_FrontWall[j] == 0) {
                if (Physics.Raycast(frontwall[j].transform.position, new Vector3(1, 0, 0), out hit, maxDistance)) {
                    if (hit.collider.gameObject.tag == "FixedBlock" || hit.collider.gameObject.tag == "OnFixedBlock") {
                        FrontSlide += 1;
                        Debug.Log("앞벽 없어야 할 것이 있음");
                    }
                }
            }
        }



        if (WallSlide + FrontSlide + FloorSlide > 0) {
            int Sum = WallSlide + FrontSlide + FloorSlide;
            Debug.Log("실패");
            playUI.SetActive(false);
            SlideButton.SetActive(false);
            FailMenu.SetActive(true);
            OnPlay = false;
            Fail = true;
            if(Fail == true) {
                FailEffect();
            }
        }

        else if(WallSlide + FrontSlide + FloorSlide == 0) {

            Debug.Log("성공");
            PlayerPrefs.SetInt(""+ stageManager.StageLevel, 1);
            playUI.SetActive(false);
            SlideButton.SetActive(false);
            ClearMenu.SetActive(true);
            OnPlay = false;
            Clear = true;
            if (Clear == true) {
                ClearEffect();
            }
        }
    }

    void FailEffect() {

    }

    void ClearEffect() {

    }

    void CloseAllBlock() {
        GameObject[] Blocks = GameObject.FindGameObjectsWithTag("Block");
        GameObject[] OnFixedBlocks = GameObject.FindGameObjectsWithTag("OnFixedBlock");
        GameObject[] FixedBlocks = GameObject.FindGameObjectsWithTag("FixedBlock");
        GameObject[] ParentBlocks = GameObject.FindGameObjectsWithTag("ParentBlock");

        foreach (GameObject blocks in Blocks) {
            Destroy(blocks);
        }
        foreach (GameObject blocks in OnFixedBlocks) {
            Destroy(blocks);
        }
        foreach (GameObject blocks in FixedBlocks) {
            Destroy(blocks);
        }
        foreach (GameObject blocks in ParentBlocks) {
            Destroy(blocks);
        }
        
    }
    
    public void Retry() {
        FailMenu.SetActive(false);
        ClearMenu.SetActive(false);
        PauseMenu.SetActive(false);
        SlideButton.SetActive(false);
        CloseAllBlock();
        GameObject.Find("StageManager").SendMessage("stage" + stageManager.StageLevel);
        PreReady();
        SoundManager.instance.PlayEffectSound();
    }

    public void NextLevel() {
        FailMenu.SetActive(false);
        ClearMenu.SetActive(false);
        PauseMenu.SetActive(false);
        SlideButton.SetActive(false);
        CloseAllBlock();
        if (stageManager.StageLevel != 130 || stageManager.StageLevel != 230 || stageManager.StageLevel != 330 || stageManager.StageLevel != 430 || stageManager.StageLevel != 530) {
            GameObject.Find("StageManager").SendMessage("stage" + (stageManager.StageLevel + 1));
        }
        PreReady();
        SoundManager.instance.PlayEffectSound();
    }

    public void oPenPauseMene() {

        SoundManager.instance.PlayEffectSound();

        if(Clear == true) {
            ClearMenu.SetActive(true);
        }
        else if(Fail == true) {
            FailMenu.SetActive(true);
        }
        else {
            PauseMenu.SetActive(true);
        }


    }

    public void openMainMenu() {
        SlideButton.SetActive(false);
        FailMenu.SetActive(false);
        ClearMenu.SetActive(false);
        PauseMenu.SetActive(false);
        AllWall.SetActive(false);
        playUI.SetActive(false);
        CloseAllBlock();
        mainMenu.SetActive(true);

        OnPlay = false;
        SoundManager.instance.PlayEffectSound();
    }

    public void CloseMenu() {
        FailMenu.SetActive(false);
        ClearMenu.SetActive(false);
        PauseMenu.SetActive(false);
        playUI.SetActive(true);
        SoundManager.instance.PlayEffectSound();
    }



    public void CallVari() {
        A1Number = stageManager.A1Number;
        A2Number = stageManager.A2Number;
        INumber = stageManager.INumber;
        ONumber = stageManager.ONumber;
        PNumber = stageManager.PNumber;
        TNumber = stageManager.TNumber;
        ZNumber = stageManager.ZNumber;


        stage_Floor = stageManager.stage_Floor;
        stage_Wall = stageManager.stage_Wall;
        stage_FrontWall = stageManager.stage_FrontWall;
    }

}


