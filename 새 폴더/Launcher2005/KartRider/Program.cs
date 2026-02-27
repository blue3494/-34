// Decompiled with JetBrains decompiler
// Type: KartRider.Program
// Assembly: Launcher, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 73CBB9FE-6439-4287-8A9B-92FF9F844B38
// Assembly location: C:\Users\Administrator\Downloads\2005 싱카 필요한것들\Launcher2005.exe

using Set_Data;
using System;
using System.IO;

#nullable disable
namespace KartRider;

internal static class Program
{
  public static int MAX_EQP_P;
  public static bool UseKartTune;
  public static bool PreventItem;
  public static ushort Version;
  public static string DataTime;
  public static string kartRiderDirectory = (string) null;
  public static string profilePath = (string) null;
  public static string KartRider = "KartRider.exe";

  static Program()
  {
    Program.MAX_EQP_P = 25;
    Program.Version = (ushort) 114;
    Program.DataTime = "C7 A1 00 00";
  }

  [STAThread]
  private static void Main()
  {
    if (File.Exists(Program.KartRider))
    {
      Program.kartRiderDirectory = Environment.CurrentDirectory;
      string str = Path.Combine(Program.kartRiderDirectory, "Profile", SessionGroup.Service);
      Program.profilePath = Path.Combine(str, "launcher.xml");
      if (!Directory.Exists(str))
        Directory.CreateDirectory(str);
      RouterListener.Start();
      StartingLoad_ALL.StartingLoad();
    }
    else
      LauncherSystem.MessageBoxType3();
  }
}
