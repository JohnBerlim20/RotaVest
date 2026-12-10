using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RotaVest.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarCatalogoInicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AreasConhecimento",
                columns: new[] { "Id", "Descricao", "Nome" },
                values: new object[,]
                {
                    { 1, "Estudos de comunicação, expressão, idiomas e manifestações artísticas.", "Linguagens" },
                    { 2, "Estudos de raciocínio lógico, cálculos e conhecimentos matemáticos.", "Matemática" },
                    { 3, "Estudos dos fenômenos naturais, dos seres vivos e da matéria.", "Ciências da Natureza" },
                    { 4, "Estudos da sociedade, história, espaço geográfico e pensamento humano.", "Ciências Humanas" }
                });

            migrationBuilder.InsertData(
                table: "Disciplinas",
                columns: new[] { "Id", "AreaConhecimentoId", "Descricao", "Nome" },
                values: new object[,]
                {
                    { 1, 1, "Língua portuguesa, interpretação e gramática.", "Português" },
                    { 2, 1, "Literatura brasileira e estrangeira.", "Literatura" },
                    { 3, 1, "Língua inglesa e interpretação textual.", "Inglês" },
                    { 4, 1, "Língua espanhola e interpretação textual.", "Espanhol" },
                    { 5, 1, "História da arte e manifestações artísticas.", "Artes" },
                    { 6, 2, "Álgebra, geometria, estatística e raciocínio lógico.", "Matemática" },
                    { 7, 3, "Estudo dos seres vivos e dos processos biológicos.", "Biologia" },
                    { 8, 3, "Estudo dos fenômenos físicos e suas aplicações.", "Física" },
                    { 9, 3, "Estudo da matéria, suas propriedades e transformações.", "Química" },
                    { 10, 4, "Estudo das sociedades e dos acontecimentos históricos.", "História" },
                    { 11, 4, "Estudo do espaço geográfico e das relações humanas e naturais.", "Geografia" },
                    { 12, 4, "Estudo do pensamento filosófico e das questões fundamentais.", "Filosofia" },
                    { 13, 4, "Estudo das relações sociais e da organização da sociedade.", "Sociologia" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Disciplinas",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Disciplinas",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Disciplinas",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Disciplinas",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Disciplinas",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Disciplinas",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Disciplinas",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Disciplinas",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Disciplinas",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Disciplinas",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Disciplinas",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Disciplinas",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Disciplinas",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "AreasConhecimento",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "AreasConhecimento",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "AreasConhecimento",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "AreasConhecimento",
                keyColumn: "Id",
                keyValue: 4);
        }
    }
}
