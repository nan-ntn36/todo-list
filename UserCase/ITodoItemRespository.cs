using Entities;


namespace UserCase
{
    public interface ITodoItemRespository
    {
        public IEnumerable<TodoItem> GetItems();

        public void Update(TodoItem item);
        TodoItem? GetById(int id);

        void Delete(int id);
        void Add(TodoItem item);
    }
}
