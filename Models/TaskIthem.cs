using System;
using System.ComponentModel.DataAnnotations;

namespace TaskPlanner.Models
{
    public class TaskItem
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Название задачи обязательно")]
        [Display(Name = "Название")]
        [StringLength(100, ErrorMessage = "Название не может превышать 100 символов")]
        public string? Title { get; set; }

        [Display(Name = "Описание")]
        [StringLength(500, ErrorMessage = "Описание не может превышать 500 символов")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Срок выполнения обязателен")]
        [Display(Name = "Срок выполнения")]
        public DateTime DueDate { get; set; }

        [Display(Name = "Дата создания")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [Display(Name = "Выполнена")]
        public bool IsCompleted { get; set; } = false;

        [Display(Name = "Уведомление отправлено")]
        public bool NotificationSent { get; set; } = false;
    }
}