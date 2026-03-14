
using Intratructure.Data;
using UserCase;
using Entities;

namespace Intratructure
{
    public class EfTodoItemResponsitory : ITodoItemRespository
    {
        private readonly AppDbContext _context;
        public EfTodoItemResponsitory(AppDbContext context)
        {
            _context = context;
        }
        public void Add(TodoItem item)
        {
            _context.TodoItems.Add(item);
            _context.SaveChanges();
        }
        public void Delete(int id)
        {
            var item = _context.TodoItems.Find(id);
            if (item != null)
            {
                _context.TodoItems.Remove(item);
                _context.SaveChanges();
            }
        }
        public TodoItem? GetById(int id)
        {
            return _context.TodoItems.Find(id);
        }
        public IEnumerable<TodoItem> GetItems()
        {
            return _context.TodoItems.ToList();
        }
        public void Update(TodoItem item)
        {
            var existingItem = _context.TodoItems.Find(item.Id);
            if (existingItem != null)
            {
                existingItem.Text = item.Text;
                existingItem.IsCompleted = item.IsCompleted;
                _context.SaveChanges();
            }
        }
    }
}
