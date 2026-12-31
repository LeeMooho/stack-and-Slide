namespace StackSlide {
    public enum Cell { Empty, Match, Missing, Extra }

    public sealed class Verdict {
        public readonly int[] Errors = new int[3];
        public readonly Cell[] Cells = new Cell[192];
        public int Missing, Extra;
        public int Total => Missing + Extra;

        internal void Observe(int index, bool wanted, bool actual) {
            Cells[index] = wanted ? (actual ? Cell.Match : Cell.Missing)
                                  : (actual ? Cell.Extra : Cell.Empty);
            if (actual == wanted) return;
            Errors[index / 64]++;
            if (wanted) Missing++;
            else Extra++;
        }
    }
}
