using System.Collections.Generic;
using StackSlide;
using UnityEngine;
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

    public GameObject GhostA1Block;
    public GameObject GhostA2Block;
    public GameObject GhostIBlock;
    public GameObject GhostOBlock;
    public GameObject GhostPBlock;
    public GameObject GhostTBlock;
    public GameObject GhostZBlock;


    public Text A1Text;
    public Text A2Text;
    public Text IText;
    public Text OText;
    public Text PText;
    public Text TText;
    public Text ZText;
    public Text StageText;

    public Challenge[] challenges = new Challenge[0];
    public PieceBinding[] pieces = new PieceBinding[0];
    public event System.Action<int, Verdict> Judged;
    public IProjectionProbe Probe { get; set; }
    public IProgressStore Store { get; set; }
    StageManager legacy;
    PlayHud hud;
    Progress progress;
    Attempt attempt;
    Projection board;
    Dictionary<int, PieceSlot> slots;
    GameObject roots;
    Block active;
    bool paused, spawning;
    int serial, spawned;

    bool Playing => attempt != null && !attempt.Complete && !paused && !hud.Modal;
    bool Ready => !active && !spawning && !System.Linq.Enumerable.Any(slots.Values, s => s.Remaining > 0);

    void Awake() {
        legacy = GameObject.Find("StageManager").GetComponent<StageManager>();
        progress = new Progress(Store ?? new LocalStore());
        hud = new GameObject("Stack and Slide HUD", typeof(RectTransform)).AddComponent<PlayHud>();
        hud.Build(progress, SelectStage, Slide, () => board?.Paint(progress.Contrast));
        openMainMenu();
    }

    void OnDestroy() {
        if (hud) Destroy(hud.gameObject);
        if (roots) Destroy(roots);
    }

    void OnApplicationPause(bool pause) {
        if (pause && progress != null && progress.Unsaved) progress.Save();
    }

    void Update() {
        if (Playing) attempt.Tick(Time.deltaTime);
        SlideButton.SetActive(Playing && Ready);
        hud.Draw(attempt, board?.Last, Playing);
    }

    // Preserve serialized references in stage1_1. Extensions use the inspector arrays.
    Dictionary<int, PieceSlot> Bindings() {
        var result = new Dictionary<int, PieceSlot>();
        result.Add(1, new PieceSlot(1, A1Block, GhostA1Block, A1Image, A1Text));
        result.Add(2, new PieceSlot(2, A2Block, GhostA2Block, A2Image, A2Text));
        result.Add(3, new PieceSlot(3, IBlock, GhostIBlock, IImage, IText));
        result.Add(4, new PieceSlot(4, OBlock, GhostOBlock, OImage, OText));
        result.Add(5, new PieceSlot(5, PBlock, GhostPBlock, PImage, PText));
        result.Add(6, new PieceSlot(6, TBlock, GhostTBlock, TImage, TText));
        result.Add(7, new PieceSlot(7, ZBlock, GhostZBlock, ZImage, ZText));
        foreach (var binding in pieces) {
            var slot = binding.Resolve();
            result.Add(slot.Id, slot);
        }
        var icons = new HashSet<GameObject>();
        var counters = new HashSet<Text>();
        foreach (var slot in result.Values) slot.Validate(icons, counters);
        return result;
    }

    public void SelectStage(int id) {
        Plan plan;
        Dictionary<int, PieceSlot> next;
        var faces = new[] { floor, wall, frontwall };
        try {
            next = Bindings();
            var custom = new Dictionary<int, Challenge>();
            foreach (var asset in challenges) {
                if (asset.id <= 601) throw new System.ArgumentException("Custom IDs start at 602");
                custom.Add(asset.id, asset);
            }
            plan = custom.ContainsKey(id) ? custom[id].Snapshot() : Plan.BuiltIn(id, legacy);
            var used = new HashSet<int>();
            foreach (var item in plan.Inventory) {
                if (item.count <= 0 || !next.ContainsKey(item.pieceId) || !used.Add(item.pieceId))
                    throw new System.ArgumentException("Invalid stock");
            }
            for (int i = 0; i < used.Count; i++)
                if (i >= Location.Length || !Location[i]) throw new System.ArgumentException("Missing slot");
            foreach (var face in faces)
                if (face.Length != 64 || System.Array.Exists(face, c => !c || !c.GetComponent<Renderer>()))
                    throw new System.ArgumentException("Invalid board");
        } catch (System.Exception error) {
            Debug.LogError("Cannot start challenge: " + error.Message);
            return;
        }

        EndSession();
        slots = next;
        attempt = new Attempt(serial, id);
        roots = new GameObject("Attempt " + serial);
        mainMenu.SetActive(false);
        playUI.SetActive(true);
        AllWall.SetActive(true);
        board = new Projection(faces, plan.Goals, Probe ?? new BlockProbe());
        board.Reset(progress.Contrast);
        foreach (var slot in slots.Values) slot.SetCount(0, null);
        int index = 0;
        foreach (var item in plan.Inventory)
            slots[item.pieceId].SetCount(item.count, Location[index++]);
        // The new banner occupies the old title's top-centre position.
        StageText.enabled = false;
        hud.Title = plan.Title;
        GameObject.Find("CamController").GetComponent<CameraMove>().SetPos();
        SoundManager.instance?.PlayEffectSound();
    }

    static void Retire(GameObject root) {
        if (!root) return;
        root.SetActive(false);
        Destroy(root);
    }

    void EndSession() {
        serial++;
        attempt = null;
        active = null;
        spawned = 0;
        paused = spawning = false;
        board?.Restore();
        board = null;
        Retire(roots);
        roots = null;
        hud.CancelEffects();
        ClosePanels();
        SlideButton.SetActive(false);
    }

    public void GenerateBlock(int id) {
        if (!Playing || active || spawning || !slots.TryGetValue(id, out var slot) || slot.Remaining == 0) return;
        var run = attempt;
        spawning = true;
        var pair = new GameObject("Piece " + id);
        pair.transform.SetParent(roots.transform, false);
        bool committed = false;
        try {
            var piece = slot.Spawn(pair.transform, () => attempt == run);
            if (!piece || attempt != run || !run.Spawn(serial, spawned + 1)) return;
            spawned++;
            committed = true;
            active = piece;
            piece.InputAllowed = () => attempt == run && Playing;
            int previous = progress.Badges;
            progress.CountBlock();
            if (attempt != run) return;
            board.Reset(progress.Contrast);
            hud.ClearFeedback();
            Badges(previous);
            int index = 0;
            foreach (var entry in slots.Values) {
                int left = entry.Remaining - (entry == slot ? 1 : 0);
                entry.SetCount(left, left > 0 ? Location[index++] : null);
                if (attempt != run) return;
            }
            SoundManager.instance?.PlayEffectSound();
        } finally {
            if (!committed) Retire(pair);
            if (attempt == run) spawning = false;
        }
    }

    void Badges(int previous) {
        for (int i = 0; i < Progress.Names.Length; i++)
            if (((progress.Badges & ~previous) & (1 << i)) != 0)
                hud.Notify("Unlocked: " + Progress.Names[i]);
    }

    public void Slide() {
        if (!Playing || spawning) return;
        var run = attempt;
        var result = board.Evaluate();
        if (attempt != run) return;
        board.Paint(progress.Contrast);
        if (run.Judge(result.Total, Ready)) {
            int previous = progress.Badges;
            progress.Clear(run);
            if (attempt != run) return;
            hud.Notify($"Stage clear!   {run.Score} points   {run.Stars}/3 stars", true);
            Badges(previous);
            playUI.SetActive(false);
            SlideButton.SetActive(false);
            ClearMenu.SetActive(true);
        } else if (result.Total == 0) hud.Notify("Finish placing all blocks, then check again.");
        else if (run.Combo > 0) hud.Notify("Improvement streak x" + run.Combo);
        else if (Ready) hud.Notify("Try again from the pause menu.");
        if (attempt == run) Judged?.Invoke(run.Id, result);
    }

    public void ReloadChallenge() {
        if (attempt != null) SelectStage(attempt.Level);
    }

    public void Retry() => ReloadChallenge();

    public void NextLevel() {
        if (attempt == null) return;
        int id = attempt.Level;
        if (id % 100 == 30 || id >= 601) openMainMenu();
        else SelectStage(id + 1);
    }

    public void oPenPauseMene() {
        if (attempt == null || hud.Modal) return;
        paused = true;
        (attempt.Complete ? ClearMenu : PauseMenu).SetActive(true);
    }

    public void openMainMenu() {
        EndSession();
        playUI.SetActive(false);
        AllWall.SetActive(false);
        mainMenu.SetActive(true);
    }

    void ClosePanels() {
        FailMenu.SetActive(false);
        ClearMenu.SetActive(false);
        PauseMenu.SetActive(false);
    }

    public void CloseMenu() {
        ClosePanels();
        paused = false;
        playUI.SetActive(attempt != null);
    }
}
