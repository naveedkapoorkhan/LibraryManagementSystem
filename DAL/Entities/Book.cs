using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Entities
{
    public class Book
    {

        [Key]  // Primary Key
        public int BookId { get; set; }

        [Required]
        [MaxLength(150)]
        public string Title { get; set; }
                
        [Range(0, 10000)]
        public int Price { get; set; }

        public int PublicationYear { get; set; }

        // Foreign Key to Author
        [ForeignKey("Author")]
        public int AuthorId { get; set; }

        // Navigation Property
        public Author Author { get; set; }
    }
}
