using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RotaVest.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarQuestoesIniciais : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Questoes",
                columns: new[] { "Id", "Ano", "ConteudoId", "Dificuldade", "Enunciado", "Explicacao", "Vestibular" },
                values: new object[,]
                {
                    { 1, null, 11, "Fácil", "Considere a função f(x) = 2x + 3. Qual é o valor de f(4)?", "Para calcular f(4), substituímos x por 4 na expressão: f(4) = 2 × 4 + 3 = 8 + 3 = 11.", null },
                    { 2, null, 11, "Fácil", "Considere a função f(x) = 3x - 12. Qual valor de x torna f(x) igual a zero?", "Para encontrar a raiz da função, fazemos f(x) = 0. Assim, 3x - 12 = 0, logo 3x = 12 e x = 4.", null },
                });

            migrationBuilder.InsertData(
                table: "Alternativas",
                columns: new[] { "Id", "Correta", "Ordem", "QuestaoId", "Texto" },
                values: new object[,]
                {
                    { 1, false, 1, 1, "8" },
                    { 2, true, 2, 1, "11" },
                    { 3, false, 3, 1, "14" },
                    { 4, false, 4, 1, "7" },
                    { 5, false, 1, 2, "3" },
                    { 6, true, 2, 2, "4" },
                    { 7, false, 3, 2, "-4" },
                    { 8, false, 4, 2, "12" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Alternativas",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Alternativas",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Alternativas",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Alternativas",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Alternativas",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Alternativas",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Alternativas",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Alternativas",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Questoes",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Questoes",
                keyColumn: "Id",
                keyValue: 2);
        }
    }
}
