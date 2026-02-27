// Decompiled with JetBrains decompiler
// Type: KartRider.ClientSession
// Assembly: Launcher, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 73CBB9FE-6439-4287-8A9B-92FF9F844B38
// Assembly location: C:\Users\Administrator\Downloads\2005 싱카 필요한것들\Launcher2005.exe

using ExcData;
using KartRider.Common.Network;
using KartRider.Common.Utilities;
using KartRider.IO;
using KartRider_TrackName;
using RiderData;
using Set_Data;
using System;
using System.Net.Sockets;

#nullable disable
namespace KartRider;

public class ClientSession : Session
{
  public static TrackName startTimeAttackTrack;

  public SessionGroup Parent { get; set; }

  public ClientSession(SessionGroup parent, Socket socket)
    : base(socket)
  {
    this.Parent = parent;
  }

  public override void OnDisconnect() => this.Parent.Client.Disconnect();

  public override void OnPacket(InPacket iPacket)
  {
    lock (this.Parent.m_lock)
    {
      iPacket.Position = 0;
      uint num1 = iPacket.ReadUInt();
      Console.WriteLine($"{num1}");
      if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqGetRecommandChatServerInfo"))
      {
        using (OutPacket pPacket = new OutPacket("PrGetRecommandChatServerInfo"))
        {
          pPacket.WriteBytes(new byte[10]);
          this.Parent.Client.Send(pPacket);
        }
      }
      else
      {
        if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("LoRqAddRacingTimePacket"))
          return;
        if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("SpRqRenameRidPacket"))
        {
          SetRider.Nickname = iPacket.ReadString();
          using (OutPacket pPacket = new OutPacket("SpRpRenameRidPacket"))
          {
            pPacket.WriteInt();
            this.Parent.Client.Send(pPacket);
          }
          SetGameData.Save_Nickname();
        }
        else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqGetRider"))
        {
          NewRider.LoadItemData();
        }
        else
        {
          if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("LoRqGetRiderItemPacket"))
            return;
          if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("LoRqSetRiderItemOnPacket"))
          {
            SetRiderItem.Set_Character = iPacket.ReadShort();
            SetRiderItem.Set_Paint = iPacket.ReadShort();
            SetRiderItem.Set_Kart = iPacket.ReadShort();
            SetRiderItem.Save_SetRiderItem();
          }
          else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqGetRiderInfo"))
          {
            using (OutPacket pPacket = new OutPacket("PrGetRiderInfo"))
            {
              pPacket.WriteByte();
              this.Parent.Client.Send(pPacket);
            }
          }
          else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqStartChallenge"))
          {
            byte num2 = iPacket.ReadByte();
            using (OutPacket pPacket = new OutPacket("PrStartChallenge"))
            {
              pPacket.WriteByte(num2);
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
              this.Send(pPacket);
            }
          }
          else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqUpdateRiderIntro"))
          {
            SetRider.RiderIntro = iPacket.ReadString();
            SetGameData.Save_RiderIntro();
          }
          else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqUpdateRiderSchoolLevelPacket"))
          {
            using (OutPacket pPacket = new OutPacket("PrUpdateRiderSchoolLevelPacket"))
            {
              pPacket.WriteInt();
              pPacket.WriteInt();
              this.Parent.Client.Send(pPacket);
            }
          }
          else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqSetPlaytimeEventTick"))
          {
            using (OutPacket pPacket = new OutPacket("PrSetPlaytimeEventTick"))
            {
              pPacket.WriteByte();
              this.Parent.Client.Send(pPacket);
            }
          }
          else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("LoRqEventTempRewardPacket"))
          {
            using (OutPacket pPacket = new OutPacket("LoRpEventTempRewardPacket"))
            {
              pPacket.WriteInt();
              pPacket.WriteInt();
              this.Parent.Client.Send(pPacket);
            }
          }
          else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("ChReRqEnterMyRoomPacket") || (int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("ChRqEnterRandomMyRoomPacket"))
          {
            switch (num1)
            {
              case 1733888222:
                GameType.EnterMyRoomType = (byte) 0;
                break;
              case 2423851656:
                GameType.EnterMyRoomType = (byte) 5;
                break;
            }
            GameSupport.ChRpEnterMyRoomPacket();
          }
          else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("ChRqEnterMyRoomPacket"))
          {
            GameType.EnterMyRoomType = !(iPacket.ReadString() == SetRider.Nickname) ? (byte) 3 : (byte) 0;
            GameSupport.ChRpEnterMyRoomPacket();
          }
          else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("RmFirstRequestPacket"))
          {
            using (OutPacket pPacket = new OutPacket("RmSlotDataPacket"))
            {
              pPacket.WriteUInt(SetRider.UserNO);
              pPacket.WriteBytes(new byte[12]);
              pPacket.WriteString(SetRider.Nickname);
              pPacket.WriteBytes(new byte[54]);
              pPacket.WriteInt(SetRider.RP);
              pPacket.WriteBytes(new byte[910]);
              this.Parent.Client.Send(pPacket);
            }
          }
          else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("RmNotiMyRoomInfoPacket"))
          {
            SetMyRoom.MyRoom = iPacket.ReadShort();
            SetMyRoom.UseRoomPwd = iPacket.ReadByte();
            int num3 = (int) iPacket.ReadByte();
            SetMyRoom.UseItemPwd = iPacket.ReadByte();
            SetMyRoom.RoomPwd = iPacket.ReadString();
            iPacket.ReadString();
            SetMyRoom.ItemPwd = iPacket.ReadString();
            SetMyRoom.MyRoomKart1 = iPacket.ReadShort();
            SetMyRoom.MyRoomKart2 = iPacket.ReadShort();
            SetMyRoom.Save_SetMyRoom();
            GameSupport.RmNotiMyRoomInfoPacket();
          }
          else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("ChRqSecedeMyRoomPacket"))
          {
            using (OutPacket pPacket = new OutPacket("ChRpSecedeMyRoomPacket"))
            {
              pPacket.WriteByte((byte) 1);
              this.Parent.Client.Send(pPacket);
            }
          }
          else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqStartScenario"))
          {
            GameType.ScenarioType = iPacket.ReadInt();
            using (OutPacket pPacket = new OutPacket("PrStartScenario"))
            {
              pPacket.WriteInt(GameType.ScenarioType);
              pPacket.WriteByte();
              this.Parent.Client.Send(pPacket);
            }
          }
          else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqCompleteScenarioSingle"))
          {
            using (OutPacket pPacket = new OutPacket("PrCompleteScenarioSingle"))
            {
              pPacket.WriteInt(GameType.ScenarioType);
              pPacket.WriteByte();
              this.Parent.Client.Send(pPacket);
            }
          }
          else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqKartSpec"))
          {
            StartGameData.StartTimeAttack_SpeedType = iPacket.ReadByte();
            StartGameData.Kart_id = iPacket.ReadShort();
            StartGameData.FlyingPet_id = iPacket.ReadShort();
            GameType.StartType = (byte) 1;
            SpeedType.SpeedTypeData();
          }
          else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqChapterInfoPacket"))
          {
            using (OutPacket pPacket = new OutPacket("PrChapterInfoPacket"))
            {
              pPacket.WriteInt();
              this.Parent.Client.Send(pPacket);
            }
          }
          else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqContenderInfoPacket"))
          {
            using (OutPacket pPacket = new OutPacket("PrContenderInfoPacket"))
            {
              int num4 = 50;
              pPacket.WriteInt(num4);
              for (int index = 0; index < num4; ++index)
                pPacket.WriteShort((short) 55);
              pPacket.WriteInt();
              pPacket.WriteByte((byte) 1);
              this.Parent.Client.Send(pPacket);
            }
          }
          else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqStartContender"))
          {
            int num5 = iPacket.ReadInt();
            int num6 = iPacket.ReadInt();
            using (OutPacket pPacket = new OutPacket("PrStartContender"))
            {
              pPacket.WriteInt(num5);
              pPacket.WriteInt(num6);
              pPacket.WriteByte();
              pPacket.WriteByte((byte) 1);
              this.Parent.Client.Send(pPacket);
            }
          }
          else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqCompleteContender"))
          {
            int num7 = 50;
            int num8 = iPacket.ReadInt();
            iPacket.ReadInt();
            byte num9 = iPacket.ReadByte();
            using (OutPacket pPacket = new OutPacket("PrCompleteContender"))
            {
              pPacket.WriteInt(num8);
              pPacket.WriteInt();
              pPacket.WriteByte(num9);
              pPacket.WriteInt();
              pPacket.WriteInt();
              pPacket.WriteInt(num7);
              for (int index = 0; index < num7; ++index)
                pPacket.WriteShort((short) 55);
              pPacket.WriteInt();
              pPacket.WriteInt();
              pPacket.WriteInt();
              pPacket.WriteInt();
              pPacket.WriteByte();
              this.Parent.Client.Send(pPacket);
            }
          }
          else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqDisassembleXPartsItem") || (int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqExChangePacket") || (int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqKartLevelUpProbText") || (int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqKartLevelPointClear"))
            GameSupport.OnDisconnect();
          else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqKartLevelSpecialSlotUpdate"))
          {
            short num10 = iPacket.ReadShort();
            short num11 = iPacket.ReadShort();
            short num12 = iPacket.ReadShort();
            using (OutPacket pPacket = new OutPacket("PrKartLevelSpecialSlotUpdate"))
            {
              pPacket.WriteInt(1);
              pPacket.WriteShort(num10);
              pPacket.WriteShort(num11);
              pPacket.WriteShort((short) 5);
              pPacket.WriteShort();
              pPacket.WriteShort((short) 10);
              pPacket.WriteShort((short) 5);
              pPacket.WriteShort((short) 10);
              pPacket.WriteShort((short) 10);
              pPacket.WriteShort(num12);
              this.Parent.Client.Send(pPacket);
            }
          }
          else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqUseSocketItem"))
          {
            short num13 = iPacket.ReadShort();
            short num14 = iPacket.ReadShort();
            short num15 = iPacket.ReadShort();
            using (OutPacket pPacket = new OutPacket("PrUseSocketItem"))
            {
              pPacket.WriteInt(1);
              pPacket.WriteShort(num13);
              pPacket.WriteShort(num14);
              pPacket.WriteShort(num15);
              pPacket.WriteShort((short) 1);
              pPacket.WriteHexString("00 00 00 00 FF FF 00 00 00 00 00 00 00 00");
              this.Parent.Client.Send(pPacket);
            }
          }
          else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqGetTrainingMission"))
          {
            int num16 = iPacket.ReadInt();
            int num17 = (int) iPacket.ReadUInt();
            using (OutPacket pPacket = new OutPacket("PrGetTrainingMission"))
            {
              pPacket.WriteInt(num16);
              pPacket.WriteInt();
              pPacket.WriteInt();
              pPacket.WriteInt();
              this.Parent.Client.Send(pPacket);
            }
          }
          else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqGetDuelMissionBulk"))
          {
            using (OutPacket pPacket = new OutPacket("PrGetDuelMissionBulk"))
            {
              pPacket.WriteInt();
              pPacket.WriteInt();
              pPacket.WriteHexString(Program.DataTime);
              pPacket.WriteHexString("0F 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00");
              this.Parent.Client.Send(pPacket);
            }
          }
          else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqAdjustDuelMissionDifficulty"))
          {
            int num18 = iPacket.ReadInt();
            int num19 = iPacket.ReadInt();
            using (OutPacket pPacket = new OutPacket("PrAdjustDuelMissionDifficulty"))
            {
              pPacket.WriteInt(num18);
              pPacket.WriteInt(num19);
              pPacket.WriteInt();
              pPacket.WriteShort();
              this.Parent.Client.Send(pPacket);
            }
          }
          else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqBlueMarble"))
          {
            using (OutPacket pPacket = new OutPacket("PrBlueMarble"))
            {
              pPacket.WriteHexString("00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00");
              this.Parent.Client.Send(pPacket);
            }
          }
          else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("LoRqGetTrackRankPacket"))
          {
            uint num20 = iPacket.ReadUInt();
            byte num21 = iPacket.ReadByte();
            using (OutPacket pPacket = new OutPacket("LoRpGetTrackRankPacket"))
            {
              pPacket.WriteUInt(num20);
              pPacket.WriteByte(num21);
              pPacket.WriteInt();
              this.Parent.Client.Send(pPacket);
            }
          }
          else
          {
            if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqFavoriteTrackUpdate"))
              return;
            if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("LoRqDecLucciPacket"))
            {
              int num22 = (int) iPacket.ReadByte();
              uint num23 = iPacket.ReadUInt();
              SetRider.Lucci -= num23;
              SetGameData.Save_TimeAttackDecLucci();
            }
            else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqStartTimeAttack"))
            {
              StartGameData.StartTimeAttack_SpeedType = iPacket.ReadByte();
              StartGameData.Kart_id = iPacket.ReadShort();
              StartGameData.StartTimeAttack_Track = iPacket.ReadUInt();
              StartGameData.StartTimeAttack_StartType = iPacket.ReadByte();
              GameType.StartType = (byte) 3;
              TuneCheck.TimeAttack_TuneCheck();
            }
            else
            {
              if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqRewardTimeAttack"))
                return;
              if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqEventQuestPacket"))
              {
                using (OutPacket pPacket = new OutPacket("PrEventQuestPacket"))
                {
                  pPacket.WriteInt();
                  this.Parent.Client.Send(pPacket);
                }
              }
              else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqGameOutRunClearPacket"))
              {
                using (OutPacket pPacket = new OutPacket("PrGameOutRunClearPacket"))
                {
                  pPacket.WriteInt();
                  this.Parent.Client.Send(pPacket);
                }
              }
              else
              {
                if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqGetTrainingMissionReward"))
                  return;
                if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("SpRqBingoGachaPacket"))
                {
                  int num24 = iPacket.ReadInt();
                  switch (num24)
                  {
                    case 0:
                      using (OutPacket pPacket = new OutPacket("SpRpBingoGachaPacket"))
                      {
                        pPacket.WriteInt(num24);
                        for (int index = 0; index < 5; ++index)
                          pPacket.WriteInt();
                        pPacket.WriteByte();
                        pPacket.WriteByte();
                        pPacket.WriteByte();
                        this.Parent.Client.Send(pPacket);
                        break;
                      }
                    case 4:
                      using (OutPacket pPacket = new OutPacket("SpRpBingoGachaPacket"))
                      {
                        pPacket.WriteInt(num24);
                        for (int index = 0; index < 5; ++index)
                          pPacket.WriteInt();
                        pPacket.WriteByte();
                        pPacket.WriteByte();
                        pPacket.WriteByte();
                        this.Parent.Client.Send(pPacket);
                        break;
                      }
                  }
                }
                else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("SpRqLotteryPacket"))
                {
                  int num25 = (int) iPacket.ReadShort();
                  int num26 = (int) iPacket.ReadByte();
                  iPacket.ReadInt();
                  GameSupport.SpRpLotteryPacket();
                }
                else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqGetRiderTaskContext"))
                {
                  using (OutPacket pPacket = new OutPacket("PrGetRiderTaskContext"))
                  {
                    pPacket.WriteInt();
                    this.Parent.Client.Send(pPacket);
                  }
                }
                else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("SpRqGetGiftCountPacket"))
                {
                  using (OutPacket pPacket = new OutPacket("SpRpGetGiftCountPacket"))
                  {
                    pPacket.WriteInt();
                    this.Parent.Client.Send(pPacket);
                  }
                }
                else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqSyncJackpotPointCS"))
                {
                  using (OutPacket pPacket = new OutPacket("PrSyncJackpotPointCS"))
                  {
                    pPacket.WriteInt();
                    pPacket.WriteInt();
                    this.Parent.Client.Send(pPacket);
                  }
                }
                else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqVersusModeRankOnePacket"))
                {
                  using (OutPacket pPacket = new OutPacket("PrVersusModeRankOnePacket"))
                  {
                    pPacket.WriteHexString("00 FF FF FF FF FF FF FF FF");
                    this.Parent.Client.Send(pPacket);
                  }
                }
                else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqPcCafeShowcaseCoupon"))
                {
                  using (OutPacket pPacket = new OutPacket("PrPcCafeShowcaseCoupon"))
                  {
                    pPacket.WriteInt();
                    pPacket.WriteInt();
                    this.Parent.Client.Send(pPacket);
                  }
                }
                else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqGetRiderCareerSummary"))
                {
                  using (OutPacket pPacket = new OutPacket("PrGetRiderCareerSummary"))
                  {
                    pPacket.WriteInt();
                    pPacket.WriteInt();
                    this.Parent.Client.Send(pPacket);
                  }
                }
                else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqRsbPacket"))
                {
                  using (OutPacket pPacket = new OutPacket("PrRsbPacket"))
                  {
                    pPacket.WriteInt();
                    pPacket.WriteInt();
                    pPacket.WriteInt();
                    pPacket.WriteInt();
                    this.Parent.Client.Send(pPacket);
                  }
                }
                else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqStartRiderSchool"))
                {
                  GameType.RiderSchoolType = iPacket.ReadByte();
                  RiderSchool.PrStartRiderSchool();
                }
                else
                {
                  if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("LoRqUpdateRsbPacket"))
                    return;
                  if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqRequestExtradata"))
                  {
                    using (OutPacket pPacket = new OutPacket("PrRequestExtradata"))
                    {
                      pPacket.WriteShort();
                      this.Parent.Client.Send(pPacket);
                    }
                  }
                  else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("ChRequestChDynamicRequestPacket"))
                  {
                    using (OutPacket pPacket = new OutPacket("ChRequestChDynamicReplyPacket"))
                    {
                      pPacket.WriteByte();
                      pPacket.WriteInt();
                      this.Parent.Client.Send(pPacket);
                    }
                  }
                  else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("ChRequestChStaticRequestPacket"))
                    GameSupport.ChRequestChStaticReplyPacket();
                  else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqDynamicCommand"))
                    GameSupport.PrDynamicCommand();
                  else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqPubCommandPacket"))
                  {
                    using (OutPacket pPacket = new OutPacket("PrPubCommandPacket"))
                    {
                      pPacket.WriteInt();
                      pPacket.WriteInt();
                      this.Parent.Client.Send(pPacket);
                    }
                  }
                  else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqWebEventCompleteCheckPacket"))
                  {
                    using (OutPacket pPacket = new OutPacket("PrWebEventCompleteCheckPacket"))
                      this.Parent.Client.Send(pPacket);
                  }
                  else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqFavoriteTrackMapGet"))
                  {
                    using (OutPacket pPacket = new OutPacket("PrFavoriteTrackMapGet"))
                    {
                      pPacket.WriteInt();
                      this.Parent.Client.Send(pPacket);
                    }
                  }
                  else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqGetFavoriteChannel"))
                  {
                    using (OutPacket pPacket = new OutPacket("PrGetFavoriteChannel"))
                    {
                      pPacket.WriteHexString("02 00 00 00 00 00 00 00 00 00 01 00");
                      this.Parent.Client.Send(pPacket);
                    }
                  }
                  else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqKartPassInitPacket"))
                  {
                    using (OutPacket pPacket = new OutPacket("PrKartPassInitPacket"))
                    {
                      pPacket.WriteInt(3);
                      pPacket.WriteInt();
                      this.Parent.Client.Send(pPacket);
                    }
                  }
                  else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("SpRqGetCashInventoryPacket"))
                  {
                    using (OutPacket pPacket = new OutPacket("SpRpGetCashInventoryPacket"))
                    {
                      pPacket.WriteInt();
                      pPacket.WriteInt();
                      pPacket.WriteInt();
                      pPacket.WriteByte();
                      this.Parent.Client.Send(pPacket);
                    }
                  }
                  else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("SpRqRemainCashPacket"))
                  {
                    using (OutPacket pPacket = new OutPacket("SpRpRemainCashPacket"))
                    {
                      pPacket.WriteUInt();
                      pPacket.WriteUInt();
                      this.Parent.Client.Send(pPacket);
                    }
                  }
                  else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("SpRqRemainTcCashPacket"))
                  {
                    using (OutPacket pPacket = new OutPacket("SpRpRemainTcCashPacket"))
                    {
                      pPacket.WriteUInt(99U);
                      pPacket.WriteUInt();
                      this.Parent.Client.Send(pPacket);
                    }
                  }
                  else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("SpReqBuyItemPacket"))
                  {
                    using (OutPacket pPacket = new OutPacket("SpRepBuyItemPacket"))
                    {
                      pPacket.WriteHexString("01 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00");
                      this.Parent.Client.Send(pPacket);
                    }
                  }
                  else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqGetCurrentRid"))
                  {
                    using (OutPacket pPacket = new OutPacket("PrGetCurrentRid"))
                    {
                      pPacket.WriteInt();
                      this.Parent.Client.Send(pPacket);
                    }
                  }
                  else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqGetMyCouponList"))
                  {
                    using (OutPacket pPacket = new OutPacket("PrGetMyCouponList"))
                    {
                      pPacket.WriteInt();
                      this.Parent.Client.Send(pPacket);
                    }
                  }
                  else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqDisassembleFeeInfo"))
                  {
                    using (OutPacket pPacket = new OutPacket("PrDisassembleFeeInfo"))
                    {
                      pPacket.WriteHexString("00 00 00 00 06 00 00 00 00 00 E8 03 01 00 F4 01 00 00 E8 03 01 00 F4 01 00 00 E8 03 01 00 F4 01");
                      this.Parent.Client.Send(pPacket);
                    }
                  }
                  else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqRequestExchangeInitPacket"))
                  {
                    using (OutPacket pPacket = new OutPacket("PrRequestExchangeInitPacket"))
                    {
                      pPacket.WriteHexString("01 03 00 00 00 F4 01 00 00 01 00 00 00 02 00 00 00 03 00 00 00");
                      this.Parent.Client.Send(pPacket);
                    }
                  }
                  else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqRequestPeriodExchangeInitPacket"))
                  {
                    using (OutPacket pPacket = new OutPacket("PrRequestPeriodExchangeInitPacket"))
                    {
                      pPacket.WriteBytes(new byte[22]);
                      this.Parent.Client.Send(pPacket);
                    }
                  }
                  else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("SpRqEnterRewardBoxStage"))
                  {
                    using (OutPacket pPacket = new OutPacket("SpRpEnterRewardBoxStage"))
                    {
                      pPacket.WriteInt();
                      pPacket.WriteInt();
                      pPacket.WriteByte((byte) 1);
                      this.Parent.Client.Send(pPacket);
                    }
                  }
                  else
                  {
                    if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("SpRqExitRewardBoxStage"))
                      return;
                    if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("SpRqGetGiftListIncomingPacket"))
                    {
                      using (OutPacket pPacket = new OutPacket("SpRpGetGiftListIncomingPacket"))
                      {
                        pPacket.WriteInt();
                        pPacket.WriteInt();
                        pPacket.WriteInt();
                        this.Parent.Client.Send(pPacket);
                      }
                    }
                    else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("SpRqGetGiftListReceivedPacket"))
                    {
                      using (OutPacket pPacket = new OutPacket("SpRpGetGiftListReceivedPacket"))
                      {
                        pPacket.WriteInt();
                        pPacket.WriteInt();
                        pPacket.WriteInt();
                        this.Parent.Client.Send(pPacket);
                      }
                    }
                    else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqGetCompetitiveRankInfo"))
                    {
                      using (OutPacket pPacket = new OutPacket("PrGetCompetitiveRankInfo"))
                      {
                        pPacket.WriteHexString("01 00 00 00 00 FF 00 00 00 00 00 00 00 00 00 00 00 00");
                        this.Parent.Client.Send(pPacket);
                      }
                    }
                    else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqGetCompetitiveSlotInfo"))
                    {
                      using (OutPacket pPacket = new OutPacket("PrGetCompetitiveSlotInfo"))
                      {
                        pPacket.WriteInt();
                        this.Parent.Client.Send(pPacket);
                      }
                    }
                    else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqGetCompetitiveCount"))
                    {
                      using (OutPacket pPacket = new OutPacket("PrGetCompetitiveCount"))
                      {
                        pPacket.WriteHexString("B3 02 52 1B 00 00 B4 02 54 1B 00 00 B9 02 82 1B 00 00");
                        this.Parent.Client.Send(pPacket);
                      }
                    }
                    else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqSearchCompetitiveRankPacket"))
                    {
                      using (OutPacket pPacket = new OutPacket("PrSearchCompetitiveRankPacket"))
                      {
                        pPacket.WriteInt();
                        pPacket.WriteInt();
                        this.Parent.Client.Send(pPacket);
                      }
                    }
                    else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqGetCompetitivePreRankPacket"))
                    {
                      using (OutPacket pPacket = new OutPacket("PrGetCompetitivePreRankPacket"))
                      {
                        pPacket.WriteInt();
                        pPacket.WriteInt();
                        this.Parent.Client.Send(pPacket);
                      }
                    }
                    else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("RmOwnerClearCareerListPacket"))
                    {
                      using (OutPacket pPacket = new OutPacket("RmRpClearCareerListPacket"))
                      {
                        pPacket.WriteInt();
                        pPacket.WriteInt();
                        pPacket.WriteInt();
                        this.Parent.Client.Send(pPacket);
                      }
                    }
                    else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqCareerCompleteCheckPacket"))
                    {
                      using (OutPacket pPacket = new OutPacket("PrCareerCompleteCheckPacket"))
                      {
                        pPacket.WriteInt();
                        this.Parent.Client.Send(pPacket);
                      }
                    }
                    else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqCareerRegisterPacket"))
                    {
                      using (OutPacket pPacket = new OutPacket("PrCareerRegisterPacket"))
                      {
                        pPacket.WriteInt();
                        this.Parent.Client.Send(pPacket);
                      }
                    }
                    else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("RmRequestEmblemsPacket"))
                      Emblem.RmOwnerEmblemPacket();
                    else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("RmRqUpdateMainEmblemPacket"))
                    {
                      SetRider.Emblem1 = iPacket.ReadShort();
                      SetRider.Emblem2 = iPacket.ReadShort();
                      using (OutPacket pPacket = new OutPacket("RmRpUpdateMainEmblemPacket"))
                      {
                        pPacket.WriteByte((byte) 1);
                        pPacket.WriteByte();
                        this.Parent.Client.Send(pPacket);
                      }
                      SetGameData.Save_Emblem();
                    }
                    else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqSyncDictionaryInfoPacket"))
                    {
                      using (OutPacket pPacket = new OutPacket("PrSyncDictionaryInfoPacket"))
                      {
                        pPacket.WriteInt(1);
                        pPacket.WriteInt(1);
                        pPacket.WriteInt();
                        pPacket.WriteInt();
                        pPacket.WriteInt();
                        pPacket.WriteInt();
                        pPacket.WriteInt();
                        pPacket.WriteInt();
                        this.Parent.Client.Send(pPacket);
                      }
                    }
                    else
                    {
                      if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqGetDictionaryRewardInfoPacket"))
                        return;
                      if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqNewCareerListPacket"))
                      {
                        using (OutPacket pPacket = new OutPacket("PrNewCareerListPacket"))
                        {
                          for (int index = 0; index < 5; ++index)
                            pPacket.WriteInt();
                          this.Parent.Client.Send(pPacket);
                        }
                      }
                      else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("LoRqDeleteItemPacket"))
                      {
                        using (OutPacket pPacket = new OutPacket("LoRpDeleteItemPacket"))
                          this.Parent.Client.Send(pPacket);
                      }
                      else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("SpRqQueryCoupon"))
                      {
                        using (OutPacket pPacket = new OutPacket("SpRpQueryCoupon"))
                        {
                          pPacket.WriteInt(1);
                          pPacket.WriteInt();
                          this.Parent.Client.Send(pPacket);
                        }
                      }
                      else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqShopCashPage"))
                      {
                        using (OutPacket pPacket = new OutPacket("PrShopCashPage"))
                        {
                          pPacket.WriteString("https://ripay.nexon.com/Payment/Index");
                          this.Parent.Client.Send(pPacket);
                        }
                      }
                      else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("SpReqEnterShopPacket"))
                      {
                        using (OutPacket pPacket = new OutPacket("SpRepEnterShopPacket"))
                        {
                          pPacket.WriteInt();
                          this.Parent.Client.Send(pPacket);
                        }
                      }
                      else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("SpReqLeaveShopPacket"))
                      {
                        using (OutPacket pPacket = new OutPacket("SpRepLeaveShopPacket"))
                        {
                          pPacket.WriteInt();
                          this.Parent.Client.Send(pPacket);
                        }
                      }
                      else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("SpRqLucconBalance"))
                      {
                        using (OutPacket pPacket = new OutPacket("SpRpLucconBalance"))
                        {
                          pPacket.WriteInt();
                          this.Parent.Client.Send(pPacket);
                        }
                      }
                      else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqBingoSync"))
                      {
                        using (OutPacket pPacket = new OutPacket("PrBingoSync"))
                        {
                          pPacket.WriteByte();
                          pPacket.WriteUShort();
                          pPacket.WriteUShort();
                          for (int index = 0; index < 15; ++index)
                            pPacket.WriteByte();
                          this.Parent.Client.Send(pPacket);
                        }
                      }
                      else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqEnterKartPassPacket"))
                      {
                        using (OutPacket pPacket = new OutPacket("PrEnterKartPassPacket"))
                        {
                          pPacket.WriteHexString("00 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00 00 01 00 00 00 00 00 00 00 00 00 00 00");
                          this.Parent.Client.Send(pPacket);
                        }
                      }
                      else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqKartPassPlayTimePacket"))
                      {
                        using (OutPacket pPacket = new OutPacket("PrKartPassPlayTimePacket"))
                        {
                          pPacket.WriteInt();
                          this.Parent.Client.Send(pPacket);
                        }
                      }
                      else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqKartPassRewardPacket"))
                      {
                        using (OutPacket pPacket = new OutPacket("PrKartPassRewardPacket"))
                        {
                          pPacket.WriteHexString("00 00 00 00 00 00 00 00 01 00 00 00 01 00 00 00");
                          this.Parent.Client.Send(pPacket);
                        }
                      }
                      else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqEnterSeasonPassPacket"))
                      {
                        byte num27 = iPacket.ReadByte();
                        using (OutPacket pPacket = new OutPacket("PrEnterSeasonPassPacket"))
                        {
                          pPacket.WriteInt();
                          pPacket.WriteByte(num27);
                          pPacket.WriteInt();
                          this.Parent.Client.Send(pPacket);
                        }
                      }
                      else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqSeasonPassRewardPacket"))
                      {
                        using (OutPacket pPacket = new OutPacket("PrSeasonPassRewardPacket"))
                        {
                          pPacket.WriteHexString("00 00 00 00 00 00 00 00 01 00 00 00 01 00 00 00");
                          this.Parent.Client.Send(pPacket);
                        }
                      }
                      else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqCheckPassword"))
                      {
                        using (OutPacket pPacket = new OutPacket("PrCheckPassword"))
                        {
                          pPacket.WriteInt();
                          this.Parent.Client.Send(pPacket);
                        }
                      }
                      else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("LoRqGetRiderPacket"))
                      {
                        using (OutPacket pPacket = new OutPacket(1075054315U))
                        {
                          pPacket.WriteByte((byte) 1);
                          pPacket.WriteString(SetRider.Nickname);
                          pPacket.WriteInt(1);
                          pPacket.WriteShort();
                          pPacket.WriteShort();
                          pPacket.WriteByte((byte) 4);
                          pPacket.WriteHexString("04 00 03 00 03 00 03 00 03 00 03 00 01 00 01 00 01 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00");
                          pPacket.WriteString("");
                          pPacket.WriteUInt(SetRider.Lucci);
                          pPacket.WriteUInt(100000U);
                          pPacket.WriteUInt(100000U);
                          pPacket.WriteUInt(100000U);
                          pPacket.WriteUInt(100000U);
                          pPacket.WriteUInt(100000U);
                          this.Parent.Client.Send(pPacket);
                        }
                        using (OutPacket pPacket = new OutPacket("LoRpGetRiderItemPacket"))
                        {
                          pPacket.WriteUInt(186U);
                          for (int index = 0; index < 16 /*0x10*/; ++index)
                          {
                            pPacket.WriteShort((short) 1);
                            pPacket.WriteShort((short) (index + 1));
                            pPacket.WriteHexString("FF FF 00 02 FF FF 00 00");
                          }
                          for (int index = 0; index < 11; ++index)
                          {
                            pPacket.WriteShort((short) 2);
                            pPacket.WriteShort((short) (index + 1));
                            pPacket.WriteHexString("FF FF 00 02 FF FF 00 00");
                          }
                          for (int index = 0; index < 72; ++index)
                          {
                            pPacket.WriteShort((short) 3);
                            pPacket.WriteShort((short) (index + 1));
                            pPacket.WriteHexString("FF FF 00 02 FF FF 00 00");
                          }
                          for (int index = 0; index < 43; ++index)
                          {
                            pPacket.WriteShort((short) 4);
                            pPacket.WriteShort((short) (index + 1));
                            pPacket.WriteHexString("FF FF 00 02 FF FF 00 00");
                          }
                          for (int index = 0; index < 5; ++index)
                          {
                            pPacket.WriteShort((short) 8);
                            pPacket.WriteShort((short) (index + 1));
                            pPacket.WriteHexString("FF FF 00 02 FF FF 00 00");
                          }
                          for (int index = 0; index < 25; ++index)
                          {
                            pPacket.WriteShort((short) 9);
                            pPacket.WriteShort((short) (index + 1));
                            pPacket.WriteHexString("FF FF 00 02 FF FF 00 00");
                          }
                          for (int index = 0; index < 6; ++index)
                          {
                            pPacket.WriteShort((short) 11);
                            pPacket.WriteShort((short) (index + 1));
                            pPacket.WriteHexString("FF FF 00 02 FF FF 00 00");
                          }
                          for (int index = 0; index < 1; ++index)
                          {
                            pPacket.WriteShort((short) 12);
                            pPacket.WriteShort((short) (index + 1));
                            pPacket.WriteHexString("FF FF 00 02 FF FF 00 00");
                          }
                          for (int index = 0; index < 1; ++index)
                          {
                            pPacket.WriteShort((short) 13);
                            pPacket.WriteShort((short) (index + 1));
                            pPacket.WriteHexString("FF FF 00 02 FF FF 00 00");
                          }
                          for (int index = 0; index < 6; ++index)
                          {
                            pPacket.WriteShort((short) 14);
                            pPacket.WriteShort((short) (index + 1));
                            pPacket.WriteHexString("FF FF 00 02 FF FF 00 00");
                          }
                          this.Parent.Client.Send(pPacket);
                        }
                      }
                      else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqUnLockedItem"))
                      {
                        int num28 = iPacket.ReadInt();
                        iPacket.ReadInt();
                        for (int index = 0; index < num28; ++index)
                          iPacket.ReadString();
                        byte num29 = iPacket.ReadByte();
                        using (OutPacket pPacket = new OutPacket("PrUnLockedItem"))
                        {
                          pPacket.WriteByte(num29);
                          this.Parent.Client.Send(pPacket);
                        }
                      }
                      else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("ChGuildInfoRequestPacket"))
                      {
                        using (OutPacket pPacket = new OutPacket("ChGuildInfoReplayPacket"))
                        {
                          pPacket.WriteBytes(new byte[50]);
                          this.Parent.Client.Send(pPacket);
                        }
                      }
                      else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqChannelSwitch"))
                      {
                        using (OutPacket pPacket = new OutPacket("PrChannelSwitch"))
                        {
                          pPacket.WriteHexString("01 00 00 00 01 00 01 00 00 00 00 00 00 00");
                          this.Parent.Client.Send(pPacket);
                        }
                      }
                      else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("ChGetRoomListRequestPacket"))
                      {
                        using (OutPacket pPacket = new OutPacket("ChGetRoomListReplyPacket"))
                        {
                          pPacket.WriteInt();
                          pPacket.WriteInt();
                          pPacket.WriteInt();
                          pPacket.WriteInt();
                          this.Parent.Client.Send(pPacket);
                        }
                      }
                      else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("ChCreateRoomRequestPacket"))
                      {
                        using (OutPacket pPacket = new OutPacket("ChCreateRoomReplyPacket"))
                        {
                          pPacket.WriteInt();
                          this.Parent.Client.Send(pPacket);
                        }
                      }
                      else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("SpRqTimeShopPacket"))
                      {
                        using (OutPacket pPacket = new OutPacket("SpRpTimeShopPacket"))
                        {
                          pPacket.WriteHexString("00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 FF FF FF FF FF FF FF FF FF FF FF FF FF 47 00 00 00 00 00 47 00 00 00 00 00 00 00 01 00 00 00");
                          this.Parent.Client.Send(pPacket);
                        }
                      }
                      else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqSecretShopEnterPacket"))
                      {
                        using (OutPacket pPacket = new OutPacket("PrSecretShopEnterPacket"))
                        {
                          pPacket.WriteHexString("00 FF FF FF FF 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00");
                          this.Parent.Client.Send(pPacket);
                        }
                      }
                      else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqEnterUpgradeGearPacket"))
                      {
                        using (OutPacket pPacket = new OutPacket("PrEnterUpgradeGearPacket"))
                        {
                          pPacket.WriteHexString("05 00 00 00 03 00 00 00 05 00 00 00 00 00 00 00 00 00 00 00");
                          this.Parent.Client.Send(pPacket);
                        }
                      }
                      else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("RqEnterFishingStagePacket"))
                      {
                        using (OutPacket pPacket = new OutPacket("RpEnterFishingStagePacket"))
                        {
                          pPacket.WriteByte();
                          this.Parent.Client.Send(pPacket);
                        }
                      }
                      else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqBlockCatchEnterPacket"))
                      {
                        using (OutPacket pPacket = new OutPacket("PrBlockCatchEnterPacket"))
                        {
                          pPacket.WriteInt();
                          pPacket.WriteInt();
                          pPacket.WriteInt();
                          pPacket.WriteInt(3);
                          pPacket.WriteInt(3);
                          pPacket.WriteInt();
                          pPacket.WriteInt(5);
                          pPacket.WriteInt(1);
                          pPacket.WriteInt(7);
                          pPacket.WriteInt(2);
                          pPacket.WriteInt(600);
                          pPacket.WriteInt(300);
                          pPacket.WriteInt(200);
                          pPacket.WriteInt(100);
                          pPacket.WriteInt(-100);
                          this.Parent.Client.Send(pPacket);
                        }
                      }
                      else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqGetXEnergyPacket"))
                      {
                        using (OutPacket pPacket = new OutPacket("PrGetXEnergyPacket"))
                        {
                          pPacket.WriteInt();
                          this.Parent.Client.Send(pPacket);
                        }
                      }
                      else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqPlantStartGenerator"))
                      {
                        using (OutPacket pPacket = new OutPacket("PrPlantStartGenerator"))
                        {
                          pPacket.WriteInt(1);
                          this.Parent.Client.Send(pPacket);
                        }
                      }
                      else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqPlantSyncPacket"))
                      {
                        using (OutPacket pPacket = new OutPacket("PrPlantSyncPacket"))
                        {
                          pPacket.WriteInt();
                          pPacket.WriteInt();
                          pPacket.WriteInt();
                          this.Parent.Client.Send(pPacket);
                        }
                      }
                      else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqPlantShakePacket"))
                      {
                        using (OutPacket pPacket = new OutPacket("PrPlantShakePacket"))
                        {
                          pPacket.WriteInt();
                          this.Parent.Client.Send(pPacket);
                        }
                      }
                      else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqEquipTuningPacket"))
                      {
                        int num30 = iPacket.ReadInt();
                        for (int index = 0; index < num30; ++index)
                        {
                          short num31 = iPacket.ReadShort();
                          short num32 = iPacket.ReadShort();
                          if (num32 == (short) 43)
                          {
                            PlantEngine_EquipTuning.Item = num31;
                            PlantEngine_EquipTuning.RePlant_Engine_Kart();
                          }
                          if (num32 == (short) 44)
                          {
                            PlantHandlebar_EquipTuning.Item = num31;
                            PlantHandlebar_EquipTuning.RePlant_Handlebar_Kart();
                          }
                          if (num32 == (short) 45)
                          {
                            PlantWheel_EquipTuning.Item = num31;
                            PlantWheel_EquipTuning.RePlant_Wheel_Kart();
                          }
                          if (num32 == (short) 46)
                          {
                            PlantKits_EquipTuning.Item = num31;
                            PlantKits_EquipTuning.RePlant_Kits_Kart();
                          }
                        }
                        int num33 = iPacket.ReadInt();
                        for (int index = 0; index < num33; ++index)
                        {
                          short num34 = iPacket.ReadShort();
                          short num35 = iPacket.ReadShort();
                          int num36 = (int) iPacket.ReadShort();
                          short num37 = iPacket.ReadShort();
                          if (num34 == (short) 43)
                          {
                            PlantEngine_EquipTuning.Item = num35;
                            PlantEngine_EquipTuning.Kart = num37;
                            PlantEngine_EquipTuning.UsePlant_Engine_Kart();
                          }
                          if (num34 == (short) 44)
                          {
                            PlantHandlebar_EquipTuning.Item = num35;
                            PlantHandlebar_EquipTuning.Kart = num37;
                            PlantHandlebar_EquipTuning.UsePlant_Handlebar_Kart();
                          }
                          if (num34 == (short) 45)
                          {
                            PlantWheel_EquipTuning.Item = num35;
                            PlantWheel_EquipTuning.Kart = num37;
                            PlantWheel_EquipTuning.UsePlant_Wheel_Kart();
                          }
                          if (num34 == (short) 46)
                          {
                            PlantKits_EquipTuning.Item = num35;
                            PlantKits_EquipTuning.Kart = num37;
                            PlantKits_EquipTuning.UsePlant_Kits_Kart();
                          }
                        }
                        using (OutPacket pPacket = new OutPacket("PrEquipTuningPacket"))
                        {
                          pPacket.WriteInt(1);
                          this.Parent.Client.Send(pPacket);
                        }
                      }
                      else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("checkSecondAuthenPacket"))
                      {
                        using (OutPacket pPacket = new OutPacket("checkSecondAuthenPacket"))
                        {
                          pPacket.WriteInt(2);
                          pPacket.WriteInt();
                          this.Parent.Client.Send(pPacket);
                        }
                      }
                      else if ((int) num1 == (int) Adler32Helper.GenerateAdler32_ASCII("PqServerTime"))
                      {
                        using (OutPacket pPacket = new OutPacket("PrServerTime"))
                        {
                          DateTime time = new DateTime(2012, 7, 12, 0, 0, 0);
                          pPacket.WriteTime(time);
                          this.Parent.Client.Send(pPacket);
                        }
                      }
                      else
                      {
                        if ((int) num1 != (int) Adler32Helper.GenerateAdler32_ASCII("PqLogin"))
                          return;
                        GameDataReset.DataReset();
                      }
                    }
                  }
                }
              }
            }
          }
        }
      }
    }
  }
}
