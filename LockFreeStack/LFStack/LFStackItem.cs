namespace LFStack;

/// <summary>
///
/// </summary>
internal class LFStackItem
{
    /// <summary>
    ///
    /// </summary>
    private readonly LFStackItem? next;

    /// <summary>
    ///
    /// </summary>
    /// <param name="next"></param>
    public LFStackItem(LFStackItem? next)
    {
        this.next = next;
    }

    /// <summary>
    ///
    /// </summary>
    public LFStackItem? Next => this.next;
}

/// <summary>
///
/// </summary>
/// <typeparam name="T"></typeparam>
internal sealed class LFStackItem<T> : LFStackItem
{
    /// <summary>
    ///
    /// </summary>
    private readonly T? data;

    /// <summary>
    ///
    /// </summary>
    /// <param name="data"></param>
    /// <param name="next"></param>
    public LFStackItem(T? data, LFStackItem? next)
        : base(next)
    {
        this.data = data;
    }

    /// <summary>
    ///
    /// </summary>
    public T? Data => this.data;
}
