using UnityEngine;

namespace StackSlide {
    public interface IProjectionProbe {
        bool Occupied(Vector3 origin, Vector3 direction);
    }

    public sealed class BlockProbe : IProjectionProbe {
        readonly int mask = LayerMask.GetMask("Block");
        public bool Occupied(Vector3 origin, Vector3 direction) {
            return Physics.Raycast(origin, direction, 10f, mask, QueryTriggerInteraction.Collide);
        }
    }

    public enum Cell { Empty, Match, Missing, Extra }

    public sealed class Verdict {
        public readonly int[] Errors = new int[3];
        public readonly Cell[] Cells = new Cell[192];
        public int Missing, Extra;
        public int Total => Missing + Extra;
    }

    public sealed class Projection {
        readonly Renderer[] tiles = new Renderer[192];
        readonly Color[] original = new Color[192];
        readonly Vector3[] directions = { Vector3.up, Vector3.forward, Vector3.right };
        readonly IProjectionProbe probe;
        readonly int[][] goals;
        public Verdict Last { get; private set; }

        public Projection(GameObject[][] faces, int[][] goals, IProjectionProbe probe) {
            this.goals = goals;
            this.probe = probe;
            for (int i = 0; i < tiles.Length; i++) {
                tiles[i] = faces[i / 64][i % 64].GetComponent<Renderer>();
                original[i] = tiles[i].material.color;
            }
        }

        public Verdict Evaluate() {
            Physics.SyncTransforms();
            var result = new Verdict();
            for (int i = 0; i < tiles.Length; i++) {
                int face = i / 64;
                bool actual = probe.Occupied(tiles[i].transform.position, directions[face]);
                bool wanted = goals[face][i % 64] == 1;
                result.Cells[i] = wanted ? (actual ? Cell.Match : Cell.Missing)
                                         : (actual ? Cell.Extra : Cell.Empty);
                if (actual == wanted) continue;
                result.Errors[face]++;
                if (wanted) result.Missing++;
                else result.Extra++;
            }
            return Last = result;
        }

        public void Reset(bool contrast) {
            Last = null;
            Paint(contrast);
        }

        public void Paint(bool contrast) {
            for (int i = 0; i < tiles.Length; i++) {
                Color color = original[i];
                if (Last == null) {
                    if (goals[i / 64][i % 64] == 1) color = contrast ? Color.yellow : Color.cyan;
                } else {
                    switch (Last.Cells[i]) {
                        case Cell.Match: color = contrast ? Color.cyan : Color.green; break;
                        case Cell.Missing: color = contrast ? Color.yellow : new Color(1f, .57f, .05f); break;
                        case Cell.Extra: color = contrast ? Color.magenta : Color.red; break;
                    }
                }
                tiles[i].material.color = color;
            }
        }

        public void Restore() {
            for (int i = 0; i < tiles.Length; i++) tiles[i].material.color = original[i];
        }
    }
}
