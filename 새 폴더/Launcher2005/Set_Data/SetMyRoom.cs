// Decompiled with JetBrains decompiler
// Type: Set_Data.SetMyRoom
// Assembly: Launcher, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 73CBB9FE-6439-4287-8A9B-92FF9F844B38
// Assembly location: C:\Users\Administrator\Downloads\2005 싱카 필요한것들\Launcher2005.exe

using System.IO;

#nullable disable
namespace Set_Data;

public static class SetMyRoom
{
  public static short MyRoom = 0;
  public static byte UseRoomPwd = 0;
  public static byte UseItemPwd = 0;
  public static string RoomPwd = "";
  public static string ItemPwd = "";
  public static short MyRoomKart1 = 0;
  public static short MyRoomKart2 = 0;

  public static void Save_SetMyRoom()
  {
    using (StreamWriter streamWriter = new StreamWriter(FileName.SetMyRoom_LoadFile + FileName.SetMyRoom_MyRoom + FileName.Extension, false))
      streamWriter.Write((int) SetMyRoom.MyRoom);
    using (StreamWriter streamWriter = new StreamWriter(FileName.SetMyRoom_LoadFile + FileName.SetMyRoom_UseRoomPwd + FileName.Extension, false))
      streamWriter.Write((int) SetMyRoom.UseRoomPwd);
    using (StreamWriter streamWriter = new StreamWriter(FileName.SetMyRoom_LoadFile + FileName.SetMyRoom_UseItemPwd + FileName.Extension, false))
      streamWriter.Write((int) SetMyRoom.UseItemPwd);
    using (StreamWriter streamWriter = new StreamWriter(FileName.SetMyRoom_LoadFile + FileName.SetMyRoom_RoomPwd + FileName.Extension, false))
      streamWriter.Write(SetMyRoom.RoomPwd);
    using (StreamWriter streamWriter = new StreamWriter(FileName.SetMyRoom_LoadFile + FileName.SetMyRoom_ItemPwd + FileName.Extension, false))
      streamWriter.Write(SetMyRoom.ItemPwd);
    using (StreamWriter streamWriter = new StreamWriter(FileName.SetMyRoom_LoadFile + FileName.SetMyRoom_MyRoomKart1 + FileName.Extension, false))
      streamWriter.Write((int) SetMyRoom.MyRoomKart1);
    using (StreamWriter streamWriter = new StreamWriter(FileName.SetMyRoom_LoadFile + FileName.SetMyRoom_MyRoomKart2 + FileName.Extension, false))
      streamWriter.Write((int) SetMyRoom.MyRoomKart2);
  }

  public static void Load_SetMyRoom()
  {
    string path1 = FileName.SetMyRoom_LoadFile + FileName.SetMyRoom_MyRoom + FileName.Extension;
    if (File.Exists(path1))
    {
      SetMyRoom.MyRoom = short.Parse(File.ReadAllText(path1));
    }
    else
    {
      using (StreamWriter streamWriter = new StreamWriter(path1, false))
        streamWriter.Write((int) SetMyRoom.MyRoom);
    }
    string path2 = FileName.SetMyRoom_LoadFile + FileName.SetMyRoom_UseRoomPwd + FileName.Extension;
    if (File.Exists(path2))
    {
      SetMyRoom.UseRoomPwd = byte.Parse(File.ReadAllText(path2));
    }
    else
    {
      using (StreamWriter streamWriter = new StreamWriter(path2, false))
        streamWriter.Write((int) SetMyRoom.UseRoomPwd);
    }
    string path3 = FileName.SetMyRoom_LoadFile + FileName.SetMyRoom_UseItemPwd + FileName.Extension;
    if (File.Exists(path3))
    {
      SetMyRoom.UseItemPwd = byte.Parse(File.ReadAllText(path3));
    }
    else
    {
      using (StreamWriter streamWriter = new StreamWriter(path3, false))
        streamWriter.Write((int) SetMyRoom.UseItemPwd);
    }
    string path4 = FileName.SetMyRoom_LoadFile + FileName.SetMyRoom_RoomPwd + FileName.Extension;
    if (File.Exists(path4))
    {
      SetMyRoom.RoomPwd = File.ReadAllText(path4);
    }
    else
    {
      using (StreamWriter streamWriter = new StreamWriter(path4, false))
        streamWriter.Write(SetMyRoom.RoomPwd);
    }
    string path5 = FileName.SetMyRoom_LoadFile + FileName.SetMyRoom_ItemPwd + FileName.Extension;
    if (File.Exists(path5))
    {
      SetMyRoom.ItemPwd = File.ReadAllText(path5);
    }
    else
    {
      using (StreamWriter streamWriter = new StreamWriter(path5, false))
        streamWriter.Write(SetMyRoom.ItemPwd);
    }
    string path6 = FileName.SetMyRoom_LoadFile + FileName.SetMyRoom_MyRoomKart1 + FileName.Extension;
    if (File.Exists(path6))
    {
      SetMyRoom.MyRoomKart1 = short.Parse(File.ReadAllText(path6));
    }
    else
    {
      using (StreamWriter streamWriter = new StreamWriter(path6, false))
        streamWriter.Write((int) SetMyRoom.MyRoomKart1);
    }
    string path7 = FileName.SetMyRoom_LoadFile + FileName.SetMyRoom_MyRoomKart2 + FileName.Extension;
    if (File.Exists(path7))
    {
      SetMyRoom.MyRoomKart2 = short.Parse(File.ReadAllText(path7));
    }
    else
    {
      using (StreamWriter streamWriter = new StreamWriter(path7, false))
        streamWriter.Write((int) SetMyRoom.MyRoomKart2);
    }
  }
}
