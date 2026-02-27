// Decompiled with JetBrains decompiler
// Type: KartRider.GameSupport
// Assembly: Launcher, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 73CBB9FE-6439-4287-8A9B-92FF9F844B38
// Assembly location: C:\Users\Administrator\Downloads\2005 싱카 필요한것들\Launcher2005.exe

using KartRider.IO;
using Set_Data;

#nullable disable
namespace KartRider;

public static class GameSupport
{
  public static void PcFirstMessage()
  {
    using (OutPacket pPacket = new OutPacket(nameof (PcFirstMessage)))
    {
      pPacket.WriteUShort((ushort) 1002);
      pPacket.WriteUShort((ushort) 1);
      pPacket.WriteUShort((ushort) 236);
      pPacket.WriteString("");
      pPacket.WriteUInt();
      pPacket.WriteUInt();
      pPacket.WriteByte(SessionGroup.nClientLoc);
      pPacket.WriteHexString("00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 0D 00 00 00 00 00 00 00 00 00 00");
      RouterListener.MySession.Client.Send(pPacket);
    }
    RouterListener.MySession.Client._RIV = 0U;
    RouterListener.MySession.Client._SIV = 0U;
  }

  public static void OnDisconnect() => RouterListener.MySession.Client.Disconnect();

  public static void SpRpLotteryPacket()
  {
    using (OutPacket pPacket = new OutPacket(nameof (SpRpLotteryPacket)))
    {
      pPacket.WriteHexString("05 00 00 00 00 00 00 00 FF FF FF FF 00 00 00 00 00 00 00 00 00 00 00");
      RouterListener.MySession.Client.Send(pPacket);
    }
  }

  public static void ChRpEnterMyRoomPacket()
  {
    if (GameType.EnterMyRoomType == (byte) 0)
    {
      using (OutPacket pPacket = new OutPacket(nameof (ChRpEnterMyRoomPacket)))
      {
        pPacket.WriteString(SetRider.Nickname);
        pPacket.WriteByte();
        pPacket.WriteShort(SetMyRoom.MyRoom);
        pPacket.WriteByte(SetMyRoom.UseRoomPwd);
        pPacket.WriteByte();
        pPacket.WriteByte(SetMyRoom.UseItemPwd);
        pPacket.WriteString(SetMyRoom.RoomPwd);
        pPacket.WriteString("");
        pPacket.WriteString(SetMyRoom.ItemPwd);
        pPacket.WriteShort(SetMyRoom.MyRoomKart1);
        pPacket.WriteShort(SetMyRoom.MyRoomKart2);
        RouterListener.MySession.Client.Send(pPacket);
      }
    }
    else
    {
      using (OutPacket pPacket = new OutPacket(nameof (ChRpEnterMyRoomPacket)))
      {
        pPacket.WriteString("");
        pPacket.WriteByte(GameType.EnterMyRoomType);
        pPacket.WriteShort();
        pPacket.WriteByte();
        pPacket.WriteByte();
        pPacket.WriteByte((byte) 1);
        pPacket.WriteString("");
        pPacket.WriteString("");
        pPacket.WriteString("");
        pPacket.WriteShort();
        pPacket.WriteShort();
        RouterListener.MySession.Client.Send(pPacket);
      }
    }
  }

  public static void RmNotiMyRoomInfoPacket()
  {
    using (OutPacket pPacket = new OutPacket(nameof (RmNotiMyRoomInfoPacket)))
    {
      pPacket.WriteShort(SetMyRoom.MyRoom);
      pPacket.WriteByte(SetMyRoom.UseRoomPwd);
      pPacket.WriteByte();
      pPacket.WriteByte(SetMyRoom.UseItemPwd);
      pPacket.WriteString(SetMyRoom.RoomPwd);
      pPacket.WriteString("");
      pPacket.WriteString(SetMyRoom.ItemPwd);
      pPacket.WriteShort(SetMyRoom.MyRoomKart1);
      pPacket.WriteShort(SetMyRoom.MyRoomKart2);
      RouterListener.MySession.Client.Send(pPacket);
    }
  }

  public static void PrGetRiderInfo()
  {
    using (OutPacket pPacket = new OutPacket(nameof (PrGetRiderInfo)))
    {
      pPacket.WriteByte((byte) 1);
      pPacket.WriteUInt(SetRider.UserNO);
      pPacket.WriteString(SetRider.UserID);
      pPacket.WriteString(SetRider.Nickname);
      pPacket.WriteHexString("3C 9A 17 43");
      for (int index = 1; index <= Program.MAX_EQP_P; ++index)
        pPacket.WriteShort();
      pPacket.WriteByte();
      pPacket.WriteString("");
      pPacket.WriteInt(SetRider.RP);
      pPacket.WriteBytes(new byte[28]);
      pPacket.WriteShort(SetRider.Emblem1);
      pPacket.WriteShort(SetRider.Emblem2);
      pPacket.WriteShort();
      pPacket.WriteInt();
      pPacket.WriteInt();
      pPacket.WriteString(SetRider.RiderIntro);
      pPacket.WriteInt();
      pPacket.WriteInt();
      pPacket.WriteInt();
      pPacket.WriteInt();
      pPacket.WriteInt();
      pPacket.WriteInt();
      RouterListener.MySession.Client.Send(pPacket);
    }
  }

  public static void ChRequestChStaticReplyPacket()
  {
    using (OutPacket pPacket = new OutPacket(nameof (ChRequestChStaticReplyPacket)))
    {
      pPacket.WriteBool(true);
      pPacket.WriteInt(133);
      pPacket.WriteHexString("53 01 90 3A 1D 50 0C 01 00 00 78 DA 75 CE 5B 0A 83 30 10 85 E1 DF 5C 1F BA 1A 75 15 AE 43 F2 20 96 06 4A E9 F6 DB 33 01 2F 08 E6 21 1C BE 99 64 26 03 5D D2 F5 A2 F2 65 61 A6 E0 1E 82 B7 A0 B2 8A 0A 93 CA 9F 26 DE 7A CF A5 E0 05 4F 3D 1D 89 5B 1C 48 5B EC C9 51 B1 28 96 F6 49 B6 81 5C 27 76 3F 1D C7 FD 5C 67 0D BE BD 3B 37 78 E3 C0 B1 43 30 88 3B 0C 44 83 B4 43 4F 32 C8 5C B6 32 FC 03 51 29 3A 91");
      RouterListener.MySession.Client.Send(pPacket);
    }
  }

  public static void PrDynamicCommand()
  {
    using (OutPacket pPacket = new OutPacket(nameof (PrDynamicCommand)))
    {
      pPacket.WriteByte();
      pPacket.WriteInt();
      RouterListener.MySession.Client.Send(pPacket);
    }
  }

  public static void PrLogin()
  {
    using (OutPacket pPacket = new OutPacket(nameof (PrLogin)))
    {
      pPacket.WriteHexString("00 00 00 00 9D A3 1A 00 00 00 00 00 00 00 00 00 02 00 00 00 FF FF FF 7F 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00 00");
      RouterListener.MySession.Client.Send(pPacket);
    }
  }
}
