// Decompiled with JetBrains decompiler
// Type: KartRider.Kart
// Assembly: Launcher, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 73CBB9FE-6439-4287-8A9B-92FF9F844B38
// Assembly location: C:\Users\Administrator\Downloads\2005 싱카 필요한것들\Launcher2005.exe

#nullable disable
namespace KartRider;

public class Kart
{
  public static float AirFriction;
  public static float AnimalBoosterTime;
  public static float antiCollideBalance;
  public static float BackwardAccelForce;
  public static bool BikeRearWheel;
  public static float BoostAccelFactor;
  public static float BoostAccelFactorOnlyItem;
  public static float chargeBoostBySpeed;
  public static float CornerDrawFactor;
  public static float draftMulAccelFactor;
  public static int draftTick;
  public static float DragFactor;
  public static float driftBoostMulAccelFactor;
  public static int driftBoostTick;
  public static float DriftEscapeForce;
  public static float DriftGaguePreservePercent;
  public static float DriftLeanFactor;
  public static float DriftMaxGauge;
  public static float DriftSlipFactor;
  public static float DriftTriggerFactor;
  public static float DriftTriggerTime;
  public static float ForwardAccelForce;
  public static float FrontGripFactor;
  public static float GripBrakeForce;
  public static float ItemBoosterTime;
  public static byte ItemSlotCapacity;
  public static float Mass;
  public static float MaxSteerAngle;
  public static bool motorcycleType;
  public static float NormalBoosterTime;
  public static float RearGripFactor;
  public static float SlipBrakeForce;
  public static byte SpecialSlotCapacity;
  public static byte SpeedSlotCapacity;
  public static float StartBoosterTimeItem;
  public static float StartBoosterTimeSpeed;
  public static float StartForwardAccelForceItem;
  public static float StartForwardAccelForceSpeed;
  public static float SteerConstraint;
  public static float SteerLeanFactor;
  public static float SuperBoosterTime;
  public static float TeamBoosterTime;
  public static float TransAccelFactor;
  public static bool UseExtendedAfterBooster;
  public static bool UseTransformBooster;
  public static bool dualBoosterSetAuto;
  public static bool PartsSteeringLock;
  public static float instAccelGaugeMinVelLoss = 50f;
  public static float dualBoosterTickMin = 40f;
  public static float dualBoosterTickMax = 60f;
  public static float dualMulAccelFactor = 1.1f;
  public static float dualTransLowSpeed = 100f;
  public static bool PartsEngineLock = false;
  public static bool PartsWheelLock = false;
  public static bool artsSteeringLock = false;
  public static bool PartsBoosterLock = false;
  public static bool PartsCoatingLock = false;
  public static bool PartsTailLampLock = false;
  public static float chargeInstAccelGaugeByBoost = 0.02f;
  public static float chargeInstAccelGaugeByGrip = 0.02f;
  public static float chargeInstAccelGaugeByWall = 0.2f;
  public static float instAccelFactor = 1.25f;
  public static float instAccelGaugeCooldownTime = 0.0f;
  public static float instAccelGaugeLength = 0.0f;
  public static float instAccelGaugeMinUsable = 0.0f;
  public static float instAccelGaugeMinVelBound;
  public static float instAccelGaugeMinVelLossf;
  public static bool useExtendedAfterBoosterMore = false;
  public static float wallCollGaugeCooldownTime = 0.0f;
  public static float wallCollGaugeMaxVelLoss;
  public static float wallCollGaugeMinVelBound;
  public static float wallCollGaugeMinVelLoss;
}
