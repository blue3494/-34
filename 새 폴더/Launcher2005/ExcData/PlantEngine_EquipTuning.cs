// Decompiled with JetBrains decompiler
// Type: ExcData.PlantEngine_EquipTuning
// Assembly: Launcher, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 73CBB9FE-6439-4287-8A9B-92FF9F844B38
// Assembly location: C:\Users\Administrator\Downloads\2005 싱카 필요한것들\Launcher2005.exe

#nullable disable
namespace ExcData;

public class PlantEngine_EquipTuning
{
  public static short Item = 0;
  public static short Kart = 0;
  public static short UsePlant_EngineKart1 = 10000;
  public static short UsePlant_EngineKart4 = 10000;
  public static short UsePlant_EngineKart6 = 10000;
  public static short UsePlant_EngineKart7 = 10000;
  public static short UsePlant_EngineKart8 = 10000;
  public static short UsePlant_EngineKart10 = 10000;
  public static short UsePlant_EngineKart13 = 10000;
  public static short UsePlant_EngineKart15 = 10000;

  public static void UsePlant_Engine_Kart()
  {
    switch (PlantEngine_EquipTuning.Item)
    {
      case 1:
        PlantEngine_EquipTuning.UsePlant_EngineKart1 = PlantEngine_EquipTuning.Kart;
        break;
      case 4:
        PlantEngine_EquipTuning.UsePlant_EngineKart4 = PlantEngine_EquipTuning.Kart;
        break;
      case 6:
        PlantEngine_EquipTuning.UsePlant_EngineKart6 = PlantEngine_EquipTuning.Kart;
        break;
      case 7:
        PlantEngine_EquipTuning.UsePlant_EngineKart7 = PlantEngine_EquipTuning.Kart;
        break;
      case 8:
        PlantEngine_EquipTuning.UsePlant_EngineKart8 = PlantEngine_EquipTuning.Kart;
        break;
      case 10:
        PlantEngine_EquipTuning.UsePlant_EngineKart10 = PlantEngine_EquipTuning.Kart;
        break;
      case 13:
        PlantEngine_EquipTuning.UsePlant_EngineKart13 = PlantEngine_EquipTuning.Kart;
        break;
      case 15:
        PlantEngine_EquipTuning.UsePlant_EngineKart15 = PlantEngine_EquipTuning.Kart;
        break;
    }
  }

  public static void RePlant_Engine_Kart()
  {
    switch (PlantEngine_EquipTuning.Item)
    {
      case 1:
        PlantEngine_EquipTuning.UsePlant_EngineKart1 = (short) 10000;
        break;
      case 4:
        PlantEngine_EquipTuning.UsePlant_EngineKart4 = (short) 10000;
        break;
      case 6:
        PlantEngine_EquipTuning.UsePlant_EngineKart6 = (short) 10000;
        break;
      case 7:
        PlantEngine_EquipTuning.UsePlant_EngineKart7 = (short) 10000;
        break;
      case 8:
        PlantEngine_EquipTuning.UsePlant_EngineKart8 = (short) 10000;
        break;
      case 10:
        PlantEngine_EquipTuning.UsePlant_EngineKart10 = (short) 10000;
        break;
      case 13:
        PlantEngine_EquipTuning.UsePlant_EngineKart13 = (short) 10000;
        break;
      case 15:
        PlantEngine_EquipTuning.UsePlant_EngineKart15 = (short) 10000;
        break;
    }
  }
}
