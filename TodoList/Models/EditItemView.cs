namespace TodoList.Models
{
    public class EditItemViewModel
    {
        public int Id { get; set; }
        public string Text { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }
    }
}
