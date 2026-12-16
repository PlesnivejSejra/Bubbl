using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;

namespace Bubbl {
 internal static class L {
  static readonly string SettingsPath=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Bubbl","language.txt");
  static readonly Dictionary<string,string> English=Load("en");
  static readonly Dictionary<string,string> Czech=Load("cs");
  static readonly Dictionary<string,string> Active=Resolve(ReadPreference())=="cs"?Czech:English;

  static Dictionary<string,string> Load(string language){
   try{
    using(var stream=typeof(L).Assembly.GetManifestResourceStream("Bubbl.lang."+language+".json")){
     if(stream==null)return new Dictionary<string,string>();
     using(var reader=new StreamReader(stream,Encoding.UTF8)){
      return new JavaScriptSerializer().Deserialize<Dictionary<string,string>>(reader.ReadToEnd())??new Dictionary<string,string>();
     }
    }
   }catch{return new Dictionary<string,string>();}
  }
  internal static string ReadPreference(){
   try{if(File.Exists(SettingsPath)){var value=File.ReadAllText(SettingsPath).Trim();if(value=="cs"||value=="en")return value;}}catch{}
   return "auto";
  }
  internal static string Resolve(string preference){
   if(preference=="cs"||preference=="en")return preference;
   return CultureInfo.CurrentUICulture.TwoLetterISOLanguageName=="cs"?"cs":"en";
  }
  internal static string T(string key){
   string value;
   if(Active.TryGetValue(key,out value)&&!String.IsNullOrEmpty(value))return value;
   if(English.TryGetValue(key,out value)&&!String.IsNullOrEmpty(value))return value;
   if(Czech.TryGetValue(key,out value)&&!String.IsNullOrEmpty(value))return value;
   return key;
  }
  internal static void SavePreference(string value){
   if(value!="auto"&&value!="cs"&&value!="en")throw new ArgumentException("Invalid language");
   Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath));
   string temp=SettingsPath+".tmp";
   try{
    File.WriteAllText(temp,value,Encoding.UTF8);
    if(File.Exists(SettingsPath))File.Replace(temp,SettingsPath,null);else File.Move(temp,SettingsPath);
   }finally{if(File.Exists(temp))File.Delete(temp);}
  }
 }
}
