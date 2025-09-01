using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CoreLibrarymgt.Migrations
{
    /// <inheritdoc />
    public partial class tblBookcatalogAdd : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Book_Catalogs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudId = table.Column<int>(type: "int", nullable: false),
                    StudentStudId = table.Column<int>(type: "int", nullable: true),
                    Bookid = table.Column<int>(name: "Book_id", type: "int", nullable: false),
                    BookId = table.Column<int>(type: "int", nullable: true),
                    IssueDate = table.Column<DateTime>(type: "date", nullable: false),
                    ReturnDate = table.Column<DateTime>(type: "date", nullable: false),
                    PenaltyAmount = table.Column<int>(name: "Penalty_Amount", type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Book_Catalogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Book_Catalogs_Books_BookId",
                        column: x => x.BookId,
                        principalTable: "Books",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Book_Catalogs_TblStudents_StudentStudId",
                        column: x => x.StudentStudId,
                        principalTable: "TblStudents",
                        principalColumn: "StudId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Book_Catalogs_BookId",
                table: "Book_Catalogs",
                column: "BookId");

            migrationBuilder.CreateIndex(
                name: "IX_Book_Catalogs_StudentStudId",
                table: "Book_Catalogs",
                column: "StudentStudId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Book_Catalogs");
        }
    }
}
