# Fixed cast — 12 roles
| Role | Name | Stable ID |
|---|---|---|
| Player 1 | معتز | Motaz |
| Player 2 | أبو شهاب | AbuShihab |
| Player 3 | عصام | Issam |
| Chaser | أبو جودت | AbuJoudat |
| Roadside 1 | أبو بشير | AbuBashir |
| Roadside 2 | أبو حاتم | AbuHatem |
| Roadside 3 | أبو عصام | AbuIssam |
| Roadside 4 | أبو خاطر | AbuKhater |
| Roadside 5 | أبو النار | AbuAlNar |
| Roadside 6 | أبو ظافر | AbuZafer |
| Roadside 7 | أم عصام | UmmIssam |
| Roadside 8 | فوزية | Fawziya |

The editor Hara Run > Configure Cast now has separate fields for all twelve roles. Import authorized FBX/prefabs and assign them, or place a prefab at Assets/Resources/Cast/<ID>/Model.prefab, an optional portrait at Portrait, and a permitted recording at Voice. Player and chaser prefabs need forward +Z and a foot-level origin, with Speed, Jump and Slide Animator parameters. NPC prefabs can use Greeting. The original generic player and male NPC models are marked as temporary; Umm Issam and Fawziya are reserved but will not spawn until their own models are supplied. Default lines are original prototype lines, not claimed quotations from the series. Existing v1 catalog assignments are not assumed to match these roles. Prior v1 catalog data remains on disk until the new catalog is saved. This commit does not include new likeness meshes or actor recordings and has not been executed in Unity.
