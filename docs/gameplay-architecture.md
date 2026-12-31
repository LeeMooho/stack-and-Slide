# Extending gameplay

The existing stage component keeps its serialized scene references and UnityEvent entry points. It coordinates five modules under Assets/Gameplay. No manual setup is needed for the built-in stages.

1. **Data** creates a Plan snapshot before replacing an attempt. Legacy stage methods remain available through StageManager. The runtime overrides 102 and 103 with short challenges. Create a Stack and Slide/Challenge asset with a unique ID above 601, a title, positive counts per unique piece ID and three 64-entry binary masks in scene array order. Add it to the stage challenges array. Bind a selector button to SelectStage(int). Retry or ReloadChallenge reads the data again.
2. **Pieces** resolves prefab pairs and UI slots. IDs 1–7 map to A1, A2, I, O, P, T and Z. For another piece create a Stack and Slide/Piece asset with a new ID, add a pieces binding with its own icon and count Text, then bind GenerateBlock(int). Provide enough Location entries for the distinct types. Use an active root, a direct child with Block on the Block layer and tag, and enabled 0.95-unit box triggers at unit cell centres. Match the preview hierarchy and attach GhostBlock to its child. Spawning owns a temporary pair under the attempt root. Synchronous menu or reload callbacks invalidate the old attempt before inventory changes.
3. **Board** reads IProjectionProbe once per cell. Reserve the Block layer for active and fixed pieces. The ghost disables its colliders. Assign stage.Probe before selection to substitute a probe. Judged publishes the session ID and result after rewards. Subscribers may leave the session immediately.
4. **Presentation** creates one overlay owned by stage. The panel consumes pointer input and offers 44-unit rows at a minimum scale of one. The message queue holds three pending notifications. The sixteen reusable sparks respect reduced motion.
5. **Progression** owns attempts and best records. Assign stage.Store before Awake on an inactive object to replace IProgressStore. The default adapter maintains legacy clear flags. The version-one binary payload contains totals, badge and preference bits, then per-stage best score, stars and time.

Run the engine-independent checks with Mono from the repository root.

```sh
mcs -out:/tmp/progress.exe Assets/Gameplay/Progression/Progress.cs Assets/Gameplay/Board/Verdict.cs Tests/ProgressChecks.cs
mono /tmp/progress.exe
python3 Tests/layouts.py
```

See [player verification](player-experience.md) for checks that require the editor.
