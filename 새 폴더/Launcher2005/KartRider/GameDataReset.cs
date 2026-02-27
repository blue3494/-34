// Decompiled with JetBrains decompiler
// Type: KartRider.GameDataReset
// Assembly: Launcher, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 73CBB9FE-6439-4287-8A9B-92FF9F844B38
// Assembly location: C:\Users\Administrator\Downloads\2005 싱카 필요한것들\Launcher2005.exe

using ExcData;
using RiderData;
using Set_Data;

#nullable disable
namespace KartRider;

public class GameDataReset
{
  public static void GameType_DataReset()
  {
    GameType.RiderSchoolType = (byte) 0;
    GameType.ScenarioType = 0;
    GameType.StartType = (byte) 0;
    GameType.EnterMyRoomType = (byte) 0;
  }

  public static void StartGame_DataReset()
  {
    StartGameData.StartTimeAttack_SpeedType = (byte) 0;
    StartGameData.Kart_id = (short) 0;
    StartGameData.FlyingPet_id = (short) 0;
    StartGameData.StartTimeAttack_Track = 0U;
    StartGameData.StartTimeAttack_StartType = (byte) 0;
  }

  public static void SpeedType_DataReset()
  {
    SpeedType.DragFactor = 0.0f;
    SpeedType.ForwardAccelForce = 0.0f;
    SpeedType.BackwardAccelForce = 0.0f;
    SpeedType.GripBrakeForce = 0.0f;
    SpeedType.SlipBrakeForce = 0.0f;
    SpeedType.SteerConstraint = 0.0f;
    SpeedType.DriftEscapeForce = 0.0f;
    SpeedType.CornerDrawFactor = 0.0f;
    SpeedType.DriftMaxGauge = 0.0f;
    SpeedType.TransAccelFactor = 0.0f;
    SpeedType.BoostAccelFactor = 0.0f;
    SpeedType.StartForwardAccelForceItem = 0.0f;
    SpeedType.StartForwardAccelForceSpeed = 0.0f;
  }

  public static void FlyingPet_DataReset()
  {
    FlyingPet.DragFactor = 0.0f;
    FlyingPet.ForwardAccelForce = 0.0f;
    FlyingPet.DriftEscapeForce = 0.0f;
    FlyingPet.CornerDrawFactor = 0.0f;
    FlyingPet.NormalBoosterTime = 0.0f;
    FlyingPet.ItemBoosterTime = 0.0f;
    FlyingPet.TeamBoosterTime = 0.0f;
    FlyingPet.StartForwardAccelForceItem = 0.0f;
    FlyingPet.StartForwardAccelForceSpeed = 0.0f;
  }

  public static void Kart_DataReset()
  {
    Kart.draftMulAccelFactor = 0.0f;
    Kart.draftTick = 0;
    Kart.driftBoostMulAccelFactor = 0.0f;
    Kart.driftBoostTick = 0;
    Kart.chargeBoostBySpeed = 0.0f;
    Kart.SpeedSlotCapacity = (byte) 0;
    Kart.ItemSlotCapacity = (byte) 0;
    Kart.SpecialSlotCapacity = (byte) 0;
    Kart.UseTransformBooster = false;
    Kart.motorcycleType = false;
    Kart.BikeRearWheel = false;
    Kart.Mass = 0.0f;
    Kart.AirFriction = 0.0f;
    Kart.DragFactor = 0.0f;
    Kart.ForwardAccelForce = 0.0f;
    Kart.BackwardAccelForce = 0.0f;
    Kart.GripBrakeForce = 0.0f;
    Kart.SlipBrakeForce = 0.0f;
    Kart.MaxSteerAngle = 0.0f;
    Kart.SteerConstraint = 0.0f;
    Kart.FrontGripFactor = 0.0f;
    Kart.RearGripFactor = 0.0f;
    Kart.DriftTriggerFactor = 0.0f;
    Kart.DriftTriggerTime = 0.0f;
    Kart.DriftSlipFactor = 0.0f;
    Kart.DriftEscapeForce = 0.0f;
    Kart.CornerDrawFactor = 0.0f;
    Kart.DriftLeanFactor = 0.0f;
    Kart.SteerLeanFactor = 0.0f;
    Kart.DriftMaxGauge = 0.0f;
    Kart.NormalBoosterTime = 0.0f;
    Kart.ItemBoosterTime = 0.0f;
    Kart.TeamBoosterTime = 0.0f;
    Kart.AnimalBoosterTime = 0.0f;
    Kart.SuperBoosterTime = 0.0f;
    Kart.TransAccelFactor = 0.0f;
    Kart.BoostAccelFactor = 0.0f;
    Kart.StartBoosterTimeItem = 0.0f;
    Kart.StartBoosterTimeSpeed = 0.0f;
    Kart.StartForwardAccelForceItem = 0.0f;
    Kart.StartForwardAccelForceSpeed = 0.0f;
    Kart.DriftGaguePreservePercent = 0.0f;
    Kart.UseExtendedAfterBooster = false;
    Kart.BoostAccelFactorOnlyItem = 0.0f;
    Kart.antiCollideBalance = 0.0f;
  }

  public static void Check_UseKartUpgrade()
  {
    if (Set_ETC.UseKartTune)
      Program.UseKartTune = true;
    else
      Program.UseKartTune = false;
  }

  public static void DataReset()
  {
    if (SetRider.Lucci > SessionGroup.LucciMax)
      SetRider.Lucci = SessionGroup.LucciMax;
    NewRider.KartSN();
    GameDataReset.GameType_DataReset();
    GameDataReset.StartGame_DataReset();
    GameDataReset.SpeedType_DataReset();
    GameDataReset.FlyingPet_DataReset();
    GameDataReset.Kart_DataReset();
    GameDataReset.Check_UseKartUpgrade();
    PlantSpec.Reset_PlantSpec();
    TuneSpec.Reset_TuneSpec();
    GameSupport.PrLogin();
  }
}
