using System.ComponentModel.DataAnnotations;

namespace CloudBackend.Models
{
    public class CloudTask
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Nazwa zadania jest wymagana")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Nazwa musi mieć od 3 do 100 znaków")]
        public string Name { get; set; } = string.Empty;

        public bool IsCompleted { get; set; }
    }
}   