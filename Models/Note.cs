using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NotesApi.Models
{
    public class Note
    {
        public int Id {get;set;}
        [Required]
        [MaxLength(50)]

        public string Title{get; set;} = string.Empty;

        public string Content{get; set;} = string.Empty;

        public DateTime CreatedAt{get; set;} = DateTime.UtcNow;

        public DateTime? UpdatedAt {get; set;}

        [ForeignKey(nameof(User))]
        public int UserId {get; set;}

        public User? User {get; set;}
    }
}
