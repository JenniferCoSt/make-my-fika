using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MakeMyFika.Web.Migrations
{
    /// <inheritdoc />
    public partial class SeedPastriesData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Ingredients",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "vetemjöl" },
                    { 2, "smör" },
                    { 3, "kanel" },
                    { 4, "socker" },
                    { 5, "kakao" },
                    { 6, "mandelmassa" },
                    { 7, "grädde" },
                    { 8, "saffran" },
                    { 9, "kardemumma" }
                });

            migrationBuilder.InsertData(
                table: "Pastries",
                columns: new[] { "Id", "Name", "Rating", "Topping" },
                values: new object[,]
                {
                    { 1, "Kanelbulle", 3, "Parlsocker" },
                    { 2, "Kladdkaka", 5, "Florsocker" },
                    { 3, "Semla", 4, "Gradde" },
                    { 4, "Choklad Cupcake", 2, "Glasyr" },
                    { 5, "Lussekatt", 5, "None" }
                });

            migrationBuilder.InsertData(
                table: "PastryIngredients",
                columns: new[] { "IngredientId", "PastryId", "Amount" },
                values: new object[,]
                {
                    { 1, 1, "8 dl" },
                    { 2, 1, "150 g" },
                    { 3, 1, "2 msk" },
                    { 4, 1, "1 dl" },
                    { 1, 2, "1 dl" },
                    { 2, 2, "100 g" },
                    { 5, 2, "4 msk" },
                    { 1, 3, "6 dl" },
                    { 6, 3, "200 g" },
                    { 7, 3, "3 dl" },
                    { 9, 3, "1 tsk" },
                    { 1, 4, "3 dl" },
                    { 2, 4, "100 g" },
                    { 5, 4, "3 msk" },
                    { 1, 5, "14 dl" },
                    { 2, 5, "150 g" },
                    { 8, 5, "1 g" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "PastryIngredients",
                keyColumns: new[] { "IngredientId", "PastryId" },
                keyValues: new object[] { 1, 1 });

            migrationBuilder.DeleteData(
                table: "PastryIngredients",
                keyColumns: new[] { "IngredientId", "PastryId" },
                keyValues: new object[] { 2, 1 });

            migrationBuilder.DeleteData(
                table: "PastryIngredients",
                keyColumns: new[] { "IngredientId", "PastryId" },
                keyValues: new object[] { 3, 1 });

            migrationBuilder.DeleteData(
                table: "PastryIngredients",
                keyColumns: new[] { "IngredientId", "PastryId" },
                keyValues: new object[] { 4, 1 });

            migrationBuilder.DeleteData(
                table: "PastryIngredients",
                keyColumns: new[] { "IngredientId", "PastryId" },
                keyValues: new object[] { 1, 2 });

            migrationBuilder.DeleteData(
                table: "PastryIngredients",
                keyColumns: new[] { "IngredientId", "PastryId" },
                keyValues: new object[] { 2, 2 });

            migrationBuilder.DeleteData(
                table: "PastryIngredients",
                keyColumns: new[] { "IngredientId", "PastryId" },
                keyValues: new object[] { 5, 2 });

            migrationBuilder.DeleteData(
                table: "PastryIngredients",
                keyColumns: new[] { "IngredientId", "PastryId" },
                keyValues: new object[] { 1, 3 });

            migrationBuilder.DeleteData(
                table: "PastryIngredients",
                keyColumns: new[] { "IngredientId", "PastryId" },
                keyValues: new object[] { 6, 3 });

            migrationBuilder.DeleteData(
                table: "PastryIngredients",
                keyColumns: new[] { "IngredientId", "PastryId" },
                keyValues: new object[] { 7, 3 });

            migrationBuilder.DeleteData(
                table: "PastryIngredients",
                keyColumns: new[] { "IngredientId", "PastryId" },
                keyValues: new object[] { 9, 3 });

            migrationBuilder.DeleteData(
                table: "PastryIngredients",
                keyColumns: new[] { "IngredientId", "PastryId" },
                keyValues: new object[] { 1, 4 });

            migrationBuilder.DeleteData(
                table: "PastryIngredients",
                keyColumns: new[] { "IngredientId", "PastryId" },
                keyValues: new object[] { 2, 4 });

            migrationBuilder.DeleteData(
                table: "PastryIngredients",
                keyColumns: new[] { "IngredientId", "PastryId" },
                keyValues: new object[] { 5, 4 });

            migrationBuilder.DeleteData(
                table: "PastryIngredients",
                keyColumns: new[] { "IngredientId", "PastryId" },
                keyValues: new object[] { 1, 5 });

            migrationBuilder.DeleteData(
                table: "PastryIngredients",
                keyColumns: new[] { "IngredientId", "PastryId" },
                keyValues: new object[] { 2, 5 });

            migrationBuilder.DeleteData(
                table: "PastryIngredients",
                keyColumns: new[] { "IngredientId", "PastryId" },
                keyValues: new object[] { 8, 5 });

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Ingredients",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Pastries",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Pastries",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Pastries",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Pastries",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Pastries",
                keyColumn: "Id",
                keyValue: 5);
        }
    }
}
