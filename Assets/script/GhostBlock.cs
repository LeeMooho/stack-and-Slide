using UnityEngine;

public class GhostBlock : MonoBehaviour {
    Block source;
    Renderer[] visuals;

    public void BlockGeneration(Block block) {
        source = block;
        visuals = GetComponentsInChildren<Renderer>();
        // The preview must never intercept gameplay or stage-clear queries.
        foreach (Collider collider in GetComponentsInChildren<Collider>(true))
            collider.enabled = false;
    }

    void LateUpdate() {
        if (!source || !source.CompareTag("Block")) {
            Destroy(transform.parent.gameObject);
            return;
        }

        bool visible = source.TryGetDropDistance(out float distance);
        foreach (Renderer visual in visuals)
            visual.enabled = visible;

        if (visible) {
            Transform piece = source.transform.parent;
            transform.parent.SetPositionAndRotation(
                piece.position + Vector3.down * distance, piece.rotation);
        }
    }
}
