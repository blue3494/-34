// Decompiled with JetBrains decompiler
// Type: ExcData.PlantKits_EquipTuning
// Assembly: Launcher, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 73CBB9FE-6439-4287-8A9B-92FF9F844B38
// Assembly location: C:\Users\Administrator\Downloads\2005 싱카 필요한것들\Launcher2005.exe

#nullable disable
namespace ExcData;

public class PlantKits_EquipTuning
{
  public static short Item = 0;
  public static short Kart = 0;
  public static short UsePlant_KitsKart1 = 10000;
  public static short UsePlant_KitsKart2 = 10000;
  public static short UsePlant_KitsKart5 = 10000;
  public static short UsePlant_KitsKart6 = 10000;
  public static short UsePlant_KitsKart7 = 10000;
  public static short UsePlant_KitsKart12 = 10000;
  public static short UsePlant_KitsKart23 = 10000;
  public static short UsePlant_KitsKart24 = 10000;
  public static short UsePlant_KitsKart25 = 10000;
  public static short UsePlant_KitsKart26 = 10000;

  public static void UsePlant_Kits_Kart()
  {
    switch (PlantKits_EquipTuning.Item)
    {
      case 1:
        PlantKits_EquipTuning.UsePlant_KitsKart1 = PlantKits_EquipTuning.Kart;
        break;
      case 2:
        PlantKits_EquipTuning.UsePlant_KitsKart2 = PlantKits_EquipTuning.Kart;
        break;
      case 5:
        PlantKits_EquipTuning.UsePlant_KitsKart5 = PlantKits_EquipTuning.Kart;
        break;
      case 6:
        PlantKits_EquipTuning.UsePlant_KitsKart6 = PlantKits_EquipTuning.Kart;
        break;
      case 7:
        PlantKits_EquipTuning.UsePlant_KitsKart7 = PlantKits_EquipTuning.Kart;
        break;
      case 12:
        PlantKits_EquipTuning.UsePlant_KitsKart12 = PlantKits_EquipTuning.Kart;
        break;
      case 23:
        PlantKits_EquipTuning.UsePlant_KitsKart23 = PlantKits_EquipTuning.Kart;
        break;
      case 24:
        PlantKits_EquipTuning.UsePlant_KitsKart24 = PlantKits_EquipTuning.Kart;
        break;
      case 25:
        PlantKits_EquipTuning.UsePlant_KitsKart25 = PlantKits_EquipTuning.Kart;
        break;
      case 26:
        PlantKits_EquipTuning.UsePlant_KitsKart26 = PlantKits_EquipTuning.Kart;
        break;
    }
  }

  public static void RePlant_Kits_Kart()
  {
    switch (PlantKits_EquipTuning.Item)
    {
      case 1:
        PlantKits_EquipTuning.UsePlant_KitsKart1 = (short) 10000;
        break;
      case 2:
        PlantKits_EquipTuning.UsePlant_KitsKart2 = (short) 10000;
        break;
      case 5:
        PlantKits_EquipTuning.UsePlant_KitsKart5 = (short) 10000;
        break;
      case 6:
        PlantKits_EquipTuning.UsePlant_KitsKart6 = (short) 10000;
        break;
      case 7:
        PlantKits_EquipTuning.UsePlant_KitsKart7 = (short) 10000;
        break;
      case 12:
        PlantKits_EquipTuning.UsePlant_KitsKart12 = (short) 10000;
        break;
      case 23:
        PlantKits_EquipTuning.UsePlant_KitsKart23 = (short) 10000;
        break;
      case 24:
        PlantKits_EquipTuning.UsePlant_KitsKart24 = (short) 10000;
        break;
      case 25:
        PlantKits_EquipTuning.UsePlant_KitsKart25 = (short) 10000;
        break;
      case 26:
        PlantKits_EquipTuning.UsePlant_KitsKart26 = (short) 10000;
        break;
    }
  }
}
