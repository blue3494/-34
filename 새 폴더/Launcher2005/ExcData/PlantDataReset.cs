// Decompiled with JetBrains decompiler
// Type: ExcData.PlantDataReset
// Assembly: Launcher, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 73CBB9FE-6439-4287-8A9B-92FF9F844B38
// Assembly location: C:\Users\Administrator\Downloads\2005 싱카 필요한것들\Launcher2005.exe

#nullable disable
namespace ExcData;

public class PlantDataReset
{
  public static void PlantSpecReset()
  {
    PlantSpec.Plant_SpeedSlotCapacity = (byte) 0;
    PlantSpec.Plant_DragFactor = 0.0f;
    PlantSpec.Plant_ForwardAccelForce = 0.0f;
    PlantSpec.Plant_BackwardAccelForce = 0.0f;
    PlantSpec.Plant_GripBrakeForce = 0.0f;
    PlantSpec.Plant_SlipBrakeForce = 0.0f;
    PlantSpec.Plant_SteerConstraint = 0.0f;
    PlantSpec.Plant_FrontGripFactor = 0.0f;
    PlantSpec.Plant_RearGripFactor = 0.0f;
    PlantSpec.Plant_DriftSlipFactor = 0.0f;
    PlantSpec.Plant_DriftEscapeForce = 0.0f;
    PlantSpec.Plant_CornerDrawFactor = 0.0f;
    PlantSpec.Plant_DriftMaxGauge = 0.0f;
    PlantSpec.Plant_NormalBoosterTime = 0.0f;
    PlantSpec.Plant_TeamBoosterTime = 0.0f;
    PlantSpec.Plant_TransAccelFactor = 0.0f;
    PlantSpec.Plant_BoostAccelFactor = 0.0f;
    PlantSpec.Plant_StartBoosterTimeSpeed = 0.0f;
  }
}
