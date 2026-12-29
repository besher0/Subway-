# Market art review

Blender previews of the actual geometry. Lighting and runtime smoothing differ in Unity.

![Citadel lira, horseshoe magnet, multiplier and 10-lira purse](MarketPreview.png)

| Run | Jump | Slide |
| --- | --- | --- |
| ![Run](Motion0.jpg) | ![Jump](Motion1.jpg) | ![Slide](Motion2.jpg) |

The portraits are the original fictional runners. The boots, loose trousers, sleeves, trim, leather bags and harness are weighted to the existing skeleton. Motion previews sample representative target poses in Blender and align the soles to a display plane. They are not gameplay captures.

Run **Hara Run > Play Prototype**, then **Hara Run > Check Obstacles and Pickups** during Play. This checks five obstacle models for road contact and loads all four pickup meshes without changing the course. The awning and rug have two stone bases. Slide through their central opening. Jump the barrel, cart or crate.

Run Blender 4.3 from the repository root with `blender -b --factory-startup -P Tools/CharacterArt/BuildMarketLoot.py`. The generator uses DejaVu Sans Bold from the Linux font path for raised numerals. Copy human-output/MarketLoot.bytes to Assets/Resources/Art. The mesh contains normals and grouped material indices. After generating both humans and pickups, run `python Tools/CharacterArt/ValidateHumans.py`.