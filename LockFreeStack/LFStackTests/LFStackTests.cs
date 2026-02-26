using LFStack;
using System.Threading;
using Xunit;

namespace LFStackTests;

public sealed class LFStackTests
{
    [Fact]
    public void Push_PushSingleItem_ItemShouldBePushed()
    {
        // Arrange
        LFStack<int> lfStack = new();

        // Act
        lfStack.Push(1);

        // Accert
        Assert.NotNull(lfStack.head);

        Assert.Equal(1, ((LFStackItem<int>)lfStack.head).Data);
    }

    [Fact]
    public void Push_PushSomeItems_ShouldBeInStackInReverseOrder()
    {
        // Arrange
        LFStack<int> lfStack = new();

        // Act
        lfStack.Push(1);

        lfStack.Push(2);

        lfStack.Push(3);

        // Accert
        Assert.Equal(3, ((LFStackItem<int>)lfStack.head).Data);

        Assert.Equal(2, ((LFStackItem<int>)lfStack.head.Next).Data);

        Assert.Equal(1, ((LFStackItem<int>)lfStack.head.Next.Next).Data);
    }

    [Fact]
    public void TryPop_PopFromEmptyStack_ShouldReturnFalse()
    {
        // Arrange
        LFStack<int?> lfStack = new();

        // Act
        bool isPopped = lfStack.TryPop(out int? value);

        // Accert
        Assert.False(isPopped);
        Assert.Null(value);
    }

    [Fact]
    public void TryPop_PopFromNotEmptyStack_ShouldReturnTrue()
    {
        // Arrange
        LFStack<int?> lfStack = new();

        lfStack.Push(1);

        // Act
        bool isPopped = lfStack.TryPop(out int? value);

        // Accert
        Assert.True(isPopped);

        Assert.Equal(1, value);
    }

    [Fact]
    public void TryPop_PopSomeItems_OrderOfDataGotShouldBeReversed()
    {
        // Arrange
        LFStack<int?> lfStack = new();

        lfStack.Push(1);

        lfStack.Push(2);

        lfStack.Push(3);

        // Act
        bool isPopped1 = lfStack.TryPop(out int? value1);

        bool isPopped2 = lfStack.TryPop(out int? value2);

        bool isPopped3 = lfStack.TryPop(out int? value3);

        // Accert
        Assert.True(isPopped1);

        Assert.True(isPopped2);

        Assert.True(isPopped3);

        Assert.Equal(3, value1);

        Assert.Equal(2, value2);

        Assert.Equal(1, value3);
    }

    [Fact]
    public void TryPop_TwoConcurentThreadsFirstStartsAndFinishesFirst_SecondThredDoesntGetValue()
    {
        // Arrange
        LFStack<int?> lfStack = new();

        lfStack.Push(1);

        bool isPopped1 = false;

        bool isPopped2 = false;

        int? value1 = null;

        int? value2 = null;

        var firstThread = new Thread(_ => isPopped1 = lfStack.TryPop(out value1));

        var secondThread = new Thread(_ =>
        {
            Thread.Sleep(0);

            isPopped2 = lfStack.TryPop(out value2);
        });

        // Act
        firstThread.Start();

        secondThread.Start();

        firstThread.Join();

        secondThread.Join();

        // Accert
        Assert.True(isPopped1);

        Assert.False(isPopped2);

        Assert.Equal(1, value1);

        Assert.Null(value2);
    }

    [Fact]
    public void TryPop_TwoConcurentThreadsFirstStartsFirstButFinishesLast_FirstThredDoesntGetValue()
    {
        // Arrange
        LFStack<int?> lfStack = new();

        lfStack.Push(1);

        bool isPopped1 = false;

        bool isPopped2 = false;

        int? value1 = null;

        int? value2 = null;

        var firstThread = new Thread(
            _ =>
            {
                Thread.Sleep(1);

                isPopped1 = lfStack.TryPop(out value1);
            });

        var secondThread = new Thread(_ => isPopped2 = lfStack.TryPop(out value2));

        // Act
        firstThread.Start();

        secondThread.Start();

        firstThread.Join();

        secondThread.Join();

        // Accert
        Assert.False(isPopped1);

        Assert.True(isPopped2);

        Assert.Null(value1);

        Assert.Equal(1, value2);
    }
}
