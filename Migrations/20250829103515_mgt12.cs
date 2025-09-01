using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CoreLibrarymgt.Migrations
{
    /// <inheritdoc />
    public partial class mgt12 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TblDepts",
                columns: table => new
                {
                    DeptId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DeptName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblDepts", x => x.DeptId);
                });

            migrationBuilder.CreateTable(
                name: "TblLogins",
                columns: table => new
                {
                    loginId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblLogins", x => x.loginId);
                });

            migrationBuilder.CreateTable(
                name: "TblLibrarians",
                columns: table => new
                {
                    Libid = table.Column<int>(name: "Lib_id", type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Libname = table.Column<string>(name: "Lib_name", type: "nvarchar(max)", nullable: false),
                    Contact = table.Column<decimal>(type: "numeric(12,0)", nullable: false),
                    isActive = table.Column<bool>(type: "bit", nullable: false),
                    loginId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblLibrarians", x => x.Libid);
                    table.ForeignKey(
                        name: "FK_TblLibrarians_TblLogins_loginId",
                        column: x => x.loginId,
                        principalTable: "TblLogins",
                        principalColumn: "loginId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TblStudents",
                columns: table => new
                {
                    Libidno = table.Column<int>(name: "Lib_id_no", type: "int", nullable: false),
                    StudId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentName = table.Column<string>(type: "varchar(50)", nullable: false),
                    Contact = table.Column<decimal>(type: "numeric(12,0)", nullable: false),
                    isActive = table.Column<bool>(type: "bit", nullable: false),
                    DeptId = table.Column<int>(type: "int", nullable: false),
                    loginId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TblStudents", x => x.StudId);
                    table.ForeignKey(
                        name: "FK_TblStudents_TblDepts_DeptId",
                        column: x => x.DeptId,
                        principalTable: "TblDepts",
                        principalColumn: "DeptId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TblStudents_TblLogins_loginId",
                        column: x => x.loginId,
                        principalTable: "TblLogins",
                        principalColumn: "loginId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TblLibrarians_loginId",
                table: "TblLibrarians",
                column: "loginId");

            migrationBuilder.CreateIndex(
                name: "IX_TblStudents_DeptId",
                table: "TblStudents",
                column: "DeptId");

            migrationBuilder.CreateIndex(
                name: "IX_TblStudents_loginId",
                table: "TblStudents",
                column: "loginId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TblLibrarians");

            migrationBuilder.DropTable(
                name: "TblStudents");

            migrationBuilder.DropTable(
                name: "TblDepts");

            migrationBuilder.DropTable(
                name: "TblLogins");
        }
    }
}
