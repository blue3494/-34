// Decompiled with JetBrains decompiler
// Type: KartRider.LauncherSystem
// Assembly: Launcher, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 73CBB9FE-6439-4287-8A9B-92FF9F844B38
// Assembly location: C:\Users\Administrator\Downloads\2005 싱카 필요한것들\Launcher2005.exe

using Set_Data;
using System;
using System.Diagnostics;
using System.IO;
using System.Media;
using System.Threading;

#nullable disable
namespace KartRider;

public static class LauncherSystem
{
  public static bool System_ButtonClick = true;
  public static bool System_KeyError = true;
  public static bool System_Error = true;
  public static bool System_CheckOn = true;
  public static bool System_CheckOff = true;

  public static void MessageBoxType1()
  {
    LauncherSystem.Program_Error();
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Please exit KartRider and try again.");
    Console.ForegroundColor = ConsoleColor.Gray;
  }

  public static void MessageBoxType2()
  {
    LauncherSystem.Program_Error();
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("KartRider is already running.");
    Console.ForegroundColor = ConsoleColor.Gray;
  }

  public static void MessageBoxType3()
  {
    LauncherSystem.Program_Error();
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine(Program.KartRider + " file not found!");
    Console.ForegroundColor = ConsoleColor.Gray;
    Console.WriteLine();
    Console.WriteLine("Press any key to continue");
    Console.ReadKey(true);
  }

  public static void MessageBoxType4()
  {
    LauncherSystem.Program_KeyError();
    Console.WriteLine("Invalid argument!");
  }

  public static void Program_ButtonClick()
  {
    string Program_ButtonClick = FileName.Sound_LoadFile + FileName.Program_ButtonClick;
    if (!File.Exists(Program_ButtonClick) || !LauncherSystem.System_ButtonClick)
      return;
    new Thread((ThreadStart) (() =>
    {
      LauncherSystem.System_ButtonClick = false;
      new SoundPlayer(Program_ButtonClick).PlaySync();
      LauncherSystem.System_ButtonClick = true;
    })).Start();
  }

  public static void Program_KeyError()
  {
    string Program_KeyError = FileName.Sound_LoadFile + FileName.Program_KeyError;
    if (!File.Exists(Program_KeyError) || !LauncherSystem.System_KeyError)
      return;
    new Thread((ThreadStart) (() =>
    {
      LauncherSystem.System_KeyError = false;
      new SoundPlayer(Program_KeyError).PlaySync();
      LauncherSystem.System_KeyError = true;
    })).Start();
  }

  public static void Program_Error()
  {
    string Program_Error = FileName.Sound_LoadFile + FileName.Program_Error;
    if (!File.Exists(Program_Error) || !LauncherSystem.System_Error)
      return;
    new Thread((ThreadStart) (() =>
    {
      LauncherSystem.System_Error = false;
      new SoundPlayer(Program_Error).PlaySync();
      LauncherSystem.System_Error = true;
    })).Start();
  }

  public static void RunAsConsole()
  {
    Console.Clear();
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine($"KartRider PV:{Program.Version.ToString()} (by TEST)");
    Console.ForegroundColor = ConsoleColor.Gray;
    Console.WriteLine();
    Console.WriteLine("Please press a key to continue...");
    Console.WriteLine("-[r]: Run KartRider");
    Console.WriteLine("-[t]: Tuning Options");
    Console.WriteLine("-[e]: Exit");
    string empty = string.Empty;
    string str = Console.ReadKey().KeyChar.ToString();
    Console.WriteLine();
    switch (str)
    {
      case "r":
        if (Process.GetProcessesByName("KartRider").Length != 0)
        {
          LauncherSystem.MessageBoxType2();
          break;
        }
        LauncherSystem.Program_ButtonClick();
        LauncherSystem.StartKartRider();
        break;
      case "t":
        if (Process.GetProcessesByName("KartRider").Length != 0)
        {
          LauncherSystem.MessageBoxType1();
          break;
        }
        LauncherSystem.Program_ButtonClick();
        LauncherSystem.UseKartTuning();
        break;
      case "e":
        if (Process.GetProcessesByName("KartRider").Length != 0)
        {
          LauncherSystem.MessageBoxType1();
          break;
        }
        Environment.Exit(1);
        break;
      default:
        LauncherSystem.MessageBoxType4();
        break;
    }
    Console.WriteLine();
    Console.WriteLine("Press any key to continue");
    Console.ReadKey(true);
    LauncherSystem.RunAsConsole();
  }

  public static void StartKartRider()
  {
    Console.WriteLine("Starting KartRider...");
    File.WriteAllText(Program.profilePath, $"<?xml version='1.0' encoding='UTF-16'?>\r\n<profile>\r\n<username>{SetRider.UserID}</username>\r\n</profile>");
    new Process()
    {
      StartInfo = new ProcessStartInfo(Program.KartRider, "-profile:launcher")
      {
        WorkingDirectory = Program.kartRiderDirectory
      }
    }.Start();
  }

  public static void UseKartTuning()
  {
    Console.Clear();
    Console.WriteLine("Welcome! Set up your kartbody tuning");
    Console.WriteLine();
    Console.ForegroundColor = ConsoleColor.White;
    Console.Write("UseKartTune: ");
    if (Set_ETC.KartTune_Use == (byte) 0)
    {
      Console.ForegroundColor = ConsoleColor.DarkYellow;
      Console.Write("OFF");
      Console.ForegroundColor = ConsoleColor.Gray;
    }
    else
    {
      Console.ForegroundColor = ConsoleColor.Yellow;
      Console.Write("ON");
      Console.ForegroundColor = ConsoleColor.Gray;
    }
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine("Please press a key to continue...");
    Console.WriteLine("-[1]: UseKartTune");
    Console.WriteLine("-[g]: Go back");
    string empty = string.Empty;
    string str = Console.ReadKey().KeyChar.ToString();
    Console.WriteLine();
    switch (str)
    {
      case "1":
        LauncherSystem.Program_ButtonClick();
        Set_ETC.KartTune_Use = Set_ETC.KartTune_Use != (byte) 0 ? (byte) 0 : (byte) 1;
        Set_ETC.Save_KartTune();
        Set_ETC.Check_KartTune();
        Console.WriteLine("Uploading: {0}", (object) (FileName.config_LoadFile + FileName.SetETC_KartTune + FileName.Extension));
        break;
      case "g":
        LauncherSystem.Program_ButtonClick();
        LauncherSystem.RunAsConsole();
        break;
      default:
        LauncherSystem.MessageBoxType4();
        break;
    }
    Console.WriteLine();
    Console.WriteLine("Press any key to continue");
    Console.ReadKey(true);
    LauncherSystem.UseKartTuning();
  }
}
