// Decompiled with JetBrains decompiler
// Type: RiderData.Emblem
// Assembly: Launcher, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 73CBB9FE-6439-4287-8A9B-92FF9F844B38
// Assembly location: C:\Users\Administrator\Downloads\2005 싱카 필요한것들\Launcher2005.exe

using KartRider;
using KartRider.IO;

#nullable disable
namespace RiderData;

public static class Emblem
{
  public static void RmOwnerEmblemPacket()
  {
    using (OutPacket pPacket = new OutPacket(nameof (RmOwnerEmblemPacket)))
    {
      pPacket.WriteInt(1);
      pPacket.WriteInt(1);
      int num = 216;
      pPacket.WriteInt(num - 68);
      for (short index = 8193; index <= (short) 8408; ++index)
      {
        if (index != (short) 8201 && index != (short) 8232 && index != (short) 8235 && index != (short) 8261 && index != (short) 8265 && index != (short) 8271 && index != (short) 8272 && index != (short) 8279 && index != (short) 8280 && index != (short) 8283 && index != (short) 8284 && index != (short) 8292 && index != (short) 8294 && index != (short) 8303 && index != (short) 8304 && index != (short) 8308 && index != (short) 8315 && index != (short) 8316 && index != (short) 8317 && index != (short) 8318 && index != (short) 8319 && index != (short) 8320 && index != (short) 8321 && index != (short) 8322 && index != (short) 8323 && index != (short) 8324 && index != (short) 8325 && index != (short) 8326 && index != (short) 8327 && index != (short) 8328 && index != (short) 8329 && index != (short) 8330 && index != (short) 8331 && index != (short) 8332 && index != (short) 8333 && index != (short) 8334 && index != (short) 8335 && index != (short) 8336 && index != (short) 8337 && index != (short) 8339 && index != (short) 8340 && index != (short) 8341 && index != (short) 8342 && index != (short) 8343 && index != (short) 8348 && index != (short) 8349 && index != (short) 8350 && index != (short) 8351 && index != (short) 8352 && index != (short) 8353 && index != (short) 8354 && index != (short) 8355 && index != (short) 8356 && index != (short) 8357 && index != (short) 8358 && index != (short) 8359 && index != (short) 8360 && index != (short) 8369 && index != (short) 8370 && index != (short) 8375 && index != (short) 8383 && index != (short) 8384 && index != (short) 8385 && index != (short) 8392 && index != (short) 8394 && index != (short) 8395 && index != (short) 8404 && index != (short) 8407)
          pPacket.WriteShort(index);
      }
      RouterListener.MySession.Client.Send(pPacket);
    }
  }
}
