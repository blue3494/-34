// Decompiled with JetBrains decompiler
// Type: KartRider.RouterListener
// Assembly: Launcher, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 73CBB9FE-6439-4287-8A9B-92FF9F844B38
// Assembly location: C:\Users\Administrator\Downloads\2005 싱카 필요한것들\Launcher2005.exe

using System;
using System.Net;
using System.Net.Sockets;

#nullable disable
namespace KartRider;

public class RouterListener
{
  public static string sIP = "127.0.0.1";
  public static string forceConnect;

  public static IPEndPoint CurrentUDPServer { get; set; }

  public static string ForceConnect { get; set; }

  public static TcpListener Listener { get; private set; }

  public static SessionGroup MySession { get; set; }

  public static void OnAcceptSocket(IAsyncResult ar)
  {
    try
    {
      Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
      Socket clientSocket = RouterListener.Listener.EndAcceptSocket(ar);
      RouterListener.forceConnect = RouterListener.sIP;
      if (!(RouterListener.ForceConnect == "") && RouterListener.ForceConnect != "0.0.0.0")
        RouterListener.forceConnect = RouterListener.ForceConnect;
      RouterListener.MySession = new SessionGroup(clientSocket, (Socket) null);
      GameSupport.PcFirstMessage();
    }
    catch
    {
    }
    RouterListener.Listener.BeginAcceptSocket(new AsyncCallback(RouterListener.OnAcceptSocket), (object) null);
  }

  public static void Start()
  {
    RouterListener.ForceConnect = "";
    RouterListener.Listener = new TcpListener(IPAddress.Parse("127.0.0.1"), 39312);
    RouterListener.Listener.Start();
    RouterListener.Listener.BeginAcceptSocket(new AsyncCallback(RouterListener.OnAcceptSocket), (object) null);
    RouterListener.CurrentUDPServer = new IPEndPoint(IPAddress.Parse(RouterListener.sIP), 39311);
  }
}
