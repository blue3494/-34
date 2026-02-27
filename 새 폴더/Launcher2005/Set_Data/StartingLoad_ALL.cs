// Decompiled with JetBrains decompiler
// Type: Set_Data.StartingLoad_ALL
// Assembly: Launcher, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 73CBB9FE-6439-4287-8A9B-92FF9F844B38
// Assembly location: C:\Users\Administrator\Downloads\2005 싱카 필요한것들\Launcher2005.exe

using KartRider;
using System.IO;

#nullable disable
namespace Set_Data;

public static class StartingLoad_ALL
{
  public static void StartingLoad()
  {
    DirectoryInfo directoryInfo1 = new DirectoryInfo(FileName.SetRiderItem_LoadFile);
    if (!directoryInfo1.Exists)
      directoryInfo1.Create();
    DirectoryInfo directoryInfo2 = new DirectoryInfo(FileName.SetMyRoom_LoadFile);
    if (!directoryInfo2.Exists)
      directoryInfo2.Create();
    DirectoryInfo directoryInfo3 = new DirectoryInfo(FileName.config_LoadFile);
    if (!directoryInfo3.Exists)
      directoryInfo3.Create();
    SetRider.Load_SetRider();
    SetRiderItem.Load_SetRiderItem();
    SetMyRoom.Load_SetMyRoom();
    Set_ETC.Load_ALL();
    config.Load_ALL();
    LauncherSystem.RunAsConsole();
  }
}
