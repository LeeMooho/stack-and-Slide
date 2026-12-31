using System;
using UnityEngine;

namespace StackSlide {
    [Serializable]
    public struct Stock {
        public int pieceId, count;
        public Stock(int id, int quantity) { pieceId = id; count = quantity; }
    }

    [CreateAssetMenu(menuName = "Stack and Slide/Challenge")]
    public sealed class Challenge : ScriptableObject {
        public int id;
        public string title;
        public Stock[] inventory;
        public int[] floor, wall, front;

        public Plan Snapshot() => new Plan(id, title, inventory, floor, wall, front);
    }

    public sealed class Plan {
        public readonly int Id;
        public readonly string Title;
        public readonly Stock[] Inventory;
        public readonly int[][] Goals;
        public Plan(int id, string title, Stock[] inventory, params int[][] faces) {
            if (id <= 0 || string.IsNullOrWhiteSpace(title) || inventory == null || inventory.Length == 0 ||
                faces.Length != 3) throw new ArgumentException("Invalid challenge");
            Id = id;
            Title = title;
            Inventory = (Stock[])inventory.Clone();
            Goals = new int[3][];
            for (int i = 0; i < 3; i++) {
                int[] face = faces[i];
                if (face == null || face.Length != 64 || !Array.Exists(face, x => x == 1) ||
                    Array.Exists(face, x => x != 0 && x != 1)) throw new ArgumentException("Invalid projection");
                Goals[i] = (int[])face.Clone();
            }
        }

        static int[] Face(params int[] indices) {
            var face = new int[64];
            foreach (int i in indices) face[i] = 1;
            return face;
        }

        public static Plan BuiltIn(int id, StageManager legacy) {
            if (id == 102) return new Plan(id, "Warm-up I", new[] { new Stock(3, 1) },
                Face(19,27,35,43), Face(58,59,60,61), Face(59));
            if (id == 103) return new Plan(id, "Flat square", new[] { new Stock(4, 1) },
                Face(27,28,35,36), Face(59,60), Face(59,60));

            legacy.ResetStage();
            legacy.LoadLegacy(id);
            int[] counts = { legacy.A1Number, legacy.A2Number, legacy.INumber, legacy.ONumber,
                             legacy.PNumber, legacy.TNumber, legacy.ZNumber };
            var items = new System.Collections.Generic.List<Stock>();
            for (int i = 0; i < counts.Length; i++)
                if (counts[i] != 0) items.Add(new Stock(i + 1, counts[i]));
            return new Plan(id, id == 101 ? "Original tower" : "Stage " + id, items.ToArray(),
                legacy.stage_Floor, legacy.stage_Wall, legacy.stage_FrontWall);
        }
    }
}
