using UnityEngine;
namespace HaraRun {
[CreateAssetMenu(fileName="HaraArtCatalog",menuName="Hara Run/Art Catalog")]
public sealed class ArtCatalog : ScriptableObject {
 [Tooltip("24 meter street modules. Origin at start, Y up, Z forward. Keep all three lanes clear.")]
 public GameObject[] streetModules;
 [Tooltip("Character prefabs in shop order. Origin at feet, facing positive Z.")]
 public GameObject[] characters;
 public GameObject citadel;
 [Tooltip("Optional imported portraits and names, in playable-character order.")]
 public Texture2D[] characterPortraits;
 public string[] characterDisplayNames;
 [Tooltip("Optional authorized roadside actors. No colliders or root motion needed.")]
 public RoadsideCharacter[] roadsideCharacters;
 public Texture2D Portrait(int index)=>characterPortraits!=null&&index>=0&&index<characterPortraits.Length?characterPortraits[index]:null;
 public string DisplayName(int index,string fallback)=>characterDisplayNames!=null&&index>=0&&index<characterDisplayNames.Length&&!string.IsNullOrEmpty(characterDisplayNames[index])?characterDisplayNames[index]:fallback;
 public RoadsideCharacter Roadside(int index)=>roadsideCharacters!=null&&roadsideCharacters.Length>0?roadsideCharacters[Mathf.Abs(index%roadsideCharacters.Length)]:null;
 public GameObject Street(int index){if(streetModules==null||streetModules.Length==0)return null;return streetModules[Mathf.Abs(index%streetModules.Length)];}
 public GameObject Character(int index){return characters!=null&&index>=0&&index<characters.Length?characters[index]:null;}
}}
