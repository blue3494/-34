// Decompiled with JetBrains decompiler
// Type: KartNew.Utilities.TimeUtil
// Assembly: Launcher, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 73CBB9FE-6439-4287-8A9B-92FF9F844B38
// Assembly location: C:\Users\Administrator\Downloads\2005 싱카 필요한것들\Launcher2005.exe

using System;
using System.Xml;

#nullable disable
namespace KartNew.Utilities;

public class TimeUtil
{
  private static ushort[] _yearTable = new ushort[181]
  {
    (ushort) 0,
    (ushort) 365,
    (ushort) 730,
    (ushort) 1095,
    (ushort) 1460,
    (ushort) 1826,
    (ushort) 2191,
    (ushort) 2556,
    (ushort) 2921,
    (ushort) 3287,
    (ushort) 3652,
    (ushort) 4017,
    (ushort) 4382,
    (ushort) 4748,
    (ushort) 5113,
    (ushort) 5478,
    (ushort) 5843,
    (ushort) 6209,
    (ushort) 6574,
    (ushort) 6939,
    (ushort) 7304,
    (ushort) 7670,
    (ushort) 8035,
    (ushort) 8400,
    (ushort) 8765,
    (ushort) 9131,
    (ushort) 9496,
    (ushort) 9861,
    (ushort) 10226,
    (ushort) 10592,
    (ushort) 10957,
    (ushort) 11322,
    (ushort) 11687,
    (ushort) 12053,
    (ushort) 12418,
    (ushort) 12783,
    (ushort) 13148,
    (ushort) 13514,
    (ushort) 13879,
    (ushort) 14244,
    (ushort) 14609,
    (ushort) 14975,
    (ushort) 15340,
    (ushort) 15705,
    (ushort) 16070,
    (ushort) 16436,
    (ushort) 16801,
    (ushort) 17166,
    (ushort) 17531,
    (ushort) 17897,
    (ushort) 18262,
    (ushort) 18627,
    (ushort) 18992,
    (ushort) 19358,
    (ushort) 19723,
    (ushort) 20088,
    (ushort) 20453,
    (ushort) 20819,
    (ushort) 21184,
    (ushort) 21549,
    (ushort) 21914,
    (ushort) 22280,
    (ushort) 22645,
    (ushort) 23010,
    (ushort) 23375,
    (ushort) 23741,
    (ushort) 24106,
    (ushort) 24471,
    (ushort) 24836,
    (ushort) 25202,
    (ushort) 25567,
    (ushort) 25932,
    (ushort) 26297,
    (ushort) 26663,
    (ushort) 27028,
    (ushort) 27393,
    (ushort) 27758,
    (ushort) 28124,
    (ushort) 28489,
    (ushort) 28854,
    (ushort) 29219,
    (ushort) 29585,
    (ushort) 29950,
    (ushort) 30315,
    (ushort) 30680,
    (ushort) 31046,
    (ushort) 31411,
    (ushort) 31776,
    (ushort) 32141,
    (ushort) 32507,
    (ushort) 32872,
    (ushort) 33237,
    (ushort) 33602,
    (ushort) 33968,
    (ushort) 34333,
    (ushort) 34698,
    (ushort) 35063,
    (ushort) 35429,
    (ushort) 35794,
    (ushort) 36159,
    (ushort) 36524,
    (ushort) 36890,
    (ushort) 37255,
    (ushort) 37620,
    (ushort) 37985,
    (ushort) 38351,
    (ushort) 38716,
    (ushort) 39081,
    (ushort) 39446,
    (ushort) 39812,
    (ushort) 40177,
    (ushort) 40542,
    (ushort) 40907,
    (ushort) 41273,
    (ushort) 41638,
    (ushort) 42003,
    (ushort) 42368,
    (ushort) 42734,
    (ushort) 43099,
    (ushort) 43464,
    (ushort) 43829,
    (ushort) 44195,
    (ushort) 44560,
    (ushort) 44925,
    (ushort) 45290,
    (ushort) 45656,
    (ushort) 46021,
    (ushort) 46386,
    (ushort) 46751,
    (ushort) 47117,
    (ushort) 47482,
    (ushort) 47847,
    (ushort) 48212,
    (ushort) 48578,
    (ushort) 48943,
    (ushort) 49308,
    (ushort) 49673,
    (ushort) 50039,
    (ushort) 50404,
    (ushort) 50769,
    (ushort) 51134,
    (ushort) 51500,
    (ushort) 51865,
    (ushort) 52230,
    (ushort) 52595,
    (ushort) 52961,
    (ushort) 53326,
    (ushort) 53691,
    (ushort) 54056,
    (ushort) 54422,
    (ushort) 54787,
    (ushort) 55152,
    (ushort) 55517,
    (ushort) 55883,
    (ushort) 56248,
    (ushort) 56613,
    (ushort) 56978,
    (ushort) 57344 /*0xE000*/,
    (ushort) 57709,
    (ushort) 58074,
    (ushort) 58439,
    (ushort) 58805,
    (ushort) 59170,
    (ushort) 59535,
    (ushort) 59900,
    (ushort) 60266,
    (ushort) 60631,
    (ushort) 60996,
    (ushort) 61361,
    (ushort) 61727,
    (ushort) 62092,
    (ushort) 62457,
    (ushort) 62822,
    (ushort) 63188,
    (ushort) 63553,
    (ushort) 63918,
    (ushort) 64283,
    (ushort) 64649,
    (ushort) 65014,
    (ushort) 65379,
    ushort.MaxValue
  };
  private static ushort[] _monthTable = new ushort[13]
  {
    (ushort) 0,
    (ushort) 31 /*0x1F*/,
    (ushort) 59,
    (ushort) 90,
    (ushort) 120,
    (ushort) 151,
    (ushort) 181,
    (ushort) 212,
    (ushort) 243,
    (ushort) 273,
    (ushort) 304,
    (ushort) 334,
    (ushort) 365
  };
  private static ushort[] _monthLeapYearTable = new ushort[13]
  {
    (ushort) 0,
    (ushort) 31 /*0x1F*/,
    (ushort) 60,
    (ushort) 91,
    (ushort) 121,
    (ushort) 152,
    (ushort) 182,
    (ushort) 213,
    (ushort) 244,
    (ushort) 274,
    (ushort) 305,
    (ushort) 335,
    (ushort) 366
  };

  public static int GetDays(DateTime time)
  {
    int index1 = time.Year - 1900;
    int index2 = time.Month - 1;
    return (int) TimeUtil._yearTable[index1] + (TimeUtil.IsLeapYear(time.Year) ? (int) TimeUtil._monthLeapYearTable[index2] : (int) TimeUtil._monthTable[index2]) + time.Day;
  }

  public static int GetMonth(ref int date, bool leapYear)
  {
    int month = 0;
    if (!leapYear)
    {
      while (true)
      {
        if (month < 12 && ((int) TimeUtil._monthTable[month] >= date || date > (int) TimeUtil._monthTable[month + 1]))
          ++month;
        else
          break;
      }
      date -= (int) TimeUtil._monthTable[month];
    }
    else
    {
      while (true)
      {
        if (month < 12 && ((int) TimeUtil._monthLeapYearTable[month] >= date || date > (int) TimeUtil._monthLeapYearTable[month + 1]))
          ++month;
        else
          break;
      }
      date -= (int) TimeUtil._monthLeapYearTable[month];
    }
    return month;
  }

  public static int GetYear(ref int date)
  {
    int num1 = 0;
    int num2 = 180;
    int index;
    while (true)
    {
      if (num1 < num2)
      {
        index = (num1 + num2) / 2;
        if ((int) TimeUtil._yearTable[index] > date)
          num2 = (num1 + num2) / 2;
        else if ((int) TimeUtil._yearTable[index + 1] <= date)
          num1 = index + 1;
        else
          break;
      }
      else
        goto label_8;
    }
    date -= (int) TimeUtil._yearTable[index];
    int year = index;
    goto label_9;
label_8:
    date += 157;
    year = 179;
label_9:
    return year;
  }

  public static bool IsInYear(string period, DateTime time)
  {
    string[] strArray = period.Split('~');
    return !((strArray[0] == "*" ? DateTime.MinValue : XmlConvert.ToDateTime(strArray[0], XmlDateTimeSerializationMode.RoundtripKind)) >= time) && time < (strArray[1] == "*" ? DateTime.MaxValue : XmlConvert.ToDateTime(strArray[1], XmlDateTimeSerializationMode.RoundtripKind));
  }

  public static bool IsLeapYear(int year) => year % 4 == 0 && (year % 100 != 0 || year % 400 == 0);
}
