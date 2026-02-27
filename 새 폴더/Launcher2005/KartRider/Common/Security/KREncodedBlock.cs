// Decompiled with JetBrains decompiler
// Type: KartRider.Common.Security.KREncodedBlock
// Assembly: Launcher, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 73CBB9FE-6439-4287-8A9B-92FF9F844B38
// Assembly location: C:\Users\Administrator\Downloads\2005 싱카 필요한것들\Launcher2005.exe

using KartRider.Common.Utilities;
using KartRider.IO;
using System;
using System.IO;
using System.IO.Compression;
using System.Net;

#nullable disable
namespace KartRider.Common.Security;

public class KREncodedBlock
{
  public static byte[] Decode(byte[] inputBytes)
  {
    InPacket inPacket = new InPacket(inputBytes);
    byte[] numArray1;
    if (inPacket.ReadByte() == (byte) 83)
    {
      KREncodedBlock.EncodeFlag encodeFlag = (KREncodedBlock.EncodeFlag) inPacket.ReadByte();
      uint num1 = inPacket.ReadUInt();
      uint key = (encodeFlag & KREncodedBlock.EncodeFlag.KartCrypto) == (KREncodedBlock.EncodeFlag) 0 ? 0U : inPacket.ReadUInt();
      uint num2 = (encodeFlag & KREncodedBlock.EncodeFlag.ZLib) == (KREncodedBlock.EncodeFlag) 0 ? 0U : inPacket.ReadUInt();
      byte[] numArray2 = inPacket.ReadBytes(inPacket.Available);
      if ((encodeFlag & KREncodedBlock.EncodeFlag.KartCrypto) != 0)
        numArray2 = KRCrypto.ApplyCrypto(numArray2, key);
      if ((encodeFlag & KREncodedBlock.EncodeFlag.ZLib) != 0)
      {
        int host = numArray2[0] == (byte) 120 || numArray2[1] == (byte) 218 ? BitConverter.ToInt32(numArray2, numArray2.Length - 4) : throw new Exception("Invalid magic header! (zlib)");
        byte[] numArray3 = new byte[numArray2.Length - 2];
        Buffer.BlockCopy((Array) numArray2, 2, (Array) numArray3, 0, numArray3.Length);
        using (MemoryStream destination = new MemoryStream())
        {
          using (MemoryStream memoryStream = new MemoryStream(numArray3))
          {
            using (DeflateStream deflateStream = new DeflateStream((Stream) memoryStream, CompressionMode.Decompress))
            {
              deflateStream.CopyTo((Stream) destination);
              deflateStream.Close();
              numArray2 = destination.ToArray();
            }
          }
        }
        if ((long) num2 != (long) numArray2.Length)
          throw new Exception("Length was not equal");
        if (Adler32Helper.GenerateSimpleAdler32(numArray2) != IPAddress.HostToNetworkOrder(host))
          throw new Exception("Invalid checksum!");
      }
      if ((int) Adler32Helper.GenerateAdler32(numArray2) != (int) num1)
        throw new Exception("Checksums didnt match.");
      if ((encodeFlag & KREncodedBlock.EncodeFlag.ZLib) != (KREncodedBlock.EncodeFlag) 0 && (long) num2 != (long) numArray2.Length)
        throw new Exception("Lengths did not match");
      numArray1 = numArray2;
    }
    else
      numArray1 = inputBytes;
    return numArray1;
  }

  public static byte[] Encode(
    byte[] inputBytes,
    KREncodedBlock.EncodeFlag flag,
    uint? kartCryptoKey)
  {
    byte[] array1;
    using (OutPacket outPacket = new OutPacket())
    {
      outPacket.WriteByte((byte) 83);
      outPacket.WriteByte((byte) flag);
      outPacket.WriteUInt(Adler32Helper.GenerateAdler32(inputBytes));
      if ((flag & KREncodedBlock.EncodeFlag.KartCrypto) != 0)
      {
        if (!kartCryptoKey.HasValue)
          kartCryptoKey = new uint?(Adler32Helper.GenerateAdler32(inputBytes));
        outPacket.WriteUInt(kartCryptoKey.Value);
      }
      if ((flag & KREncodedBlock.EncodeFlag.ZLib) != 0)
      {
        using (MemoryStream output = new MemoryStream())
        {
          using (BinaryWriter binaryWriter = new BinaryWriter((Stream) output))
          {
            using (MemoryStream memoryStream1 = new MemoryStream())
            {
              using (DeflateStream destination = new DeflateStream((Stream) memoryStream1, CompressionMode.Compress))
              {
                using (MemoryStream memoryStream2 = new MemoryStream(inputBytes))
                  memoryStream2.CopyTo((Stream) destination);
                destination.Close();
                outPacket.WriteInt(inputBytes.Length);
                byte[] array2 = memoryStream1.ToArray();
                binaryWriter.Write(new byte[2]
                {
                  (byte) 120,
                  (byte) 218
                });
                binaryWriter.Write(array2);
                binaryWriter.Write(IPAddress.HostToNetworkOrder(Adler32Helper.GenerateSimpleAdler32(inputBytes)));
                inputBytes = output.ToArray();
              }
            }
          }
        }
      }
      if ((flag & KREncodedBlock.EncodeFlag.KartCrypto) != 0)
        inputBytes = KRCrypto.ApplyCrypto(inputBytes, kartCryptoKey.Value);
      outPacket.WriteBytes(inputBytes);
      array1 = outPacket.ToArray();
    }
    return array1;
  }

  public enum EncodeFlag : byte
  {
    ZLib = 1,
    KartCrypto = 2,
  }
}
