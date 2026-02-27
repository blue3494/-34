// Decompiled with JetBrains decompiler
// Type: KartRider.Common.Utilities.ByteArraySegment
// Assembly: Launcher, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 73CBB9FE-6439-4287-8A9B-92FF9F844B38
// Assembly location: C:\Users\Administrator\Downloads\2005 싱카 필요한것들\Launcher2005.exe

#nullable disable
namespace KartRider.Common.Utilities;

public sealed class ByteArraySegment
{
  private byte[] mBuffer = (byte[]) null;
  private int mStart = 0;
  private int mLength = 0;
  private bool mEncrypted = true;

  public byte[] Buffer
  {
    get => this.mBuffer;
    set => this.mBuffer = value;
  }

  public bool Encrypted => this.mEncrypted;

  public int Length => this.mLength;

  public int Start => this.mStart;

  public ByteArraySegment(byte[] pBuffer, bool pEncrypted)
  {
    this.mBuffer = pBuffer;
    this.mLength = this.mBuffer.Length;
    this.mEncrypted = pEncrypted;
  }

  public ByteArraySegment(byte[] pBuffer, int pStart, int pLength)
  {
    this.mBuffer = pBuffer;
    this.mStart = pStart;
    this.mLength = pLength;
  }

  public bool Advance(int pLength)
  {
    this.mStart += pLength;
    this.mLength -= pLength;
    return this.mLength <= 0;
  }
}
