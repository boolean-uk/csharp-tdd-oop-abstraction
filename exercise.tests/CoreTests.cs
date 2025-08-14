using exercise.main;

namespace exercise.tests;

[TestFixture]
public class CoreTests
{
    [Test]
    public void TodoItemHasDate()
    {
        TodoItem todoItem = new TodoItem("Test Title", "Test Detail", "Pending");
        Assert.That(todoItem.CreatedAt, Is.Not.EqualTo(default(DateTime)));

    }

    [Test]
    public void TodoItemTimeCreatedCannotBeChanged()
    {
        TodoItem todoItem = new TodoItem("Test Title", "Test Detail", "Pending");
        DateTime initialCreatedAt = todoItem.CreatedAt;

        // Simulate passage of time
        System.Threading.Thread.Sleep(10);

        // The value should remain unchanged
        Assert.That(todoItem.CreatedAt, Is.EqualTo(initialCreatedAt));
    }
}