// Decompiled with JetBrains decompiler
// Type: KartRider.SessionGroup
// Assembly: Launcher, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 73CBB9FE-6439-4287-8A9B-92FF9F844B38
// Assembly location: C:\Users\Administrator\Downloads\2005 싱카 필요한것들\Launcher2005.exe

using System.Net.Sockets;

#nullable disable
namespace KartRider;

public class SessionGroup
{
  public object m_lock = new object();
  public static uint LucciMax = 2000000;
  public static ushort usLocale = 3002;
  public static byte nClientLoc = 47;
  public static string Service = "cn";
  public static string Developer = "KartRider 2023 by LAON";

  public ClientSession Client { get; set; }

  public SessionGroup(Socket clientSocket, Socket serverSocket)
  {
    this.Client = new ClientSession(this, clientSocket);
  }
}
