using System.ComponentModel.DataAnnotations;

namespace Core_Library_mgt.Models
{
    public class TblDept
    {
        [Key]
        public int DeptId { get; set; }
        [Required]
        public String DeptName { get; set; }
    }
   
}
