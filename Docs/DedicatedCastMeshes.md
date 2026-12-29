# First dedicated cast mesh batch
- Motaz: 19721 vertices, 35668 triangles, 24 joints.
- AbuShihab: 19631 vertices, 35520 triangles, 24 joints.
- Issam: 19721 vertices, 35668 triangles, 24 joints.
- AbuJoudat: 19661 vertices, 35912 triangles, 24 joints.
Four separate HRG1 mesh files with material regions and normalized skin weights. The three runner assets derive from the existing CC0-based original bodies, with individually selected proportions and costume palettes. Abu Joudat has a newly modelled peaked cap, brim and badge, with a muted olive uniform palette; these are original approximations, not replica actor likenesses or verified screen costumes. The runtime loads the role-specific asset when no authorized prefab is supplied. Existing roster portraits remain explicitly marked as previews and have not been re-rendered for this pass. Assets were round-tripped and checked for index/weight integrity. No Blender rendering or Unity test was run. The assets use valid gzip stored blocks; compression can be improved before release.
