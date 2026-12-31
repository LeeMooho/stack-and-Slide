using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace StackSlide {
    [CreateAssetMenu(menuName = "Stack and Slide/Piece")]
    public sealed class PieceAsset : ScriptableObject {
        public int id;
        public GameObject prefab, ghost;
    }

    [System.Serializable]
    public sealed class PieceBinding {
        public PieceAsset asset;
        public GameObject icon;
        public Text counter;
        public PieceSlot Resolve() => new PieceSlot(asset.id, asset.prefab, asset.ghost, icon, counter);
    }

    public sealed class PieceSlot {
        public readonly int Id;
        readonly GameObject prefab, ghost, icon;
        readonly Text counter;
        public int Remaining { get; private set; }

        public PieceSlot(int id, GameObject prefab, GameObject ghost, GameObject icon, Text counter) {
            Id = id;
            this.prefab = prefab;
            this.ghost = ghost;
            this.icon = icon;
            this.counter = counter;
        }

        public void Validate(HashSet<GameObject> icons, HashSet<Text> counters) {
            if (Id <= 0 || !prefab || !ghost || !icon || !counter ||
                !prefab.activeSelf || !ghost.activeSelf || !icons.Add(icon) || !counters.Add(counter))
                throw new System.ArgumentException("Missing piece binding " + Id);
            var block = prefab.GetComponentInChildren<Block>();
            var preview = ghost.GetComponentInChildren<GhostBlock>();
            if (!block || !preview || !block.enabled || !preview.enabled ||
                block.transform.parent != prefab.transform || preview.transform.parent != ghost.transform ||
                !block.CompareTag("Block") || block.gameObject.layer != LayerMask.NameToLayer("Block") ||
                !System.Array.Exists(block.GetComponents<BoxCollider>(), c => c.enabled && c.isTrigger))
                throw new System.ArgumentException("Invalid piece prefab " + Id);
        }

        public void SetCount(int count, RectTransform location) {
            Remaining = count;
            icon.SetActive(count > 0);
            if (count == 0) return;
            icon.transform.position = location.position;
            counter.text = count.ToString();
        }

        public Block Spawn(Transform root, System.Func<bool> current) {
            // Instantiation can synchronously run user callbacks that retire this session.
            var piece = Object.Instantiate(prefab, new Vector3(5,9,5), Quaternion.identity, root);
            if (!current() || !piece) return null;
            var block = piece.GetComponentInChildren<Block>();
            var shadow = Object.Instantiate(ghost, new Vector3(5,2,5), Quaternion.identity, root);
            if (!current() || !shadow || !block) return null;
            shadow.GetComponentInChildren<GhostBlock>().BlockGeneration(block);
            return block;
        }
    }
}
