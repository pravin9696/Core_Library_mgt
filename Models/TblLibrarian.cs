using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core_Library_mgt.Models
{
    public class TblLibrarian
    {
        [Key]
        [Column(Order =1)]
        public int Lib_id { get; set; }
        [Required]
        public String Lib_name { get; set; }
        [Required]
        [Column(TypeName = "numeric(12)")]
        public int Contact { get; set; }
        [DefaultValue(false)]
        public bool isActive { get; set; }
        [ForeignKey("loginId")]
        public int loginId { get; set; }
        public virtual TblLogin? Login { get; set; }

    }
}
