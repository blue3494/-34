// Decompiled with JetBrains decompiler
// Type: Set_Data.SetRiderItem
// Assembly: Launcher, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 73CBB9FE-6439-4287-8A9B-92FF9F844B38
// Assembly location: C:\Users\Administrator\Downloads\2005 싱카 필요한것들\Launcher2005.exe

using System.IO;

#nullable disable
namespace Set_Data;

public static class SetRiderItem
{
  public static short Set_Character = 3;
  public static short Set_Paint = 1;
  public static short Set_Kart = 0;
  public static short Set_Plate = 0;
  public static short Set_Goggle = 0;
  public static short Set_Balloon = 0;
  public static short Set_HeadBand = 0;
  public static short Set_HandGearL = 0;
  public static short Set_Uniform = 0;
  public static short Set_Pet = 0;
  public static short Set_FlyingPet = 0;
  public static short Set_Aura = 0;
  public static short Set_SkidMark = 0;
  public static short Set_RidColor = 0;
  public static short Set_BonusCard = 0;

  public static void Save_SetRiderItem()
  {
    using (StreamWriter streamWriter = new StreamWriter(FileName.SetRiderItem_LoadFile + FileName.SetRiderItem_Character + FileName.Extension, false))
      streamWriter.Write((int) SetRiderItem.Set_Character);
    using (StreamWriter streamWriter = new StreamWriter(FileName.SetRiderItem_LoadFile + FileName.SetRiderItem_Paint + FileName.Extension, false))
      streamWriter.Write((int) SetRiderItem.Set_Paint);
    using (StreamWriter streamWriter = new StreamWriter(FileName.SetRiderItem_LoadFile + FileName.SetRiderItem_Kart + FileName.Extension, false))
      streamWriter.Write((int) SetRiderItem.Set_Kart);
    using (StreamWriter streamWriter = new StreamWriter(FileName.SetRiderItem_LoadFile + FileName.SetRiderItem_Plate + FileName.Extension, false))
      streamWriter.Write((int) SetRiderItem.Set_Plate);
    using (StreamWriter streamWriter = new StreamWriter(FileName.SetRiderItem_LoadFile + FileName.SetRiderItem_Goggle + FileName.Extension, false))
      streamWriter.Write((int) SetRiderItem.Set_Goggle);
    using (StreamWriter streamWriter = new StreamWriter(FileName.SetRiderItem_LoadFile + FileName.SetRiderItem_Balloon + FileName.Extension, false))
      streamWriter.Write((int) SetRiderItem.Set_Balloon);
    using (StreamWriter streamWriter = new StreamWriter(FileName.SetRiderItem_LoadFile + FileName.SetRiderItem_HeadBand + FileName.Extension, false))
      streamWriter.Write((int) SetRiderItem.Set_HeadBand);
    using (StreamWriter streamWriter = new StreamWriter(FileName.SetRiderItem_LoadFile + FileName.SetRiderItem_HandGearL + FileName.Extension, false))
      streamWriter.Write((int) SetRiderItem.Set_HandGearL);
    using (StreamWriter streamWriter = new StreamWriter(FileName.SetRiderItem_LoadFile + FileName.SetRiderItem_Uniform + FileName.Extension, false))
      streamWriter.Write((int) SetRiderItem.Set_Uniform);
    using (StreamWriter streamWriter = new StreamWriter(FileName.SetRiderItem_LoadFile + FileName.SetRiderItem_Pet + FileName.Extension, false))
      streamWriter.Write((int) SetRiderItem.Set_Pet);
    using (StreamWriter streamWriter = new StreamWriter(FileName.SetRiderItem_LoadFile + FileName.SetRiderItem_FlyingPet + FileName.Extension, false))
      streamWriter.Write((int) SetRiderItem.Set_FlyingPet);
    using (StreamWriter streamWriter = new StreamWriter(FileName.SetRiderItem_LoadFile + FileName.SetRiderItem_Aura + FileName.Extension, false))
      streamWriter.Write((int) SetRiderItem.Set_Aura);
    using (StreamWriter streamWriter = new StreamWriter(FileName.SetRiderItem_LoadFile + FileName.SetRiderItem_SkidMark + FileName.Extension, false))
      streamWriter.Write((int) SetRiderItem.Set_SkidMark);
    using (StreamWriter streamWriter = new StreamWriter(FileName.SetRiderItem_LoadFile + FileName.SetRiderItem_RidColor + FileName.Extension, false))
      streamWriter.Write((int) SetRiderItem.Set_RidColor);
    using (StreamWriter streamWriter = new StreamWriter(FileName.SetRiderItem_LoadFile + FileName.SetRiderItem_BonusCard + FileName.Extension, false))
      streamWriter.Write((int) SetRiderItem.Set_BonusCard);
  }

  public static void Load_SetRiderItem()
  {
    string path1 = FileName.SetRiderItem_LoadFile + FileName.SetRiderItem_Character + FileName.Extension;
    if (File.Exists(path1))
    {
      SetRiderItem.Set_Character = short.Parse(File.ReadAllText(path1));
    }
    else
    {
      using (StreamWriter streamWriter = new StreamWriter(path1, false))
        streamWriter.Write((int) SetRiderItem.Set_Character);
    }
    string path2 = FileName.SetRiderItem_LoadFile + FileName.SetRiderItem_Paint + FileName.Extension;
    if (File.Exists(path2))
    {
      SetRiderItem.Set_Paint = short.Parse(File.ReadAllText(path2));
    }
    else
    {
      using (StreamWriter streamWriter = new StreamWriter(path2, false))
        streamWriter.Write((int) SetRiderItem.Set_Paint);
    }
    string path3 = FileName.SetRiderItem_LoadFile + FileName.SetRiderItem_Kart + FileName.Extension;
    if (File.Exists(path3))
    {
      SetRiderItem.Set_Kart = short.Parse(File.ReadAllText(path3));
    }
    else
    {
      using (StreamWriter streamWriter = new StreamWriter(path3, false))
        streamWriter.Write((int) SetRiderItem.Set_Kart);
    }
    string path4 = FileName.SetRiderItem_LoadFile + FileName.SetRiderItem_Plate + FileName.Extension;
    if (File.Exists(path4))
    {
      SetRiderItem.Set_Plate = short.Parse(File.ReadAllText(path4));
    }
    else
    {
      using (StreamWriter streamWriter = new StreamWriter(path4, false))
        streamWriter.Write((int) SetRiderItem.Set_Plate);
    }
    string path5 = FileName.SetRiderItem_LoadFile + FileName.SetRiderItem_Goggle + FileName.Extension;
    if (File.Exists(path5))
    {
      SetRiderItem.Set_Goggle = short.Parse(File.ReadAllText(path5));
    }
    else
    {
      using (StreamWriter streamWriter = new StreamWriter(path5, false))
        streamWriter.Write((int) SetRiderItem.Set_Goggle);
    }
    string path6 = FileName.SetRiderItem_LoadFile + FileName.SetRiderItem_Balloon + FileName.Extension;
    if (File.Exists(path6))
    {
      SetRiderItem.Set_Balloon = short.Parse(File.ReadAllText(path6));
    }
    else
    {
      using (StreamWriter streamWriter = new StreamWriter(path6, false))
        streamWriter.Write((int) SetRiderItem.Set_Balloon);
    }
    string path7 = FileName.SetRiderItem_LoadFile + FileName.SetRiderItem_HeadBand + FileName.Extension;
    if (File.Exists(path7))
    {
      SetRiderItem.Set_HeadBand = short.Parse(File.ReadAllText(path7));
    }
    else
    {
      using (StreamWriter streamWriter = new StreamWriter(path7, false))
        streamWriter.Write((int) SetRiderItem.Set_HeadBand);
    }
    string path8 = FileName.SetRiderItem_LoadFile + FileName.SetRiderItem_HandGearL + FileName.Extension;
    if (File.Exists(path8))
    {
      SetRiderItem.Set_HandGearL = short.Parse(File.ReadAllText(path8));
    }
    else
    {
      using (StreamWriter streamWriter = new StreamWriter(path8, false))
        streamWriter.Write((int) SetRiderItem.Set_HandGearL);
    }
    string path9 = FileName.SetRiderItem_LoadFile + FileName.SetRiderItem_Uniform + FileName.Extension;
    if (File.Exists(path9))
    {
      SetRiderItem.Set_Uniform = short.Parse(File.ReadAllText(path9));
    }
    else
    {
      using (StreamWriter streamWriter = new StreamWriter(path9, false))
        streamWriter.Write((int) SetRiderItem.Set_Uniform);
    }
    string path10 = FileName.SetRiderItem_LoadFile + FileName.SetRiderItem_Pet + FileName.Extension;
    if (File.Exists(path10))
    {
      SetRiderItem.Set_Pet = short.Parse(File.ReadAllText(path10));
    }
    else
    {
      using (StreamWriter streamWriter = new StreamWriter(path10, false))
        streamWriter.Write((int) SetRiderItem.Set_Pet);
    }
    string path11 = FileName.SetRiderItem_LoadFile + FileName.SetRiderItem_FlyingPet + FileName.Extension;
    if (File.Exists(path11))
    {
      SetRiderItem.Set_FlyingPet = short.Parse(File.ReadAllText(path11));
    }
    else
    {
      using (StreamWriter streamWriter = new StreamWriter(path11, false))
        streamWriter.Write((int) SetRiderItem.Set_FlyingPet);
    }
    string path12 = FileName.SetRiderItem_LoadFile + FileName.SetRiderItem_Aura + FileName.Extension;
    if (File.Exists(path12))
    {
      SetRiderItem.Set_Aura = short.Parse(File.ReadAllText(path12));
    }
    else
    {
      using (StreamWriter streamWriter = new StreamWriter(path12, false))
        streamWriter.Write((int) SetRiderItem.Set_Aura);
    }
    string path13 = FileName.SetRiderItem_LoadFile + FileName.SetRiderItem_SkidMark + FileName.Extension;
    if (File.Exists(path13))
    {
      SetRiderItem.Set_SkidMark = short.Parse(File.ReadAllText(path13));
    }
    else
    {
      using (StreamWriter streamWriter = new StreamWriter(path13, false))
        streamWriter.Write((int) SetRiderItem.Set_SkidMark);
    }
    string path14 = FileName.SetRiderItem_LoadFile + FileName.SetRiderItem_RidColor + FileName.Extension;
    if (File.Exists(path14))
    {
      SetRiderItem.Set_RidColor = short.Parse(File.ReadAllText(path14));
    }
    else
    {
      using (StreamWriter streamWriter = new StreamWriter(path14, false))
        streamWriter.Write((int) SetRiderItem.Set_RidColor);
    }
    string path15 = FileName.SetRiderItem_LoadFile + FileName.SetRiderItem_BonusCard + FileName.Extension;
    if (File.Exists(path15))
    {
      SetRiderItem.Set_BonusCard = short.Parse(File.ReadAllText(path15));
    }
    else
    {
      using (StreamWriter streamWriter = new StreamWriter(path15, false))
        streamWriter.Write((int) SetRiderItem.Set_BonusCard);
    }
  }
}
