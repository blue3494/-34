// Decompiled with JetBrains decompiler
// Type: ExcData.PlantCheck
// Assembly: Launcher, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 73CBB9FE-6439-4287-8A9B-92FF9F844B38
// Assembly location: C:\Users\Administrator\Downloads\2005 싱카 필요한것들\Launcher2005.exe

using KartPlant;

#nullable disable
namespace ExcData;

public class PlantCheck
{
  public static byte Plant_StartType;

  public static void Start_PlantCheck()
  {
    ++PlantCheck.Plant_StartType;
    switch (PlantCheck.Plant_StartType)
    {
      case 1:
        Plant_Engine.Plant_SetEngineType = true;
        Plant_Engine.RePlant_Engine();
        break;
      case 2:
        Plant_Handlebar.Plant_SetHandlebarType = true;
        Plant_Handlebar.RePlant_Handlebar();
        break;
      case 3:
        Plant_Wheel.Plant_SetWheelType = true;
        Plant_Wheel.RePlant_Wheel();
        break;
      case 4:
        Plant_Kits.Plant_SetKitsType = true;
        Plant_Kits.RePlant_Kits();
        break;
      case 5:
        PlantCheck.Plant_StartType = (byte) 0;
        PlantCheck.TimeAttack_PlantCheck();
        break;
    }
  }

  public static void TimeAttack_PlantCheck()
  {
    PlantSpec.Plant_SpeedSlotCapacity = Plant_Kits.PlantKits_SpeedSlotCapacity;
    PlantSpec.Plant_DragFactor = Plant_Engine.PlantEngine_DragFactor + Plant_Handlebar.PlantHandlebar_DragFactor + Plant_Wheel.PlantWheel_DragFactor + Plant_Kits.PlantKits_DragFactor + Plant_Kits.PlantKits_DragFactor;
    PlantSpec.Plant_ForwardAccelForce = Plant_Engine.PlantEngine_ForwardAccelForce + Plant_Handlebar.PlantHandlebar_ForwardAccelForce + Plant_Wheel.PlantWheel_ForwardAccelForce + Plant_Kits.PlantKits_ForwardAccelForce;
    PlantSpec.Plant_BackwardAccelForce = Plant_Engine.PlantEngine_BackwardAccelForce + Plant_Handlebar.PlantHandlebar_BackwardAccelForce + Plant_Wheel.PlantWheel_BackwardAccelForce + Plant_Kits.PlantKits_BackwardAccelForce;
    PlantSpec.Plant_GripBrakeForce = Plant_Engine.PlantEngine_GripBrakeForce + Plant_Handlebar.PlantHandlebar_GripBrakeForce + Plant_Wheel.PlantWheel_GripBrakeForce + Plant_Kits.PlantKits_GripBrakeForce;
    PlantSpec.Plant_SlipBrakeForce = Plant_Engine.PlantEngine_SlipBrakeForce + Plant_Handlebar.PlantHandlebar_SlipBrakeForce + Plant_Wheel.PlantWheel_SlipBrakeForce + Plant_Kits.PlantKits_SlipBrakeForce;
    PlantSpec.Plant_SteerConstraint = Plant_Engine.PlantEngine_SteerConstraint + Plant_Handlebar.PlantHandlebar_SteerConstraint + Plant_Wheel.PlantWheel_SteerConstraint + Plant_Kits.PlantKits_SteerConstraint;
    PlantSpec.Plant_FrontGripFactor = Plant_Engine.PlantEngine_FrontGripFactor + Plant_Handlebar.PlantHandlebar_FrontGripFactor + Plant_Wheel.PlantWheel_FrontGripFactor + Plant_Kits.PlantKits_FrontGripFactor;
    PlantSpec.Plant_RearGripFactor = Plant_Engine.PlantEngine_RearGripFactor + Plant_Handlebar.PlantHandlebar_RearGripFactor + Plant_Wheel.PlantWheel_RearGripFactor + Plant_Kits.PlantKits_RearGripFactor;
    PlantSpec.Plant_DriftSlipFactor = Plant_Engine.PlantEngine_DriftSlipFactor + Plant_Handlebar.PlantHandlebar_DriftSlipFactor + Plant_Wheel.PlantWheel_DriftSlipFactor + Plant_Kits.PlantKits_DriftSlipFactor;
    PlantSpec.Plant_DriftEscapeForce = Plant_Engine.PlantEngine_DriftEscapeForce + Plant_Handlebar.PlantHandlebar_DriftEscapeForce + Plant_Wheel.PlantWheel_DriftEscapeForce + Plant_Kits.PlantKits_DriftEscapeForce;
    PlantSpec.Plant_CornerDrawFactor = Plant_Engine.PlantEngine_CornerDrawFactor + Plant_Handlebar.PlantHandlebar_CornerDrawFactor + Plant_Wheel.PlantWheel_CornerDrawFactor + Plant_Kits.PlantKits_CornerDrawFactor;
    PlantSpec.Plant_DriftMaxGauge = Plant_Engine.PlantEngine_DriftMaxGauge + Plant_Handlebar.PlantHandlebar_DriftMaxGauge + Plant_Wheel.PlantWheel_DriftMaxGauge + Plant_Kits.PlantKits_DriftMaxGauge;
    PlantSpec.Plant_NormalBoosterTime = Plant_Engine.PlantEngine_NormalBoosterTime + Plant_Handlebar.PlantHandlebar_NormalBoosterTime + Plant_Wheel.PlantWheel_NormalBoosterTime + Plant_Kits.PlantKits_NormalBoosterTime;
    PlantSpec.Plant_TeamBoosterTime = Plant_Engine.PlantEngine_TeamBoosterTime + Plant_Handlebar.PlantHandlebar_TeamBoosterTime + Plant_Wheel.PlantWheel_TeamBoosterTime + Plant_Kits.PlantKits_TeamBoosterTime;
    PlantSpec.Plant_TransAccelFactor = Plant_Engine.PlantEngine_TransAccelFactor + Plant_Handlebar.PlantHandlebar_TransAccelFactor + Plant_Wheel.PlantWheel_TransAccelFactor + Plant_Kits.PlantKits_TransAccelFactor;
    PlantSpec.Plant_BoostAccelFactor = Plant_Kits.PlantKits_BoostAccelFactor;
    PlantSpec.Plant_StartBoosterTimeSpeed = Plant_Engine.PlantEngine_StartBoosterTimeSpeed + Plant_Handlebar.PlantHandlebar_StartBoosterTimeSpeed + Plant_Wheel.PlantWheel_StartBoosterTimeSpeed + Plant_Kits.PlantKits_StartBoosterTimeSpeed;
    SpeedType.SpeedTypeData();
  }
}
