using System.ComponentModel.DataAnnotations;

namespace Core_Library_mgt.Models
{
    public class TblLogin
    {
        [Key]
        public int loginId { get; set; }
        public String UserName { get; set; }
        public String Password { get; set; }

        public ICollection<tblStudent> tblStudents { get; set; }
        public ICollection<TblLibrarian> tblLibrarians { get; set; }
    }
}
