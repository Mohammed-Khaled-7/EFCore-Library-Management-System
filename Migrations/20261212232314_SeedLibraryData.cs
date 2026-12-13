using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LMS.Migrations
{
    /// <inheritdoc />
    public partial class SeedLibraryData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Member",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Loan",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Fine",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.InsertData(
                table: "Author",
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
                table: "Category",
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
                table: "Member",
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
                table: "Book",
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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Author",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Book",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Book",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Book",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Book",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Book",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Book",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Book",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Book",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Book",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Category",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Category",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Category",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Member",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Member",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Member",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Member",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Member",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Member",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Member",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Member",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Member",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Member",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Member",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Member",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Member",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Member",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Member",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Author",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Author",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Author",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Author",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Author",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Category",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Category",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Category",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Category",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.AlterColumn<int>(
                name: "Status",
                table: "Member",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "Status",
                table: "Loan",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "Status",
                table: "Fine",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");
        }
    }
}
