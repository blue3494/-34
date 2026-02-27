// Decompiled with JetBrains decompiler
// Type: KartRider.IO.OutPacket
// Assembly: Launcher, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 73CBB9FE-6439-4287-8A9B-92FF9F844B38
// Assembly location: C:\Users\Administrator\Downloads\2005 싱카 필요한것들\Launcher2005.exe

using KartNew.Utilities;
using KartRider.Common.Utilities;
using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;

#nullable disable
namespace KartRider.IO;

public class OutPacket : PacketBase, IDisposable
{
  private MemoryStream m_stream;
  private bool m_disposed;

  public bool Disposed => this.m_disposed;

  public override int Length => (int) this.m_stream.Position;

  public override int Position
  {
    get => (int) this.m_stream.Position;
    set => this.m_stream.Position = (long) value;
  }

  public OutPacket(int size = 64 /*0x40*/)
  {
    this.m_stream = new MemoryStream(size);
    this.m_disposed = false;
  }

  public OutPacket(string rttiVal)
    : this()
  {
    this.WriteUInt(Adler32Helper.GenerateAdler32(Encoding.ASCII.GetBytes(rttiVal)));
  }

  private void Append(long value, int byteCount)
  {
    for (int index = 0; index < byteCount; ++index)
    {
      this.m_stream.WriteByte((byte) value);
      value >>= 8;
    }
  }

  public OutPacket(uint rttiValue)
  {
    this.m_stream = new MemoryStream(64 /*0x40*/);
    this.m_disposed = false;
    this.WriteUInt(rttiValue);
  }

  public new void Dispose()
  {
    this.m_disposed = true;
    if (this.m_stream != null)
      this.m_stream.Dispose();
    this.m_stream = (MemoryStream) null;
  }

  private void ThrowIfDisposed()
  {
    if (this.m_disposed)
      throw new ObjectDisposedException(this.GetType().FullName);
  }

  public override byte[] ToArray()
  {
    this.ThrowIfDisposed();
    return this.m_stream.ToArray();
  }

  public void WriteBool(bool value)
  {
    this.ThrowIfDisposed();
    this.WriteByte(value ? (byte) 1 : (byte) 0);
  }

  public void WriteByte(byte value = 0)
  {
    this.ThrowIfDisposed();
    this.m_stream.WriteByte(value);
  }

  public void WriteBytes(params byte[] value)
  {
    this.ThrowIfDisposed();
    this.m_stream.Write(value, 0, value.Length);
  }

  public void WriteEncByte(byte value)
  {
    this.WriteBytes(CryptoConstants.encryptBytes(new byte[1]
    {
      value
    }));
  }

  public void WriteEncFloat(float value)
  {
    this.WriteBytes(CryptoConstants.encryptBytes(BitConverter.GetBytes(value)));
  }

  public void WriteEncInt(int value)
  {
    this.WriteBytes(CryptoConstants.encryptBytes(BitConverter.GetBytes(value)));
  }

  public void WriteEncUInt(uint value)
  {
    this.WriteBytes(CryptoConstants.encryptBytes(BitConverter.GetBytes(value)));
  }

  public void WriteEndPoint(IPEndPoint endpoint)
  {
    if (endpoint != null)
    {
      this.WriteEndPoint(endpoint.Address, (ushort) endpoint.Port);
    }
    else
    {
      this.WriteInt();
      this.WriteUShort();
    }
  }

  public void WriteEndPoint(IPAddress ip, ushort port)
  {
    this.WriteBytes(ip.GetAddressBytes());
    this.WriteUShort(port);
  }

  public void WriteFloat(float value = 0.0f) => this.WriteBytes(BitConverter.GetBytes(value));

  public void WriteHexString(string value)
  {
    value = value != null ? value.Replace(" ", "") : throw new ArgumentNullException(nameof (value));
    for (int startIndex = 0; startIndex < value.Length; startIndex += 2)
      this.WriteByte(byte.Parse(value.Substring(startIndex, 2), NumberStyles.HexNumber));
  }

  public void WriteInt(int value = 0)
  {
    this.ThrowIfDisposed();
    this.Append((long) value, 4);
  }

  public void WriteLong(long value = 0)
  {
    this.ThrowIfDisposed();
    this.Append(value, 8);
  }

  public void WriteSByte(sbyte value = 0) => this.WriteByte((byte) value);

  public void WriteShort(short value = 0)
  {
    this.ThrowIfDisposed();
    this.Append((long) value, 2);
  }

  public void WriteString(string value)
  {
    if (value == null)
      throw new ArgumentNullException(nameof (value));
    this.WriteInt(value.Length);
    this.WriteString(value, value.Length);
  }

  public void WriteString(string value, int length)
  {
    if (value == null || length < 0 || length > value.Length)
      throw new ArgumentNullException(nameof (value));
    byte[] bytes = Encoding.Unicode.GetBytes(value);
    int num;
    for (num = 0; num < value.Length & num < length; ++num)
    {
      int index = num * 2;
      this.WriteByte(bytes[index]);
      this.WriteByte(bytes[index + 1]);
    }
    for (; num < length; ++num)
      this.WriteShort();
  }

  public void WriteTime(DateTime time)
  {
    this.WriteTime(time == DateTime.MinValue ? -1L : time.Ticks);
  }

  public void WriteTime(long ticks)
  {
    if (ticks != -1L)
    {
      DateTime time = new DateTime(ticks);
      this.WriteShort((short) (TimeUtil.GetDays(time) - 1));
      this.WriteShort((short) (time.Second / 4 + time.Minute * 15 + time.Hour * 900));
    }
    else
    {
      this.WriteShort((short) -1);
      this.WriteShort();
    }
  }

  public void WriteUInt(uint value = 0) => this.WriteInt((int) value);

  public void WriteULong(ulong value = 0) => this.WriteLong((long) value);

  public void WriteUShort(ushort value = 0) => this.WriteShort((short) value);
}
