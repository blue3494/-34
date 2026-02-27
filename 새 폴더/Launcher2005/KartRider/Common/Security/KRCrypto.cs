// Decompiled with JetBrains decompiler
// Type: KartRider.Common.Security.KRCrypto
// Assembly: Launcher, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 73CBB9FE-6439-4287-8A9B-92FF9F844B38
// Assembly location: C:\Users\Administrator\Downloads\2005 싱카 필요한것들\Launcher2005.exe

using System;

#nullable disable
namespace KartRider.Common.Security;

public class KRCrypto
{
  public static byte[] ApplyCrypto(byte[] input, uint key)
  {
    byte[] dst1 = new byte[input.Length];
    Buffer.BlockCopy((Array) input, 0, (Array) dst1, 0, input.Length);
    uint[] numArray = new uint[17];
    byte[] dst2 = new byte[68];
    numArray[0] = key ^ 2222193601U;
    for (int index = 1; index < 16 /*0x10*/; ++index)
      numArray[index] = numArray[index - 1] - 2072773695U;
    for (int index = 0; index <= 16 /*0x10*/; ++index)
      Buffer.BlockCopy((Array) BitConverter.GetBytes(numArray[index]), 0, (Array) dst2, index * 4, 4);
    int num;
    for (num = 0; num + 64 /*0x40*/ <= dst1.Length; num += 64 /*0x40*/)
    {
      for (int index = 0; index < 16 /*0x10*/; ++index)
        Buffer.BlockCopy((Array) BitConverter.GetBytes(numArray[index] ^ BitConverter.ToUInt32(dst1, num + 4 * index)), 0, (Array) dst1, num + 4 * index, 4);
    }
    for (int index = num; index < dst1.Length; ++index)
      dst1[index] = (byte) ((uint) dst1[index] ^ (uint) dst2[index - num]);
    return dst1;
  }
}
