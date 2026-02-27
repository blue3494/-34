// Decompiled with JetBrains decompiler
// Type: Set_Data.SetGameData
// Assembly: Launcher, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 73CBB9FE-6439-4287-8A9B-92FF9F844B38
// Assembly location: C:\Users\Administrator\Downloads\2005 싱카 필요한것들\Launcher2005.exe

using System.IO;

#nullable disable
namespace Set_Data;

public static class SetGameData
{
  public static void Save_Nickname()
  {
    using (StreamWriter streamWriter = new StreamWriter(FileName.SetRider_LoadFile + FileName.SetRider_Nickname + FileName.Extension, false))
      streamWriter.Write(SetRider.Nickname);
  }

  public static void Save_RiderIntro()
  {
    using (StreamWriter streamWriter = new StreamWriter(FileName.SetRider_LoadFile + FileName.SetRider_RiderIntro + FileName.Extension, false))
      streamWriter.Write(SetRider.RiderIntro);
  }

  public static void Save_Emblem()
  {
    using (StreamWriter streamWriter = new StreamWriter(FileName.SetRider_LoadFile + FileName.SetRider_Emblem1 + FileName.Extension, false))
      streamWriter.Write((int) SetRider.Emblem1);
    using (StreamWriter streamWriter = new StreamWriter(FileName.SetRider_LoadFile + FileName.SetRider_Emblem2 + FileName.Extension, false))
      streamWriter.Write((int) SetRider.Emblem2);
  }

  public static void Save_RewardTimeAttack()
  {
    using (StreamWriter streamWriter = new StreamWriter(FileName.SetRider_LoadFile + FileName.SetRider_Lucci + FileName.Extension, false))
      streamWriter.Write(SetRider.Lucci);
    using (StreamWriter streamWriter = new StreamWriter(FileName.SetRider_LoadFile + FileName.SetRider_RP + FileName.Extension, false))
      streamWriter.Write(SetRider.RP);
  }

  public static void Save_TimeAttackDecLucci()
  {
    using (StreamWriter streamWriter = new StreamWriter(FileName.SetRider_LoadFile + FileName.SetRider_Lucci + FileName.Extension, false))
      streamWriter.Write(SetRider.Lucci);
  }
}
