// Decompiled with JetBrains decompiler
// Type: ExcData.KartExcData
// Assembly: Launcher, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 73CBB9FE-6439-4287-8A9B-92FF9F844B38
// Assembly location: C:\Users\Administrator\Downloads\2005 싱카 필요한것들\Launcher2005.exe

using KartRider;
using KartRider.IO;
using RiderData;

#nullable disable
namespace ExcData;

public static class KartExcData
{
  public static void Kart_ExcData()
  {
    int kartOldCut = (int) NewRider.Kart_Old_Cut;
    if (Program.UseKartTune)
    {
      using (OutPacket pPacket = new OutPacket("LoRpGetRiderExcDataPacket"))
      {
        pPacket.WriteInt(kartOldCut);
        for (short index = 1; (int) index <= (int) NewRider.MaxKart; ++index)
        {
          if (index <= (short) 25 || index == (short) 27 || index == (short) 29 || index == (short) 45 || index == (short) 54 || index == (short) 59 || index == (short) 63 /*0x3F*/ || index == (short) 70 || index == (short) 82 || index == (short) 95 || index == (short) 101 || index == (short) 103 || index == (short) 111 || index == (short) 114 || index == (short) 117 || index == (short) 210 || index == (short) 219 || index == (short) 220 || index == (short) 232 || index == (short) 265 || index == (short) 285 || index == (short) 292 || index == (short) 302 || index == (short) 311 || index == (short) 326 || index == (short) 357 || index == (short) 358 || index == (short) 361 || index == (short) 371 || index == (short) 378 || index == (short) 382 || index == (short) 420 || index == (short) 429 || index == (short) 433 || index == (short) 436 || index == (short) 437 || index == (short) 439 || index == (short) 453 || index == (short) 458 || index == (short) 459 || index == (short) 464 || index == (short) 473 || index == (short) 481 || index == (short) 484 || index == (short) 501 || index == (short) 510 || index == (short) 517 || index == (short) 531 || index == (short) 543 || index == (short) 550 || index == (short) 559 || index == (short) 564 || index == (short) 566 || index == (short) 574 || index == (short) 596 || index == (short) 597 || index == (short) 602 || index == (short) 604 || index == (short) 606 || index == (short) 608 || index == (short) 611 || index == (short) 619 || index == (short) 620 || index == (short) 624 || index == (short) 627 || index == (short) 628 || index == (short) 629 || index == (short) 630 || index == (short) 631 || index == (short) 632 || index == (short) 633 || index == (short) 636 || index == (short) 637 || index == (short) 638)
          {
            pPacket.WriteShort((short) 3);
            pPacket.WriteShort(index);
            pPacket.WriteShort();
            pPacket.WriteShort();
            if (index == (short) 628 || index == (short) 631 || index == (short) 637)
            {
              switch (index)
              {
                case 628:
                  pPacket.WriteShort((short) 702);
                  pPacket.WriteShort((short) 602);
                  pPacket.WriteShort();
                  break;
                case 631:
                  pPacket.WriteShort((short) 703);
                  pPacket.WriteShort((short) 603);
                  pPacket.WriteShort((short) 102);
                  break;
                case 637:
                  pPacket.WriteShort((short) 703);
                  pPacket.WriteShort((short) 603);
                  pPacket.WriteShort();
                  break;
              }
            }
            else
            {
              int num;
              switch (index)
              {
                case 629:
                case 632:
                  num = 1;
                  break;
                case 633:
                  pPacket.WriteShort((short) 603);
                  pPacket.WriteShort((short) 903);
                  pPacket.WriteShort((short) 702);
                  goto label_27;
                default:
                  num = index == (short) 638 ? 1 : 0;
                  break;
              }
              if (num != 0)
              {
                switch (index)
                {
                  case 629:
                    pPacket.WriteShort((short) 502);
                    pPacket.WriteShort((short) 802);
                    pPacket.WriteShort();
                    break;
                  case 632:
                    pPacket.WriteShort((short) 503);
                    pPacket.WriteShort((short) 803);
                    pPacket.WriteShort((short) 702);
                    break;
                  case 638:
                    pPacket.WriteShort((short) 503);
                    pPacket.WriteShort((short) 803);
                    pPacket.WriteShort();
                    break;
                }
              }
              else if (index == (short) 597)
              {
                pPacket.WriteShort((short) 103);
                pPacket.WriteShort((short) 203);
                pPacket.WriteShort((short) 303);
              }
              else
              {
                if (index > (short) 70)
                {
                  switch (index)
                  {
                    case 82:
                    case 95:
                    case 101:
                    case 103:
                    case 111:
                    case 114:
                    case 117:
                    case 210:
                    case 219:
                    case 220:
                    case 265:
                    case 285:
                    case 292:
                    case 358:
                    case 420:
                    case 501:
                      pPacket.WriteShort((short) 503);
                      pPacket.WriteShort((short) 703);
                      pPacket.WriteShort((short) 903);
                      goto label_27;
                    case 232:
                    case 464:
                      break;
                    default:
                      pPacket.WriteShort((short) 603);
                      pPacket.WriteShort((short) 703);
                      pPacket.WriteShort((short) 903);
                      goto label_27;
                  }
                }
                pPacket.WriteShort((short) 503);
                pPacket.WriteShort((short) 803);
                pPacket.WriteShort((short) 203);
              }
            }
label_27:
            pPacket.WriteShort();
            pPacket.WriteShort();
          }
        }
        pPacket.WriteInt();
        RouterListener.MySession.Client.Send(pPacket);
      }
    }
    else
    {
      using (OutPacket pPacket = new OutPacket("LoRpGetRiderExcDataPacket"))
      {
        pPacket.WriteInt();
        for (short index = 1; (int) index <= (int) NewRider.MaxKart; ++index)
        {
          if (index == (short) 628 || index == (short) 629 || index == (short) 631 || index == (short) 632 || index == (short) 633 || index == (short) 637 || index == (short) 638)
          {
            pPacket.WriteShort((short) 3);
            pPacket.WriteShort(index);
            pPacket.WriteShort();
            pPacket.WriteShort();
            if (index == (short) 628 || index == (short) 631 || index == (short) 637)
            {
              switch (index)
              {
                case 628:
                  pPacket.WriteShort((short) 702);
                  pPacket.WriteShort((short) 602);
                  pPacket.WriteShort();
                  break;
                case 631:
                  pPacket.WriteShort((short) 703);
                  pPacket.WriteShort((short) 603);
                  pPacket.WriteShort((short) 102);
                  break;
                case 637:
                  pPacket.WriteShort((short) 703);
                  pPacket.WriteShort((short) 603);
                  pPacket.WriteShort();
                  break;
              }
            }
            else
            {
              int num;
              switch (index)
              {
                case 629:
                case 632:
                  num = 1;
                  break;
                case 633:
                  pPacket.WriteShort((short) 603);
                  pPacket.WriteShort((short) 903);
                  pPacket.WriteShort((short) 702);
                  goto label_53;
                default:
                  num = index == (short) 638 ? 1 : 0;
                  break;
              }
              if (num != 0)
              {
                switch (index)
                {
                  case 629:
                    pPacket.WriteShort((short) 502);
                    pPacket.WriteShort((short) 802);
                    pPacket.WriteShort();
                    break;
                  case 632:
                    pPacket.WriteShort((short) 503);
                    pPacket.WriteShort((short) 803);
                    pPacket.WriteShort((short) 702);
                    break;
                  case 638:
                    pPacket.WriteShort((short) 503);
                    pPacket.WriteShort((short) 803);
                    pPacket.WriteShort();
                    break;
                }
              }
            }
label_53:
            pPacket.WriteShort();
            pPacket.WriteShort();
          }
        }
        pPacket.WriteInt();
        RouterListener.MySession.Client.Send(pPacket);
      }
    }
  }
}
