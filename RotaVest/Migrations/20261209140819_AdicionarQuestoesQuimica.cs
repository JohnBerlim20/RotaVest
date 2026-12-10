using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RotaVest.Migrations
{
    public partial class AdicionarQuestoesQuimica : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Questoes",
                columns: new[] { "Id", "Ano", "ConteudoId", "Dificuldade", "Enunciado", "Explicacao", "Vestibular" },
                values: new object[,]
                {
                    {
                        81, null, 18, "Médio",
                        "(Adaptada do Toda Matéria) Um átomo de oxigênio apresenta número atômico 8, número de massa 16 e distribuição eletrônica 1s² 2s² 2p⁴. Analise as afirmações: I. O átomo apresenta 8 prótons. II. O núcleo apresenta 7 nêutrons. III. O átomo neutro apresenta 7 elétrons. IV. A camada de valência possui 6 elétrons. Quais afirmações estão corretas?",
                        "As afirmações I e IV estão corretas. O número atômico (Z = 8) indica que o oxigênio possui 8 prótons. O número de nêutrons é calculado por A - Z: 16 - 8 = 8, portanto a afirmação II está incorreta. Como o átomo é neutro, possui 8 elétrons, e não 7. Pela distribuição 1s² 2s² 2p⁴, a camada mais externa contém 6 elétrons, confirmando a afirmação IV.",
                        null
                    },
                    {
                        82, null, 18, "Fácil",
                        "(Adaptada do Toda Matéria) O sódio (Na) possui número atômico 11 e distribuição eletrônica 1s² 2s² 2p⁶ 3s¹. Considerando a distribuição dos elétrons em camadas ou níveis de energia, em quantos níveis estão distribuídos os elétrons do átomo de sódio?",
                        "A distribuição eletrônica do sódio pode ser organizada em três níveis: K = 2 elétrons, L = 8 elétrons e M = 1 elétron. Portanto, seus elétrons ocupam três níveis de energia. O elétron mais externo está na terceira camada e corresponde ao elétron de valência do sódio.",
                        null
                    },
                    {
                        83, null, 18, "Médio",
                        "(Adaptada do Toda Matéria) Isótopos são átomos de um mesmo elemento com números atômicos iguais e números de massa diferentes; isóbaros possuem o mesmo número de massa; e isótonos apresentam o mesmo número de nêutrons. Analise: I. Cl-37 (Z = 17) e Ca-40 (Z = 20) são isótonos. II. Ca-40 (Z = 20) e Ar-40 (Z = 18) são isóbaros. III. H-1 e H-2 são isótopos. Quais afirmações estão corretas?",
                        "As três afirmações estão corretas. Cl-37 possui 37 - 17 = 20 nêutrons, e Ca-40 possui 40 - 20 = 20 nêutrons; portanto, são isótonos. Ca-40 e Ar-40 possuem o mesmo número de massa (40), sendo isóbaros. H-1 e H-2 pertencem ao mesmo elemento, pois ambos têm número atômico 1, mas possuem números de massa diferentes, sendo isótopos.",
                        null
                    },
                    {
                        84, null, 18, "Médio",
                        "(UFSCAR-SP, adaptada) Um isótopo do ferro é representado por Fe-56, com número atômico 26. Em determinados compostos, o ferro pode apresentar estado de oxidação 2+, formando o íon Fe²⁺. Considerando esse isótopo, quantos prótons, nêutrons e elétrons existem, respectivamente, nesse íon?",
                        "O número atômico 26 indica que o ferro possui 26 prótons. O número de nêutrons é a diferença entre o número de massa e o número atômico: 56 - 26 = 30. O íon Fe²⁺ perdeu dois elétrons em relação ao átomo neutro, que teria 26; assim, possui 24 elétrons. Portanto, são 26 prótons, 30 nêutrons e 24 elétrons.",
                        "UFSCAR-SP"
                    },
                    {
                        85, null, 19, "Fácil",
                        "(FEEQ-CE, adaptada) O selênio e o enxofre pertencem à família 16 (antiga família VI A) da Tabela Periódica e possuem seis elétrons na camada de valência. Considerando que o hidrogênio realiza uma ligação covalente, quais são as fórmulas do seleneto de hidrogênio e do sulfeto de hidrogênio, respectivamente?",
                        "O selênio e o enxofre possuem seis elétrons de valência e precisam compartilhar dois elétrons para completar a camada de valência. Cada átomo de hidrogênio compartilha um elétron e estabelece uma ligação covalente. Por isso, são necessários dois átomos de hidrogênio para cada átomo de selênio ou enxofre, formando H2Se e H2S.",
                        "FEEQ-CE"
                    },
                    {
                        86, null, 19, "Médio",
                        "(FUVEST-SP, adaptada) O cloro pode formar compostos com hidrogênio, carbono, sódio e cálcio. Considerando a classificação desses elementos na Tabela Periódica e o tipo de ligação predominante nos compostos, com quais deles o cloro forma ligações covalentes?",
                        "As ligações covalentes são formadas, em geral, pelo compartilhamento de elétrons entre ametais. O cloro, o hidrogênio e o carbono são ametais e podem formar compostos covalentes. Sódio e cálcio são metais e, ao formar compostos com o cloro, tendem a originar ligações iônicas por transferência de elétrons. Assim, o cloro forma compostos covalentes com hidrogênio e carbono.",
                        "FUVEST-SP"
                    },
                    {
                        87, null, 19, "Médio",
                        "(UNI-RIO, adaptada) O dióxido de carbono (CO2) é formado por um átomo de carbono ligado a dois átomos de oxigênio. Sua representação estrutural simplificada é O=C=O. Considerando que cada ligação dupla corresponde a dois pares de elétrons compartilhados, quantas ligações covalentes existem ao todo na molécula?",
                        "Na estrutura O=C=O, o carbono estabelece uma ligação dupla com cada átomo de oxigênio. Uma ligação dupla corresponde a dois pares de elétrons compartilhados, ou seja, duas ligações covalentes. Como existem duas ligações duplas, o total é de quatro ligações covalentes.",
                        "UNI-RIO"
                    },
                    {
                        88, null, 19, "Médio",
                        "(Adaptada do Brasil Escola) O cloreto de sódio (NaCl), o pentano (C5H12) e o etanol (CH3CH2OH) apresentam diferentes tipos de ligações químicas. Considerando a composição de cada substância, quais são os tipos de ligação predominantes no NaCl, no pentano e no etanol, respectivamente?",
                        "O NaCl é formado por sódio (metal) e cloro (ametal), com transferência de elétrons e formação de íons, caracterizando ligação iônica. O pentano é constituído por carbono e hidrogênio, ambos ametais, que compartilham elétrons e formam ligações covalentes. O etanol também apresenta ligações covalentes entre carbono, hidrogênio e oxigênio, todos ametais. Portanto, a sequência é iônica, covalente e covalente.",
                        null
                    }
                });

            migrationBuilder.InsertData(
                table: "Alternativas",
                columns: new[] { "Id", "Correta", "Ordem", "QuestaoId", "Texto" },
                values: new object[,]
                {
                    { 325, false, 1, 81, "Apenas as afirmações I e II." },
                    { 326, true, 2, 81, "Apenas as afirmações I e IV." },
                    { 327, false, 3, 81, "Apenas as afirmações II e III." },
                    { 328, false, 4, 81, "As afirmações I, II, III e IV." },

                    { 329, false, 1, 82, "Um nível de energia." },
                    { 330, false, 2, 82, "Dois níveis de energia." },
                    { 331, true, 3, 82, "Três níveis de energia." },
                    { 332, false, 4, 82, "Quatro níveis de energia." },

                    { 333, false, 1, 83, "Apenas I e II." },
                    { 334, false, 2, 83, "Apenas I e III." },
                    { 335, false, 3, 83, "Apenas II e III." },
                    { 336, true, 4, 83, "I, II e III." },

                    { 337, false, 1, 84, "26 prótons, 56 nêutrons e 24 elétrons." },
                    { 338, false, 2, 84, "24 prótons, 30 nêutrons e 26 elétrons." },
                    { 339, true, 3, 84, "26 prótons, 30 nêutrons e 24 elétrons." },
                    { 340, false, 4, 84, "26 prótons, 30 nêutrons e 26 elétrons." },

                    { 341, true, 1, 85, "H2Se e H2S." },
                    { 342, false, 2, 85, "HSe e HS." },
                    { 343, false, 3, 85, "H3Se e H3S." },
                    { 344, false, 4, 85, "HSe2 e HS2." },

                    { 345, false, 1, 86, "Sódio e cálcio." },
                    { 346, true, 2, 86, "Hidrogênio e carbono." },
                    { 347, false, 3, 86, "Carbono e cálcio." },
                    { 348, false, 4, 86, "Hidrogênio e sódio." },

                    { 349, false, 1, 87, "Uma ligação covalente." },
                    { 350, false, 2, 87, "Duas ligações covalentes." },
                    { 351, false, 3, 87, "Três ligações covalentes." },
                    { 352, true, 4, 87, "Quatro ligações covalentes." },

                    { 353, true, 1, 88, "Iônicas, covalentes e covalentes." },
                    { 354, false, 2, 88, "Covalentes, covalentes e iônicas." },
                    { 355, false, 3, 88, "Iônicas, iônicas e covalentes." },
                    { 356, false, 4, 88, "Covalentes, iônicas e iônicas." }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            for (var id = 325; id <= 356; id++)
            {
                migrationBuilder.DeleteData(
                    table: "Alternativas",
                    keyColumn: "Id",
                    keyValue: id);
            }

            for (var id = 81; id <= 88; id++)
            {
                migrationBuilder.DeleteData(
                    table: "Questoes",
                    keyColumn: "Id",
                    keyValue: id);
            }
        }
    }
}
