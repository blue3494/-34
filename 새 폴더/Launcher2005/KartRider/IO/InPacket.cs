// Decompiled with JetBrains decompiler
// Type: KartRider.IO.InPacket
// Assembly: Launcher, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 73CBB9FE-6439-4287-8A9B-92FF9F844B38
// Assembly location: C:\Users\Administrator\Downloads\2005 싱카 필요한것들\Launcher2005.exe

using KartNew.Utilities;
using System;
using System.Net;
using System.Text;

#nullable disable
namespace KartRider.IO;

public class InPacket : PacketBase
{
  private byte[] _buffer;
  private int _index;

  public int Available => this._buffer.Length - this._index;

  public override int Length => this._buffer.Length;

  public override int Position
  {
    get => this._index;
    set => this._index = value;
  }

  public InPacket(byte[] packet)
  {
    this._buffer = packet;
    this._index = 0;
  }

  private void CheckLength(int length)
  {
    if (this._index + length > this._buffer.Length || length < 0)
      throw new PacketReadException("Not enough space");
  }

  public override void Dispose() => this._buffer = (byte[]) null;

  public bool ReadBool() => this.ReadByte() == (byte) 1;

  public byte ReadByte()
  {
    this.CheckLength(1);
    return this._buffer[this._index++];
  }

  public byte[] ReadBytes(int count)
  {
    this.CheckLength(count);
    byte[] dst = new byte[count];
    Buffer.BlockCopy((Array) this._buffer, this._index, (Array) dst, 0, count);
    this._index += count;
    return dst;
  }

  public byte ReadEncodedByte()
  {
    return CryptoConstants.decodeBytes(new byte[1]
    {
      this.ReadByte()
    })[0];
  }

  public float ReadEncodedFloat()
  {
    return BitConverter.ToSingle(CryptoConstants.decodeBytes(new byte[4]
    {
      this.ReadByte(),
      this.ReadByte(),
      this.ReadByte(),
      this.ReadByte()
    }), 0);
  }

  public int ReadEncodedInt()
  {
    return BitConverter.ToInt32(CryptoConstants.decodeBytes(new byte[4]
    {
      this.ReadByte(),
      this.ReadByte(),
      this.ReadByte(),
      this.ReadByte()
    }), 0);
  }

  public uint ReadEncodedUInt()
  {
    return BitConverter.ToUInt32(CryptoConstants.decodeBytes(new byte[4]
    {
      this.ReadByte(),
      this.ReadByte(),
      this.ReadByte(),
      this.ReadByte()
    }), 0);
  }

  public IPEndPoint ReadEndPoint()
  {
    return new IPEndPoint(new IPAddress(this.ReadBytes(4)), (int) this.ReadUShort());
  }

  public uint ReadUInt() => (uint) this.ReadInt();

  public ulong ReadULong() => (ulong) this.ReadLong();

  public ushort ReadUShort() => (ushort) this.ReadShort();

  public sbyte ReadSByte() => (sbyte) this.ReadByte();

  public float ReadFloat()
  {
    return BitConverter.ToSingle(new byte[4]
    {
      this.ReadByte(),
      this.ReadByte(),
      this.ReadByte(),
      this.ReadByte()
    }, 0);
  }

  public unsafe int ReadInt()
  {
    this.CheckLength(4);
    int num;
    fixed (byte* numPtr = this._buffer)
      num = *(int*) (numPtr + this._index);
    this._index += 4;
    return num;
  }

  public unsafe long ReadLong()
  {
    this.CheckLength(8);
    long num;
    fixed (byte* numPtr = this._buffer)
      num = *(long*) (numPtr + this._index);
    this._index += 8;
    return num;
  }

  public unsafe short ReadShort()
  {
    this.CheckLength(2);
    short num;
    fixed (byte* numPtr = this._buffer)
      num = *(short*) (numPtr + this._index);
    this._index += 2;
    return num;
  }

  public string ReadString(bool ascii = false)
  {
    int num = this.ReadInt();
    if (!ascii)
      num *= 2;
    this.CheckLength(num);
    return !ascii ? Encoding.Unicode.GetString(this.ReadBytes(num)) : Encoding.ASCII.GetString(this.ReadBytes(num));
  }

  public DateTime ReadTime()
  {
    ushort num1 = this.ReadUShort();
    ushort num2 = this.ReadUShort();
    DateTime dateTime;
    if (num1 != ushort.MaxValue)
    {
      uint num3 = (uint) num1 * 21600U + (uint) num2;
      int date = (int) (num3 / 21600U);
      int year = TimeUtil.GetYear(ref date) + 1900;
      int month = TimeUtil.GetMonth(ref date, TimeUtil.IsLeapYear(year)) + 1;
      int hour = (int) (num3 % 21600U / 900U);
      int minute = (int) (num3 % 21600U % 900U / 15U);
      int second = 4 * (int) (num3 % 21600U % 900U % 15U);
      dateTime = new DateTime(year, month, date, hour, minute, second);
    }
    else
      dateTime = DateTime.MinValue;
    return dateTime;
  }

  public void Skip(int count)
  {
    this.CheckLength(count);
    this._index += count;
  }

  public override byte[] ToArray()
  {
    byte[] dst = new byte[this._buffer.Length];
    Buffer.BlockCopy((Array) this._buffer, 0, (Array) dst, 0, this._buffer.Length);
    return dst;
  }
}
