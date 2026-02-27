// Decompiled with JetBrains decompiler
// Type: ExcData.SpeedType
// Assembly: Launcher, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 73CBB9FE-6439-4287-8A9B-92FF9F844B38
// Assembly location: C:\Users\Administrator\Downloads\2005 싱카 필요한것들\Launcher2005.exe

using KartRider;
using KartSpec;

#nullable disable
namespace ExcData;

public class SpeedType
{
  public static float DragFactor;
  public static float ForwardAccelForce;
  public static float BackwardAccelForce;
  public static float GripBrakeForce;
  public static float SlipBrakeForce;
  public static float SteerConstraint;
  public static float DriftEscapeForce;
  public static float CornerDrawFactor;
  public static float DriftMaxGauge;
  public static float TransAccelFactor;
  public static float BoostAccelFactor;
  public static float StartForwardAccelForceItem;
  public static float StartForwardAccelForceSpeed;

  public static void SpeedTypeData()
  {
    switch (StartGameData.StartTimeAttack_SpeedType)
    {
      case 0:
        SpeedType.DragFactor = -0.01f;
        SpeedType.ForwardAccelForce = -150f;
        SpeedType.BackwardAccelForce = -225f;
        SpeedType.GripBrakeForce = -270f;
        SpeedType.SlipBrakeForce = -215f;
        SpeedType.SteerConstraint = -0.25f;
        SpeedType.DriftEscapeForce = -100f;
        SpeedType.CornerDrawFactor = 0.02f;
        SpeedType.DriftMaxGauge = -300f;
        SpeedType.TransAccelFactor = 0.0045f;
        SpeedType.BoostAccelFactor = 3f / 500f;
        SpeedType.StartForwardAccelForceItem = -270f;
        SpeedType.StartForwardAccelForceSpeed = -270f;
        break;
      case 1:
        SpeedType.DragFactor = 0.013f;
        SpeedType.ForwardAccelForce = 250f;
        SpeedType.BackwardAccelForce = 225f;
        SpeedType.GripBrakeForce = 270f;
        SpeedType.SlipBrakeForce = 145f;
        SpeedType.SteerConstraint = 0.55f;
        SpeedType.DriftEscapeForce = 700f;
        SpeedType.CornerDrawFactor = 0.02f;
        SpeedType.DriftMaxGauge = 700f;
        SpeedType.TransAccelFactor = 0.0045f;
        SpeedType.BoostAccelFactor = 3f / 500f;
        SpeedType.StartForwardAccelForceItem = 450f;
        SpeedType.StartForwardAccelForceSpeed = 450f;
        break;
      case 2:
        SpeedType.DragFactor = 0.051f;
        SpeedType.ForwardAccelForce = 750f;
        SpeedType.BackwardAccelForce = 450f;
        SpeedType.GripBrakeForce = 540f;
        SpeedType.SlipBrakeForce = 325f;
        SpeedType.SteerConstraint = 0.75f;
        SpeedType.DriftEscapeForce = 1100f;
        SpeedType.CornerDrawFactor = 0.02f;
        SpeedType.DriftMaxGauge = 1700f;
        SpeedType.TransAccelFactor = 0.0045f;
        SpeedType.BoostAccelFactor = 3f / 500f;
        SpeedType.StartForwardAccelForceItem = 1350f;
        SpeedType.StartForwardAccelForceSpeed = 1350f;
        break;
      default:
        GameSupport.OnDisconnect();
        break;
    }
    KartSpec_kr.KartSpec();
  }
}
