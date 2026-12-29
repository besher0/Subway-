using System;
using UnityEngine;
namespace HaraRun {
/// <summary>Keep progress in memory during the run, then write on checkpoints and lifecycle changes.</summary>
public sealed class DailyProgress {
 string day;int coins;float meters;bool claimed,dirty;
 DateTime nextRefresh=DateTime.MinValue;
 void Refresh(){
  var now=DateTime.UtcNow;if(day!=null&&now<nextRefresh)return;nextRefresh=now.AddSeconds(1);
  string today=now.ToString("yyyy-MM-dd");if(day==today)return;
  // Flush the old day's data before switching dates; then load or initialise the new day.
  if(day!=null)Flush();
  day=today;
  if(PlayerPrefs.GetString("DailyDate","")==day){coins=PlayerPrefs.GetInt("DailyCoins",0);meters=PlayerPrefs.GetFloat("DailyMeters",0);claimed=PlayerPrefs.GetInt("DailyClaimed",0)==1;dirty=false;}
  else{coins=0;meters=0;claimed=false;dirty=true;Flush();}
 }
 public void Flush(){if(!dirty||day==null)return;PlayerPrefs.SetString("DailyDate",day);PlayerPrefs.SetInt("DailyCoins",coins);PlayerPrefs.SetFloat("DailyMeters",meters);PlayerPrefs.SetInt("DailyClaimed",claimed?1:0);dirty=false;}
 public void AddCoin(){Refresh();if(coins>=50)return;coins=Math.Min(50,coins+1);dirty=true;}
 public void AddDistance(float d){Refresh();if(meters>=500||d<=0)return;meters=Math.Min(500,meters+d);dirty=true;}
 public bool Ready{get{Refresh();return !claimed&&coins>=50&&meters>=500;}}
 public string Label{get{Refresh();return claimed?"تم استلام المكافأة اليومية":$"اليومي: {coins}/50 ليرة | {(int)meters}/500 متر";}}
 public int Claim(){if(!Ready)return 0;claimed=true;dirty=true;Flush();return 50;}
}
}
