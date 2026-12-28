using UnityEngine;
namespace HaraRun {
[CreateAssetMenu(fileName="HaraArtCatalog",menuName="Hara Run/Art Catalog")]
public sealed class ArtCatalog : ScriptableObject {
 [Tooltip("24 meter street modules. Origin at start, Y up, Z forward. Keep all three lanes clear.")]
 public GameObject[] streetModules;
 [Tooltip("Character prefabs in shop order. Origin at feet, facing positive Z.")]
 public GameObject[] characters;
 public GameObject citadel;
 public GameObject Street(int index){if(streetModules==null||streetModules.Length==0)return null;return streetModules[Mathf.Abs(index%streetModules.Length)];}
 public GameObject Character(int index){return characters!=null&&index>=0&&index<characters.Length?characters[index]:null;}
}}
