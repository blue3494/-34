// Decompiled with JetBrains decompiler
// Type: KartRider.FlyingPet
// Assembly: Launcher, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 73CBB9FE-6439-4287-8A9B-92FF9F844B38
// Assembly location: C:\Users\Administrator\Downloads\2005 싱카 필요한것들\Launcher2005.exe

using KartSpec;

#nullable disable
namespace KartRider;

public class FlyingPet
{
  public static float DragFactor;
  public static float ForwardAccelForce;
  public static float DriftEscapeForce;
  public static float CornerDrawFactor;
  public static float NormalBoosterTime;
  public static float ItemBoosterTime;
  public static float TeamBoosterTime;
  public static float StartForwardAccelForceItem;
  public static float StartForwardAccelForceSpeed;

  public static void FlyingPet_Spec()
  {
    if (StartGameData.FlyingPet_id == (short) 1 || StartGameData.FlyingPet_id == (short) 2 || StartGameData.FlyingPet_id == (short) 3 || StartGameData.FlyingPet_id == (short) 4 || StartGameData.FlyingPet_id == (short) 5)
    {
      FlyingPet.DragFactor = 0.0f;
      FlyingPet.ForwardAccelForce = 0.0f;
      FlyingPet.DriftEscapeForce = 0.0f;
      FlyingPet.CornerDrawFactor = 0.0f;
      FlyingPet.NormalBoosterTime = 0.0f;
      FlyingPet.ItemBoosterTime = 0.0f;
      FlyingPet.TeamBoosterTime = 0.0f;
      FlyingPet.StartForwardAccelForceItem = 800f;
      FlyingPet.StartForwardAccelForceSpeed = 800f;
    }
    else
    {
      int num1;
      switch (StartGameData.FlyingPet_id)
      {
        case 6:
          FlyingPet.DragFactor = 0.0f;
          FlyingPet.ForwardAccelForce = 0.0f;
          FlyingPet.DriftEscapeForce = 0.0f;
          FlyingPet.CornerDrawFactor = 0.0f;
          FlyingPet.NormalBoosterTime = 0.0f;
          FlyingPet.ItemBoosterTime = 0.0f;
          FlyingPet.TeamBoosterTime = 0.0f;
          FlyingPet.StartForwardAccelForceItem = 1300f;
          FlyingPet.StartForwardAccelForceSpeed = 1300f;
          goto label_18;
        case 7:
        case 8:
        case 9:
        case 10:
          num1 = 1;
          break;
        default:
          num1 = StartGameData.FlyingPet_id == (short) 11 ? 1 : 0;
          break;
      }
      if (num1 != 0)
      {
        FlyingPet.DragFactor = 0.0f;
        FlyingPet.ForwardAccelForce = 0.0f;
        FlyingPet.DriftEscapeForce = 100f;
        FlyingPet.CornerDrawFactor = 0.0f;
        FlyingPet.NormalBoosterTime = 0.0f;
        FlyingPet.ItemBoosterTime = 0.0f;
        FlyingPet.TeamBoosterTime = 0.0f;
        FlyingPet.StartForwardAccelForceItem = 0.0f;
        FlyingPet.StartForwardAccelForceSpeed = 0.0f;
      }
      else
      {
        int num2;
        switch (StartGameData.FlyingPet_id)
        {
          case 12:
            FlyingPet.DragFactor = 0.0f;
            FlyingPet.ForwardAccelForce = 0.0f;
            FlyingPet.DriftEscapeForce = 200f;
            FlyingPet.CornerDrawFactor = 0.0f;
            FlyingPet.NormalBoosterTime = 0.0f;
            FlyingPet.ItemBoosterTime = 0.0f;
            FlyingPet.TeamBoosterTime = 0.0f;
            FlyingPet.StartForwardAccelForceItem = 0.0f;
            FlyingPet.StartForwardAccelForceSpeed = 0.0f;
            goto label_18;
          case 13:
          case 14:
          case 15:
          case 16 /*0x10*/:
            num2 = 1;
            break;
          default:
            num2 = StartGameData.FlyingPet_id == (short) 17 ? 1 : 0;
            break;
        }
        if (num2 != 0)
        {
          FlyingPet.DragFactor = 0.0f;
          FlyingPet.ForwardAccelForce = 0.0f;
          FlyingPet.DriftEscapeForce = 0.0f;
          FlyingPet.CornerDrawFactor = 0.0f;
          FlyingPet.NormalBoosterTime = 0.0f;
          FlyingPet.ItemBoosterTime = 0.0f;
          FlyingPet.TeamBoosterTime = 0.0f;
          FlyingPet.StartForwardAccelForceItem = 800f;
          FlyingPet.StartForwardAccelForceSpeed = 800f;
        }
        else if (StartGameData.FlyingPet_id == (short) 18)
        {
          FlyingPet.DragFactor = 0.0f;
          FlyingPet.ForwardAccelForce = 0.0f;
          FlyingPet.DriftEscapeForce = 0.0f;
          FlyingPet.CornerDrawFactor = 0.0f;
          FlyingPet.NormalBoosterTime = 0.0f;
          FlyingPet.ItemBoosterTime = 0.0f;
          FlyingPet.TeamBoosterTime = 0.0f;
          FlyingPet.StartForwardAccelForceItem = 1300f;
          FlyingPet.StartForwardAccelForceSpeed = 1300f;
        }
      }
    }
label_18:
    KartSpec_kr.KartSpec();
  }
}
