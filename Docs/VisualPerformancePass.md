# Performance and visual variety update

- Generated scenery is merged by shared material per 24m tile, when source meshes are CPU-readable. An owned runtime mesh component releases merged meshes when the tile is destroyed. If merging is unsupported, the previous static batching route is used. Imported custom prefabs are not merged.
- Pooled street variants are reused rather than rebuilt. Dynamic obstacles and residents are separate.
- Four distinct market vignettes are included: spice baskets, copper shelves, fruit stalls and clay jars. Props remain outside the running lanes. The distant citadel is an original stylised silhouette with terraced mound, courtyard wall, gate arch and battlements.
- The daily counter saves on existing 10-second checkpoints, app pause/focus loss, end of run, restart, claim, and quit; no per-frame PlayerPrefs writes.
- Mobile IMGUI layout now respects Screen.safeArea. Graphics presets configure shadows, anti-aliasing, anisotropic filtering and frame-rate targets.

## Test in Unity
Run Hara Run > Validate Prototype Assets; then Play.
1. Check all four districts and the distant citadel. Confirm no props intersect running lanes.
2. Run for at least 1 km. Verify the number of active scene tiles remains bounded. Use the Profiler to measure CPU, batches and memory, then compare Low/Medium/High.
3. Restart, pause, return from focus loss. Verify daily progress and wallet are retained.
4. Trigger a resident, test subtitle visibility on a notched phone, then pause/resume.
5. Check on actual target hardware before judging frame rate or real visual fidelity.

No Unity runtime execution or profiler results were available when this update was authored.
