using System;
using System.Windows;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
class Launcher {
 [STAThread] static void Main(){
 try{
 Directory.SetCurrentDirectory(AppDomain.CurrentDomain.BaseDirectory);
 using(var sha=SHA256.Create()){
  if(BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes("AICommon.dll"))).Replace("-","")!="06B35F3A8C455FB87B1664CFC9E8E2428723A6AF8F436443551AE61486888EA9")throw new InvalidDataException("Unexpected file: AICommon.dll");
  if(BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes("AIToolAPI.dll"))).Replace("-","")!="DBFDFD8D28E2580D8DEFDEEE710F9BF5A251C3D2EF5DDC323AEEEB5198EBB5FC")throw new InvalidDataException("Unexpected file: AIToolAPI.dll");
  if(BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes("LogEncryption.dll"))).Replace("-","")!="04B4ADB57B61FE7980C90FC05517C767C0C53EE40DE77C1332AD49065A93AE09")throw new InvalidDataException("Unexpected file: LogEncryption.dll");
  if(BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes("LogoDiy.dll"))).Replace("-","")!="5F6EFA18804DA953408F98C6EDA6058937A80537C17945E851434963EABC6E85")throw new InvalidDataException("Unexpected file: LogoDiy.dll");
  if(BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes("Newtonsoft.Json.dll"))).Replace("-","")!="E14342429BB845E7FA52B20EB2C226A1E1825C0105C543EDB874FBB3D180B88C")throw new InvalidDataException("Unexpected file: Newtonsoft.Json.dll");
 }
 using(var sha=SHA256.Create()) if(BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(@"Images\pc.png"))).Replace("-","")!="9C5A6D3536BDBB3E96603BAC659F6BB127D1610BE70A7F88E1E6BCF6F9536D33") throw new InvalidDataException("Unexpected preview image");
 var app=new Application();
 var lib=Assembly.LoadFrom("LogoDiy.dll");
 var w=(Window)Activator.CreateInstance(lib.GetType("LogoDiy.LogoDiyView",true));
 app.Run(w);
 }catch(Exception e){MessageBox.Show(e.GetBaseException().Message,"LogoDiy");Environment.ExitCode=1;}
 }
}


