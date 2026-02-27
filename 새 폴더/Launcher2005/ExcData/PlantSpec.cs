// Decompiled with JetBrains decompiler
// Type: ExcData.PlantSpec
// Assembly: Launcher, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 73CBB9FE-6439-4287-8A9B-92FF9F844B38
// Assembly location: C:\Users\Administrator\Downloads\2005 싱카 필요한것들\Launcher2005.exe

using KartPlant;

#nullable disable
namespace ExcData;

public class PlantSpec
{
  public static byte Plant_SpeedSlotCapacity;
  public static float Plant_DragFactor;
  public static float Plant_ForwardAccelForce;
  public static float Plant_BackwardAccelForce;
  public static float Plant_GripBrakeForce;
  public static float Plant_SlipBrakeForce;
  public static float Plant_SteerConstraint;
  public static float Plant_FrontGripFactor;
  public static float Plant_RearGripFactor;
  public static float Plant_DriftSlipFactor;
  public static float Plant_DriftEscapeForce;
  public static float Plant_CornerDrawFactor;
  public static float Plant_DriftMaxGauge;
  public static float Plant_NormalBoosterTime;
  public static float Plant_TeamBoosterTime;
  public static float Plant_TransAccelFactor;
  public static float Plant_BoostAccelFactor;
  public static float Plant_StartBoosterTimeSpeed;

  public static void Reset_PlantSpec()
  {
    PlantCheck.Plant_StartType = (byte) 0;
    PlantDataReset.PlantSpecReset();
    EquipTuningReset.EquipTuningDataReset();
    Plant_Engine.Plant_SetEngineType = false;
    Plant_Engine.RePlant_Engine();
    Plant_Handlebar.Plant_SetHandlebarType = false;
    Plant_Handlebar.RePlant_Handlebar();
    Plant_Wheel.Plant_SetWheelType = false;
    Plant_Wheel.RePlant_Wheel();
    Plant_Kits.Plant_SetKitsType = false;
    Plant_Kits.RePlant_Kits();
  }
}
