using System.Threading;

namespace LFQueue;

/// <summary>
/// 
/// </summary>
/// <typeparam name="T"></typeparam>
public class LFQueue<T>
{
    /// <summary>
    ///
    /// </summary>
    internal LFQueueItem head;

    /// <summary>
    /// 
    /// </summary>
    internal LFQueueItem tail;

    /// <summary>
    ///
    /// </summary>
    public LFQueue()
    {
        var sentinel = new LFQueueItem(null);

        this.head = this.tail = sentinel;
    }

    /// <summary>
    ///
    /// </summary>
    /// <param name="data"></param>
    public void Enqueue(T? data)
    {
        LFQueueItem oldTail;

        LFQueueItem? oldNext;

        LFQueueItem newItem = new LFQueueItem<T>(data);

        while (true)
        {
            oldTail = this.tail;

            oldNext = oldTail.next;

            Thread.MemoryBarrier();

            if (oldNext is null)
            {
                if (Interlocked.CompareExchange(ref this.tail.next, newItem, null) == null)
                {
                    break;
                }
            }
            else
            {
                Interlocked.CompareExchange(ref this.tail, oldNext, oldTail);

                continue;
            }
        }

        Interlocked.CompareExchange(ref this.tail, newItem, oldTail);
    }

    /// <summary>
    ///
    /// </summary>
    /// <param name="data"></param>
    /// <returns></returns>
    public bool TryDuqueue(out T? data)
    {
        LFQueueItem oldHead;

        LFQueueItem oldTail;

        LFQueueItem? oldNext;

        do
        {
            oldHead = this.head!;

            oldTail = this.tail;

            oldNext = oldHead!.next;

            Thread.MemoryBarrier();

            if (oldHead == oldTail)
            {
                // Lagging tail. Fix it.
                if (oldNext is not null)
                {
                    Interlocked.CompareExchange(ref this.tail, oldNext, oldTail);

                    continue;
                }

                data = default;

                return false;
            }
        }
        while (Interlocked.CompareExchange(ref this.head!, oldNext, oldHead) != oldHead);

        var oldNextTyped = (LFQueueItem<T>)oldNext!;

        data = oldNextTyped.Data;

        oldNextTyped.Data = default;

        oldHead.next = null;

        return true;
    }
}
