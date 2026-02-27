// Decompiled with JetBrains decompiler
// Type: KartRider.Common.Utilities.NativeMethods
// Assembly: Launcher, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 73CBB9FE-6439-4287-8A9B-92FF9F844B38
// Assembly location: C:\Users\Administrator\Downloads\2005 싱카 필요한것들\Launcher2005.exe

using System;
using System.Runtime.InteropServices;

#nullable disable
namespace KartRider.Common.Utilities;

public static class NativeMethods
{
  public static bool IsAmd64
  {
    get => Environment.GetEnvironmentVariable("PROCESSOR_ARCHITECTURE").ToLower() == "amd64";
  }

  [DllImport("kernel32.dll", SetLastError = true)]
  public static extern int AllocConsole();

  [DllImport("kernel32.dll", SetLastError = true)]
  public static extern int FreeConsole();
}
