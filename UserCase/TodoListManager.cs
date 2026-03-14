using Entities;

namespace UserCase
{
    public class TodoListManager
    {
        private readonly ITodoItemRespository _repository;

        public TodoListManager(ITodoItemRespository repository)
        {
            _repository = repository;
        }

        public IEnumerable<TodoItem> GetTodoItems()
        {
            return _repository.GetItems();
        }

        public void AddTodoItem(TodoItem item)
        {
            _repository.Add(item);
        }

        public void MarkAsCompleted(int id)
        {
            var item = _repository.GetById(id);
            if (item != null)
            {
                item.IsCompleted = true;
                _repository.Update(item);
            }
        }

        public void Delete(int id)
        {
             _repository.Delete(id);
        }

        public void Update (TodoItem item)
        {
            _repository.Update(item);
        }
    }
}
