# Android test APK
1. Install the project's Unity version and Android Build Support with SDK, NDK, OpenJDK.
2. Switch the active platform to Android in File > Build Profiles.
3. Run Hara Run > Build Android Test APK. This checks the active scene, resources and rule cases, then asks where to write an APK (default Builds/Android).
4. Install the generated development APK on a test device and verify touch controls, textures, character movement, Arabic UI, sound and FPS.
The command generates six small material assets in Assets/Resources/HaraBuildMaterials to reference runtime shaders; review these generated assets before committing. It builds the prototype scene only and restores the previous App Bundle setting. This is a development build, not a signed Play Store release. No APK has been compiled or installed from this environment.
