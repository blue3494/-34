// Decompiled with JetBrains decompiler
// Type: KartRider.Common.Utilities.HexEncoding
// Assembly: Launcher, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 73CBB9FE-6439-4287-8A9B-92FF9F844B38
// Assembly location: C:\Users\Administrator\Downloads\2005 싱카 필요한것들\Launcher2005.exe

using System;
using System.Globalization;
using System.Text;

#nullable disable
namespace KartRider.Common.Utilities;

public class HexEncoding
{
  public static byte[] GetBytes(string pHexString)
  {
    string str = string.Empty;
    for (int index = 0; index < pHexString.Length; ++index)
    {
      char pChar = pHexString[index];
      if (HexEncoding.IsHexDigit(pChar))
        str += pChar.ToString();
    }
    if (str.Length % 2 != 0)
      str = str.Substring(0, str.Length - 1);
    byte[] bytes = new byte[str.Length / 2];
    int index1 = 0;
    for (int index2 = 0; index2 < bytes.Length; ++index2)
    {
      bytes[index2] = HexEncoding.HexToByte(new string(new char[2]
      {
        str[index1],
        str[index1 + 1]
      }));
      index1 += 2;
    }
    return bytes;
  }

  public static string GetString(byte[] pArray)
  {
    StringBuilder stringBuilder = new StringBuilder();
    foreach (byte p in pArray)
      stringBuilder.Append(p.ToString("X2")).Append(" ");
    return stringBuilder.ToString();
  }

  private static byte HexToByte(string pHex)
  {
    return pHex.Length <= 2 && pHex.Length > 0 ? byte.Parse(pHex, NumberStyles.HexNumber) : throw new ArgumentException("hex must be 1 or 2 characters in length");
  }

  public static bool IsHexDigit(char pChar)
  {
    int int32_1 = Convert.ToInt32('A');
    int int32_2 = Convert.ToInt32('0');
    pChar = char.ToUpper(pChar);
    int int32_3 = Convert.ToInt32(pChar);
    return int32_3 >= int32_1 && int32_3 < int32_1 + 6 || (int32_3 < int32_2 ? 1 : (int32_3 >= int32_2 + 10 ? 1 : 0)) == 0;
  }

  public static string ToStringFromAscii(byte[] pBytes)
  {
    char[] chArray = new char[pBytes.Length];
    for (int index = 0; index < pBytes.Length; ++index)
    {
      int num = pBytes[index] >= (byte) 32 /*0x20*/ ? 1 : (pBytes[index] < (byte) 0 ? 1 : 0);
      chArray[index] = num == 0 ? '.' : (char) ((uint) pBytes[index] & (uint) byte.MaxValue);
    }
    return new string(chArray);
  }
}
