using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RotaVest.Migrations
{
    /// <inheritdoc />
    public partial class AdicionarConteudosIniciais : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Conteudos",
                columns: new[] { "Id", "Descricao", "DisciplinaId", "Nome" },
                values: new object[,]
                {
                    { 1, "Compreensão, interpretação e análise textual.", 1, "Interpretação de texto" },
                    { 2, "Características e finalidades dos gêneros textuais.", 1, "Gêneros textuais" },
                    { 3, "Movimentos e períodos da literatura.", 2, "Escolas literárias" },
                    { 4, "Características e principais autores do Modernismo.", 2, "Modernismo brasileiro" },
                    { 5, "Reading comprehension e interpretação de textos.", 3, "Interpretação textual" },
                    { 6, "Principais tempos verbais da língua inglesa.", 3, "Tempos verbais" },
                    { 7, "Interpretação de textos em língua espanhola.", 4, "Compreensão de textos" },
                    { 8, "Tempos e modos verbais da língua espanhola.", 4, "Verbos e conjugações" },
                    { 9, "Movimentos artísticos e suas características.", 5, "História da arte" },
                    { 10, "Manifestações artísticas e cultura brasileira.", 5, "Arte brasileira" },
                    { 11, "Funções do primeiro e segundo grau e suas aplicações.", 6, "Funções" },
                    { 12, "Figuras planas, áreas e perímetros.", 6, "Geometria plana" },
                    { 13, "Análise de dados, médias e probabilidade.", 6, "Probabilidade e estatística" },
                    { 14, "Estrutura, funcionamento e organização celular.", 7, "Citologia" },
                    { 15, "Ecossistemas, cadeias alimentares e relações ecológicas.", 7, "Ecologia" },
                    { 16, "Movimento, velocidade e aceleração.", 8, "Cinemática" },
                    { 17, "Fundamentos da dinâmica e suas aplicações.", 8, "Leis de Newton" },
                    { 18, "Composição e propriedades dos átomos.", 9, "Estrutura atômica" },
                    { 19, "Ligações iônicas, covalentes e metálicas.", 9, "Ligações químicas" },
                    { 20, "Colonização, economia e sociedade colonial.", 10, "Brasil Colonial" },
                    { 21, "Formação e transformações da República brasileira.", 10, "Brasil República" },
                    { 22, "Mapas, escalas, coordenadas e orientação geográfica.", 11, "Cartografia" },
                    { 23, "Integração econômica, política e cultural mundial.", 11, "Globalização" },
                    { 24, "Pensamento filosófico grego e seus principais representantes.", 12, "Filosofia antiga" },
                    { 25, "Valores morais, comportamento e reflexão ética.", 12, "Ética" },
                    { 26, "Cultura, identidade e relações sociais.", 13, "Cultura e sociedade" },
                    { 27, "Estratificação, classes sociais e desigualdades.", 13, "Desigualdade social" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Conteudos",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Conteudos",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Conteudos",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Conteudos",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Conteudos",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Conteudos",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Conteudos",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Conteudos",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Conteudos",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Conteudos",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Conteudos",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Conteudos",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Conteudos",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Conteudos",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Conteudos",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Conteudos",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Conteudos",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Conteudos",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Conteudos",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Conteudos",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Conteudos",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Conteudos",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Conteudos",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Conteudos",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Conteudos",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.DeleteData(
                table: "Conteudos",
                keyColumn: "Id",
                keyValue: 26);

            migrationBuilder.DeleteData(
                table: "Conteudos",
                keyColumn: "Id",
                keyValue: 27);
        }
    }
}
