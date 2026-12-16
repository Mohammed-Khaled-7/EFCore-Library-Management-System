using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LMS.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Authors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    DateOfBirth = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Authors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Loans",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LoanDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GetDate()"),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Loans", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Members",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(11)", maxLength: 11, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    MembershipDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GetDate()"),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Members", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Books",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(6,2)", nullable: false),
                    PublicationYear = table.Column<int>(type: "int", nullable: false),
                    AvailableCopies = table.Column<int>(type: "int", nullable: false),
                    TotalCopies = table.Column<int>(type: "int", nullable: false),
                    AuthorId = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Books", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Books_Authors_AuthorId",
                        column: x => x.AuthorId,
                        principalTable: "Authors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Books_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Fines",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Amount = table.Column<decimal>(type: "decimal(6,2)", nullable: false),
                    IssuedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GetDate()"),
                    PaidDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LoanId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Fines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Fines_Loans_LoanId",
                        column: x => x.LoanId,
                        principalTable: "Loans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MemberLoans",
                columns: table => new
                {
                    MemberId = table.Column<int>(type: "int", nullable: false),
                    BookId = table.Column<int>(type: "int", nullable: false),
                    LoanId = table.Column<int>(type: "int", nullable: false),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReturnDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MemberLoans", x => new { x.MemberId, x.LoanId, x.BookId });
                    table.ForeignKey(
                        name: "FK_MemberLoans_Books_BookId",
                        column: x => x.BookId,
                        principalTable: "Books",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MemberLoans_Loans_LoanId",
                        column: x => x.LoanId,
                        principalTable: "Loans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MemberLoans_Members_MemberId",
                        column: x => x.MemberId,
                        principalTable: "Members",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Authors",
                columns: new[] { "Id", "DateOfBirth", "FirstName", "LastName" },
                values: new object[,]
                {
                    { 1, new DateOnly(1975, 3, 15), "Ahmed", "Ali" },
                    { 2, new DateOnly(1980, 7, 22), "Sara", "Hassan" },
                    { 3, new DateOnly(1990, 11, 5), "Omar", "Khaled" },
                    { 4, new DateOnly(1985, 4, 9), "Mona", "Gaber" },
                    { 5, new DateOnly(1978, 12, 1), "Khaled", "Nasser" },
                    { 6, new DateOnly(1992, 8, 17), "Layla", "Tawfik" }
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Description", "Title" },
                values: new object[,]
                {
                    { 1, "Books about love and relationships.", "Romance" },
                    { 2, "Books covering historical events and figures.", "History" },
                    { 3, "Books about journeys, places, and cultures.", "Travel" },
                    { 4, "Recipe books and culinary guides.", "Cooking" },
                    { 5, "Books on wellness, exercise, and healthy living.", "Health & Fitness" },
                    { 6, "Books exploring visual arts, design, and creativity.", "Art" },
                    { 7, "Books about coding, software development, and computer science.", "Programming" }
                });

            migrationBuilder.InsertData(
                table: "Members",
                columns: new[] { "Id", "Address", "Email", "MembershipDate", "Name", "PhoneNumber", "Status" },
                values: new object[,]
                {
                    { 1, "12 Nile St, Cairo", "ali.hassan@example.com", new DateTime(2023, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Ali Hassan", "01015551111", "Active" },
                    { 2, "45 Zamalek, Cairo", "sara.mahmoud@example.com", new DateTime(2023, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sara Mahmoud", "01025552222", "Active" },
                    { 3, "89 Downtown, Alexandria", "omar.youssef@example.com", new DateTime(2023, 6, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Omar Youssef", "01035553333", "Suspended" },
                    { 4, "22 Garden City, Cairo", "mona.said@example.com", new DateTime(2024, 2, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Mona Said", "01045554444", "Active" },
                    { 5, "77 El-Maadi, Cairo", "khaled.nabil@example.com", new DateTime(2024, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Khaled Nabil", "01055555555", "Suspended" },
                    { 6, "34 Tanta St, Giza", "heba.fathy@example.com", new DateTime(2024, 7, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Heba Fathy", "01065556666", "Active" },
                    { 7, "5 El-Montaza, Alexandria", "mohamed.adel@example.com", new DateTime(2022, 11, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Mohamed Adel", "01075557777", "Suspended" },
                    { 8, "9 Heliopolis, Cairo", "nour.elsherif@example.com", new DateTime(2024, 1, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Nour El-Sherif", "01085558888", "Active" },
                    { 9, "65 Mansoura Rd, Mansoura", "farida.gamal@example.com", new DateTime(2023, 9, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Farida Gamal", "01095559999", "Suspended" },
                    { 10, "2 Sporting, Alexandria", "youssef.ibrahim@example.com", new DateTime(2022, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Youssef Ibrahim", "01106661111", "Active" },
                    { 11, "31 Shubra St, Cairo", "rana.magdy@example.com", new DateTime(2024, 5, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Rana Magdy", "01116662222", "Active" },
                    { 12, "7 Fayoum Rd, Giza", "mostafa.kamal@example.com", new DateTime(2023, 4, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Mostafa Kamal", "01126663333", "Suspended" },
                    { 13, "56 Port Said Rd, Ismailia", "dina.lotfy@example.com", new DateTime(2023, 8, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "Dina Lotfy", "01136664444", "Active" },
                    { 14, "12 Luxor St, Luxor", "hossam.reda@example.com", new DateTime(2022, 10, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Hossam Reda", "01146665555", "Suspended" },
                    { 15, "19 Aswan Rd, Aswan", "layla.tarek@example.com", new DateTime(2024, 6, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "Layla Tarek", "01156666666", "Active" }
                });

            migrationBuilder.InsertData(
                table: "Books",
                columns: new[] { "Id", "AuthorId", "AvailableCopies", "CategoryId", "Price", "PublicationYear", "Title", "TotalCopies" },
                values: new object[,]
                {
                    { 1, 2, 6, 1, 180.00m, 2021, "Love Across the Nile", 6 },
                    { 2, 4, 5, 1, 150.00m, 2019, "Cairo Hearts", 5 },
                    { 3, 6, 6, 2, 340.00m, 2021, "Modern Egypt: A Political History", 6 },
                    { 4, 4, 5, 4, 180.00m, 2019, "Egyptian Kitchen Classics", 5 },
                    { 5, 3, 6, 4, 200.00m, 2021, "Spices of the Middle East", 6 },
                    { 6, 5, 6, 7, 320.00m, 2021, "C# Fundamentals", 6 },
                    { 7, 4, 5, 7, 450.00m, 2023, "Mastering .NET", 5 },
                    { 8, 2, 6, 7, 350.00m, 2022, "Data Structures in Java", 6 },
                    { 9, 3, 5, 7, 400.00m, 2024, "Algorithms Explained", 5 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Books_AuthorId",
                table: "Books",
                column: "AuthorId");

            migrationBuilder.CreateIndex(
                name: "IX_Books_CategoryId",
                table: "Books",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Fines_LoanId",
                table: "Fines",
                column: "LoanId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MemberLoans_BookId",
                table: "MemberLoans",
                column: "BookId");

            migrationBuilder.CreateIndex(
                name: "IX_MemberLoans_LoanId",
                table: "MemberLoans",
                column: "LoanId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Fines");

            migrationBuilder.DropTable(
                name: "MemberLoans");

            migrationBuilder.DropTable(
                name: "Books");

            migrationBuilder.DropTable(
                name: "Loans");

            migrationBuilder.DropTable(
                name: "Members");

            migrationBuilder.DropTable(
                name: "Authors");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
