# Playing Stack and Slide

Open Assets/Scenes/stage1_1.unity and press Play. Choose **Stages / Stats** and pick 101, 102 or 103. The existing stage selector also works. Picking a stage starts a fresh attempt. Choose a piece from the inventory. Use arrows to move, Z/X/C for quarter turns around X/Y/Z, A to descend and S to lift. The ghost previews the landing. A landed piece is fixed.

**Check** samples all three faces, including the moving piece. The original Slide button becomes available after the inventory is placed. Both count as checks. Moving leaves the last check visible. Check again to update it. Each consecutive decrease in total errors adds one improvement. A new piece clears the comparison. Finish placing all pieces before the winning check.

| Cell | Standard | High contrast |
| --- | --- | --- |
| Target before checking | Cyan | Yellow |
| Missing | Orange | Yellow |
| Extra | Red | Magenta |
| Matching occupied | Green | Cyan |

Empty matches retain their original color. The match count includes empty matches. **Stages / Stats** pauses the attempt clock and locks block input. It offers hints, high contrast, reduced motion and six local achievements. Scroll for progress and total XP.

## Records

Only the first completed check seals an attempt. Score is max(100, 1000 − 2 × rounded-up seconds − 100 × previous checks). A first-check clear within 60 seconds gives three stars. Up to three checks within 180 seconds give two. Other clears give one. XP sums the best score for each stage. Fastest time and best stars are tracked independently. Using a block counts when its pair spawns successfully.

PlayerPrefs stores the local versioned record. UNSAVED means the in-memory result may be lost on exit. Failed writes retry on application pause. Unreadable data is left intact. No platform account or cloud sync is used.

## Editor verification

Use Unity 6000.6.5f1. Check the existing scene without editing its Inspector. Test a narrow portrait view, landscape, a simulated notch, scrolling and touch controls. Try moving with the settings panel open. Verify repeated checks, a retry, a return to menu during celebration and a restart after saving. Check all three challenges against [the layouts](challenge-layouts.md). Monitor the console and verify the pause and slide buttons remain usable. Standalone model and geometry checks do not exercise Unity physics, canvas layout or device storage.
