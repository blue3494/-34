// Decompiled with JetBrains decompiler
// Type: KartRider.Common.Network.Session
// Assembly: Launcher, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 73CBB9FE-6439-4287-8A9B-92FF9F844B38
// Assembly location: C:\Users\Administrator\Downloads\2005 싱카 필요한것들\Launcher2005.exe

using KartRider.Common.Security;
using KartRider.Common.Utilities;
using KartRider.IO;
using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;

#nullable disable
namespace KartRider.Common.Network;

public abstract class Session
{
  private readonly Socket _socket;
  public uint _RIV;
  public uint _SIV;
  private const int DEFAULT_SIZE = 65536 /*0x010000*/;
  private byte[] mBuffer = new byte[65536 /*0x010000*/];
  private byte[] mSharedBuffer = new byte[65536 /*0x010000*/];
  private int mCursor = 0;
  public int mDisconnected = 0;
  private LockFreeQueue<ByteArraySegment> mSendSegments = new LockFreeQueue<ByteArraySegment>();
  private int mSending = 0;
  private string _label;

  public string Label => this._label;

  private SocketAsyncEventArgs mReadEventArgs { get; set; }

  private SocketAsyncEventArgs mWriteEventArgs { get; set; }

  public Socket Socket => this._socket;

  public Session(Socket socket)
  {
    this._socket = socket;
    this.mWriteEventArgs = new SocketAsyncEventArgs()
    {
      DisconnectReuseSocket = false
    };
    this.mWriteEventArgs.Completed += (EventHandler<SocketAsyncEventArgs>) ((s, a) => this.EndSend(a));
    this.WaitForData();
  }

  public void Append(byte[] pBuffer) => this.Append(pBuffer, 0, pBuffer.Length);

  public void Append(byte[] pBuffer, int pStart, int pLength)
  {
    try
    {
      if (this.mBuffer.Length - this.mCursor < pLength)
      {
        int newSize = this.mBuffer.Length * 2;
        while (newSize < this.mCursor + pLength)
          newSize *= 2;
        Array.Resize<byte>(ref this.mBuffer, newSize);
      }
      Buffer.BlockCopy((Array) pBuffer, pStart, (Array) this.mBuffer, this.mCursor, pLength);
      this.mCursor += pLength;
    }
    catch (Exception ex)
    {
    }
  }

  public void BeginReceive()
  {
    if (this.mDisconnected == 0 && this._socket.Connected)
    {
      try
      {
        this._socket.BeginReceive(this.mSharedBuffer, 0, 65536 /*0x010000*/, SocketFlags.None, new AsyncCallback(this.EndReceive), (object) this._socket);
      }
      catch
      {
        this.Disconnect();
      }
    }
    else
      this.Disconnect();
  }

  private void BeginSend()
  {
    ByteArraySegment next = this.mSendSegments.Next;
    try
    {
      if (next == null)
        this.mSendSegments.Dequeue();
      else if (next.Buffer.Length >= next.Length)
      {
        byte[] buffer = next.Buffer;
        byte[] numArray = new byte[buffer.Length + (this._SIV != 0U ? 8 : 4)];
        if (this._SIV > 0U)
        {
          uint num = KRPacketCrypto.HashEncrypt(buffer, (uint) buffer.Length, this._SIV);
          Buffer.BlockCopy((Array) BitConverter.GetBytes((int) ((long) this._SIV ^ (long) (buffer.Length + 4) ^ 4164199944L)), 0, (Array) numArray, 0, 4);
          Buffer.BlockCopy((Array) BitConverter.GetBytes((uint) ((int) this._SIV ^ (int) num ^ -906474864)), 0, (Array) numArray, numArray.Length - 4, 4);
          this._SIV += 21446425U;
          if (this._SIV == 0U)
            this._SIV = 1U;
        }
        else
          Buffer.BlockCopy((Array) BitConverter.GetBytes(buffer.Length), 0, (Array) numArray, 0, 4);
        Buffer.BlockCopy((Array) buffer, 0, (Array) numArray, 4, buffer.Length);
        this.mWriteEventArgs.SetBuffer(numArray, 0, numArray.Length);
        try
        {
          if (this.Socket.SendAsync(this.mWriteEventArgs))
            return;
          this.EndSend(this.mWriteEventArgs);
        }
        catch (ObjectDisposedException ex)
        {
          Console.WriteLine("[SOCKET ERR] {0}", (object) ex.ToString());
          this.Disconnect();
        }
      }
      else
      {
        Console.WriteLine("[SOCKET ERR] Tried to send a packet that has a bufferlength value that is lower than the length: {0} {1}", (object) next.Buffer.Length, (object) next.Length);
        this.mSendSegments.Dequeue();
      }
    }
    catch (Exception ex)
    {
      Console.WriteLine("[SOCKET ERR] {0}", (object) ex.ToString());
      this.Disconnect();
    }
  }

  public void Disconnect()
  {
    if (Interlocked.CompareExchange(ref this.mDisconnected, 1, 0) != 0)
      return;
    this.OnDisconnect();
    try
    {
      this.Socket.Shutdown(SocketShutdown.Both);
      this.Socket.Close();
    }
    catch
    {
    }
    this.mWriteEventArgs.Completed -= (EventHandler<SocketAsyncEventArgs>) ((s, a) => this.EndSend(a));
    this.mWriteEventArgs.Dispose();
    this.mWriteEventArgs = (SocketAsyncEventArgs) null;
  }

  private void EndReceive(IAsyncResult ar)
  {
    if (this.mDisconnected != 0)
      return;
    try
    {
      int pLength;
      try
      {
        pLength = this._socket.EndReceive(ar);
      }
      catch
      {
        this.Disconnect();
        return;
      }
      if (pLength > 0)
      {
        this.Append(this.mSharedBuffer, 0, pLength);
        while (this.mCursor >= 4)
        {
          uint count = BitConverter.ToUInt32(this.mBuffer, 0);
          if (this._RIV > 0U)
            count = (uint) ((int) this._RIV ^ (int) count ^ -130767352);
          if ((long) this.mCursor >= (long) (count + 4U))
          {
            byte[] numArray = new byte[(int) count];
            Buffer.BlockCopy((Array) this.mBuffer, 4, (Array) numArray, 0, (int) count);
            if (this._RIV > 0U)
            {
              int num = (int) count - 4;
              if (((int) this._RIV ^ (int) BitConverter.ToUInt32(numArray, num) ^ -906474864) != (int) KRPacketCrypto.HashDecrypt(numArray, (uint) num, this._RIV))
                Console.WriteLine("Different checksum while decrypting");
              this._RIV += 21446425U;
              if (this._RIV == 0U)
                this._RIV = 1U;
            }
            this.mCursor = (int) ((long) this.mCursor - (long) (count + 4U));
            if (this.mCursor > 0)
              Buffer.BlockCopy((Array) this.mBuffer, (int) count + 4, (Array) this.mBuffer, 0, this.mCursor);
            if (this.mDisconnected != 0)
              return;
            using (InPacket inPacket = new InPacket(numArray))
              this.OnPacket(inPacket);
          }
          else
            break;
        }
        this.BeginReceive();
      }
      else
        this.Disconnect();
    }
    catch (Exception ex)
    {
      Console.WriteLine(ex.ToString());
      this.Disconnect();
    }
  }

  private void EndSend(SocketAsyncEventArgs pArguments)
  {
    if (this.mDisconnected != 0)
      return;
    try
    {
      if (pArguments.BytesTransferred > 0)
      {
        if (this.mSendSegments.Next.Advance(pArguments.BytesTransferred))
          this.mSendSegments.Dequeue();
        if (this.mSendSegments.Next == null)
          this.mSending = 0;
        else
          this.BeginSend();
      }
      else
      {
        if (pArguments.SocketError != 0)
          Console.WriteLine("Send Error: {0}", (object) pArguments.SocketError);
        Console.WriteLine("Disconnected session 1 {0}", (object) pArguments.SocketError.ToString());
        this.Disconnect();
      }
    }
    catch
    {
      this.Disconnect();
    }
  }

  public string GetRemoteAddress()
  {
    try
    {
      return ((IPEndPoint) this._socket.RemoteEndPoint).Address.ToString();
    }
    catch
    {
      return "";
    }
  }

  public IPEndPoint GetRemoteEndPoint()
  {
    try
    {
      return (IPEndPoint) this._socket.RemoteEndPoint;
    }
    catch
    {
      return new IPEndPoint(0L, 0);
    }
  }

  public abstract void OnDisconnect();

  public abstract void OnPacket(InPacket inPacket);

  public void Send(OutPacket pPacket)
  {
    try
    {
      if (this.mDisconnected != 0)
        return;
      this.mSendSegments.Enqueue(new ByteArraySegment(pPacket.ToArray(), true));
      if (Interlocked.CompareExchange(ref this.mSending, 1, 0) == 0)
        this.BeginSend();
    }
    catch (Exception ex)
    {
      Console.WriteLine("Disconnected session 11 {0}", (object) ex.ToString());
      this.Disconnect();
    }
  }

  public void SendRaw(byte[] pBuffer)
  {
    if (this.mDisconnected != 0)
      return;
    this.mSendSegments.Enqueue(new ByteArraySegment(pBuffer, false));
    if (Interlocked.CompareExchange(ref this.mSending, 1, 0) == 0)
      this.BeginSend();
  }

  public void WaitForData() => this.BeginReceive();
}
