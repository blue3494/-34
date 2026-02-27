// Decompiled with JetBrains decompiler
// Type: KartRider.IO.PacketBase
// Assembly: Launcher, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 73CBB9FE-6439-4287-8A9B-92FF9F844B38
// Assembly location: C:\Users\Administrator\Downloads\2005 싱카 필요한것들\Launcher2005.exe

using System;
using System.Text;

#nullable disable
namespace KartRider.IO;

public abstract class PacketBase : IDisposable
{
  public abstract int Length { get; }

  public abstract int Position { get; set; }

  public virtual void Dispose()
  {
  }

  public abstract byte[] ToArray();

  public override string ToString()
  {
    StringBuilder stringBuilder = new StringBuilder();
    foreach (int num in this.ToArray())
      stringBuilder.AppendFormat("{0:X2} ", (object) (byte) num);
    return stringBuilder.ToString();
  }
}
