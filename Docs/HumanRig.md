# Arabic presentation and skinned humans
The default three runners and default roadside residents use three original clothed human meshes derived from the MakeHuman CC0 anatomy base. Each model uses 24 joints, four normalized influences per vertex, and original material regions. In the roster, the portrait is a Blender render of that model, not an actor photograph. Existing credited actor photographs remain under صور الممثلين; replacing the prototypes with an authorized likeness requires an actual rigged model. No actor voice recording or exact scan is included.

## Reproducibility / credits
The underlying original MakeHuman base mesh, default skeleton and default skin weights are CC0. Source: https://github.com/makehumancommunity/makehuman/tree/master/makehuman/data
Download these seven files into a local `mh-src` directory (use their original filenames):
- `3dobjs/base.obj`
- `rigs/default.mhskel`
- `rigs/default_weights.mhw`
- `targets/macrodetails/caucasian-male-young.target`
- `targets/macrodetails/caucasian-male-old.target`
- `targets/macrodetails/universal-male-young-maxmuscle-averageweight.target`
- `targets/macrodetails/universal-male-old-averagemuscle-maxweight.target`

Run from the repository root: `mkdir -p human-output && python Tools/CharacterArt/BuildHumans.py`. Blender 4.3 can render the previews with `blender -b --factory-startup -P Tools/CharacterArt/RenderPortraits.py`. Copy the three generated Runner*.bytes files into Assets/Resources/Characters and the Portrait*.jpg images into Assets/Resources/Art/Characters as Runner0.jpg through Runner2.jpg. The runtime binary starts with HRG1 and contains little-endian bone names, parent indices, absolute rest joints, vertex positions/weights, material colors and triangle lists inside GZip. The runtime builds shared Mesh/Material objects and individual bone transforms. No animation controller is necessary for the new models.

## Test in Unity 6
Open the existing project; allow the new assets and scripts to finish importing. In Play mode, verify the Arabic menu, three portraits and selected runner, visible residents, lane changes, repeated jump, down-swipe during ascent/descent, slide and jump from slide, collision timing, pause/resume and restart. This release's mesh data and preview renders were validated outside Unity; the target editor still needs the actual run test. The Arabic joining path covers common simple Arabic and numeric/Latin spans, not full Unicode bidi.
