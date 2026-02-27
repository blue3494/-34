// Decompiled with JetBrains decompiler
// Type: KartRider.Common.Network.SocketInfo
// Assembly: Launcher, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 73CBB9FE-6439-4287-8A9B-92FF9F844B38
// Assembly location: C:\Users\Administrator\Downloads\2005 싱카 필요한것들\Launcher2005.exe

using System.Net.Sockets;

#nullable disable
namespace KartRider.Common.Network;

public class SocketInfo
{
  public readonly Socket Socket;
  public bool NoEncryption;
  public SocketInfo.StateEnum State;
  public byte[] DataBuffer;
  public int Index;

  public SocketInfo(Socket socket, short headerLength)
    : this(socket, headerLength, false)
  {
  }

  public SocketInfo(Socket socket, short headerLength, bool noEncryption)
  {
    this.Socket = socket;
    this.State = SocketInfo.StateEnum.Header;
    this.NoEncryption = noEncryption;
    this.DataBuffer = new byte[(int) headerLength];
    this.Index = 0;
  }

  private SocketInfo() => this.DataBuffer = (byte[]) null;

  public enum StateEnum
  {
    Header,
    Content,
  }
}
