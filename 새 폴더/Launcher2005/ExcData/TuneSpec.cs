// Decompiled with JetBrains decompiler
// Type: ExcData.TuneSpec
// Assembly: Launcher, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 73CBB9FE-6439-4287-8A9B-92FF9F844B38
// Assembly location: C:\Users\Administrator\Downloads\2005 싱카 필요한것들\Launcher2005.exe

#nullable disable
namespace ExcData;

public class TuneSpec
{
  public static float Tune_DragFactor;
  public static float Tune_ForwardAccelForce;
  public static float Tune_DriftEscapeForce;
  public static float Tune_CornerDrawFactor;
  public static float Tune_DriftMaxGauge;
  public static float Tune_NormalBoosterTime;
  public static float Tune_TeamBoosterTime;
  public static float Tune_TransAccelFactor;
  public static float Tune_StartBoosterTimeSpeed;

  public static void Reset_TuneSpec()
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
  }
}
