using System;
using System.Collections.Generic;
using System.IO;

namespace StackSlide {
    public interface IProgressStore {
        string Read();
        void Write(string data, IEnumerable<int> cleared);
    }

    public sealed class Attempt {
        public readonly int Id, Level;
        public double Seconds { get; private set; }
        public void Tick(double delta) {
            if (!Complete && delta > 0 && !double.IsInfinity(delta)) Seconds += delta;
        }
        public int Checks, Used, Score, Stars, Combo;
        public bool Complete => Stars > 0;
        int last = -1;

        public Attempt(int id, int level) { Id = id; Level = level; }

        public bool Spawn(int session, int total) {
            if (session != Id || Complete || total != Used + 1) return false;
            Used = total;
            Combo = 0;
            last = -1;
            return true;
        }

        public bool Judge(int errors, bool ready) {
            if (Complete) return false;
            Checks++;
            Combo = errors < last ? Combo + 1 : 0;
            last = errors;
            if (!ready || errors != 0) return false;
            Score = (int)Math.Max(100, 1000 - Math.Ceiling(Seconds) * 2 - (Checks - 1) * 100.0);
            Stars = Seconds <= 60 && Checks == 1 ? 3 : Seconds <= 180 && Checks <= 3 ? 2 : 1;
            return true;
        }
    }

    public sealed class Progress {
        public static readonly string[] Names = {
            "Place your first block", "Clear a stage", "Clear on the first check",
            "Clear in 60 seconds", "Clear three different stages", "Use ten blocks"
        };
        public struct Record { public int Score, Stars; public double Seconds; }
        readonly Dictionary<int, Record> best = new Dictionary<int, Record>();
        readonly IProgressStore store;
        public bool Hints = true, Contrast, Reduced, Unsaved;
        public int Blocks { get; private set; }
        public int Badges { get; private set; }
        public int XP { get; private set; }
        public int Clears => best.Count;
        public Record Best(int level) => best.TryGetValue(level, out var record) ? record : default(Record);

        public Progress(IProgressStore storage) {
            store = storage;
            try {
                string data = store.Read();
                if (string.IsNullOrEmpty(data)) return;
                using (var reader = new BinaryReader(new MemoryStream(Convert.FromBase64String(data)))) {
                    if (reader.ReadInt32() != 1) throw new InvalidDataException();
                    int blocks = reader.ReadInt32(), badges = reader.ReadInt32(), flags = reader.ReadByte();
                    int count = reader.ReadInt32();
                    if (blocks < 0 || badges < 0 || badges > 63 || flags > 7 || count < 0 || count > 10000)
                        throw new InvalidDataException();
                    for (int i = 0; i < count; i++) {
                        int key = reader.ReadInt32(), score = reader.ReadInt32(), stars = reader.ReadInt32();
                        double seconds = reader.ReadDouble();
                        if (key <= 0 || score < 100 || score > 1000 || stars < 1 || stars > 3 ||
                            !(seconds >= 0 && seconds < double.MaxValue)) throw new InvalidDataException();
                        best.Add(key, new Record { Score = score, Stars = stars, Seconds = seconds });
                        XP += score;
                    }
                    if (reader.BaseStream.Position != reader.BaseStream.Length) throw new InvalidDataException();
                    Blocks = blocks;
                    Badges = badges;
                    Hints = (flags & 1) != 0;
                    Contrast = (flags & 2) != 0;
                    Reduced = (flags & 4) != 0;
                }
            } catch (Exception) {
                best.Clear();
                XP = 0;
                Unsaved = true;
                // Preserve unreadable or future-version data instead of overwriting it.
                readFailed = true;
            }
        }

        bool readFailed;
        public void Save() {
            if (readFailed) return;
            try {
                using (var stream = new MemoryStream())
                using (var writer = new BinaryWriter(stream)) {
                    writer.Write(1);
                    writer.Write(Blocks);
                    writer.Write(Badges);
                    writer.Write((byte)((Hints ? 1 : 0) | (Contrast ? 2 : 0) | (Reduced ? 4 : 0)));
                    writer.Write(best.Count);
                    foreach (var pair in best) {
                        writer.Write(pair.Key);
                        writer.Write(pair.Value.Score);
                        writer.Write(pair.Value.Stars);
                        writer.Write(pair.Value.Seconds);
                    }
                    store.Write(Convert.ToBase64String(stream.ToArray()), best.Keys);
                }
                Unsaved = false;
            } catch (Exception) { Unsaved = true; }
        }

        public void CountBlock() {
            Blocks++;
            Badges |= Blocks >= 10 ? 33 : 1;
            Save();
        }

        public void Clear(Attempt attempt) {
            if (!attempt.Complete) return;
            var record = Best(attempt.Level);
            XP += Math.Max(0, attempt.Score - record.Score);
            record.Seconds = record.Score == 0 ? attempt.Seconds : Math.Min(record.Seconds, attempt.Seconds);
            record.Score = Math.Max(attempt.Score, record.Score);
            record.Stars = Math.Max(attempt.Stars, record.Stars);
            best[attempt.Level] = record;
            Badges |= 2;
            if (attempt.Checks == 1) Badges |= 4;
            if (attempt.Seconds <= 60) Badges |= 8;
            if (Clears >= 3) Badges |= 16;
            Save();
        }
    }
}
