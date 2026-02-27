// Decompiled with JetBrains decompiler
// Type: RiderData.RiderSchool
// Assembly: Launcher, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 73CBB9FE-6439-4287-8A9B-92FF9F844B38
// Assembly location: C:\Users\Administrator\Downloads\2005 싱카 필요한것들\Launcher2005.exe

using KartRider;
using KartRider.IO;

#nullable disable
namespace RiderData;

public static class RiderSchool
{
  public static void PrStartRiderSchool()
  {
    using (OutPacket pPacket = new OutPacket(nameof (PrStartRiderSchool)))
    {
      pPacket.WriteByte((byte) 1);
      pPacket.WriteEncByte((byte) 2);
      pPacket.WriteEncByte((byte) 2);
      pPacket.WriteEncByte((byte) 1);
      pPacket.WriteEncByte((byte) 1);
      pPacket.WriteEncByte((byte) 0);
      pPacket.WriteEncFloat(100f);
      pPacket.WriteEncFloat(3f);
      pPacket.WriteEncFloat(0.6990001f);
      pPacket.WriteEncFloat(2250f);
      pPacket.WriteEncFloat(1815f);
      pPacket.WriteEncFloat(2070f);
      pPacket.WriteEncFloat(1415f);
      pPacket.WriteEncFloat(10f);
      pPacket.WriteEncFloat(24.05f);
      pPacket.WriteEncFloat(5f);
      pPacket.WriteEncFloat(5f);
      pPacket.WriteEncFloat(0.2f);
      pPacket.WriteEncFloat(0.2f);
      pPacket.WriteEncFloat(0.2f);
      pPacket.WriteEncFloat(2750f);
      pPacket.WriteEncFloat(0.225f);
      pPacket.WriteEncFloat(0.07f);
      pPacket.WriteEncFloat(0.01f);
      pPacket.WriteEncFloat(4300f);
      pPacket.WriteEncFloat(3000f);
      pPacket.WriteEncFloat(4500f);
      pPacket.WriteEncFloat(4000f);
      pPacket.WriteEncFloat(1.4955f);
      pPacket.WriteEncFloat(1.494f);
      pPacket.WriteEncFloat(1000f);
      pPacket.WriteEncFloat(1000f);
      pPacket.WriteEncFloat(2250f);
      pPacket.WriteEncFloat(2250f);
      pPacket.WriteEncFloat(0.0f);
      pPacket.WriteEncByte((byte) 0);
      pPacket.WriteEncFloat(1.5f);
      RouterListener.MySession.Client.Send(pPacket);
    }
  }
}
