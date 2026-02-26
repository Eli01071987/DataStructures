using LFQueue;

namespace LFQueueUnitTests;

public sealed class LFQueueUnitTests
{
    [Fact]
    public void Enqueue_NotEnqueueAnyItem_HeadAndTailShouldBeNull()
    {
        // Arrage
        var queue = new LFQueue<int>();

        // Act

        // Assert
        Assert.Equal(queue.head, queue.tail);
    }

    [Fact]
    public void Enqueue_EnqueueSingleItem_ItemShouldBeAdded()
    {
        // Arrage
        var queue = new LFQueue<int>();

        // Act
        queue.Enqueue(1);

        // Assert
        Assert.Equal(queue.tail, queue.head.next);

        Assert.Equal(1, ((LFQueueItem<int>)queue.tail).Data);
    }

    [Fact]
    public void Enqueue_EnqueueSomeItems_ItemShouldBeStoredInTheOrderOfAddition()
    {
        // Arrage
        var queue = new LFQueue<int>();

        // Act
        queue.Enqueue(1);

        queue.Enqueue(2);

        // Assert
        Assert.Equal(1, ((LFQueueItem<int>)queue.head.next!).Data);

        Assert.Equal(2, ((LFQueueItem<int>)queue.head.next.next!).Data);
    }

    [Fact]
    public void TryDuqueue_TryDuqueueFromEmptyQueue_ShouldReturnFalse()
    {
        // Arrage
        var queue = new LFQueue<int?>();

        // Act
        var isSucceeded = queue.TryDuqueue(out int? item);

        // Assert
        Assert.False(isSucceeded);

        Assert.Null(item);
    }

    [Fact]
    public void TryDuqueue_TryDuqueueSingleItemFromQueue_ShouldReturnTrueAnItem()
    {
        // Arrage
        var queue = new LFQueue<int>();

        queue.Enqueue(1);

        // Act
        var isSucceeded = queue.TryDuqueue(out int item);

        // Assert
        Assert.True(isSucceeded);

        Assert.Equal(1, item);
    }
}