using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RotaVest.Migrations
{
    public partial class AdicionarQuestoesMatematica : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Questoes",
                columns: new[] { "Id", "Ano", "ConteudoId", "Dificuldade", "Enunciado", "Explicacao", "Vestibular" },
                values: new object[,]
                {
                    {
                        3, 2015, 11, "Médio",
                        "(CEFET-MG - 2015) Um taxista cobra uma taxa fixa de R$ 5,00 por corrida e mais R$ 2,00 por quilômetro rodado. Em um dia, realizou 10 corridas e arrecadou R$ 410,00. Considerando R(x) = 2x + 50, em que x representa o total de quilômetros percorridos, qual foi a média de quilômetros rodados por corrida?",
                        "As taxas fixas somam 10 × 5 = R$ 50,00. Assim, a função da arrecadação é R(x) = 2x + 50. Igualando ao total arrecadado: 2x + 50 = 410; 2x = 360; x = 180 km. Como foram realizadas 10 corridas, a média foi 180 ÷ 10 = 18 km por corrida.",
                        "CEFET-MG"
                    },
                    {
                        4, 2021, 11, "Médio",
                        "(ENEM - 2021) Um produtor gastou R$ 1.200,00 por hectare plantado e vendeu cada saca de soja por R$ 50,00. Sabendo que plantou 10 hectares, colheu x sacas e vendeu toda a produção, qual expressão representa o lucro L em função de x?",
                        "O lucro é a receita menos o custo. A receita obtida com a venda de x sacas é 50x. O custo total do plantio foi 10 × 1.200 = R$ 12.000,00. Portanto, L(x) = 50x - 12.000.",
                        "ENEM"
                    },
                    {
                        5, 2017, 11, "Difícil",
                        "(UNESP - 2017) Uma função quadrática é dada por f(x) = x² + bx + c, com b e c reais. Sabendo que f(1) = -1 e f(2) - f(3) = 1, qual é o menor valor que f(x) pode assumir para x real?",
                        "De f(1) = -1, obtemos 1 + b + c = -1, portanto b + c = -2. Da condição f(2) - f(3) = 1, temos (4 + 2b + c) - (9 + 3b + c) = 1, logo -5 - b = 1 e b = -6. Assim, c = 4 e f(x) = x² - 6x + 4. Como a concavidade é voltada para cima, o mínimo ocorre no vértice: xᵥ = -b/(2a) = 3. Calculando, f(3) = 9 - 18 + 4 = -5.",
                        "UNESP"
                    },
                    {
                        6, 2017, 12, "Médio",
                        "(CEFET/RJ - 2017) Um quadrado de lado x e um triângulo equilátero de lado y possuem áreas de mesma medida. Qual é o valor da razão x/y?",
                        "A área do quadrado é x² e a área do triângulo equilátero é (√3/4)y². Como as áreas são iguais, x² = (√3/4)y². Dividindo por y² e extraindo a raiz positiva, obtemos x/y = √(√3/4) = ⁴√3/2.",
                        "CEFET-RJ"
                    },
                    {
                        7, 2016, 12, "Fácil",
                        "(IFSP - 2016) Uma praça pública tem formato circular e raio de 18 metros. Considerando π = 3,14, qual é a área aproximada da praça?",
                        "A área de um círculo é calculada por A = πr². Substituindo r = 18 e π = 3,14: A = 3,14 × 18² = 3,14 × 324 = 1.017,36 m².",
                        "IFSP"
                    },
                    {
                        8, 2016, 12, "Médio",
                        "(IFRS - 2016) Um retângulo possui dimensões x e y, dadas por x² = 12 e (y - 1)² = 3. Considerando que suas dimensões são positivas, quais são, respectivamente, o perímetro e a área desse retângulo?",
                        "Como x é positivo, x = √12 = 2√3. Da segunda equação, y - 1 = √3, então y = 1 + √3. O perímetro é P = 2(x + y) = 2(2√3 + 1 + √3) = 6√3 + 2. A área é A = x × y = 2√3(1 + √3) = 2√3 + 6.",
                        "IFRS"
                    },
                    {
                        9, null, 13, "Fácil",
                        "Ao lançar uma vez um dado comum de seis faces, numeradas de 1 a 6, qual é a probabilidade de obter um número maior que 4?",
                        "Os resultados possíveis são 1, 2, 3, 4, 5 e 6, totalizando 6 resultados. Os resultados maiores que 4 são 5 e 6, portanto existem 2 casos favoráveis. A probabilidade é 2/6 = 1/3.",
                        null
                    },
                    {
                        10, null, 13, "Médio",
                        "As alturas, em centímetros, de 10 estudantes são: 160, 165, 170, 172, 175, 178, 180, 183, 185 e 190. Qual é a mediana desse conjunto de dados?",
                        "Os dados já estão organizados em ordem crescente. Como existem 10 valores, a quantidade é par e a mediana é a média entre o 5º e o 6º valores. Assim, mediana = (175 + 178) ÷ 2 = 353 ÷ 2 = 176,5 cm.",
                        null
                    }
                });

            migrationBuilder.InsertData(
                table: "Alternativas",
                columns: new[] { "Id", "Correta", "Ordem", "QuestaoId", "Texto" },
                values: new object[,]
                {
                    { 9, false, 1, 3, "14 km" },
                    { 10, false, 2, 3, "16 km" },
                    { 11, true, 3, 3, "18 km" },
                    { 12, false, 4, 3, "20 km" },

                    { 13, false, 1, 4, "L(x) = 50x - 1.200" },
                    { 14, true, 2, 4, "L(x) = 50x - 12.000" },
                    { 15, false, 3, 4, "L(x) = 50x + 12.000" },
                    { 16, false, 4, 4, "L(x) = 500x - 1.200" },
                    { 17, false, 5, 4, "L(x) = 1.200x - 500" },

                    { 18, false, 1, 5, "-12" },
                    { 19, false, 2, 5, "-6" },
                    { 20, false, 3, 5, "-10" },
                    { 21, true, 4, 5, "-5" },
                    { 22, false, 5, 5, "-9" },

                    { 23, false, 1, 6, "√6/4" },
                    { 24, false, 2, 6, "3/2" },
                    { 25, false, 3, 6, "√3/4" },
                    { 26, true, 4, 6, "⁴√3/2" },

                    { 27, true, 1, 7, "1.017,36 m²" },
                    { 28, false, 2, 7, "1.254,98 m²" },
                    { 29, false, 3, 7, "1.589,77 m²" },
                    { 30, false, 4, 7, "1.698,44 m²" },
                    { 31, false, 5, 7, "1.710,34 m²" },

                    { 32, false, 1, 8, "P = 6√3 + 2 e A = 2 + 6√3" },
                    { 33, false, 2, 8, "P = 6√3 e A = 1 + 2√3" },
                    { 34, false, 3, 8, "P = 6√3 + 2 e A = 12" },
                    { 35, false, 4, 8, "P = 6 e A = 2√3" },
                    { 36, true, 5, 8, "P = 6√3 + 2 e A = 2√3 + 6" },

                    { 37, false, 1, 9, "2/3" },
                    { 38, false, 2, 9, "1/4" },
                    { 39, true, 3, 9, "1/3" },
                    { 40, false, 4, 9, "3/2" },

                    { 41, false, 1, 10, "175 cm" },
                    { 42, false, 2, 10, "176 cm" },
                    { 43, true, 3, 10, "176,5 cm" },
                    { 44, false, 4, 10, "177,5 cm" }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            for (var id = 9; id <= 44; id++)
            {
                migrationBuilder.DeleteData(
                    table: "Alternativas",
                    keyColumn: "Id",
                    keyValue: id);
            }

            for (var id = 3; id <= 10; id++)
            {
                migrationBuilder.DeleteData(
                    table: "Questoes",
                    keyColumn: "Id",
                    keyValue: id);
            }
        }
    }
}
