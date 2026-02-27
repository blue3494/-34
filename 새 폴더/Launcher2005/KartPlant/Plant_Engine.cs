// Decompiled with JetBrains decompiler
// Type: KartPlant.Plant_Engine
// Assembly: Launcher, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 73CBB9FE-6439-4287-8A9B-92FF9F844B38
// Assembly location: C:\Users\Administrator\Downloads\2005 싱카 필요한것들\Launcher2005.exe

using ExcData;
using KartRider;

#nullable disable
namespace KartPlant;

public class Plant_Engine
{
  public static bool Plant_SetEngineType;
  public static byte PlantEngine_SpeedSlotCapacity;
  public static float PlantEngine_DragFactor;
  public static float PlantEngine_ForwardAccelForce;
  public static float PlantEngine_BackwardAccelForce;
  public static float PlantEngine_GripBrakeForce;
  public static float PlantEngine_SlipBrakeForce;
  public static float PlantEngine_SteerConstraint;
  public static float PlantEngine_FrontGripFactor;
  public static float PlantEngine_RearGripFactor;
  public static float PlantEngine_DriftSlipFactor;
  public static float PlantEngine_DriftEscapeForce;
  public static float PlantEngine_CornerDrawFactor;
  public static float PlantEngine_DriftMaxGauge;
  public static float PlantEngine_NormalBoosterTime;
  public static float PlantEngine_TeamBoosterTime;
  public static float PlantEngine_TransAccelFactor;
  public static float PlantEngine_BoostAccelFactor;
  public static float PlantEngine_StartBoosterTimeSpeed;

  public static void Plant_EngineData()
  {
    if ((int) PlantEngine_EquipTuning.UsePlant_EngineKart1 == (int) StartGameData.Kart_id)
    {
      Plant_Engine.PlantEngine_DragFactor = -0.0015f;
      Plant_Engine.PlantEngine_TransAccelFactor = 0.01f;
    }
    else if ((int) PlantEngine_EquipTuning.UsePlant_EngineKart4 == (int) StartGameData.Kart_id)
      Plant_Engine.PlantEngine_BackwardAccelForce = 8f;
    else if ((int) PlantEngine_EquipTuning.UsePlant_EngineKart6 == (int) StartGameData.Kart_id)
    {
      Plant_Engine.PlantEngine_DragFactor = 1f / 1000f;
      Plant_Engine.PlantEngine_ForwardAccelForce = 2f;
    }
    else if ((int) PlantEngine_EquipTuning.UsePlant_EngineKart7 == (int) StartGameData.Kart_id)
    {
      Plant_Engine.PlantEngine_DragFactor = 0.0015f;
      Plant_Engine.PlantEngine_ForwardAccelForce = 2f;
      Plant_Engine.PlantEngine_SlipBrakeForce = 5f;
    }
    else if ((int) PlantEngine_EquipTuning.UsePlant_EngineKart8 == (int) StartGameData.Kart_id)
    {
      Plant_Engine.PlantEngine_ForwardAccelForce = 3f;
      Plant_Engine.PlantEngine_SlipBrakeForce = 5f;
    }
    else if ((int) PlantEngine_EquipTuning.UsePlant_EngineKart10 == (int) StartGameData.Kart_id)
    {
      Plant_Engine.PlantEngine_ForwardAccelForce = 1.5f;
      Plant_Engine.PlantEngine_SlipBrakeForce = 3f;
    }
    else if ((int) PlantEngine_EquipTuning.UsePlant_EngineKart13 == (int) StartGameData.Kart_id)
    {
      Plant_Engine.PlantEngine_DragFactor = 1f / 1000f;
      Plant_Engine.PlantEngine_GripBrakeForce = 7f;
    }
    else if ((int) PlantEngine_EquipTuning.UsePlant_EngineKart15 == (int) StartGameData.Kart_id)
    {
      Plant_Engine.PlantEngine_DragFactor = 0.0015f;
      Plant_Engine.PlantEngine_GripBrakeForce = 4f;
    }
    else
    {
      Plant_Engine.PlantEngine_SpeedSlotCapacity = (byte) 0;
      Plant_Engine.PlantEngine_DragFactor = 0.0f;
      Plant_Engine.PlantEngine_ForwardAccelForce = 0.0f;
      Plant_Engine.PlantEngine_BackwardAccelForce = 0.0f;
      Plant_Engine.PlantEngine_GripBrakeForce = 0.0f;
      Plant_Engine.PlantEngine_SlipBrakeForce = 0.0f;
      Plant_Engine.PlantEngine_SteerConstraint = 0.0f;
      Plant_Engine.PlantEngine_FrontGripFactor = 0.0f;
      Plant_Engine.PlantEngine_RearGripFactor = 0.0f;
      Plant_Engine.PlantEngine_DriftSlipFactor = 0.0f;
      Plant_Engine.PlantEngine_DriftEscapeForce = 0.0f;
      Plant_Engine.PlantEngine_CornerDrawFactor = 0.0f;
      Plant_Engine.PlantEngine_DriftMaxGauge = 0.0f;
      Plant_Engine.PlantEngine_NormalBoosterTime = 0.0f;
      Plant_Engine.PlantEngine_TeamBoosterTime = 0.0f;
      Plant_Engine.PlantEngine_TransAccelFactor = 0.0f;
      Plant_Engine.PlantEngine_BoostAccelFactor = 0.0f;
      Plant_Engine.PlantEngine_StartBoosterTimeSpeed = 0.0f;
    }
    PlantCheck.Start_PlantCheck();
  }

  public static void RePlant_Engine()
  {
    Plant_Engine.PlantEngine_SpeedSlotCapacity = (byte) 0;
    Plant_Engine.PlantEngine_DragFactor = 0.0f;
    Plant_Engine.PlantEngine_ForwardAccelForce = 0.0f;
    Plant_Engine.PlantEngine_BackwardAccelForce = 0.0f;
    Plant_Engine.PlantEngine_GripBrakeForce = 0.0f;
    Plant_Engine.PlantEngine_SlipBrakeForce = 0.0f;
    Plant_Engine.PlantEngine_SteerConstraint = 0.0f;
    Plant_Engine.PlantEngine_FrontGripFactor = 0.0f;
    Plant_Engine.PlantEngine_RearGripFactor = 0.0f;
    Plant_Engine.PlantEngine_DriftSlipFactor = 0.0f;
    Plant_Engine.PlantEngine_DriftEscapeForce = 0.0f;
    Plant_Engine.PlantEngine_CornerDrawFactor = 0.0f;
    Plant_Engine.PlantEngine_DriftMaxGauge = 0.0f;
    Plant_Engine.PlantEngine_NormalBoosterTime = 0.0f;
    Plant_Engine.PlantEngine_TeamBoosterTime = 0.0f;
    Plant_Engine.PlantEngine_TransAccelFactor = 0.0f;
    Plant_Engine.PlantEngine_BoostAccelFactor = 0.0f;
    Plant_Engine.PlantEngine_StartBoosterTimeSpeed = 0.0f;
    if (!Plant_Engine.Plant_SetEngineType)
      return;
    Plant_Engine.Plant_EngineData();
  }
}
