using Microsoft.EntityFrameworkCore;

namespace Core_Library_mgt.Models
{
    public class LibraryDBContext:DbContext
    {
        public LibraryDBContext(DbContextOptions<LibraryDBContext> options):base(options)
        {

        }
        public DbSet<TblDept> TblDepts { get; set; }
        public DbSet<tblStudent> TblStudents { get; set; }
        public DbSet<TblLibrarian> TblLibrarians { get; set; }
        public DbSet<TblLogin> TblLogins { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Book_Catalog> Book_Catalogs { get; set; }
    }
}
