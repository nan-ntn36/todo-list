using Entities;
using UserCase;
using Intratructure;

namespace TestProject
{
    public class UnitTest1
    {
        [Fact]
        public void CreateTodoItemAndSetCompleted()
        {
            // Arrange
            var mockRepo = new InmemoryTodoItemRepository();
            var todoListManager = new TodoListManager(mockRepo);
            var todoItem = new TodoItem { Id = 1, Text = "Test 1" };

            todoListManager.AddTodoItem(todoItem);
            todoListManager.MarkAsCompleted(1);

            Assert.True(todoListManager.GetTodoItems().First().IsCompleted);
        }

    }
}
