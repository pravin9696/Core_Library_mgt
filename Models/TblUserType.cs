using System.ComponentModel.DataAnnotations;

namespace Core_Library_mgt.Models
{
    public class TblUserType
    {
        [Key]
        public int UserTypeID { get; set; }

        public string UserTypeName { get; set; }
    }
}
