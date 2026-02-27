// Decompiled with JetBrains decompiler
// Type: Set_Data.SetRider
// Assembly: Launcher, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 73CBB9FE-6439-4287-8A9B-92FF9F844B38
// Assembly location: C:\Users\Administrator\Downloads\2005 싱카 필요한것들\Launcher2005.exe

using KartRider;
using System.IO;

#nullable disable
namespace Set_Data;

public static class SetRider
{
  public static string UserID = "speed7075";
  public static uint UserNO = 184810911;
  public static string Nickname = "LAON";
  public static string RiderIntro = "";
  public static short Emblem1 = 0;
  public static short Emblem2 = 0;
  public static uint Lucci = 1000000;
  public static int RP = 10000000;
  public static uint pmap = 0;

  public static void Save_SetRider()
  {
    using (StreamWriter streamWriter = new StreamWriter(FileName.SetRider_LoadFile + FileName.SetRider_Nickname + FileName.Extension, false))
      streamWriter.Write(SetRider.Nickname);
    using (StreamWriter streamWriter = new StreamWriter(FileName.SetRider_LoadFile + FileName.SetRider_RiderIntro + FileName.Extension, false))
      streamWriter.Write(SetRider.RiderIntro);
    using (StreamWriter streamWriter = new StreamWriter(FileName.SetRider_LoadFile + FileName.SetRider_Emblem1 + FileName.Extension, false))
      streamWriter.Write((int) SetRider.Emblem1);
    using (StreamWriter streamWriter = new StreamWriter(FileName.SetRider_LoadFile + FileName.SetRider_Emblem2 + FileName.Extension, false))
      streamWriter.Write((int) SetRider.Emblem2);
    using (StreamWriter streamWriter = new StreamWriter(FileName.SetRider_LoadFile + FileName.SetRider_Lucci + FileName.Extension, false))
      streamWriter.Write(SetRider.Lucci);
    using (StreamWriter streamWriter = new StreamWriter(FileName.SetRider_LoadFile + FileName.SetRider_RP + FileName.Extension, false))
      streamWriter.Write(SetRider.RP);
  }

  public static void Load_SetRider()
  {
    string path1 = FileName.SetRider_LoadFile + FileName.SetRider_Nickname + FileName.Extension;
    if (File.Exists(path1))
    {
      SetRider.Nickname = File.ReadAllText(path1);
    }
    else
    {
      using (StreamWriter streamWriter = new StreamWriter(path1, false))
        streamWriter.Write(SetRider.Nickname);
    }
    string path2 = FileName.SetRider_LoadFile + FileName.SetRider_RiderIntro + FileName.Extension;
    if (File.Exists(path2))
    {
      SetRider.RiderIntro = File.ReadAllText(path2);
    }
    else
    {
      using (StreamWriter streamWriter = new StreamWriter(path2, false))
        streamWriter.Write(SetRider.RiderIntro);
    }
    string path3 = FileName.SetRider_LoadFile + FileName.SetRider_Emblem1 + FileName.Extension;
    if (File.Exists(path3))
    {
      SetRider.Emblem1 = short.Parse(File.ReadAllText(path3));
    }
    else
    {
      using (StreamWriter streamWriter = new StreamWriter(path3, false))
        streamWriter.Write((int) SetRider.Emblem1);
    }
    string path4 = FileName.SetRider_LoadFile + FileName.SetRider_Emblem2 + FileName.Extension;
    if (File.Exists(path4))
    {
      SetRider.Emblem2 = short.Parse(File.ReadAllText(path4));
    }
    else
    {
      using (StreamWriter streamWriter = new StreamWriter(path4, false))
        streamWriter.Write((int) SetRider.Emblem2);
    }
    string path5 = FileName.SetRider_LoadFile + FileName.SetRider_Lucci + FileName.Extension;
    if (File.Exists(path5))
    {
      SetRider.Lucci = uint.Parse(File.ReadAllText(path5));
      if (SetRider.Lucci > SessionGroup.LucciMax)
      {
        SetRider.Lucci = SessionGroup.LucciMax;
        using (StreamWriter streamWriter = new StreamWriter(path5, false))
          streamWriter.Write(SessionGroup.LucciMax);
      }
    }
    else
    {
      using (StreamWriter streamWriter = new StreamWriter(path5, false))
        streamWriter.Write(SetRider.Lucci);
    }
    string path6 = FileName.SetRider_LoadFile + FileName.SetRider_RP + FileName.Extension;
    if (File.Exists(path6))
    {
      SetRider.RP = int.Parse(File.ReadAllText(path6));
    }
    else
    {
      using (StreamWriter streamWriter = new StreamWriter(path6, false))
        streamWriter.Write(SetRider.RP);
    }
  }
}
