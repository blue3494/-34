// Decompiled with JetBrains decompiler
// Type: KartPlant.Plant_Handlebar
// Assembly: Launcher, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 73CBB9FE-6439-4287-8A9B-92FF9F844B38
// Assembly location: C:\Users\Administrator\Downloads\2005 싱카 필요한것들\Launcher2005.exe

using ExcData;
using KartRider;

#nullable disable
namespace KartPlant;

public class Plant_Handlebar
{
  public static bool Plant_SetHandlebarType;
  public static byte PlantHandlebar_SpeedSlotCapacity;
  public static float PlantHandlebar_DragFactor;
  public static float PlantHandlebar_ForwardAccelForce;
  public static float PlantHandlebar_BackwardAccelForce;
  public static float PlantHandlebar_GripBrakeForce;
  public static float PlantHandlebar_SlipBrakeForce;
  public static float PlantHandlebar_SteerConstraint;
  public static float PlantHandlebar_FrontGripFactor;
  public static float PlantHandlebar_RearGripFactor;
  public static float PlantHandlebar_DriftSlipFactor;
  public static float PlantHandlebar_DriftEscapeForce;
  public static float PlantHandlebar_CornerDrawFactor;
  public static float PlantHandlebar_DriftMaxGauge;
  public static float PlantHandlebar_NormalBoosterTime;
  public static float PlantHandlebar_TeamBoosterTime;
  public static float PlantHandlebar_TransAccelFactor;
  public static float PlantHandlebar_BoostAccelFactor;
  public static float PlantHandlebar_StartBoosterTimeSpeed;

  public static void Plant_HandlebarData()
  {
    if ((int) PlantHandlebar_EquipTuning.UsePlant_HandlebarKart1 == (int) StartGameData.Kart_id)
    {
      Plant_Handlebar.PlantHandlebar_GripBrakeForce = -20f;
      Plant_Handlebar.PlantHandlebar_SteerConstraint = -0.1f;
      Plant_Handlebar.PlantHandlebar_FrontGripFactor = 0.5f;
      Plant_Handlebar.PlantHandlebar_RearGripFactor = 0.5f;
    }
    else if ((int) PlantHandlebar_EquipTuning.UsePlant_HandlebarKart2 == (int) StartGameData.Kart_id)
    {
      Plant_Handlebar.PlantHandlebar_GripBrakeForce = -12f;
      Plant_Handlebar.PlantHandlebar_FrontGripFactor = 0.3f;
      Plant_Handlebar.PlantHandlebar_RearGripFactor = 0.3f;
      Plant_Handlebar.PlantHandlebar_CornerDrawFactor = 1f / 1000f;
    }
    else if ((int) PlantHandlebar_EquipTuning.UsePlant_HandlebarKart3 == (int) StartGameData.Kart_id)
    {
      Plant_Handlebar.PlantHandlebar_FrontGripFactor = 0.1f;
      Plant_Handlebar.PlantHandlebar_RearGripFactor = 0.1f;
    }
    else if ((int) PlantHandlebar_EquipTuning.UsePlant_HandlebarKart4 == (int) StartGameData.Kart_id)
    {
      Plant_Handlebar.PlantHandlebar_SlipBrakeForce = 4f;
      Plant_Handlebar.PlantHandlebar_FrontGripFactor = 0.1f;
      Plant_Handlebar.PlantHandlebar_RearGripFactor = 0.1f;
    }
    else if ((int) PlantHandlebar_EquipTuning.UsePlant_HandlebarKart5 == (int) StartGameData.Kart_id)
    {
      Plant_Handlebar.PlantHandlebar_ForwardAccelForce = -2f;
      Plant_Handlebar.PlantHandlebar_SteerConstraint = 1.5f;
      Plant_Handlebar.PlantHandlebar_FrontGripFactor = 0.1f;
      Plant_Handlebar.PlantHandlebar_RearGripFactor = 0.1f;
    }
    else if ((int) PlantHandlebar_EquipTuning.UsePlant_HandlebarKart6 == (int) StartGameData.Kart_id)
    {
      Plant_Handlebar.PlantHandlebar_GripBrakeForce = -20f;
      Plant_Handlebar.PlantHandlebar_SlipBrakeForce = 4f;
    }
    else if ((int) PlantHandlebar_EquipTuning.UsePlant_HandlebarKart7 == (int) StartGameData.Kart_id)
    {
      Plant_Handlebar.PlantHandlebar_ForwardAccelForce = -1f;
      Plant_Handlebar.PlantHandlebar_GripBrakeForce = -20f;
    }
    else if ((int) PlantHandlebar_EquipTuning.UsePlant_HandlebarKart8 == (int) StartGameData.Kart_id)
      Plant_Handlebar.PlantHandlebar_SteerConstraint = 0.2f;
    else if ((int) PlantHandlebar_EquipTuning.UsePlant_HandlebarKart9 == (int) StartGameData.Kart_id)
      Plant_Handlebar.PlantHandlebar_SteerConstraint = 0.5f;
    else if ((int) PlantHandlebar_EquipTuning.UsePlant_HandlebarKart10 == (int) StartGameData.Kart_id)
      Plant_Handlebar.PlantHandlebar_SteerConstraint = 1f;
    else if ((int) PlantHandlebar_EquipTuning.UsePlant_HandlebarKart11 == (int) StartGameData.Kart_id)
      Plant_Handlebar.PlantHandlebar_SteerConstraint = -0.3f;
    else if ((int) PlantHandlebar_EquipTuning.UsePlant_HandlebarKart12 == (int) StartGameData.Kart_id)
    {
      Plant_Handlebar.PlantHandlebar_ForwardAccelForce = -1f;
      Plant_Handlebar.PlantHandlebar_GripBrakeForce = -12f;
    }
    else if ((int) PlantHandlebar_EquipTuning.UsePlant_HandlebarKart13 == (int) StartGameData.Kart_id)
    {
      Plant_Handlebar.PlantHandlebar_GripBrakeForce = -12f;
      Plant_Handlebar.PlantHandlebar_SlipBrakeForce = 3f;
    }
    else if ((int) PlantHandlebar_EquipTuning.UsePlant_HandlebarKart14 == (int) StartGameData.Kart_id)
    {
      Plant_Handlebar.PlantHandlebar_GripBrakeForce = -20f;
      Plant_Handlebar.PlantHandlebar_SlipBrakeForce = 5f;
    }
    else if ((int) PlantHandlebar_EquipTuning.UsePlant_HandlebarKart15 == (int) StartGameData.Kart_id)
    {
      Plant_Handlebar.PlantHandlebar_ForwardAccelForce = -2f;
      Plant_Handlebar.PlantHandlebar_GripBrakeForce = -20f;
    }
    else
    {
      Plant_Handlebar.PlantHandlebar_SpeedSlotCapacity = (byte) 0;
      Plant_Handlebar.PlantHandlebar_DragFactor = 0.0f;
      Plant_Handlebar.PlantHandlebar_ForwardAccelForce = 0.0f;
      Plant_Handlebar.PlantHandlebar_BackwardAccelForce = 0.0f;
      Plant_Handlebar.PlantHandlebar_GripBrakeForce = 0.0f;
      Plant_Handlebar.PlantHandlebar_SlipBrakeForce = 0.0f;
      Plant_Handlebar.PlantHandlebar_SteerConstraint = 0.0f;
      Plant_Handlebar.PlantHandlebar_FrontGripFactor = 0.0f;
      Plant_Handlebar.PlantHandlebar_RearGripFactor = 0.0f;
      Plant_Handlebar.PlantHandlebar_DriftSlipFactor = 0.0f;
      Plant_Handlebar.PlantHandlebar_DriftEscapeForce = 0.0f;
      Plant_Handlebar.PlantHandlebar_CornerDrawFactor = 0.0f;
      Plant_Handlebar.PlantHandlebar_DriftMaxGauge = 0.0f;
      Plant_Handlebar.PlantHandlebar_NormalBoosterTime = 0.0f;
      Plant_Handlebar.PlantHandlebar_TeamBoosterTime = 0.0f;
      Plant_Handlebar.PlantHandlebar_TransAccelFactor = 0.0f;
      Plant_Handlebar.PlantHandlebar_BoostAccelFactor = 0.0f;
      Plant_Handlebar.PlantHandlebar_StartBoosterTimeSpeed = 0.0f;
    }
    PlantCheck.Start_PlantCheck();
  }

  public static void RePlant_Handlebar()
  {
    Plant_Handlebar.PlantHandlebar_SpeedSlotCapacity = (byte) 0;
    Plant_Handlebar.PlantHandlebar_DragFactor = 0.0f;
    Plant_Handlebar.PlantHandlebar_ForwardAccelForce = 0.0f;
    Plant_Handlebar.PlantHandlebar_BackwardAccelForce = 0.0f;
    Plant_Handlebar.PlantHandlebar_GripBrakeForce = 0.0f;
    Plant_Handlebar.PlantHandlebar_SlipBrakeForce = 0.0f;
    Plant_Handlebar.PlantHandlebar_SteerConstraint = 0.0f;
    Plant_Handlebar.PlantHandlebar_FrontGripFactor = 0.0f;
    Plant_Handlebar.PlantHandlebar_RearGripFactor = 0.0f;
    Plant_Handlebar.PlantHandlebar_DriftSlipFactor = 0.0f;
    Plant_Handlebar.PlantHandlebar_DriftEscapeForce = 0.0f;
    Plant_Handlebar.PlantHandlebar_CornerDrawFactor = 0.0f;
    Plant_Handlebar.PlantHandlebar_DriftMaxGauge = 0.0f;
    Plant_Handlebar.PlantHandlebar_NormalBoosterTime = 0.0f;
    Plant_Handlebar.PlantHandlebar_TeamBoosterTime = 0.0f;
    Plant_Handlebar.PlantHandlebar_TransAccelFactor = 0.0f;
    Plant_Handlebar.PlantHandlebar_BoostAccelFactor = 0.0f;
    Plant_Handlebar.PlantHandlebar_StartBoosterTimeSpeed = 0.0f;
    if (!Plant_Handlebar.Plant_SetHandlebarType)
      return;
    Plant_Handlebar.Plant_HandlebarData();
  }
}
