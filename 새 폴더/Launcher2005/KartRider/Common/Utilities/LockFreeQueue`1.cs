// Decompiled with JetBrains decompiler
// Type: KartRider.Common.Utilities.LockFreeQueue`1
// Assembly: Launcher, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 73CBB9FE-6439-4287-8A9B-92FF9F844B38
// Assembly location: C:\Users\Administrator\Downloads\2005 싱카 필요한것들\Launcher2005.exe

using System.Threading;

#nullable disable
namespace KartRider.Common.Utilities;

public sealed class LockFreeQueue<T> where T : class
{
  private LockFreeQueue<T>.SingleLinkNode mHead;
  private LockFreeQueue<T>.SingleLinkNode mTail;

  public T Next => this.mHead.Next != null ? this.mHead.Next.Item : default (T);

  public LockFreeQueue()
  {
    this.mHead = new LockFreeQueue<T>.SingleLinkNode();
    this.mTail = this.mHead;
  }

  private static bool CompareAndExchange(
    ref LockFreeQueue<T>.SingleLinkNode pLocation,
    LockFreeQueue<T>.SingleLinkNode pComparand,
    LockFreeQueue<T>.SingleLinkNode pNewValue)
  {
    return pComparand == Interlocked.CompareExchange<LockFreeQueue<T>.SingleLinkNode>(ref pLocation, pNewValue, pComparand);
  }

  public bool Dequeue(out T pItem)
  {
    pItem = default (T);
    bool flag1 = false;
    while (true)
    {
      if (!flag1)
      {
        LockFreeQueue<T>.SingleLinkNode mHead = this.mHead;
        LockFreeQueue<T>.SingleLinkNode mTail = this.mTail;
        LockFreeQueue<T>.SingleLinkNode next = mHead.Next;
        if (mHead == this.mHead)
        {
          if (mHead != mTail)
          {
            pItem = next.Item;
            flag1 = LockFreeQueue<T>.CompareAndExchange(ref this.mHead, mHead, next);
          }
          else if (next != null)
            LockFreeQueue<T>.CompareAndExchange(ref this.mTail, mTail, next);
          else
            break;
        }
      }
      else
        goto label_10;
    }
    bool flag2 = false;
    goto label_11;
label_10:
    flag2 = true;
label_11:
    return flag2;
  }

  public T Dequeue()
  {
    T pItem;
    this.Dequeue(out pItem);
    return pItem;
  }

  public void Enqueue(T pItem)
  {
    LockFreeQueue<T>.SingleLinkNode pComparand = (LockFreeQueue<T>.SingleLinkNode) null;
    LockFreeQueue<T>.SingleLinkNode pNewValue = new LockFreeQueue<T>.SingleLinkNode()
    {
      Item = pItem
    };
    bool flag = false;
    while (!flag)
    {
      pComparand = this.mTail;
      LockFreeQueue<T>.SingleLinkNode next = pComparand.Next;
      if (this.mTail == pComparand)
      {
        if (next != null)
          LockFreeQueue<T>.CompareAndExchange(ref this.mTail, pComparand, next);
        else
          flag = LockFreeQueue<T>.CompareAndExchange(ref this.mTail.Next, (LockFreeQueue<T>.SingleLinkNode) null, pNewValue);
      }
    }
    LockFreeQueue<T>.CompareAndExchange(ref this.mTail, pComparand, pNewValue);
  }

  private class SingleLinkNode
  {
    public LockFreeQueue<T>.SingleLinkNode Next;
    public T Item;
  }
}
