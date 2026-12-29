# Rigged character interchange assets
Three binary glTF 2.0 files in ArtSource/Characters are exported from the existing original HRG1 meshes. They are editable in Blender and preserve 24 joint transforms, four skin weights, material regions, and four original keyframed motion clips (Idle, Run, Jump, Slide). They are not new actor likeness sculpts and the animations are not motion capture. Unity currently uses the same underlying HRG1 models with its live procedural animation; the exported GLBs are editable source assets outside Assets, not replacements for the live runtime.

- Runner0: 23042 vertices, 35668 triangles, 24 joints, 4 clips, 1471836 bytes.
- Runner1: 22719 vertices, 35624 triangles, 24 joints, 4 clips, 1454772 bytes.
- Runner2: 22942 vertices, 35520 triangles, 24 joints, 4 clips, 1465516 bytes.

Geometry indices, weights, gzip payload and GLB chunk sizes were validated during export. Open these files in Blender to inspect and refine them. The current preview portraits still match the underlying meshes. Import into Unity requires a glTF importer or conversion to FBX; no Unity or Blender execution was performed for this export. The CC0 MakeHuman anatomy base credit remains in Docs/HumanRig.md.
