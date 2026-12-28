using System;
using UnityEngine;
namespace HaraRun {
public sealed class DailyProgress {
 string day; int coins; float meters; bool claimed;
 void Refresh(){string today=DateTime.UtcNow.ToString("yyyy-MM-dd");if(day==today)return;day=today;if(PlayerPrefs.GetString("DailyDate","")==day){coins=PlayerPrefs.GetInt("DailyCoins",0);meters=PlayerPrefs.GetFloat("DailyMeters",0);claimed=PlayerPrefs.GetInt("DailyClaimed",0)==1;}else{coins=0;meters=0;claimed=false;Save();}}
 void Save(){PlayerPrefs.SetString("DailyDate",day);PlayerPrefs.SetInt("DailyCoins",coins);PlayerPrefs.SetFloat("DailyMeters",meters);PlayerPrefs.SetInt("DailyClaimed",claimed?1:0);}
 public void AddCoin(){Refresh();coins=Math.Min(50,coins+1);Save();}
 public void AddDistance(float d){Refresh();if(meters>=500)return;meters=Math.Min(500,meters+d);PlayerPrefs.SetFloat("DailyMeters",meters);}
 public bool Ready{get{Refresh();return !claimed&&coins>=50&&meters>=500;}}
 public string Label{get{Refresh();return claimed?"Daily reward claimed":$"Daily: {coins}/50 lira | {(int)meters}/500 m";}}
 public int Claim(){if(!Ready)return 0;claimed=true;Save();return 50;}
}}
