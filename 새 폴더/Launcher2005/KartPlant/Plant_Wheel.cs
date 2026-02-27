// Decompiled with JetBrains decompiler
// Type: KartPlant.Plant_Wheel
// Assembly: Launcher, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 73CBB9FE-6439-4287-8A9B-92FF9F844B38
// Assembly location: C:\Users\Administrator\Downloads\2005 싱카 필요한것들\Launcher2005.exe

using ExcData;
using KartRider;

#nullable disable
namespace KartPlant;

public class Plant_Wheel
{
  public static bool Plant_SetWheelType;
  public static byte PlantWheel_SpeedSlotCapacity;
  public static float PlantWheel_DragFactor;
  public static float PlantWheel_ForwardAccelForce;
  public static float PlantWheel_BackwardAccelForce;
  public static float PlantWheel_GripBrakeForce;
  public static float PlantWheel_SlipBrakeForce;
  public static float PlantWheel_SteerConstraint;
  public static float PlantWheel_FrontGripFactor;
  public static float PlantWheel_RearGripFactor;
  public static float PlantWheel_DriftSlipFactor;
  public static float PlantWheel_DriftEscapeForce;
  public static float PlantWheel_CornerDrawFactor;
  public static float PlantWheel_DriftMaxGauge;
  public static float PlantWheel_NormalBoosterTime;
  public static float PlantWheel_TeamBoosterTime;
  public static float PlantWheel_TransAccelFactor;
  public static float PlantWheel_BoostAccelFactor;
  public static float PlantWheel_StartBoosterTimeSpeed;

  public static void Plant_WheelData()
  {
    if ((int) PlantWheel_EquipTuning.UsePlant_WheelKart1 == (int) StartGameData.Kart_id)
    {
      Plant_Wheel.PlantWheel_SlipBrakeForce = -18f;
      Plant_Wheel.PlantWheel_DriftMaxGauge = -50f;
      Plant_Wheel.PlantWheel_TeamBoosterTime = 100f;
    }
    else if ((int) PlantWheel_EquipTuning.UsePlant_WheelKart2 == (int) StartGameData.Kart_id)
    {
      Plant_Wheel.PlantWheel_SlipBrakeForce = -18f;
      Plant_Wheel.PlantWheel_TeamBoosterTime = 100f;
    }
    else if ((int) PlantWheel_EquipTuning.UsePlant_WheelKart3 == (int) StartGameData.Kart_id)
    {
      Plant_Wheel.PlantWheel_DriftMaxGauge = -50f;
      Plant_Wheel.PlantWheel_DriftEscapeForce = 70f;
    }
    else if ((int) PlantWheel_EquipTuning.UsePlant_WheelKart5 == (int) StartGameData.Kart_id)
      Plant_Wheel.PlantWheel_SlipBrakeForce = -12f;
    else if ((int) PlantWheel_EquipTuning.UsePlant_WheelKart6 == (int) StartGameData.Kart_id)
      Plant_Wheel.PlantWheel_DriftEscapeForce = 70f;
    else if ((int) PlantWheel_EquipTuning.UsePlant_WheelKart7 == (int) StartGameData.Kart_id)
    {
      Plant_Wheel.PlantWheel_DriftEscapeForce = 100f;
      Plant_Wheel.PlantWheel_CornerDrawFactor = -0.0005f;
    }
    else if ((int) PlantWheel_EquipTuning.UsePlant_WheelKart8 == (int) StartGameData.Kart_id)
    {
      Plant_Wheel.PlantWheel_SlipBrakeForce = -18f;
      Plant_Wheel.PlantWheel_CornerDrawFactor = 0.0005f;
    }
    else if ((int) PlantWheel_EquipTuning.UsePlant_WheelKart9 == (int) StartGameData.Kart_id)
    {
      Plant_Wheel.PlantWheel_GripBrakeForce = 4f;
      Plant_Wheel.PlantWheel_SlipBrakeForce = -18f;
    }
    else if ((int) PlantWheel_EquipTuning.UsePlant_WheelKart10 == (int) StartGameData.Kart_id)
    {
      Plant_Wheel.PlantWheel_SlipBrakeForce = -12f;
      Plant_Wheel.PlantWheel_SteerConstraint = -0.05f;
    }
    else if ((int) PlantWheel_EquipTuning.UsePlant_WheelKart11 == (int) StartGameData.Kart_id)
    {
      Plant_Wheel.PlantWheel_ForwardAccelForce = -1f;
      Plant_Wheel.PlantWheel_SlipBrakeForce = -12f;
    }
    else if ((int) PlantWheel_EquipTuning.UsePlant_WheelKart13 == (int) StartGameData.Kart_id)
    {
      Plant_Wheel.PlantWheel_DriftEscapeForce = 70f;
      Plant_Wheel.PlantWheel_CornerDrawFactor = -1f / 1000f;
    }
    else if ((int) PlantWheel_EquipTuning.UsePlant_WheelKart15 == (int) StartGameData.Kart_id)
    {
      Plant_Wheel.PlantWheel_DriftEscapeForce = 50f;
      Plant_Wheel.PlantWheel_CornerDrawFactor = -0.0005f;
    }
    else
    {
      Plant_Wheel.PlantWheel_SpeedSlotCapacity = (byte) 0;
      Plant_Wheel.PlantWheel_DragFactor = 0.0f;
      Plant_Wheel.PlantWheel_ForwardAccelForce = 0.0f;
      Plant_Wheel.PlantWheel_BackwardAccelForce = 0.0f;
      Plant_Wheel.PlantWheel_GripBrakeForce = 0.0f;
      Plant_Wheel.PlantWheel_SlipBrakeForce = 0.0f;
      Plant_Wheel.PlantWheel_SteerConstraint = 0.0f;
      Plant_Wheel.PlantWheel_FrontGripFactor = 0.0f;
      Plant_Wheel.PlantWheel_RearGripFactor = 0.0f;
      Plant_Wheel.PlantWheel_DriftSlipFactor = 0.0f;
      Plant_Wheel.PlantWheel_DriftEscapeForce = 0.0f;
      Plant_Wheel.PlantWheel_CornerDrawFactor = 0.0f;
      Plant_Wheel.PlantWheel_DriftMaxGauge = 0.0f;
      Plant_Wheel.PlantWheel_NormalBoosterTime = 0.0f;
      Plant_Wheel.PlantWheel_TeamBoosterTime = 0.0f;
      Plant_Wheel.PlantWheel_TransAccelFactor = 0.0f;
      Plant_Wheel.PlantWheel_BoostAccelFactor = 0.0f;
      Plant_Wheel.PlantWheel_StartBoosterTimeSpeed = 0.0f;
    }
    PlantCheck.Start_PlantCheck();
  }

  public static void RePlant_Wheel()
  {
    Plant_Wheel.PlantWheel_SpeedSlotCapacity = (byte) 0;
    Plant_Wheel.PlantWheel_DragFactor = 0.0f;
    Plant_Wheel.PlantWheel_ForwardAccelForce = 0.0f;
    Plant_Wheel.PlantWheel_BackwardAccelForce = 0.0f;
    Plant_Wheel.PlantWheel_GripBrakeForce = 0.0f;
    Plant_Wheel.PlantWheel_SlipBrakeForce = 0.0f;
    Plant_Wheel.PlantWheel_SteerConstraint = 0.0f;
    Plant_Wheel.PlantWheel_FrontGripFactor = 0.0f;
    Plant_Wheel.PlantWheel_RearGripFactor = 0.0f;
    Plant_Wheel.PlantWheel_DriftSlipFactor = 0.0f;
    Plant_Wheel.PlantWheel_DriftEscapeForce = 0.0f;
    Plant_Wheel.PlantWheel_CornerDrawFactor = 0.0f;
    Plant_Wheel.PlantWheel_DriftMaxGauge = 0.0f;
    Plant_Wheel.PlantWheel_NormalBoosterTime = 0.0f;
    Plant_Wheel.PlantWheel_TeamBoosterTime = 0.0f;
    Plant_Wheel.PlantWheel_TransAccelFactor = 0.0f;
    Plant_Wheel.PlantWheel_BoostAccelFactor = 0.0f;
    Plant_Wheel.PlantWheel_StartBoosterTimeSpeed = 0.0f;
    if (!Plant_Wheel.Plant_SetWheelType)
      return;
    Plant_Wheel.Plant_WheelData();
  }
}
