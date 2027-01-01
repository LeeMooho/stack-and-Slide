using UnityEditor;
using UnityEngine;

public static class LandingChecks {
    [MenuItem("Tools/Stack and Slide/Check landing")]
    public static void Run() {
        if (Application.isPlaying) throw new System.InvalidOperationException("Run in Edit Mode.");
        var root = new GameObject("Landing checks");
        try {
            root.transform.position = new Vector3(500, 0, 500);
            var floor = root.AddComponent<BoxCollider>();
            root.tag = "Floor";
            floor.size = new Vector3(8, 1, 8);
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/IBlock.prefab");
            var piece = Object.Instantiate(prefab, root.transform, false).transform;
            piece.localPosition = Vector3.up * 4;
            var block = piece.GetComponentInChildren<Block>();
            Expect(block, 3f);

            var support = new GameObject("Edge support");
            support.transform.SetParent(root.transform, false);
            support.tag = "FixedBlock";
            var trigger = support.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.size = Vector3.one * 0.95f;
            support.transform.localPosition = new Vector3(-1.5f, 1, 0);
            Expect(block, 2f);
            support.transform.localPosition += Vector3.left * 0.5f;
            Expect(block, 2f);
            support.transform.localPosition += Vector3.left * 0.5f;
            Expect(block, 3f);

            piece.localRotation = Quaternion.Euler(0, 0, 90);
            Expect(block, 1.5f);
            piece.localPosition = Vector3.up * 2.5f;
            Expect(block, 0f);
            floor.enabled = false;
            Physics.SyncTransforms();
            if (block.TryGetDropDistance(out _))
                throw new System.Exception("Unexpected support after floor removal");
            Debug.Log("Landing checks passed");
        } finally {
            Object.DestroyImmediate(root);
        }
    }

    static void Expect(Block block, float expected) {
        Physics.SyncTransforms();
        if (!block.TryGetDropDistance(out float actual) || Mathf.Abs(actual - expected) > 0.0001f)
            throw new System.Exception($"Expected {expected}, got {actual}");
    }
}
