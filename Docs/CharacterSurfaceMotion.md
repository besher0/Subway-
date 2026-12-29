# Character surface and motion pass
- The existing three rigged models now receive shared woven-fabric and leather grain maps with subtle normals. Rest-space projected UV coordinates follow the skinned vertices. These are micro-detail maps, not a hand-painted UV atlas; projection distortion is possible.
- Jump poses now use normalized jump phase in addition to height, distinguishing takeoff and descent. The guard follows the same delayed jump phase.
- The character validator checks UV/tangent counts and samples 32 poses including takeoff, apex, descent, landing and slide.
- Existing HRG1 model data and portraits are unchanged. No new actor likeness or motion-capture clip is included.
- Inspect the result in Unity under daylight and lantern lighting, especially cloth distortion, elbow/knee deformation and landing. No Unity validation has been run here.
