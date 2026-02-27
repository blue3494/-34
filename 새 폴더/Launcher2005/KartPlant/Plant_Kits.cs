// Decompiled with JetBrains decompiler
// Type: KartPlant.Plant_Kits
// Assembly: Launcher, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 73CBB9FE-6439-4287-8A9B-92FF9F844B38
// Assembly location: C:\Users\Administrator\Downloads\2005 싱카 필요한것들\Launcher2005.exe

using ExcData;
using KartRider;

#nullable disable
namespace KartPlant;

public class Plant_Kits
{
  public static bool Plant_SetKitsType;
  public static byte PlantKits_SpeedSlotCapacity;
  public static float PlantKits_DragFactor;
  public static float PlantKits_ForwardAccelForce;
  public static float PlantKits_BackwardAccelForce;
  public static float PlantKits_GripBrakeForce;
  public static float PlantKits_SlipBrakeForce;
  public static float PlantKits_SteerConstraint;
  public static float PlantKits_FrontGripFactor;
  public static float PlantKits_RearGripFactor;
  public static float PlantKits_DriftSlipFactor;
  public static float PlantKits_DriftEscapeForce;
  public static float PlantKits_CornerDrawFactor;
  public static float PlantKits_DriftMaxGauge;
  public static float PlantKits_NormalBoosterTime;
  public static float PlantKits_TeamBoosterTime;
  public static float PlantKits_TransAccelFactor;
  public static float PlantKits_BoostAccelFactor;
  public static float PlantKits_StartBoosterTimeSpeed;

  public static void Plant_KitsData()
  {
    if ((int) PlantKits_EquipTuning.UsePlant_KitsKart1 == (int) StartGameData.Kart_id)
    {
      Plant_Kits.PlantKits_DriftMaxGauge = -300f;
      Plant_Kits.PlantKits_NormalBoosterTime = 200f;
      Plant_Kits.PlantKits_TransAccelFactor = -0.012f;
    }
    else if ((int) PlantKits_EquipTuning.UsePlant_KitsKart2 == (int) StartGameData.Kart_id)
    {
      Plant_Kits.PlantKits_ForwardAccelForce = 2.5f;
      Plant_Kits.PlantKits_DriftSlipFactor = -0.03f;
    }
    else if ((int) PlantKits_EquipTuning.UsePlant_KitsKart5 == (int) StartGameData.Kart_id)
    {
      Plant_Kits.PlantKits_TransAccelFactor = -0.06f;
      Plant_Kits.PlantKits_BoostAccelFactor = 1.7f;
    }
    else if ((int) PlantKits_EquipTuning.UsePlant_KitsKart6 == (int) StartGameData.Kart_id)
      Plant_Kits.PlantKits_NormalBoosterTime = 100f;
    else if ((int) PlantKits_EquipTuning.UsePlant_KitsKart7 == (int) StartGameData.Kart_id)
      Plant_Kits.PlantKits_StartBoosterTimeSpeed = 100f;
    else if ((int) PlantKits_EquipTuning.UsePlant_KitsKart12 == (int) StartGameData.Kart_id)
      Plant_Kits.PlantKits_SpeedSlotCapacity = (byte) 3;
    else if ((int) PlantKits_EquipTuning.UsePlant_KitsKart23 == (int) StartGameData.Kart_id)
    {
      Plant_Kits.PlantKits_DragFactor = 1f / 500f;
      Plant_Kits.PlantKits_NormalBoosterTime = 100f;
    }
    else if ((int) PlantKits_EquipTuning.UsePlant_KitsKart24 == (int) StartGameData.Kart_id)
    {
      Plant_Kits.PlantKits_CornerDrawFactor = 1f / 1000f;
      Plant_Kits.PlantKits_TeamBoosterTime = 100f;
    }
    else if ((int) PlantKits_EquipTuning.UsePlant_KitsKart25 == (int) StartGameData.Kart_id)
    {
      Plant_Kits.PlantKits_DragFactor = 1f / 1000f;
      Plant_Kits.PlantKits_NormalBoosterTime = 70f;
    }
    else if ((int) PlantKits_EquipTuning.UsePlant_KitsKart26 == (int) StartGameData.Kart_id)
    {
      Plant_Kits.PlantKits_CornerDrawFactor = 0.0005f;
      Plant_Kits.PlantKits_TeamBoosterTime = 70f;
    }
    else
    {
      Plant_Kits.PlantKits_SpeedSlotCapacity = (byte) 0;
      Plant_Kits.PlantKits_DragFactor = 0.0f;
      Plant_Kits.PlantKits_ForwardAccelForce = 0.0f;
      Plant_Kits.PlantKits_BackwardAccelForce = 0.0f;
      Plant_Kits.PlantKits_GripBrakeForce = 0.0f;
      Plant_Kits.PlantKits_SlipBrakeForce = 0.0f;
      Plant_Kits.PlantKits_SteerConstraint = 0.0f;
      Plant_Kits.PlantKits_FrontGripFactor = 0.0f;
      Plant_Kits.PlantKits_RearGripFactor = 0.0f;
      Plant_Kits.PlantKits_DriftSlipFactor = 0.0f;
      Plant_Kits.PlantKits_DriftEscapeForce = 0.0f;
      Plant_Kits.PlantKits_CornerDrawFactor = 0.0f;
      Plant_Kits.PlantKits_DriftMaxGauge = 0.0f;
      Plant_Kits.PlantKits_NormalBoosterTime = 0.0f;
      Plant_Kits.PlantKits_TeamBoosterTime = 0.0f;
      Plant_Kits.PlantKits_TransAccelFactor = 0.0f;
      Plant_Kits.PlantKits_BoostAccelFactor = 0.0f;
      Plant_Kits.PlantKits_StartBoosterTimeSpeed = 0.0f;
    }
    PlantCheck.Start_PlantCheck();
  }

  public static void RePlant_Kits()
  {
    Plant_Kits.PlantKits_SpeedSlotCapacity = (byte) 0;
    Plant_Kits.PlantKits_DragFactor = 0.0f;
    Plant_Kits.PlantKits_ForwardAccelForce = 0.0f;
    Plant_Kits.PlantKits_BackwardAccelForce = 0.0f;
    Plant_Kits.PlantKits_GripBrakeForce = 0.0f;
    Plant_Kits.PlantKits_SlipBrakeForce = 0.0f;
    Plant_Kits.PlantKits_SteerConstraint = 0.0f;
    Plant_Kits.PlantKits_FrontGripFactor = 0.0f;
    Plant_Kits.PlantKits_RearGripFactor = 0.0f;
    Plant_Kits.PlantKits_DriftSlipFactor = 0.0f;
    Plant_Kits.PlantKits_DriftEscapeForce = 0.0f;
    Plant_Kits.PlantKits_CornerDrawFactor = 0.0f;
    Plant_Kits.PlantKits_DriftMaxGauge = 0.0f;
    Plant_Kits.PlantKits_NormalBoosterTime = 0.0f;
    Plant_Kits.PlantKits_TeamBoosterTime = 0.0f;
    Plant_Kits.PlantKits_TransAccelFactor = 0.0f;
    Plant_Kits.PlantKits_BoostAccelFactor = 0.0f;
    Plant_Kits.PlantKits_StartBoosterTimeSpeed = 0.0f;
    if (!Plant_Kits.Plant_SetKitsType)
      return;
    Plant_Kits.Plant_KitsData();
  }
}
