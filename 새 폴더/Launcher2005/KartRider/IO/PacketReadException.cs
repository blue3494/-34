// Decompiled with JetBrains decompiler
// Type: KartRider.IO.PacketReadException
// Assembly: Launcher, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 73CBB9FE-6439-4287-8A9B-92FF9F844B38
// Assembly location: C:\Users\Administrator\Downloads\2005 싱카 필요한것들\Launcher2005.exe

using System;

#nullable disable
namespace KartRider.IO;

public sealed class PacketReadException(string message) : Exception(message)
{
}
