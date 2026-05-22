using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaskManagement.Models
{
    [Table("taskItems")]
    public class TaskItems
    {
        [Key]
        [Column("id")]
        public int Id { get; private set; }
        [Required]
        [Column("title")]
        public string Title { get; private set; }
        [Column("description")]
        public string? Description { get; private set; }
        [Required]
        [Column("isCompleted")]
        public bool IsCompleted { get; private set; }
        [Required]
        [Column("createdAt")]
        public DateTime CreatedAt { get; private set; }

        private TaskItems() { }

        public TaskItems(string title, string? description)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Tên công việc không được để trống!");

            Title = title;
            Description = description;
            IsCompleted = false; 
            CreatedAt = DateTime.UtcNow;
        }

        public void MarkAsCompleted()
        {
            if (IsCompleted) return;
            IsCompleted = true;
        }

        public void UpdateInfo(string newTitle, string? newDescription)
        {
            if (string.IsNullOrWhiteSpace(newTitle))
                throw new ArgumentException("Tên công việc không hợp lệ!");

            Title = newTitle;
            Description = newDescription;
        }
    }
}
