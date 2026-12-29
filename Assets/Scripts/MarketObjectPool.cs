using System.Collections.Generic;
using UnityEngine;
namespace HaraRun {
/// <summary>Run-local reuse for authored pickup meshes and procedural obstacle hierarchies.
/// A released object is detached from the tile before that tile is destroyed.</summary>
public sealed class MarketObjectPool {
 const int PickupKinds=4,ObstacleKinds=5;
 readonly Stack<Transform>[] pickups=new Stack<Transform>[PickupKinds];
 readonly Stack<Transform>[] obstacles=new Stack<Transform>[ObstacleKinds];
 readonly Dictionary<Transform,int> keys=new Dictionary<Transform,int>();
 readonly Transform storage;
 readonly SoukArt art;readonly MarketLoot loot;
 public MarketObjectPool(Transform world,SoukArt art,MarketLoot loot){
  this.art=art;this.loot=loot;
  storage=new GameObject("Inactive market objects").transform;storage.SetParent(world,false);storage.gameObject.SetActive(false);
  for(int i=0;i<PickupKinds;i++)pickups[i]=new Stack<Transform>();
  for(int i=0;i<ObstacleKinds;i++)obstacles[i]=new Stack<Transform>();
 }
 Transform Rent(Stack<Transform> stack,Transform parent,Vector3 position){
  while(stack.Count>0){
   var item=stack.Pop();if(!item)continue;
   item.SetParent(parent,false);item.localPosition=position;item.localRotation=Quaternion.identity;item.localScale=Vector3.one;item.gameObject.SetActive(true);return item;
  }
  return null;
 }
 public Transform Pickup(Transform parent,int kind,Vector3 position){
  var item=Rent(pickups[kind],parent,position);
  if(!item){item=loot.Spawn(parent,kind,position);keys.Add(item,kind);}
  return item;
 }
 public Transform Obstacle(Transform parent,CoursePlanner.Kind kind,Vector3 position){
  int i=(int)kind;var item=Rent(obstacles[i],parent,position);
  if(!item){item=art.BuildObstacle(parent,position,kind);keys.Add(item,PickupKinds+i);}
  return item;
 }
 public bool TryRelease(Transform item){
  if(!item||!keys.TryGetValue(item,out int key))return false;
  if(item.parent==storage)return true;
  var stack=key<PickupKinds?pickups[key]:obstacles[key-PickupKinds];
  int limit=key==0?64:key<PickupKinds?8:12;
  item.gameObject.SetActive(false);item.SetParent(storage,false);
  if(stack.Count>=limit){keys.Remove(item);Object.Destroy(item.gameObject);}else stack.Push(item);
  return true;
 }
}
}
