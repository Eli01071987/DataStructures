namespace LFQueue;

/// <summary>
/// 
/// </summary>
internal class LFQueueItem
{
    /// <summary>
    ///
    /// </summary>
    internal LFQueueItem? next;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="next"></param>
    internal LFQueueItem(LFQueueItem? next)
    {
        this.next = next;
    }
}

/// <summary>
///
/// </summary>
/// <typeparam name="T"></typeparam>
internal sealed class LFQueueItem<T> : LFQueueItem
{
    /// <summary>
    ///
    /// </summary>
    /// <param name="data"></param>
    internal LFQueueItem(T? data)
        : base(null)
    {
        this.Data = data;
    }

    /// <summary>
    ///
    /// </summary>
    internal T? Data { get; set; }
}
