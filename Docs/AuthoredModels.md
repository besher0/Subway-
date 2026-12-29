# Authored market models — first asset pack
Five original editable Wavefront OBJ meshes with MTL files are committed under Assets/Resources/Models/Market. All dimensions are metres, Y-up, with a ground-level origin. The runtime prefers these assets and uses the prior procedural version only when a model cannot be loaded. Unity may combine OBJ groups or change importer scale, so the loader re-centres and grounds the imported bounds. Material names are mapped to existing shared market textures when available.

- Crate: 984 vertices (including UV seams), 246 polygon faces; bounds -0.775, 0, -0.605 to 0.775, 1.1, 0.605.
- Barrel: 1132 vertices (including UV seams), 630 polygon faces; bounds -0.524, 0, -0.524 to 0.524, 1.1105, 0.524.
- Handcart: 2059 vertices (including UV seams), 1318 polygon faces; bounds -0.79, 0, -0.59 to 0.79, 1.02, 0.59.
- Canopy: 2166 vertices (including UV seams), 2976 polygon faces; bounds -1.07, 0, -0.5825 to 1.07, 2.205, 0.32.
- HangingRug: 1371 vertices (including UV seams), 478 polygon faces; bounds -1.07, 0, -0.32 to 1.07, 2.08, 0.32.

These are original geometrically authored assets, not scans or purchased photorealistic models. Mesh indices and base bounds were checked before committing. Unity import, material binding, actual visual results and collision alignment still require a Play Mode check. Inspect them individually in Blender or Unity. The existing characters are unchanged by this pack.
