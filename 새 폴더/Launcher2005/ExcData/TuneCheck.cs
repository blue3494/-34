// Decompiled with JetBrains decompiler
// Type: ExcData.TuneCheck
// Assembly: Launcher, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 73CBB9FE-6439-4287-8A9B-92FF9F844B38
// Assembly location: C:\Users\Administrator\Downloads\2005 싱카 필요한것들\Launcher2005.exe

using KartRider;

#nullable disable
namespace ExcData;

public class TuneCheck
{
  public static void TimeAttack_TuneCheck()
  {
    TuneSpec.Tune_DragFactor = 0.0f;
    TuneSpec.Tune_ForwardAccelForce = 0.0f;
    TuneSpec.Tune_DriftEscapeForce = 0.0f;
    TuneSpec.Tune_CornerDrawFactor = 0.0f;
    TuneSpec.Tune_DriftMaxGauge = 0.0f;
    TuneSpec.Tune_NormalBoosterTime = 0.0f;
    TuneSpec.Tune_TeamBoosterTime = 0.0f;
    TuneSpec.Tune_TransAccelFactor = 0.0f;
    TuneSpec.Tune_StartBoosterTimeSpeed = 0.0f;
    int num1;
    switch (StartGameData.Kart_id)
    {
      case 0:
        TuneSpec.Tune_DragFactor = 0.0f;
        TuneSpec.Tune_ForwardAccelForce = 0.0f;
        TuneSpec.Tune_DriftEscapeForce = 0.0f;
        TuneSpec.Tune_CornerDrawFactor = 0.0f;
        TuneSpec.Tune_DriftMaxGauge = 0.0f;
        TuneSpec.Tune_NormalBoosterTime = 0.0f;
        TuneSpec.Tune_TeamBoosterTime = 0.0f;
        TuneSpec.Tune_TransAccelFactor = 0.0f;
        TuneSpec.Tune_StartBoosterTimeSpeed = 0.0f;
        goto label_28;
      case 628:
      case 631:
        num1 = 1;
        break;
      default:
        num1 = StartGameData.Kart_id == (short) 637 ? 1 : 0;
        break;
    }
    if (num1 != 0)
    {
      switch (StartGameData.Kart_id)
      {
        case 628:
          TuneSpec.Tune_TransAccelFactor = 0.01f;
          TuneSpec.Tune_StartBoosterTimeSpeed = 400f;
          break;
        case 631:
          TuneSpec.Tune_TransAccelFactor = 0.018f;
          TuneSpec.Tune_StartBoosterTimeSpeed = 800f;
          TuneSpec.Tune_DragFactor = -0.0015f;
          break;
        case 637:
          TuneSpec.Tune_TransAccelFactor = 0.018f;
          TuneSpec.Tune_StartBoosterTimeSpeed = 800f;
          break;
      }
    }
    else
    {
      int num2;
      switch (StartGameData.Kart_id)
      {
        case 629:
        case 632:
          num2 = 1;
          break;
        case 633:
          TuneSpec.Tune_StartBoosterTimeSpeed = 800f;
          TuneSpec.Tune_DriftEscapeForce = 210f;
          TuneSpec.Tune_TransAccelFactor = 0.01f;
          goto label_28;
        default:
          num2 = StartGameData.Kart_id == (short) 638 ? 1 : 0;
          break;
      }
      if (num2 != 0)
      {
        switch (StartGameData.Kart_id)
        {
          case 629:
            TuneSpec.Tune_NormalBoosterTime = 120f;
            TuneSpec.Tune_DriftMaxGauge = -140f;
            break;
          case 632:
            TuneSpec.Tune_NormalBoosterTime = 190f;
            TuneSpec.Tune_DriftMaxGauge = -200f;
            TuneSpec.Tune_TransAccelFactor = 0.01f;
            break;
          case 638:
            TuneSpec.Tune_NormalBoosterTime = 190f;
            TuneSpec.Tune_DriftMaxGauge = -200f;
            break;
        }
      }
      else if (Program.UseKartTune)
      {
        if (StartGameData.Kart_id == (short) 597)
        {
          TuneSpec.Tune_DragFactor = -0.0022f;
          TuneSpec.Tune_ForwardAccelForce = 3.5f;
          TuneSpec.Tune_CornerDrawFactor = 1f / 500f;
        }
        else if (StartGameData.Kart_id <= (short) 70 || StartGameData.Kart_id == (short) 232 || StartGameData.Kart_id == (short) 464)
        {
          TuneSpec.Tune_NormalBoosterTime = 190f;
          TuneSpec.Tune_DriftMaxGauge = -200f;
          TuneSpec.Tune_ForwardAccelForce = 3.5f;
        }
        else if (StartGameData.Kart_id == (short) 82 || StartGameData.Kart_id == (short) 95 || StartGameData.Kart_id == (short) 101 || StartGameData.Kart_id == (short) 103 || StartGameData.Kart_id == (short) 111 || StartGameData.Kart_id == (short) 114 || StartGameData.Kart_id == (short) 117 || StartGameData.Kart_id == (short) 210 || StartGameData.Kart_id == (short) 219 || StartGameData.Kart_id == (short) 220 || StartGameData.Kart_id == (short) 265 || StartGameData.Kart_id == (short) 285 || StartGameData.Kart_id == (short) 292 || StartGameData.Kart_id == (short) 358 || StartGameData.Kart_id == (short) 420 || StartGameData.Kart_id == (short) 501)
        {
          TuneSpec.Tune_NormalBoosterTime = 190f;
          TuneSpec.Tune_TransAccelFactor = 0.018f;
          TuneSpec.Tune_DriftEscapeForce = 210f;
        }
        else
        {
          TuneSpec.Tune_StartBoosterTimeSpeed = 800f;
          TuneSpec.Tune_TransAccelFactor = 0.018f;
          TuneSpec.Tune_DriftEscapeForce = 210f;
        }
      }
    }
label_28:
    PlantCheck.Start_PlantCheck();
  }
}
