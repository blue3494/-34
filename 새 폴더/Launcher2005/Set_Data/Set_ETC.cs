// Decompiled with JetBrains decompiler
// Type: Set_Data.Set_ETC
// Assembly: Launcher, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 73CBB9FE-6439-4287-8A9B-92FF9F844B38
// Assembly location: C:\Users\Administrator\Downloads\2005 싱카 필요한것들\Launcher2005.exe

using System.IO;

#nullable disable
namespace Set_Data;

public static class Set_ETC
{
  public static byte KartTune_Use;
  public static bool UseKartTune;

  public static void Load_KartTune()
  {
    string path = FileName.config_LoadFile + FileName.SetETC_KartTune + FileName.Extension;
    if (File.Exists(path))
    {
      Set_ETC.KartTune_Use = byte.Parse(File.ReadAllText(path));
    }
    else
    {
      using (StreamWriter streamWriter = new StreamWriter(path, false))
        streamWriter.Write((int) Set_ETC.KartTune_Use);
    }
    Set_ETC.Check_KartTune();
  }

  public static void Save_KartTune()
  {
    using (StreamWriter streamWriter = new StreamWriter(FileName.config_LoadFile + FileName.SetETC_KartTune + FileName.Extension, false))
      streamWriter.Write((int) Set_ETC.KartTune_Use);
  }

  public static void Check_KartTune()
  {
    if (Set_ETC.KartTune_Use == (byte) 0)
      Set_ETC.UseKartTune = false;
    else
      Set_ETC.UseKartTune = true;
  }

  public static void Load_ALL() => Set_ETC.Load_KartTune();
}
