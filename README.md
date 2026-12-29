# Hara Run

Original Syria/Aleppo-inspired endless runner. Unity 6 (6000.0 LTS), Built-in render pipeline.

## First launch
1. Open the repository root in Unity Hub.
2. Install the Unity Editor version from `ProjectSettings/ProjectVersion.txt` and Android Build Support if targeting Android.
3. After import, run **Hara Run > Validate Prototype Assets** and check Console.
4. Choose **Hara Run > Play Prototype** while stopped. This opens or creates the scene. **Hara Run > Validate 3D Characters** checks the portraits and bakes the three skinned models in several poses.
5. Arrow keys / WASD or touch swipes. R restarts; Escape pauses.

The prototype includes original semi-realistic menu art, procedural limestone streets and arches, repeatable albedo and normal maps, articulated fallback characters, reusable scenery tiles with per-material mesh combining, deterministic obstacle rows, and roadside residents with configurable voice clips and Arabic subtitles. Includes five obstacle types, a deterministic safe-lane route, original market ambience, camera motion and a floating origin for long runs.

The green pickup awards 10 lira. The run ends on the first obstacle collision. The guard follows the last four metres of player movement.

**Cast:** Two reference photos remain in the project. The playable characters are original models. Genuine likeness 3D models and actor recordings are not included. Use **Hara Run > Configure Cast** to attach your permitted models, voice clips and optional idle/gesture animations. See [cast and audio integration](Docs/CastAndVoices.md) and [art catalog](Docs/ArtCatalog.md).

Install Android Build Support (SDK, NDK and OpenJDK), switch the active build platform to Android, then use **Hara Run > Build Android Test APK**. This checks the required resources and generates shader-reference materials before attempting a local development build. See [Android test build](Docs/AndroidTestBuild.md). Compilation, visual quality, Arabic rendering, and device performance must still be verified in Unity; this is not a finished production build.
