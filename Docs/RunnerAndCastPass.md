# Runner movement, course variety and market ambience

- Five procedural obstacle kinds: wood crate, oak barrel, loaded handcart, suspended canopy and hanging rug.
- Early levels keep one blocked lane; later rows can block two lanes. The deterministic escape route never changes by more than one lane per row. Every row still has an open lane.
- Lane-change body lean, smoother procedural stance transitions, subtle camera lean and impact shake, speed-responsive camera field of view, and visible coin movement toward active magnet.
- Floating origin shifts active world roots by whole 24 m tiles after 960 m. Deterministic segment numbers, distance and score remain absolute; camera, actors and pickups remain in the local coordinate system.
- New generated original bazaar ambience in `Assets/Resources/Audio/MarketAmbience.ogg`, 9.5 seconds stereo Vorbis, with crossfade preparation and dialogue ducking. The raw Sound take was normalized and crossfaded and the encoded file's duration, decoding and signal levels checked. Subjective listening and seamless in-game playback still need verification.
- Cast Setup Window: optional idle and greeting clips, model/portrait/authorized voice slot, automatic catalog loader. Without actual supplied models or recordings the generic resident remains the fallback.

## Unity check
Run Hara Run > Validate Prototype Assets and create the Prototype Scene.
1. Play through the first 150 m: obstacle shapes, lanes, jump/slide and magnet should match.
2. Run beyond 960 m: no visible camera jump or misplaced obstacles when rebasing.
3. At high speed, verify double obstacles leave an achievable lane and collision is consistent with the model.
4. Pause/resume; ambience must stop/resume and reduce volume while a dialogue line is active.
5. Import genuine test cast assets via Configure Cast and check idle/gesture and subtitle sync.
6. Profile performance on a real phone; adjust Low/Medium/High as required.

No Unity executable was available in the authoring workspace, so these checks remain to be run.
