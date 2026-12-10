using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RotaVest.Migrations
{
    public partial class AdicionarQuestoesArtes : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Questoes",
                columns: new[] { "Id", "Ano", "ConteudoId", "Dificuldade", "Enunciado", "Explicacao", "Vestibular" },
                values: new object[,]
                {
                    {
                        11, null, 10, "Fácil",
                        "(Adaptada do Toda Matéria) Durante o período colonial brasileiro, a produção artística esteve fortemente ligada à atuação da Igreja Católica. Qual foi uma das principais funções dessa arte naquele contexto?",
                        "A produção artística colonial foi amplamente utilizada pela Igreja Católica para divulgar os valores do cristianismo, apoiar a catequização e reforçar sua influência sobre a população. Pinturas, esculturas e elementos arquitetônicos contribuíam para a transmissão visual de ensinamentos religiosos.",
                        null
                    },
                    {
                        12, null, 10, "Fácil",
                        "(Adaptada do Toda Matéria) Qual estilo artístico marcou de maneira significativa a produção cultural do Brasil colonial, especialmente durante os séculos XVIII e XIX?",
                        "O Barroco foi um dos estilos predominantes na arte do Brasil colonial, com forte presença em igrejas, esculturas e pinturas religiosas. No país, desenvolveu características próprias, associadas à religiosidade e à ornamentação das construções.",
                        null
                    },
                    {
                        13, null, 10, "Fácil",
                        "(Adaptada do Toda Matéria) Qual artista é reconhecido como um dos principais nomes da arte produzida no Brasil durante o período colonial, destacando-se por trabalhos de escultura, arquitetura e entalhe?",
                        "Antônio Francisco Lisboa, conhecido como Aleijadinho, foi um importante artista do Brasil colonial. Sua produção inclui esculturas, projetos arquitetônicos, entalhes e obras de temática religiosa, com destaque para trabalhos realizados em Minas Gerais.",
                        null
                    },
                    {
                        14, null, 10, "Médio",
                        "(Adaptada do Toda Matéria) Uma característica marcante do Barroco brasileiro pode ser identificada pela combinação de ornamentação abundante, dramaticidade e efeitos de contraste. Qual alternativa descreve melhor esse estilo?",
                        "O Barroco valoriza a dramaticidade, a riqueza de detalhes e a ornamentação. Nas igrejas e obras religiosas, esses recursos eram utilizados para impressionar os fiéis, despertar a devoção e destacar a grandiosidade dos temas sagrados.",
                        null
                    },
                    {
                        15, null, 9, "Médio",
                        "(Adaptada do Toda Matéria) As manifestações artísticas dos maias, incas e astecas, desenvolvidas antes da chegada dos europeus ao continente americano, são conhecidas como arte pré-colombiana. No território brasileiro, como são denominadas as manifestações artísticas dos povos indígenas anteriores à chegada dos portugueses?",
                        "A arte pré-colombiana reúne manifestações de diferentes povos e civilizações que viviam nas Américas antes da chegada de Cristóvão Colombo, incluindo maias, incas e astecas. No Brasil, as produções indígenas anteriores à chegada dos portugueses são chamadas de arte pré-cabralina.",
                        null
                    },
                    {
                        16, null, 9, "Fácil",
                        "(Adaptada do Toda Matéria) As pirâmides de Quéops, Quéfren e Miquerinos, o Templo de Luxor e as representações de Akhenaton são exemplos de manifestações artísticas e arquitetônicas de qual civilização antiga?",
                        "Essas construções e representações pertencem ao Egito Antigo. A arte egípcia estava ligada à religião, ao poder dos governantes e às crenças sobre a vida após a morte, o que ajuda a explicar a construção de grandes monumentos funerários e templos.",
                        null
                    },
                    {
                        17, null, 9, "Médio",
                        "(Adaptada do Toda Matéria) A arte romana incorporou referências de diferentes povos que tiveram contato com Roma. Quais foram as duas principais influências destacadas na formação de suas manifestações artísticas?",
                        "A arte romana recebeu influência especialmente dos gregos e dos etruscos. Dos gregos, os romanos incorporaram referências estéticas e artísticas; dos etruscos, assimilaram elementos ligados à objetividade e a determinadas práticas construtivas e escultóricas.",
                        null
                    },
                    {
                        18, null, 9, "Médio",
                        "(Adaptada do Toda Matéria) Durante o Renascimento, artistas e pensadores retomaram referências da Antiguidade greco-romana. Qual transformação de pensamento também se refletiu na produção artística desse período?",
                        "O Renascimento valorizou o humanismo e o antropocentrismo, destacando o ser humano e sua relação com a natureza. Essa perspectiva se refletiu nas obras artísticas, que passaram a explorar proporções, observação da realidade e referências da cultura greco-romana.",
                        null
                    }
                });

            migrationBuilder.InsertData(
                table: "Alternativas",
                columns: new[] { "Id", "Correta", "Ordem", "QuestaoId", "Texto" },
                values: new object[,]
                {
                    { 45, false, 1, 11, "Servir exclusivamente como entretenimento da corte portuguesa." },
                    { 46, false, 2, 11, "Estimular a produção artística sem qualquer relação com a religião." },
                    { 47, true, 3, 11, "Divulgar os valores da Igreja Católica e contribuir para a catequização." },
                    { 48, false, 4, 11, "Incentivar principalmente o crescimento econômico das atividades comerciais." },

                    { 49, true, 1, 12, "Barroco." },
                    { 50, false, 2, 12, "Impressionismo." },
                    { 51, false, 3, 12, "Realismo." },
                    { 52, false, 4, 12, "Neoclassicismo." },

                    { 53, false, 1, 13, "Candido Portinari." },
                    { 54, true, 2, 13, "Aleijadinho." },
                    { 55, false, 3, 13, "Di Cavalcanti." },
                    { 56, false, 4, 13, "Tarsila do Amaral." },

                    { 57, false, 1, 14, "Predomínio de linhas simples, ausência de ornamentos e rejeição de temas religiosos." },
                    { 58, false, 2, 14, "Uso exclusivo de formas geométricas abstratas e ausência de representação figurativa." },
                    { 59, true, 3, 14, "Dramaticidade, riqueza de detalhes e ornamentação abundante." },
                    { 60, false, 4, 14, "Valorização da simplicidade, da simetria rígida e da inspiração exclusivamente científica." },

                    { 61, true, 1, 15, "Arte pré-cabralina." },
                    { 62, false, 2, 15, "Arte barroca." },
                    { 63, false, 3, 15, "Arte renascentista." },
                    { 64, false, 4, 15, "Arte neoclássica." },

                    { 65, false, 1, 16, "Civilização maia." },
                    { 66, false, 2, 16, "Civilização grega." },
                    { 67, true, 3, 16, "Civilização egípcia." },
                    { 68, false, 4, 16, "Civilização asteca." },

                    { 69, false, 1, 17, "Fenícios e persas." },
                    { 70, true, 2, 17, "Gregos e etruscos." },
                    { 71, false, 3, 17, "Egípcios e chineses." },
                    { 72, false, 4, 17, "Maias e astecas." },

                    { 73, false, 1, 18, "Teocentrismo e valorização exclusiva da autoridade religiosa." },
                    { 74, true, 2, 18, "Humanismo e antropocentrismo, com maior valorização do ser humano." },
                    { 75, false, 3, 18, "Feudalismo e abandono das referências culturais da Antiguidade." },
                    { 76, false, 4, 18, "Industrialização e valorização das máquinas como tema central da arte." }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            for (var id = 45; id <= 76; id++)
            {
                migrationBuilder.DeleteData(
                    table: "Alternativas",
                    keyColumn: "Id",
                    keyValue: id);
            }

            for (var id = 11; id <= 18; id++)
            {
                migrationBuilder.DeleteData(
                    table: "Questoes",
                    keyColumn: "Id",
                    keyValue: id);
            }
        }
    }
}
