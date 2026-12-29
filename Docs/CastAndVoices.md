# Cast references and roadside voices

The current prototype includes two genuine reference photographs, available in the main menu's **Cast** view. Photos are unmodified in subject, although delivered as web-resolution previews. They are photographic references, not 3D character assets or evidence of an endorsement.

| Character / actor | Candidate short cue (not a verified popularity ranking) | Source |
|---|---|---|
| Abu Issam / Abbas Al-Noory | يا عيب الشوم | [Efeeh clip listing](https://efeeh.com/s/4176-%D9%8A%D8%A7-%D8%B9%D9%8A%D8%A8-%D8%A7%D9%84%D8%B4%D9%88%D9%85) |
| Abu Shihab / Samer Al-Masry | حلوانك عندي | [Efeeh clip listing](https://efeeh.com/s/4205-%D8%AD%D9%84%D9%88%D8%A7%D9%86%D9%83-%D8%B9%D9%86%D8%AF%D9%8A) |

## Photo credits
- **Abbas Al Noory.jpg** — Ahmed Zayer, [Wikimedia Commons](https://commons.wikimedia.org/wiki/File:Abbas_Al_Noory.jpg).
- **Samer Al-Masry.jpg** — Ahmed Zayer, [Wikimedia Commons](https://commons.wikimedia.org/wiki/File:Samer_Al-Masry.jpg).
- Both are licensed [Creative Commons Attribution 2.0 Generic](https://creativecommons.org/licenses/by/2.0/). The files are included as reference images, not as 3D likenesses. Display/UI cropping only.

## Ready-to-import files
For an authorized 3D likeness and clean recorded speech (without any unlicensed music or other third-party audio), add the assets at these exact paths:
- `Assets/Resources/Actors/AbbasAlNoory.prefab`
- `Assets/Resources/Actors/SamerAlMasry.prefab`
- `Assets/Resources/Dialogue/AbbasAlNoory.wav`
- `Assets/Resources/Dialogue/SamerAlMasry.wav`

The prefab should have its origin at the feet, metre-scale proportions, forward +Z, an idle Animator state (root motion off), and no gameplay colliders. The WAV should be a short, clean single line matching the caption. The automatic resource loader will use any available prefab or clip. If neither is supplied, a fictional resident is used with a generic Arabic subtitle and no actor recording. The two reference photos stay accessible separately.

Alternatively create an **Hara Run / Art Catalog** asset, populate Roadside Characters with prefab, portrait, display name, exact subtitle, and audio clip; assign it to RunnerGame. Additional residents can be added in the array. Playable imported character portraits and names can also be added in catalog order.

A resident is placed outside the running lanes every other segment, faces the corridor, and triggers once per pass within 12 metres. Speech uses a spatial AudioSource, no doppler, and a cooldown while the previous subtitle is active. The fallback now uses an original, anatomically based skinned 3D character with idle/gesture animation. It is not a scan of either actor. The Arabic prototype text path supports plain single-line Arabic but needs runtime testing and a full bidi/shaping library for complex mixed-script captions.

Actor recordings and 3D likeness assets are currently **not provided**. Obtain the clean permitted recordings and models; do not extract soundtrack/music from a TV episode.

## Cast setup window
After importing the model and clean recorded dialogue, choose **Hara Run > Configure Cast**. Drag the supplied model, portrait, voice clip and exact subtitle into the corresponding actor entry. Optionally select compatible idle and greeting animation clips. Save cast catalog; the runtime loads `Resources/HaraArtCatalog` automatically. The editor can generate a simple idle/greeting Animator Controller, and roadside actors pause and resume animations and speech with the run. Enable playable slots only when supplied models have a suitable runner controller. Existing fictional characters remain the fallback.

## Face motion and testing

- In Hara Run > Character Studio, select Blink or Speech preview for a close-up. Turn off Animate and scrub Time to inspect the shapes. Speech preview uses a synthetic motion curve and emits no audio.
- Hara Run > Validate 3D Characters checks all three facial shapes per mesh and measures full-slide clearance for the three runners and the chaser.
- A roadside recording can be assigned independently of the model in Configure Cast or placed in Assets/Resources/Cast/<id>/Voice.wav. The built-in meshes use the audio level to open the jaw. Imported meshes can expose JawOpen or jawOpen with a 0–100 weight range. Leave this channel unkeyed in the imported controller.
- With no audio, the resident smiles and waves without speech. This is amplitude-driven motion and does not infer phonemes.
