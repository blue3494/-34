// Decompiled with JetBrains decompiler
// Type: Set_Data.config
// Assembly: Launcher, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 73CBB9FE-6439-4287-8A9B-92FF9F844B38
// Assembly location: C:\Users\Administrator\Downloads\2005 싱카 필요한것들\Launcher2005.exe

using KartRider;
using System.IO;

#nullable disable
namespace Set_Data;

public static class config
{
  public static byte PreventItem_Use;

  public static void Load_PreventItem()
  {
    string path = FileName.config_LoadFile + FileName.config_PreventItem + FileName.Extension;
    if (File.Exists(path))
    {
      config.PreventItem_Use = byte.Parse(File.ReadAllText(path));
    }
    else
    {
      using (StreamWriter streamWriter = new StreamWriter(path, false))
        streamWriter.Write((int) config.PreventItem_Use);
    }
    config.Check_PreventItem();
  }

  public static void Check_PreventItem()
  {
    if (config.PreventItem_Use == (byte) 0)
      Program.PreventItem = false;
    else
      Program.PreventItem = true;
  }

  public static void Load_ALL() => config.Load_PreventItem();
}
