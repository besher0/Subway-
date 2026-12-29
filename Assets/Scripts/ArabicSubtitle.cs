using System;
using System.Collections.Generic;
namespace HaraRun {
/// <summary>Minimal contextual Arabic joining for single-line, simple RTL prototype captions in IMGUI.
/// Production mixed-script UI should use a full bidi/shaping solution.</summary>
public static class ArabicSubtitle {
 static readonly Dictionary<char,int[]> Forms=new Dictionary<char,int[]>{
 {'ء',new[]{0xFE80}}, {'آ',new[]{0xFE81,0xFE82}}, {'أ',new[]{0xFE83,0xFE84}}, {'ؤ',new[]{0xFE85,0xFE86}}, {'إ',new[]{0xFE87,0xFE88}}, {'ئ',new[]{0xFE89,0xFE8A,0xFE8B,0xFE8C}},
 {'ا',new[]{0xFE8D,0xFE8E}}, {'ب',new[]{0xFE8F,0xFE90,0xFE91,0xFE92}}, {'ة',new[]{0xFE93,0xFE94}}, {'ت',new[]{0xFE95,0xFE96,0xFE97,0xFE98}}, {'ث',new[]{0xFE99,0xFE9A,0xFE9B,0xFE9C}}, {'ج',new[]{0xFE9D,0xFE9E,0xFE9F,0xFEA0}},
 {'ح',new[]{0xFEA1,0xFEA2,0xFEA3,0xFEA4}}, {'خ',new[]{0xFEA5,0xFEA6,0xFEA7,0xFEA8}}, {'د',new[]{0xFEA9,0xFEAA}}, {'ذ',new[]{0xFEAB,0xFEAC}}, {'ر',new[]{0xFEAD,0xFEAE}}, {'ز',new[]{0xFEAF,0xFEB0}},
 {'س',new[]{0xFEB1,0xFEB2,0xFEB3,0xFEB4}}, {'ش',new[]{0xFEB5,0xFEB6,0xFEB7,0xFEB8}}, {'ص',new[]{0xFEB9,0xFEBA,0xFEBB,0xFEBC}}, {'ض',new[]{0xFEBD,0xFEBE,0xFEBF,0xFEC0}}, {'ط',new[]{0xFEC1,0xFEC2,0xFEC3,0xFEC4}}, {'ظ',new[]{0xFEC5,0xFEC6,0xFEC7,0xFEC8}},
 {'ع',new[]{0xFEC9,0xFECA,0xFECB,0xFECC}}, {'غ',new[]{0xFECD,0xFECE,0xFECF,0xFED0}}, {'ف',new[]{0xFED1,0xFED2,0xFED3,0xFED4}}, {'ق',new[]{0xFED5,0xFED6,0xFED7,0xFED8}}, {'ك',new[]{0xFED9,0xFEDA,0xFEDB,0xFEDC}}, {'ل',new[]{0xFEDD,0xFEDE,0xFEDF,0xFEE0}},
 {'م',new[]{0xFEE1,0xFEE2,0xFEE3,0xFEE4}}, {'ن',new[]{0xFEE5,0xFEE6,0xFEE7,0xFEE8}}, {'ه',new[]{0xFEE9,0xFEEA,0xFEEB,0xFEEC}}, {'و',new[]{0xFEED,0xFEEE}}, {'ى',new[]{0xFEEF,0xFEF0}}, {'ي',new[]{0xFEF1,0xFEF2,0xFEF3,0xFEF4}}
 };
 public static bool HasArabic(string text){if(string.IsNullOrEmpty(text))return false;foreach(char c in text)if(Forms.ContainsKey(c))return true;return false;}
 static bool IsLtr(char c)=>char.IsDigit(c)||(c>='A'&&c<='Z')||(c>='a'&&c<='z');
 public static string Visual(string text){
  if(!HasArabic(text))return text;
  var result=new List<char>();
  for(int i=0;i<text.Length;i++){
   char c=text[i];if(!Forms.TryGetValue(c,out var f)){result.Add(c);continue;}
   bool prev=i>0&&Forms.TryGetValue(text[i-1],out var p)&&p.Length==4&&f.Length>1;
   if(c=='ل'&&i+1<text.Length){
    int lig=text[i+1]=='آ'?0xFEF5:text[i+1]=='أ'?0xFEF7:text[i+1]=='إ'?0xFEF9:text[i+1]=='ا'?0xFEFB:0;
    if(lig!=0){result.Add((char)(lig+(prev?1:0)));i++;continue;}
   }
   bool next=i+1<text.Length&&Forms.TryGetValue(text[i+1],out var n)&&n.Length>1&&f.Length==4;
   result.Add((char)f[prev&&next?3:next?2:prev?1:0]);
  }
  result.Reverse();
  // Restore left-to-right digit groups, fractions and Latin acronyms within RTL text.
  for(int i=0;i<result.Count;i++){
   if(!IsLtr(result[i]))continue;int end=i+1;
   while(end<result.Count&&(IsLtr(result[end])||((result[end]=='/'||result[end]=='.'||result[end]==':'||result[end]==' ')&&end+1<result.Count&&IsLtr(result[end+1]))))end++;
   result.Reverse(i,end-i);i=end-1;
  }
  return new string(result.ToArray());
 }
}
}
