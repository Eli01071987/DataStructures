using System.Threading;

namespace LFStack;

public class LFStack<T>
{
    /// <summary>
    ///
    /// </summary>
    internal LFStackItem? head = null;

    /// <summary>
    ///
    /// </summary>
    /// <param name="item"></param>
    public void Push(T item)
    {
        LFStackItem? oldHead;

        LFStackItem<T> newItem;

        do
        {
            oldHead = head;

            newItem = new(item, oldHead);
        }
        while (Interlocked.CompareExchange(ref this.head, newItem, oldHead) != oldHead);
    }

    /// <summary>
    ///
    /// </summary>
    /// <param name="item"></param>
    /// <returns></returns>
    public bool TryPop(out T? item)
    {
        LFStackItem? oldHead;

        do
        {
            oldHead = this.head;

            if (oldHead is null)
            {
                item = default;

                return false;
            }
        }
        while (Interlocked.CompareExchange(ref this.head, oldHead!.Next, oldHead) != oldHead);

        item = ((LFStackItem<T>)oldHead).Data;

        return true;
    }
}
