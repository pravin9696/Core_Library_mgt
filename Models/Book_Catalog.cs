using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core_Library_mgt.Models
{
    public class Book_Catalog
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("StudId")]
        public int StudId { get; set; }
        public virtual tblStudent? Student { get; set; }

        [ForeignKey("Id")]
        public int Book_id { get; set; }
        public virtual Book? Book { get; set; }
        [Column(TypeName = "date")]
        public DateTime IssueDate { get; set; }
        [Column(TypeName = "date")]
        public DateTime ReturnDate { get; set; }
        public int Penalty_Amount { get; set; } = 0;
       
    }
}
