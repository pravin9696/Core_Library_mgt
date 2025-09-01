using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core_Library_mgt.Models
{
    public class tblStudent
    {
        [Key]
        
        public int StudId { get; set; }
        [Required]
        [Column("StudentName",TypeName ="varchar(50)")]
        public String Name { get; set; }
        [Column(Order =1)]
        public int Lib_id_no { get; set; }

        [Column("Contact",TypeName="numeric(12)")]
        public long Contact { get; set; }

        public bool isActive { get; set; } = false;
        [ForeignKey("DeptId")]
        public int DeptId { get; set; }
       
        public virtual TblDept? Dept { get; set; }
        [ForeignKey("loginId")]
        public int loginId { get; set; }
        public virtual TblLogin? Login { get; set; }
        public ICollection<Book_Catalog> Book_Catalogs { get; set; }
    }
}
