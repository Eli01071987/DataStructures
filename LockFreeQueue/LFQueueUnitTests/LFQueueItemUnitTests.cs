using LFQueue;

namespace LFQueueUnitTests;

/// <summary>
///
/// </summary>
public sealed class LFQueueItemUnitTests
{
    [Fact]
    public void LFQueueItemUnitTests_NoSetNextItem_NextItemShouldNotBeSet()
    {
        // Arrage
        var item = new LFQueueItem(null);

        // Act

        // Assert
        Assert.Null(item.next);
    }

    [Fact]
    public void LFQueueItemUnitTests_SetNextItem_NextItemShouldBeSet()
    {
        // Arrage
        var nextItem = new LFQueueItem(null);

        var item = new LFQueueItem(null);

        // Act
        item.next = nextItem;

        // Assert
        Assert.Equal(nextItem, item.next);
    }

    [Fact]
    public void FQueueItemUnitTests_CreateItemWithData_ItemWithDataShouldBeCreated()
    {
        // Arrage
        var nextItem = new LFQueueItem<int>(1);

        // Act

        // Assert
        Assert.Equal(1, nextItem.Data);
    }
    
}