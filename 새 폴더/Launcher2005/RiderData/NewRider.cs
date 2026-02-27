// Decompiled with JetBrains decompiler
// Type: RiderData.NewRider
// Assembly: Launcher, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 73CBB9FE-6439-4287-8A9B-92FF9F844B38
// Assembly location: C:\Users\Administrator\Downloads\2005 싱카 필요한것들\Launcher2005.exe

using KartRider;
using KartRider.IO;
using Set_Data;

#nullable disable
namespace RiderData;

public static class NewRider
{
  public static short Value1 = 30000;
  public static short Value2 = 1;
  public static short Kart_Old_Cut = 0;
  public static short MaxKart = 0;

  public static void LoadItemData()
  {
    NewRider.Kart();
    NewRider.Character();
    NewRider.Paint();
    NewRider.NewRiderData();
  }

  public static void NewRiderData()
  {
    using (OutPacket pPacket = new OutPacket("PrGetRider"))
    {
      pPacket.WriteByte((byte) 1);
      pPacket.WriteString(SetRider.Nickname);
      pPacket.WriteShort();
      pPacket.WriteShort();
      pPacket.WriteShort(SetRider.Emblem1);
      pPacket.WriteShort(SetRider.Emblem2);
      pPacket.WriteShort();
      pPacket.WriteShort(SetRiderItem.Set_Character);
      pPacket.WriteShort(SetRiderItem.Set_Paint);
      pPacket.WriteShort(SetRiderItem.Set_Kart);
      pPacket.WriteShort(SetRiderItem.Set_Plate);
      pPacket.WriteShort(SetRiderItem.Set_Goggle);
      pPacket.WriteShort(SetRiderItem.Set_Balloon);
      pPacket.WriteShort();
      pPacket.WriteShort(SetRiderItem.Set_HeadBand);
      pPacket.WriteShort();
      pPacket.WriteShort(SetRiderItem.Set_HandGearL);
      pPacket.WriteShort();
      pPacket.WriteShort(SetRiderItem.Set_Uniform);
      pPacket.WriteShort();
      pPacket.WriteShort(SetRiderItem.Set_Pet);
      pPacket.WriteShort(SetRiderItem.Set_Aura);
      pPacket.WriteShort(SetRiderItem.Set_SkidMark);
      pPacket.WriteShort();
      pPacket.WriteShort(SetRiderItem.Set_RidColor);
      pPacket.WriteShort(SetRiderItem.Set_BonusCard);
      pPacket.WriteShort();
      pPacket.WriteShort();
      pPacket.WriteShort();
      pPacket.WriteShort();
      pPacket.WriteShort();
      pPacket.WriteString("");
      pPacket.WriteUInt();
      pPacket.WriteInt();
      for (int index = 0; index < 25; ++index)
        pPacket.WriteInt();
      RouterListener.MySession.Client.Send(pPacket);
    }
  }

  public static void KartSN()
  {
    NewRider.Kart_Old_Cut = (short) 25;
    NewRider.MaxKart = (short) 25;
  }

  public static void Kart()
  {
    int kartOldCut = (int) NewRider.Kart_Old_Cut;
    using (OutPacket pPacket = new OutPacket("LoRpGetRiderItemPacket"))
    {
      pPacket.WriteInt(1);
      pPacket.WriteInt(1);
      pPacket.WriteInt(kartOldCut);
      for (short index = 1; (int) index <= (int) NewRider.MaxKart; ++index)
      {
        if (index <= (short) 25 || index == (short) 27 || index == (short) 29 || index == (short) 45 || index == (short) 54 || index == (short) 59 || index == (short) 63 /*0x3F*/ || index == (short) 70 || index == (short) 82 || index == (short) 95 || index == (short) 101 || index == (short) 103 || index == (short) 111 || index == (short) 114 || index == (short) 117 || index == (short) 210 || index == (short) 219 || index == (short) 220 || index == (short) 232 || index == (short) 265 || index == (short) 285 || index == (short) 292 || index == (short) 302 || index == (short) 311 || index == (short) 326 || index == (short) 357 || index == (short) 358 || index == (short) 361 || index == (short) 371 || index == (short) 378 || index == (short) 382 || index == (short) 420 || index == (short) 429 || index == (short) 433 || index == (short) 436 || index == (short) 437 || index == (short) 439 || index == (short) 453 || index == (short) 458 || index == (short) 459 || index == (short) 464 || index == (short) 473 || index == (short) 481 || index == (short) 484 || index == (short) 501 || index == (short) 510 || index == (short) 517 || index == (short) 531 || index == (short) 543 || index == (short) 550 || index == (short) 559 || index == (short) 564 || index == (short) 566 || index == (short) 574 || index == (short) 596 || index == (short) 597 || index == (short) 602 || index == (short) 604 || index == (short) 606 || index == (short) 608 || index == (short) 611 || index == (short) 619 || index == (short) 620 || index == (short) 624 || index == (short) 627 || index == (short) 628 || index == (short) 629 || index == (short) 630 || index == (short) 631 || index == (short) 632 || index == (short) 633 || index == (short) 636 || index == (short) 637 || index == (short) 638)
        {
          pPacket.WriteShort((short) 3);
          pPacket.WriteShort(index);
          pPacket.WriteShort(NewRider.Value2);
          pPacket.WriteByte(Program.PreventItem ? (byte) 1 : (byte) 0);
          pPacket.WriteByte();
          pPacket.WriteShort((short) -1);
          pPacket.WriteShort();
        }
      }
      RouterListener.MySession.Client.Send(pPacket);
    }
  }

  public static void Paint()
  {
    using (OutPacket pPacket = new OutPacket("LoRpGetRiderItemPacket"))
    {
      pPacket.WriteInt(1);
      pPacket.WriteInt(1);
      int num = 10;
      pPacket.WriteInt(num);
      for (short index = 1; (int) index <= num; ++index)
      {
        if (index != (short) 13 && index != (short) 31 /*0x1F*/)
        {
          pPacket.WriteShort((short) 2);
          pPacket.WriteShort(index);
          pPacket.WriteShort(NewRider.Value2);
          pPacket.WriteByte(Program.PreventItem ? (byte) 1 : (byte) 0);
          pPacket.WriteByte();
          pPacket.WriteShort((short) -1);
          pPacket.WriteShort();
        }
      }
      RouterListener.MySession.Client.Send(pPacket);
    }
  }

  public static void Character()
  {
    using (OutPacket pPacket = new OutPacket("LoRpGetRiderItemPacket"))
    {
      pPacket.WriteInt(1);
      pPacket.WriteInt(1);
      int num = 5;
      pPacket.WriteInt(num);
      for (short index = 1; (int) index <= num; ++index)
      {
        if (index != (short) 33 && index != (short) 34 && index != (short) 35 && index != (short) 36 && index != (short) 45 && index != (short) 47 && index != (short) 48 /*0x30*/ && index != (short) 52 && index != (short) 56 && index != (short) 57 && index != (short) 58 && index != (short) 59 && index != (short) 63 /*0x3F*/ && index != (short) 67 && index != (short) 70)
        {
          pPacket.WriteShort((short) 1);
          pPacket.WriteShort(index);
          pPacket.WriteShort(NewRider.Value2);
          pPacket.WriteByte(Program.PreventItem ? (byte) 1 : (byte) 0);
          pPacket.WriteByte();
          pPacket.WriteShort((short) -1);
          pPacket.WriteShort();
        }
      }
      RouterListener.MySession.Client.Send(pPacket);
    }
  }

  public static void Pet()
  {
    using (OutPacket pPacket = new OutPacket("LoRpGetRiderItemPacket"))
    {
      pPacket.WriteInt(1);
      pPacket.WriteInt(1);
      int num = 98;
      pPacket.WriteInt(num + 6 - 10);
      for (short index = 30003; index <= (short) 30008; ++index)
      {
        pPacket.WriteShort((short) 21);
        pPacket.WriteShort(index);
        pPacket.WriteShort(NewRider.Value2);
        pPacket.WriteByte(Program.PreventItem ? (byte) 1 : (byte) 0);
        pPacket.WriteByte();
        pPacket.WriteShort((short) -1);
        pPacket.WriteShort();
      }
      for (short index = 1; (int) index <= num; ++index)
      {
        if (index != (short) 8 && index != (short) 10 && index != (short) 11 && index != (short) 14 && index != (short) 18 && index != (short) 50 && index != (short) 77 && index != (short) 85 && index != (short) 91 && index != (short) 92)
        {
          pPacket.WriteShort((short) 21);
          pPacket.WriteShort(index);
          pPacket.WriteShort(NewRider.Value2);
          pPacket.WriteByte(Program.PreventItem ? (byte) 1 : (byte) 0);
          pPacket.WriteByte();
          pPacket.WriteShort((short) -1);
          pPacket.WriteShort();
        }
      }
      RouterListener.MySession.Client.Send(pPacket);
    }
  }

  public static void FlyingPet()
  {
    using (OutPacket pPacket = new OutPacket("LoRpGetRiderItemPacket"))
    {
      pPacket.WriteInt(1);
      pPacket.WriteInt(1);
      int num = 18;
      pPacket.WriteInt(num);
      for (short index = 1; (int) index <= num; ++index)
      {
        pPacket.WriteShort((short) 52);
        pPacket.WriteShort(index);
        pPacket.WriteShort(NewRider.Value2);
        pPacket.WriteByte(Program.PreventItem ? (byte) 1 : (byte) 0);
        pPacket.WriteByte();
        pPacket.WriteShort((short) -1);
        pPacket.WriteShort();
      }
      RouterListener.MySession.Client.Send(pPacket);
    }
  }

  public static void Uniform()
  {
    using (OutPacket pPacket = new OutPacket("LoRpGetRiderItemPacket"))
    {
      pPacket.WriteInt(1);
      pPacket.WriteInt(1);
      int num = 108;
      pPacket.WriteInt(num - 62);
      for (short index = 1; (int) index <= num; ++index)
      {
        if (index != (short) 15 && index != (short) 18 && index != (short) 20 && index != (short) 21 && index != (short) 23 && index != (short) 26 && index != (short) 31 /*0x1F*/ && index != (short) 32 /*0x20*/ && index != (short) 33 && index != (short) 34 && index != (short) 40 && index != (short) 41 && index != (short) 42 && index != (short) 43 && index != (short) 44 && index != (short) 45 && index != (short) 46 && index != (short) 47 && index != (short) 48 /*0x30*/ && index != (short) 49 && index != (short) 51 && index != (short) 52 && index != (short) 53 && index != (short) 54 && index != (short) 55 && index != (short) 56 && index != (short) 57 && index != (short) 58 && index != (short) 59 && index != (short) 61 && index != (short) 62 && index != (short) 63 /*0x3F*/ && index != (short) 64 /*0x40*/ && index != (short) 65 && index != (short) 66 && index != (short) 67 && index != (short) 68 && index != (short) 69 && index != (short) 70 && index != (short) 71 && index != (short) 73 && index != (short) 74 && index != (short) 75 && index != (short) 76 && index != (short) 77 && index != (short) 78 && index != (short) 79 && index != (short) 80 /*0x50*/ && index != (short) 81 && index != (short) 84 && index != (short) 87 && index != (short) 88 && index != (short) 89 && index != (short) 94 && index != (short) 95 && index != (short) 96 /*0x60*/ && index != (short) 97 && index != (short) 99 && index != (short) 100 && index != (short) 101 && index != (short) 102 && index != (short) 108)
        {
          pPacket.WriteShort((short) 18);
          pPacket.WriteShort(index);
          pPacket.WriteShort(NewRider.Value2);
          pPacket.WriteByte(Program.PreventItem ? (byte) 1 : (byte) 0);
          pPacket.WriteByte();
          pPacket.WriteShort((short) -1);
          pPacket.WriteShort();
        }
      }
      RouterListener.MySession.Client.Send(pPacket);
    }
  }

  public static void Aura()
  {
    using (OutPacket pPacket = new OutPacket("LoRpGetRiderItemPacket"))
    {
      pPacket.WriteInt(1);
      pPacket.WriteInt(1);
      int num = 41;
      pPacket.WriteInt(num + 1 - 3);
      pPacket.WriteShort((short) 26);
      pPacket.WriteShort((short) 30000);
      pPacket.WriteShort(NewRider.Value2);
      pPacket.WriteByte(Program.PreventItem ? (byte) 1 : (byte) 0);
      pPacket.WriteByte();
      pPacket.WriteShort((short) -1);
      pPacket.WriteShort();
      for (short index = 1; (int) index <= num; ++index)
      {
        if (index != (short) 28 && index != (short) 33 && index != (short) 35)
        {
          pPacket.WriteShort((short) 26);
          pPacket.WriteShort(index);
          pPacket.WriteShort(NewRider.Value2);
          pPacket.WriteByte(Program.PreventItem ? (byte) 1 : (byte) 0);
          pPacket.WriteByte();
          pPacket.WriteShort((short) -1);
          pPacket.WriteShort();
        }
      }
      RouterListener.MySession.Client.Send(pPacket);
    }
  }

  public static void SkidMark()
  {
    using (OutPacket pPacket = new OutPacket("LoRpGetRiderItemPacket"))
    {
      pPacket.WriteInt(1);
      pPacket.WriteInt(1);
      int num = 22;
      pPacket.WriteInt(num - 3);
      for (short index = 1; (int) index <= num; ++index)
      {
        if (index != (short) 14 && index != (short) 20 && index != (short) 21)
        {
          pPacket.WriteShort((short) 27);
          pPacket.WriteShort(index);
          pPacket.WriteShort(NewRider.Value2);
          pPacket.WriteByte(Program.PreventItem ? (byte) 1 : (byte) 0);
          pPacket.WriteByte();
          pPacket.WriteShort((short) -1);
          pPacket.WriteShort();
        }
      }
      RouterListener.MySession.Client.Send(pPacket);
    }
  }

  public static void Plate()
  {
    using (OutPacket pPacket = new OutPacket("LoRpGetRiderItemPacket"))
    {
      pPacket.WriteInt(1);
      pPacket.WriteInt(1);
      int num = 226;
      pPacket.WriteInt(num - 98);
      for (short index = 1; (int) index <= num; ++index)
      {
        if (index != (short) 57 && index != (short) 66 && index != (short) 67 && index != (short) 68 && index != (short) 75 && index != (short) 78 && index != (short) 80 /*0x50*/ && index != (short) 81 && index != (short) 88 && index != (short) 92 && index != (short) 97 && index != (short) 98 && index != (short) 99 && index != (short) 100 && index != (short) 105 && index != (short) 110 && index != (short) 111 && index != (short) 116 && index != (short) 120 && index != (short) 121 && index != (short) 122 && index != (short) 123 && index != (short) 124 && index != (short) 125 && index != (short) 126 && index != (short) sbyte.MaxValue && index != (short) 128 /*0x80*/ && index != (short) 129 && index != (short) 130 && index != (short) 131 && index != (short) 133 && index != (short) 134 && index != (short) 139 && index != (short) 140 && index != (short) 141 && index != (short) 143 && index != (short) 146 && index != (short) 147 && index != (short) 148 && index != (short) 149 && index != (short) 150 && index != (short) 152 && index != (short) 153 && index != (short) 154 && index != (short) 155 && index != (short) 156 && index != (short) 157 && index != (short) 158 && index != (short) 159 && index != (short) 160 /*0xA0*/ && index != (short) 161 && index != (short) 162 && index != (short) 163 && index != (short) 164 && index != (short) 165 && index != (short) 166 && index != (short) 167 && index != (short) 168 && index != (short) 169 && index != (short) 170 && index != (short) 171 && index != (short) 172 && index != (short) 173 && index != (short) 174 && index != (short) 175 && index != (short) 176 /*0xB0*/ && index != (short) 177 && index != (short) 178 && index != (short) 179 && index != (short) 180 && index != (short) 181 && index != (short) 182 && index != (short) 183 && index != (short) 184 && index != (short) 186 && index != (short) 187 && index != (short) 188 && index != (short) 189 && index != (short) 190 && index != (short) 191 && index != (short) 192 /*0xC0*/ && index != (short) 193 && index != (short) 194 && index != (short) 195 && index != (short) 196 && index != (short) 197 && index != (short) 198 && index != (short) 204 && index != (short) 206 && index != (short) 210 && index != (short) 211 && index != (short) 212 && index != (short) 214 && index != (short) 215 && index != (short) 216 && index != (short) 217 && index != (short) 218 && index != (short) 221)
        {
          pPacket.WriteShort((short) 4);
          pPacket.WriteShort(index);
          pPacket.WriteShort(NewRider.Value2);
          pPacket.WriteByte(Program.PreventItem ? (byte) 1 : (byte) 0);
          pPacket.WriteByte();
          pPacket.WriteShort((short) -1);
          pPacket.WriteShort();
        }
      }
      RouterListener.MySession.Client.Send(pPacket);
    }
  }

  public static void Balloon()
  {
    using (OutPacket pPacket = new OutPacket("LoRpGetRiderItemPacket"))
    {
      pPacket.WriteInt(1);
      pPacket.WriteInt(1);
      pPacket.WriteInt(146);
      for (short index = 30009; index <= (short) 30013; ++index)
      {
        pPacket.WriteShort((short) 9);
        pPacket.WriteShort(index);
        pPacket.WriteShort(NewRider.Value1);
        pPacket.WriteByte(Program.PreventItem ? (byte) 1 : (byte) 0);
        pPacket.WriteByte();
        pPacket.WriteShort((short) -1);
        pPacket.WriteShort();
      }
      for (short index = 1; index <= (short) 904; ++index)
      {
        if (index == (short) 71 || index == (short) 74 || index == (short) 118 || index == (short) 125 || index == (short) 139 || index == (short) 142 || index == (short) 149 || index == (short) 162 || index == (short) 182 || index == (short) 187 || index == (short) 195 || index == (short) 196 || index == (short) 199 || index == (short) 204 || index == (short) 210 || index == (short) 211 || index == (short) 214 || index == (short) 223 || index == (short) 224 /*0xE0*/ || index == (short) 266 || index == (short) 272 || index == (short) 279 || index == (short) 296 || index == (short) 298 || index == (short) 299 || index == (short) 304 || index == (short) 305 || index == (short) 308 || index == (short) 310 || index == (short) 311 || index == (short) 385 || index == (short) 432 || index == (short) 433 || index == (short) 468 || index == (short) 482 || index == (short) 523 || index == (short) 535 || index == (short) 536 || index == (short) 537 || index == (short) 538 || index == (short) 539 || index == (short) 540 || index == (short) 541 || index == (short) 542 || index == (short) 543 || index == (short) 544 || index == (short) 545 || index == (short) 623 || index == (short) 632 || index == (short) 658 || index == (short) 670 || index == (short) 781 || index == (short) 798 || index == (short) 799 || index == (short) 817 || index == (short) 846 || index == (short) 868 || index == (short) 880 || index == (short) 904 || index == (short) 1 || index == (short) 2 || index == (short) 3 || index == (short) 4 || index == (short) 11 || index == (short) 12 || index == (short) 13 || index == (short) 54 || index == (short) 56 || index == (short) 68 || index == (short) 78 || index == (short) 84 || index == (short) 103 || index == (short) 130 || index == (short) 140 || index == (short) 152 || index == (short) 213 || index == (short) 225 || index == (short) 265 || index == (short) 292 || index == (short) 318 || index == (short) 323 || index == (short) 350 || index == (short) 351 || index == (short) 378 || index == (short) 444 || index == (short) 445 || index == (short) 446 || index == (short) 447 || index == (short) 448 || index == (short) 449 || index == (short) 450 || index == (short) 512 /*0x0200*/ || index == (short) 599 || index == (short) 600 || index == (short) 602 || index == (short) 603 || index == (short) 627 || index == (short) 647 || index == (short) 655 || index == (short) 667 || index == (short) 671 || index == (short) 683 || index == (short) 684 || index == (short) 685 || index == (short) 687 || index == (short) 689 || index == (short) 690 || index == (short) 691 || index == (short) 692 || index == (short) 695 || index == (short) 697 || index == (short) 705 || index == (short) 730 || index == (short) 745 || index == (short) 746 || index == (short) 747 || index == (short) 756 || index == (short) 768 /*0x0300*/ || index == (short) 790 || index == (short) 791 || index == (short) 794 || index == (short) 795 || index == (short) 796 || index == (short) 800 || index == (short) 808 || index == (short) 822 || index == (short) 823 || index == (short) 824 || index == (short) 828 || index == (short) 850 || index == (short) 862 || index == (short) 863 || index == (short) 864 || index == (short) 865 || index == (short) 866 || index == (short) 867 || index == (short) 877 || index == (short) 878 || index == (short) 879 || index == (short) 882 || index == (short) 883)
        {
          pPacket.WriteShort((short) 9);
          pPacket.WriteShort(index);
          pPacket.WriteShort(NewRider.Value1);
          pPacket.WriteByte(Program.PreventItem ? (byte) 1 : (byte) 0);
          pPacket.WriteByte();
          pPacket.WriteShort((short) -1);
          pPacket.WriteShort();
        }
      }
      RouterListener.MySession.Client.Send(pPacket);
    }
  }

  public static void Goggle()
  {
    using (OutPacket pPacket = new OutPacket("LoRpGetRiderItemPacket"))
    {
      pPacket.WriteInt(1);
      pPacket.WriteInt(1);
      int num = 138;
      pPacket.WriteInt(num + 5 - 21);
      for (short index = 30000; index <= (short) 30004; ++index)
      {
        pPacket.WriteShort((short) 8);
        pPacket.WriteShort(index);
        pPacket.WriteShort(NewRider.Value2);
        pPacket.WriteByte(Program.PreventItem ? (byte) 1 : (byte) 0);
        pPacket.WriteByte();
        pPacket.WriteShort((short) -1);
        pPacket.WriteShort();
      }
      for (short index = 1; (int) index <= num; ++index)
      {
        if (index != (short) 7 && index != (short) 8 && index != (short) 13 && index != (short) 28 && index != (short) 33 && index != (short) 36 && index != (short) 41 && index != (short) 43 && index != (short) 49 && index != (short) 51 && index != (short) 60 && index != (short) 64 /*0x40*/ && index != (short) 65 && index != (short) 67 && index != (short) 83 && index != (short) 92 && index != (short) 105 && index != (short) 121 && index != (short) 126 && index != (short) sbyte.MaxValue && index != (short) 128 /*0x80*/)
        {
          pPacket.WriteShort((short) 8);
          pPacket.WriteShort(index);
          pPacket.WriteShort(NewRider.Value2);
          pPacket.WriteByte(Program.PreventItem ? (byte) 1 : (byte) 0);
          pPacket.WriteByte();
          pPacket.WriteShort((short) -1);
          pPacket.WriteShort();
        }
      }
      RouterListener.MySession.Client.Send(pPacket);
    }
  }

  public static void HeadBand()
  {
    using (OutPacket pPacket = new OutPacket("LoRpGetRiderItemPacket"))
    {
      pPacket.WriteInt(1);
      pPacket.WriteInt(1);
      int num = 411;
      pPacket.WriteInt(num + 5 - 37);
      for (short index = 30003; index <= (short) 30007; ++index)
      {
        pPacket.WriteShort((short) 11);
        pPacket.WriteShort(index);
        pPacket.WriteShort(NewRider.Value1);
        pPacket.WriteByte(Program.PreventItem ? (byte) 1 : (byte) 0);
        pPacket.WriteByte();
        pPacket.WriteShort((short) -1);
        pPacket.WriteShort();
      }
      for (short index = 1; (int) index <= num; ++index)
      {
        if (index != (short) 16 /*0x10*/ && index != (short) 21 && index != (short) 23 && index != (short) 29 && index != (short) 37 && index != (short) 39 && index != (short) 40 && index != (short) 41 && index != (short) 43 && index != (short) 44 && index != (short) 46 && index != (short) 59 && index != (short) 60 && index != (short) 62 && index != (short) 63 /*0x3F*/ && index != (short) 67 && index != (short) 70 && index != (short) 79 && index != (short) 89 && index != (short) 118 && index != (short) 156 && index != (short) 167 && index != (short) 168 && index != (short) 201 && index != (short) 206 && index != (short) 207 && index != (short) 213 && index != (short) 215 && index != (short) 216 && index != (short) 218 && index != (short) 261 && index != (short) 291 && index != (short) 327 && index != (short) 353 && index != (short) 385 && index != (short) 386 && index != (short) 387)
        {
          pPacket.WriteShort((short) 11);
          pPacket.WriteShort(index);
          pPacket.WriteShort(NewRider.Value1);
          pPacket.WriteByte(Program.PreventItem ? (byte) 1 : (byte) 0);
          pPacket.WriteByte();
          pPacket.WriteShort((short) -1);
          pPacket.WriteShort();
        }
      }
      RouterListener.MySession.Client.Send(pPacket);
    }
  }

  public static void HandGearL()
  {
    using (OutPacket pPacket = new OutPacket("LoRpGetRiderItemPacket"))
    {
      pPacket.WriteInt(1);
      pPacket.WriteInt(1);
      int num = 275;
      pPacket.WriteInt(num + 5 - 61);
      for (short index = 30002; index <= (short) 30006; ++index)
      {
        pPacket.WriteShort((short) 16 /*0x10*/);
        pPacket.WriteShort(index);
        pPacket.WriteShort(NewRider.Value2);
        pPacket.WriteByte(Program.PreventItem ? (byte) 1 : (byte) 0);
        pPacket.WriteByte();
        pPacket.WriteShort((short) -1);
        pPacket.WriteShort();
      }
      for (short index = 1; (int) index <= num; ++index)
      {
        if (index != (short) 21 && index != (short) 23 && index != (short) 44 && index != (short) 45 && index != (short) 48 /*0x30*/ && index != (short) 51 && index != (short) 58 && index != (short) 61 && index != (short) 63 /*0x3F*/ && index != (short) 67 && index != (short) 69 && index != (short) 71 && index != (short) 86 && index != (short) 90 && index != (short) 96 /*0x60*/ && index != (short) 100 && index != (short) 101 && index != (short) 118 && index != (short) 119 && index != (short) 120 && index != (short) 126 && index != (short) 134 && index != (short) 137 && index != (short) 138 && index != (short) 140 && index != (short) 145 && index != (short) 152 && index != (short) 153 && index != (short) 154 && index != (short) 159 && index != (short) 160 /*0xA0*/ && index != (short) 161 && index != (short) 162 && index != (short) 169 && index != (short) 172 && index != (short) 173 && index != (short) 176 /*0xB0*/ && index != (short) 182 && index != (short) 183 && index != (short) 186 && index != (short) 189 && index != (short) 190 && index != (short) 195 && index != (short) 196 && index != (short) 197 && index != (short) 199 && index != (short) 201 && index != (short) 202 && index != (short) 203 && index != (short) 204 && index != (short) 215 && index != (short) 216 && index != (short) 218 && index != (short) 219 && index != (short) 230 && index != (short) 237 && index != (short) 239 && index != (short) 243 && index != (short) 250 && index != (short) byte.MaxValue && index != (short) 273)
        {
          pPacket.WriteShort((short) 16 /*0x10*/);
          pPacket.WriteShort(index);
          pPacket.WriteShort(NewRider.Value2);
          pPacket.WriteByte(Program.PreventItem ? (byte) 1 : (byte) 0);
          pPacket.WriteByte();
          pPacket.WriteShort((short) -1);
          pPacket.WriteShort();
        }
      }
      RouterListener.MySession.Client.Send(pPacket);
    }
  }

  public static void MyRoom()
  {
    using (OutPacket pPacket = new OutPacket("LoRpGetRiderItemPacket"))
    {
      pPacket.WriteInt(1);
      pPacket.WriteInt(1);
      int num = 21;
      pPacket.WriteInt(num - 11);
      for (short index = 1; (int) index <= num; ++index)
      {
        if (index != (short) 1 && index != (short) 4 && index != (short) 5 && index != (short) 10 && index != (short) 11 && index != (short) 12 && index != (short) 13 && index != (short) 14 && index != (short) 15 && index != (short) 16 /*0x10*/ && index != (short) 18)
        {
          pPacket.WriteShort((short) 28);
          pPacket.WriteShort(index);
          pPacket.WriteShort(NewRider.Value2);
          pPacket.WriteByte(Program.PreventItem ? (byte) 1 : (byte) 0);
          pPacket.WriteByte();
          pPacket.WriteShort((short) -1);
          pPacket.WriteShort();
        }
      }
      RouterListener.MySession.Client.Send(pPacket);
    }
  }

  public static void RidColor()
  {
    using (OutPacket pPacket = new OutPacket("LoRpGetRiderItemPacket"))
    {
      pPacket.WriteInt(1);
      pPacket.WriteInt(1);
      int num = 5;
      pPacket.WriteInt(num);
      for (short index = 1; (int) index <= num; ++index)
      {
        pPacket.WriteShort((short) 31 /*0x1F*/);
        pPacket.WriteShort(index);
        pPacket.WriteShort(NewRider.Value2);
        pPacket.WriteByte(Program.PreventItem ? (byte) 1 : (byte) 0);
        pPacket.WriteByte();
        pPacket.WriteShort((short) -1);
        pPacket.WriteShort();
      }
      RouterListener.MySession.Client.Send(pPacket);
    }
  }

  public static void BonusCard()
  {
    using (OutPacket pPacket = new OutPacket("LoRpGetRiderItemPacket"))
    {
      pPacket.WriteInt(1);
      pPacket.WriteInt(1);
      int num = 6;
      pPacket.WriteInt(num);
      for (short index = 1; (int) index <= num; ++index)
      {
        pPacket.WriteShort((short) 32 /*0x20*/);
        pPacket.WriteShort(index);
        pPacket.WriteShort(NewRider.Value2);
        pPacket.WriteByte(Program.PreventItem ? (byte) 1 : (byte) 0);
        pPacket.WriteByte();
        pPacket.WriteShort((short) -1);
        pPacket.WriteShort();
      }
      RouterListener.MySession.Client.Send(pPacket);
    }
  }

  public static void SlotItem()
  {
    using (OutPacket pPacket = new OutPacket("LoRpGetRiderItemPacket"))
    {
      pPacket.WriteInt(1);
      pPacket.WriteInt(1);
      pPacket.WriteInt(2);
      for (short index = 1; index <= (short) 2; ++index)
      {
        pPacket.WriteShort((short) 7);
        pPacket.WriteShort(index);
        pPacket.WriteShort(NewRider.Value1);
        pPacket.WriteByte(Program.PreventItem ? (byte) 1 : (byte) 0);
        pPacket.WriteByte();
        pPacket.WriteShort((short) -1);
        pPacket.WriteShort();
      }
      RouterListener.MySession.Client.Send(pPacket);
    }
  }

  public static void RenameRid()
  {
    using (OutPacket pPacket = new OutPacket("LoRpGetRiderItemPacket"))
    {
      pPacket.WriteInt(1);
      pPacket.WriteInt(1);
      pPacket.WriteInt(1);
      pPacket.WriteShort((short) 23);
      pPacket.WriteShort((short) 1);
      pPacket.WriteShort(NewRider.Value1);
      pPacket.WriteByte(Program.PreventItem ? (byte) 1 : (byte) 0);
      pPacket.WriteByte();
      pPacket.WriteShort((short) -1);
      pPacket.WriteShort();
      RouterListener.MySession.Client.Send(pPacket);
    }
  }

  public static void ReplayTicket()
  {
    using (OutPacket pPacket = new OutPacket("LoRpGetRiderItemPacket"))
    {
      pPacket.WriteInt(1);
      pPacket.WriteInt(1);
      pPacket.WriteInt(1);
      pPacket.WriteShort((short) 13);
      pPacket.WriteShort((short) 1);
      pPacket.WriteShort(NewRider.Value2);
      pPacket.WriteByte(Program.PreventItem ? (byte) 1 : (byte) 0);
      pPacket.WriteByte();
      pPacket.WriteShort((short) -1);
      pPacket.WriteShort();
      RouterListener.MySession.Client.Send(pPacket);
    }
  }

  public static void LucciBag()
  {
    using (OutPacket pPacket = new OutPacket("LoRpGetRiderItemPacket"))
    {
      pPacket.WriteInt(1);
      pPacket.WriteInt(1);
      pPacket.WriteInt(1);
      pPacket.WriteShort((short) 23);
      pPacket.WriteShort((short) 3);
      pPacket.WriteShort(NewRider.Value2);
      pPacket.WriteByte(Program.PreventItem ? (byte) 1 : (byte) 0);
      pPacket.WriteByte();
      pPacket.WriteShort((short) -1);
      pPacket.WriteShort();
      RouterListener.MySession.Client.Send(pPacket);
    }
  }

  public static void Plant()
  {
    short num1 = 15;
    short num2 = 15;
    short num3 = 15;
    short num4 = 30;
    using (OutPacket pPacket = new OutPacket("LoRpGetRiderItemPacket"))
    {
      pPacket.WriteInt(1);
      pPacket.WriteInt(1);
      pPacket.WriteInt((int) num1 + (int) num2 + (int) num3 + (int) num4);
      for (short index = 1; (int) index <= (int) num1; ++index)
      {
        pPacket.WriteShort((short) 43);
        pPacket.WriteShort(index);
        pPacket.WriteShort(NewRider.Value2);
        pPacket.WriteByte();
        pPacket.WriteByte();
        pPacket.WriteShort((short) -1);
        pPacket.WriteShort();
      }
      for (short index = 1; (int) index <= (int) num2; ++index)
      {
        pPacket.WriteShort((short) 44);
        pPacket.WriteShort(index);
        pPacket.WriteShort(NewRider.Value2);
        pPacket.WriteByte();
        pPacket.WriteByte();
        pPacket.WriteShort((short) -1);
        pPacket.WriteShort();
      }
      for (short index = 1; (int) index <= (int) num3; ++index)
      {
        pPacket.WriteShort((short) 45);
        pPacket.WriteShort(index);
        pPacket.WriteShort(NewRider.Value2);
        pPacket.WriteByte();
        pPacket.WriteByte();
        pPacket.WriteShort((short) -1);
        pPacket.WriteShort();
      }
      for (short index = 1; (int) index <= (int) num4; ++index)
      {
        pPacket.WriteShort((short) 46);
        pPacket.WriteShort(index);
        pPacket.WriteShort(NewRider.Value2);
        pPacket.WriteByte();
        pPacket.WriteByte();
        pPacket.WriteShort((short) -1);
        pPacket.WriteShort();
      }
      RouterListener.MySession.Client.Send(pPacket);
    }
  }
}
