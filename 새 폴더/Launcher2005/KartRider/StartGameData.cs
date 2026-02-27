// Decompiled with JetBrains decompiler
// Type: KartRider.StartGameData
// Assembly: Launcher, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 73CBB9FE-6439-4287-8A9B-92FF9F844B38
// Assembly location: C:\Users\Administrator\Downloads\2005 싱카 필요한것들\Launcher2005.exe

using ExcData;
using KartRider.IO;

#nullable disable
namespace KartRider;

public class StartGameData
{
  public static byte StartTimeAttack_SpeedType;
  public static short Kart_id;
  public static short FlyingPet_id;
  public static uint StartTimeAttack_Track;
  public static byte StartTimeAttack_StartType;

  public static void Start_KartSpac()
  {
    switch (GameType.StartType)
    {
      case 1:
        StartGameData.PrKartSpec();
        break;
      case 3:
        if (StartGameData.StartTimeAttack_StartType == (byte) 0)
        {
          StartGameData.PrStartTimeAttack();
          break;
        }
        StartGameData.PrStartTimeAttack_QuestType();
        break;
      default:
        GameSupport.OnDisconnect();
        break;
    }
  }

  public static void PrStartTimeAttack()
  {
    using (OutPacket pPacket = new OutPacket(nameof (PrStartTimeAttack)))
    {
      pPacket.WriteByte((byte) 1);
      if (PlantSpec.Plant_SpeedSlotCapacity == (byte) 0)
        pPacket.WriteEncByte(Kart.SpeedSlotCapacity);
      else
        pPacket.WriteEncByte(PlantSpec.Plant_SpeedSlotCapacity);
      pPacket.WriteEncByte(Kart.ItemSlotCapacity);
      pPacket.WriteEncByte(Kart.SpecialSlotCapacity);
      pPacket.WriteEncByte(Kart.UseTransformBooster ? (byte) 1 : (byte) 0);
      pPacket.WriteEncByte(Kart.motorcycleType ? (byte) 1 : (byte) 0);
      pPacket.WriteEncFloat(Kart.Mass);
      pPacket.WriteEncFloat(Kart.AirFriction);
      pPacket.WriteEncFloat(SpeedType.DragFactor + Kart.DragFactor + PlantSpec.Plant_DragFactor);
      pPacket.WriteEncFloat(SpeedType.ForwardAccelForce + Kart.ForwardAccelForce + PlantSpec.Plant_ForwardAccelForce);
      pPacket.WriteEncFloat(SpeedType.BackwardAccelForce + Kart.BackwardAccelForce + PlantSpec.Plant_BackwardAccelForce);
      pPacket.WriteEncFloat(SpeedType.GripBrakeForce + Kart.GripBrakeForce + PlantSpec.Plant_GripBrakeForce);
      pPacket.WriteEncFloat(SpeedType.SlipBrakeForce + Kart.SlipBrakeForce + PlantSpec.Plant_SlipBrakeForce);
      pPacket.WriteEncFloat(Kart.MaxSteerAngle);
      pPacket.WriteEncFloat(SpeedType.SteerConstraint + Kart.SteerConstraint + PlantSpec.Plant_SteerConstraint);
      pPacket.WriteEncFloat(Kart.FrontGripFactor + PlantSpec.Plant_FrontGripFactor);
      pPacket.WriteEncFloat(Kart.RearGripFactor + PlantSpec.Plant_RearGripFactor);
      pPacket.WriteEncFloat(Kart.DriftTriggerFactor);
      pPacket.WriteEncFloat(Kart.DriftTriggerTime);
      pPacket.WriteEncFloat(Kart.DriftSlipFactor + PlantSpec.Plant_DriftSlipFactor);
      pPacket.WriteEncFloat(SpeedType.DriftEscapeForce + Kart.DriftEscapeForce + PlantSpec.Plant_DriftEscapeForce + TuneSpec.Tune_DriftEscapeForce);
      pPacket.WriteEncFloat(SpeedType.CornerDrawFactor + Kart.CornerDrawFactor + PlantSpec.Plant_CornerDrawFactor);
      pPacket.WriteEncFloat(Kart.DriftLeanFactor);
      pPacket.WriteEncFloat(Kart.SteerLeanFactor);
      pPacket.WriteEncFloat(SpeedType.DriftMaxGauge + Kart.DriftMaxGauge + PlantSpec.Plant_DriftMaxGauge);
      pPacket.WriteEncFloat(Kart.NormalBoosterTime + PlantSpec.Plant_NormalBoosterTime);
      pPacket.WriteEncFloat(Kart.TeamBoosterTime + PlantSpec.Plant_TeamBoosterTime);
      pPacket.WriteEncFloat(Kart.AnimalBoosterTime);
      pPacket.WriteEncFloat(SpeedType.TransAccelFactor + Kart.TransAccelFactor + PlantSpec.Plant_TransAccelFactor + TuneSpec.Tune_TransAccelFactor);
      pPacket.WriteEncFloat(SpeedType.BoostAccelFactor + Kart.BoostAccelFactor);
      pPacket.WriteEncFloat(Kart.StartBoosterTimeItem);
      pPacket.WriteEncFloat(Kart.StartBoosterTimeSpeed + PlantSpec.Plant_StartBoosterTimeSpeed + TuneSpec.Tune_StartBoosterTimeSpeed);
      pPacket.WriteEncFloat(SpeedType.StartForwardAccelForceItem + Kart.StartForwardAccelForceItem);
      pPacket.WriteEncFloat(SpeedType.StartForwardAccelForceSpeed + Kart.StartForwardAccelForceSpeed);
      pPacket.WriteEncFloat(Kart.DriftGaguePreservePercent);
      pPacket.WriteEncByte(Kart.UseExtendedAfterBooster ? (byte) 1 : (byte) 0);
      pPacket.WriteEncFloat(Kart.BoostAccelFactorOnlyItem);
      pPacket.WriteByte();
      pPacket.WriteInt();
      pPacket.WriteInt();
      RouterListener.MySession.Client.Send(pPacket);
    }
  }

  public static void PrKartSpec()
  {
    using (OutPacket pPacket = new OutPacket(nameof (PrKartSpec)))
    {
      pPacket.WriteByte((byte) 1);
      pPacket.WriteEncByte(Kart.SpeedSlotCapacity);
      pPacket.WriteEncByte(Kart.ItemSlotCapacity);
      pPacket.WriteEncByte(Kart.SpecialSlotCapacity);
      pPacket.WriteEncByte(Kart.UseTransformBooster ? (byte) 1 : (byte) 0);
      pPacket.WriteEncByte(Kart.motorcycleType ? (byte) 1 : (byte) 0);
      pPacket.WriteEncFloat(Kart.Mass);
      pPacket.WriteEncFloat(Kart.AirFriction);
      pPacket.WriteEncFloat(SpeedType.DragFactor + Kart.DragFactor + FlyingPet.DragFactor);
      pPacket.WriteEncFloat(SpeedType.ForwardAccelForce + Kart.ForwardAccelForce + FlyingPet.ForwardAccelForce);
      pPacket.WriteEncFloat(SpeedType.BackwardAccelForce + Kart.BackwardAccelForce);
      pPacket.WriteEncFloat(SpeedType.GripBrakeForce + Kart.GripBrakeForce);
      pPacket.WriteEncFloat(SpeedType.SlipBrakeForce + Kart.SlipBrakeForce);
      pPacket.WriteEncFloat(Kart.MaxSteerAngle);
      pPacket.WriteEncFloat(SpeedType.SteerConstraint + Kart.SteerConstraint);
      pPacket.WriteEncFloat(Kart.FrontGripFactor);
      pPacket.WriteEncFloat(Kart.RearGripFactor);
      pPacket.WriteEncFloat(Kart.DriftTriggerFactor);
      pPacket.WriteEncFloat(Kart.DriftTriggerTime);
      pPacket.WriteEncFloat(Kart.DriftSlipFactor);
      pPacket.WriteEncFloat(SpeedType.DriftEscapeForce + Kart.DriftEscapeForce + FlyingPet.DriftEscapeForce);
      pPacket.WriteEncFloat(SpeedType.CornerDrawFactor + Kart.CornerDrawFactor + FlyingPet.CornerDrawFactor);
      pPacket.WriteEncFloat(Kart.DriftLeanFactor);
      pPacket.WriteEncFloat(Kart.SteerLeanFactor);
      pPacket.WriteEncFloat(SpeedType.DriftMaxGauge + Kart.DriftMaxGauge);
      pPacket.WriteEncFloat(Kart.NormalBoosterTime + FlyingPet.NormalBoosterTime);
      pPacket.WriteEncFloat(Kart.ItemBoosterTime + FlyingPet.ItemBoosterTime);
      pPacket.WriteEncFloat(Kart.TeamBoosterTime + FlyingPet.TeamBoosterTime);
      pPacket.WriteEncFloat(Kart.AnimalBoosterTime);
      pPacket.WriteEncFloat(SpeedType.TransAccelFactor + Kart.TransAccelFactor);
      pPacket.WriteEncFloat(SpeedType.BoostAccelFactor + Kart.BoostAccelFactor);
      pPacket.WriteEncFloat(Kart.StartBoosterTimeItem);
      pPacket.WriteEncFloat(Kart.StartBoosterTimeSpeed);
      pPacket.WriteEncFloat(SpeedType.StartForwardAccelForceItem + Kart.StartForwardAccelForceItem + FlyingPet.StartForwardAccelForceItem);
      pPacket.WriteEncFloat(SpeedType.StartForwardAccelForceSpeed + Kart.StartForwardAccelForceSpeed + FlyingPet.StartForwardAccelForceSpeed);
      pPacket.WriteEncFloat(Kart.DriftGaguePreservePercent);
      pPacket.WriteEncByte(Kart.UseExtendedAfterBooster ? (byte) 1 : (byte) 0);
      pPacket.WriteEncFloat(Kart.BoostAccelFactorOnlyItem);
      pPacket.WriteEncFloat(0.0f);
      pPacket.WriteEncFloat(Kart.antiCollideBalance);
      pPacket.WriteByte();
      RouterListener.MySession.Client.Send(pPacket);
    }
  }

  public static void PrStartTimeAttack_QuestType()
  {
    using (OutPacket pPacket = new OutPacket("PrStartTimeAttack"))
    {
      pPacket.WriteByte((byte) 1);
      pPacket.WriteEncByte(Kart.SpeedSlotCapacity);
      pPacket.WriteEncByte(Kart.ItemSlotCapacity);
      pPacket.WriteEncByte(Kart.SpecialSlotCapacity);
      pPacket.WriteEncByte(Kart.UseTransformBooster ? (byte) 1 : (byte) 0);
      pPacket.WriteEncByte(Kart.motorcycleType ? (byte) 1 : (byte) 0);
      pPacket.WriteEncFloat(Kart.Mass);
      pPacket.WriteEncFloat(Kart.AirFriction);
      pPacket.WriteEncFloat(SpeedType.DragFactor + Kart.DragFactor + FlyingPet.DragFactor);
      pPacket.WriteEncFloat(SpeedType.ForwardAccelForce + Kart.ForwardAccelForce + FlyingPet.ForwardAccelForce);
      pPacket.WriteEncFloat(SpeedType.BackwardAccelForce + Kart.BackwardAccelForce);
      pPacket.WriteEncFloat(SpeedType.GripBrakeForce + Kart.GripBrakeForce);
      pPacket.WriteEncFloat(SpeedType.SlipBrakeForce + Kart.SlipBrakeForce);
      pPacket.WriteEncFloat(Kart.MaxSteerAngle);
      pPacket.WriteEncFloat(SpeedType.SteerConstraint + Kart.SteerConstraint);
      pPacket.WriteEncFloat(Kart.FrontGripFactor);
      pPacket.WriteEncFloat(Kart.RearGripFactor);
      pPacket.WriteEncFloat(Kart.DriftTriggerFactor);
      pPacket.WriteEncFloat(Kart.DriftTriggerTime);
      pPacket.WriteEncFloat(Kart.DriftSlipFactor);
      pPacket.WriteEncFloat(SpeedType.DriftEscapeForce + Kart.DriftEscapeForce + FlyingPet.DriftEscapeForce);
      pPacket.WriteEncFloat(SpeedType.CornerDrawFactor + Kart.CornerDrawFactor + FlyingPet.CornerDrawFactor);
      pPacket.WriteEncFloat(Kart.DriftLeanFactor);
      pPacket.WriteEncFloat(Kart.SteerLeanFactor);
      pPacket.WriteEncFloat(SpeedType.DriftMaxGauge + Kart.DriftMaxGauge);
      pPacket.WriteEncFloat(Kart.NormalBoosterTime + FlyingPet.NormalBoosterTime);
      pPacket.WriteEncFloat(Kart.ItemBoosterTime + FlyingPet.ItemBoosterTime);
      pPacket.WriteEncFloat(Kart.TeamBoosterTime + FlyingPet.TeamBoosterTime);
      pPacket.WriteEncFloat(Kart.AnimalBoosterTime);
      pPacket.WriteEncFloat(SpeedType.TransAccelFactor + Kart.TransAccelFactor);
      pPacket.WriteEncFloat(SpeedType.BoostAccelFactor + Kart.BoostAccelFactor);
      pPacket.WriteEncFloat(Kart.StartBoosterTimeItem);
      pPacket.WriteEncFloat(Kart.StartBoosterTimeSpeed);
      pPacket.WriteEncFloat(SpeedType.StartForwardAccelForceItem + Kart.StartForwardAccelForceItem + FlyingPet.StartForwardAccelForceItem);
      pPacket.WriteEncFloat(SpeedType.StartForwardAccelForceSpeed + Kart.StartForwardAccelForceSpeed + FlyingPet.StartForwardAccelForceSpeed);
      pPacket.WriteEncFloat(Kart.DriftGaguePreservePercent);
      pPacket.WriteEncByte(Kart.UseExtendedAfterBooster ? (byte) 1 : (byte) 0);
      pPacket.WriteEncFloat(Kart.BoostAccelFactorOnlyItem);
      pPacket.WriteEncFloat(0.0f);
      pPacket.WriteEncFloat(Kart.antiCollideBalance);
      pPacket.WriteByte();
      pPacket.WriteInt();
      pPacket.WriteInt();
      RouterListener.MySession.Client.Send(pPacket);
    }
  }
}
