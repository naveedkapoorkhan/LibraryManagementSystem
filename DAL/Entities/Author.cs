using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Entities
{
    public class Author
    {

        [Key]  // Marks as Primary Key
        public int AuthorId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [EmailAddress]
        [MaxLength(150)]
        public string Email { get; set; }

        [MaxLength(50)]
        public string Country { get; set; }

        // Navigation Property → One Author can have many Books
        public ICollection<Book> BookList { get; set; } 
    }
}
