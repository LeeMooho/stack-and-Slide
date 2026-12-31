using UnityEngine;

public class Block : MonoBehaviour {
    const float Step = 0.5f;
    const float HalfCell = 0.5f;
    const float Tolerance = 0.0001f;
    // The four unit cells use slightly inset trigger boxes to avoid touching neighbours.
    static readonly Vector3 Probe = Vector3.one * 0.475f;
    RaycastHit[] hits = new RaycastHit[16];
    BoxCollider[] cells;
    ControlBlock controlBlock;
    float nextDrop;

    void Awake() {
        controlBlock = GameObject.Find("ControlBlock").GetComponent<ControlBlock>();
    }

    // A negative gap means a lateral move or rotation entered an occupied cell.
    // Infinity means there is no support under any part of the piece.
    float DropDistance() {
        if (cells == null) cells = GetComponents<BoxCollider>();
        float nearest = float.PositiveInfinity;
        foreach (BoxCollider cell in cells) {
            if (!cell.enabled || !cell.isTrigger) continue;
            Vector3 center = transform.TransformPoint(cell.center);
            int count;
            while (true) {
                count = Physics.BoxCastNonAlloc(center, Probe, Vector3.down, hits,
                    Quaternion.identity, Mathf.Infinity, Physics.AllLayers, QueryTriggerInteraction.Collide);
                if (count < hits.Length) break;
                System.Array.Resize(ref hits, hits.Length * 2);
            }

            for (int i = 0; i < count; i++) {
                Collider support = hits[i].collider;
                float top;
                if (support.CompareTag("Floor"))
                    top = support.bounds.max.y;
                else if (support.CompareTag("FixedBlock"))
                    // Fixed triggers are 0.95 wide, but stacked cells are one unit apart.
                    top = support.bounds.center.y + HalfCell;
                else
                    continue;

                nearest = Mathf.Min(nearest, center.y - HalfCell - top);
            }
        }
        return nearest;
    }

    public bool TryGetDropDistance(out float distance) {
        float gap = DropDistance();
        distance = Mathf.Max(0f, gap);
        return gap >= -Tolerance && !float.IsInfinity(gap);
    }

    public System.Func<bool> InputAllowed;

    void Update() {
        if (InputAllowed != null && !InputAllowed()) return;
        Transform piece = transform.parent;
        Vector3 previousPosition = piece.position;
        Quaternion previousRotation = piece.rotation;

        if (Input.GetKeyDown(KeyCode.LeftArrow) || controlBlock.LeftArrow) {
            piece.Translate(Vector3.right * Step, Space.World);
            SoundManager.instance.PlayClickSound();
            controlBlock.LeftArrow = false;
        }

        if (Input.GetKeyDown(KeyCode.RightArrow) || controlBlock.RightArrow) {
            piece.Translate(Vector3.left * Step, Space.World);
            SoundManager.instance.PlayClickSound();
            controlBlock.RightArrow = false;
        }

        if (Input.GetKeyDown(KeyCode.UpArrow) || controlBlock.UpArrow) {
            piece.Translate(Vector3.back * Step, Space.World);
            SoundManager.instance.PlayClickSound();
            controlBlock.UpArrow = false;
        }

        if (Input.GetKeyDown(KeyCode.DownArrow) || controlBlock.DownArrow) {
            piece.Translate(Vector3.forward * Step, Space.World);
            SoundManager.instance.PlayClickSound();
            controlBlock.DownArrow = false;
        }

        if (Input.GetKeyDown(KeyCode.Z) || controlBlock.XRotation) {
            piece.Rotate(new Vector3(90, 0, 0), Space.World);
            SoundManager.instance.PlayClickSound();
            controlBlock.XRotation = false;

        }

        if (Input.GetKeyDown(KeyCode.X) || controlBlock.YRotation) {
            piece.Rotate(new Vector3(0, 90, 0), Space.World);
            SoundManager.instance.PlayClickSound();
            controlBlock.YRotation = false;
        }

        if (Input.GetKeyDown(KeyCode.C) || controlBlock.ZRotation) {
            piece.Rotate(new Vector3(0, 0, 90), Space.World);
            SoundManager.instance.PlayClickSound();
            controlBlock.ZRotation = false;
        }

        if (Input.GetKeyDown(KeyCode.S) || controlBlock.UpMove) {
            piece.Translate(Vector3.up * Step, Space.World);
            SoundManager.instance.PlayClickSound();
            controlBlock.UpMove = false;
        }

        if ((piece.position != previousPosition || piece.rotation != previousRotation)
            && DropDistance() < -Tolerance)
            piece.SetPositionAndRotation(previousPosition, previousRotation);

        if (Time.time < nextDrop || !(Input.GetKey(KeyCode.A) || controlBlock.DownMove))
            return;

        controlBlock.DownMove = false;
        if (!TryGetDropDistance(out float distance)) return;

        nextDrop = Time.time + 0.2f;
        SoundManager.instance.PlayClickSound();
        bool landed = distance <= Step + Tolerance;
        piece.Translate(Vector3.down * (landed ? distance : Step), Space.World);
        if (landed) {
            gameObject.tag = "FixedBlock";
            enabled = false;
            Destroy(this);
        }
    }
}
