using System.ComponentModel.DataAnnotations;

namespace Core_Library_mgt.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; }

        [Required]
        [StringLength(50)]
        public string Author { get; set; }

        [StringLength(30)]
        public string Genre { get; set; }

        [Range(1000, 9999)]
        public int Year { get; set; }
        public ICollection<Book_Catalog> Book_Catalogs { get; set; }
    }

}
