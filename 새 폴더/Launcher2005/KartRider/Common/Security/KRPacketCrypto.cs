// Decompiled with JetBrains decompiler
// Type: KartRider.Common.Security.KRPacketCrypto
// Assembly: Launcher, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 73CBB9FE-6439-4287-8A9B-92FF9F844B38
// Assembly location: C:\Users\Administrator\Downloads\2005 싱카 필요한것들\Launcher2005.exe

using System;

#nullable disable
namespace KartRider.Common.Security;

public static class KRPacketCrypto
{
  public static uint HashDecrypt(byte[] pData, uint nLength, uint nKey)
  {
    uint num1 = nKey ^ 347277256U;
    uint num2 = nKey ^ 2361332396U;
    uint num3 = nKey ^ 604215233U;
    uint num4 = nKey ^ 4089260480U;
    int num5 = 0;
    uint num6 = 0;
    int num7;
    for (num7 = 0; (ulong) num7 < (ulong) (nLength >> 4); ++num7)
    {
      Buffer.BlockCopy((Array) BitConverter.GetBytes(BitConverter.ToUInt32(pData, num5) ^ num1), 0, (Array) pData, num5, 4);
      Buffer.BlockCopy((Array) BitConverter.GetBytes(BitConverter.ToUInt32(pData, num5 + 4) ^ num2), 0, (Array) pData, num5 + 4, 4);
      Buffer.BlockCopy((Array) BitConverter.GetBytes(BitConverter.ToUInt32(pData, num5 + 8) ^ num3), 0, (Array) pData, num5 + 8, 4);
      Buffer.BlockCopy((Array) BitConverter.GetBytes(BitConverter.ToUInt32(pData, num5 + 12) ^ num4), 0, (Array) pData, num5 + 12, 4);
      num6 = num6 ^ BitConverter.ToUInt32(pData, num5 + 12) ^ BitConverter.ToUInt32(pData, num5 + 8) ^ BitConverter.ToUInt32(pData, num5 + 4) ^ BitConverter.ToUInt32(pData, num5);
      num5 += 16 /*0x10*/;
    }
    int index1 = num7 * 16 /*0x10*/;
    int index2 = 0;
    byte[] bytes1 = BitConverter.GetBytes(num1);
    byte[] bytes2 = BitConverter.GetBytes(num2);
    byte[] bytes3 = BitConverter.GetBytes(num3);
    byte[] bytes4 = BitConverter.GetBytes(num4);
    byte[] dst = new byte[16 /*0x10*/];
    Buffer.BlockCopy((Array) bytes1, 0, (Array) dst, 0, 4);
    Buffer.BlockCopy((Array) bytes2, 0, (Array) dst, 4, 4);
    Buffer.BlockCopy((Array) bytes3, 0, (Array) dst, 8, 4);
    Buffer.BlockCopy((Array) bytes4, 0, (Array) dst, 12, 4);
    while ((ulong) index1 < (ulong) nLength)
    {
      pData[index1] ^= dst[index2];
      num6 = (uint) ((ulong) num6 ^ (ulong) ((int) pData[index1] << index2));
      ++index1;
      ++index2;
    }
    return num6;
  }

  public static uint HashEncrypt(byte[] pData, uint nLength, uint nKey)
  {
    uint num1 = nKey ^ 347277256U;
    uint num2 = nKey ^ 2361332396U;
    uint num3 = nKey ^ 604215233U;
    uint num4 = nKey ^ 4089260480U;
    int num5 = 0;
    uint num6 = 0;
    int num7;
    for (num7 = 0; (ulong) num7 < (ulong) (nLength >> 4); ++num7)
    {
      num6 = num6 ^ BitConverter.ToUInt32(pData, num5 + 12) ^ BitConverter.ToUInt32(pData, num5 + 8) ^ BitConverter.ToUInt32(pData, num5 + 4) ^ BitConverter.ToUInt32(pData, num5);
      Buffer.BlockCopy((Array) BitConverter.GetBytes(BitConverter.ToUInt32(pData, num5) ^ num1), 0, (Array) pData, num5, 4);
      Buffer.BlockCopy((Array) BitConverter.GetBytes(BitConverter.ToUInt32(pData, num5 + 4) ^ num2), 0, (Array) pData, num5 + 4, 4);
      Buffer.BlockCopy((Array) BitConverter.GetBytes(BitConverter.ToUInt32(pData, num5 + 8) ^ num3), 0, (Array) pData, num5 + 8, 4);
      Buffer.BlockCopy((Array) BitConverter.GetBytes(BitConverter.ToUInt32(pData, num5 + 12) ^ num4), 0, (Array) pData, num5 + 12, 4);
      num5 += 16 /*0x10*/;
    }
    int index1 = num7 * 16 /*0x10*/;
    int index2 = 0;
    byte[] bytes1 = BitConverter.GetBytes(num1);
    byte[] bytes2 = BitConverter.GetBytes(num2);
    byte[] bytes3 = BitConverter.GetBytes(num3);
    byte[] bytes4 = BitConverter.GetBytes(num4);
    byte[] dst = new byte[16 /*0x10*/];
    Buffer.BlockCopy((Array) bytes1, 0, (Array) dst, 0, 4);
    Buffer.BlockCopy((Array) bytes2, 0, (Array) dst, 4, 4);
    Buffer.BlockCopy((Array) bytes3, 0, (Array) dst, 8, 4);
    Buffer.BlockCopy((Array) bytes4, 0, (Array) dst, 12, 4);
    while ((ulong) index1 < (ulong) nLength)
    {
      num6 = (uint) ((ulong) num6 ^ (ulong) ((int) pData[index1] << index2));
      pData[index1] ^= dst[index2];
      ++index1;
      ++index2;
    }
    return num6;
  }
}
