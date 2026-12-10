using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RotaVest.Migrations
{
    public partial class AdicionarQuestoesSociologia : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Questoes",
                columns: new[] { "Id", "Ano", "ConteudoId", "Dificuldade", "Enunciado", "Explicacao", "Vestibular" },
                values: new object[,]
                {
                    {
                        122, 2026, 26, "Médio",
                        "(Ibest - 2026, UNICEPLAC, adaptada) Um texto sobre o ensino da história brasileira observa que a contribuição dos povos indígenas e da população negra costuma aparecer de forma reduzida nos conteúdos escolares, muitas vezes limitada à chegada dos portugueses e ao período da escravidão. O texto critica a apresentação da cultura brasileira como resultado de uma única matriz cultural. Qual problema sociológico essa crítica evidencia?",
                        "A crítica evidencia o apagamento da diversidade cultural e a homogeneização da identidade nacional a partir de uma perspectiva eurocêntrica. A formação da sociedade brasileira envolve diferentes povos e matrizes culturais; reduzir essa história a uma única perspectiva desconsidera suas contribuições e experiências.",
                        "Ibest / UNICEPLAC"
                    },
                    {
                        123, 2026, 26, "Médio",
                        "(UECE-CEV - 2026, adaptada) Para Max Weber, grupos étnicos podem ser constituídos por pessoas que compartilham costumes, hábitos ou lembranças de migração e colonização, desenvolvendo uma crença subjetiva em uma origem comum. Essa interpretação considera que a existência de uma comunidade étnica depende necessariamente de laços biológicos ou de uma ancestralidade comprovada?",
                        "Não. Para Weber, a crença subjetiva em uma origem comum pode favorecer relações comunitárias mesmo quando não existe uma comunidade de sangue efetiva. A identificação étnica pode estar ligada a costumes, hábitos e memórias compartilhadas, não sendo determinada exclusivamente por vínculos biológicos.",
                        "UECE"
                    },
                    {
                        124, 2025, 26, "Médio",
                        "(VUNESP - 2025, UEA, adaptada) Uma sociedade democrática reúne grupos com diferentes identidades, tradições e práticas culturais. Em uma perspectiva multicultural, a maioria política não deve impor seus costumes às minorias, mas reconhecer que a diversidade pode coexistir com a unidade social. Qual princípio orienta essa concepção de democracia?",
                        "O multiculturalismo defende a inclusão e a valorização de diferentes culturas. Em uma democracia, o respeito às minorias e às suas identidades permite a convivência entre grupos diversos, sem exigir que todos adotem uma única tradição cultural.",
                        "VUNESP / UEA"
                    },
                    {
                        125, 2025, 26, "Fácil",
                        "(ECONRIO - 2025, FACMAR, adaptada) Dados do Censo Demográfico de 2022 indicaram o registro de 295 línguas indígenas faladas no Brasil, 21 a mais do que no levantamento de 2010. Considerando a importância das línguas para a preservação de identidades e tradições, o que esse registro evidencia sobre a sociedade brasileira?",
                        "O registro evidencia a diversidade cultural e linguística dos povos indígenas no Brasil. A identificação de diferentes línguas contribui para dar visibilidade às comunidades e reconhecer a pluralidade cultural que compõe a sociedade brasileira.",
                        "ECONRIO / FACMAR"
                    },
                    {
                        126, 2025, 26, "Difícil",
                        "(VUNESP - 2025, UNESP, adaptada) Nas redes sociais, os usuários passaram a produzir e divulgar informações, mas a visibilidade dos conteúdos costuma ser influenciada pelo número de visualizações, compartilhamentos e seguidores. Um texto argumenta que, sem uma postura crítica diante desses meios, a comunicação digital pode reproduzir características da comunicação de massa. Qual conceito da Escola de Frankfurt ajuda a compreender essa crítica?",
                        "A crítica se relaciona ao conceito de indústria cultural, desenvolvido por pensadores da Escola de Frankfurt. Quando a circulação de conteúdos é orientada principalmente pela audiência e por interesses hegemônicos, os meios digitais podem reproduzir formas de massificação e alienação, em vez de favorecer necessariamente a emancipação dos indivíduos.",
                        "VUNESP / UNESP"
                    },
                    {
                        127, null, 27, "Fácil",
                        "(Adaptada do Toda Matéria) Ao longo da história, diferentes sociedades organizaram seus integrantes em grupos hierarquizados, estabelecendo formas distintas de acesso a direitos, recursos e posições sociais. Entre os principais sistemas de estratificação social estudados pela Sociologia estão quatro formas históricas de divisão da sociedade. Quais são elas?",
                        "Os principais sistemas de estratificação social são escravidão, castas, estamentos e classes. Na escravidão, há divisão entre pessoas escravizadas e senhores; nas castas, a posição é fortemente determinada pelo nascimento; nos estamentos, os grupos são hierarquizados por status e tradição; e nas classes, a divisão está relacionada principalmente às condições econômicas, ainda que possa haver mobilidade social.",
                        null
                    },
                    {
                        128, null, 27, "Médio",
                        "(Adaptada do Toda Matéria) Max Weber analisou as desigualdades sociais considerando que os indivíduos ocupam posições diferentes em diversas esferas da sociedade. Para ele, classe, estamento e partido correspondem, respectivamente, a quais dimensões da vida social?",
                        "Em Weber, a classe está relacionada à dimensão econômica e às oportunidades de acesso a bens e recursos; o estamento corresponde à posição social ou ao status, associado à honra e à tradição; e o partido está ligado à dimensão política e à disputa pelo poder. Essas esferas podem se relacionar, mas não são idênticas.",
                        null
                    },
                    {
                        129, null, 27, "Médio",
                        "(Adaptada do Toda Matéria) O coeficiente de Gini é um indicador utilizado para avaliar a desigualdade na distribuição de renda de uma população. De modo geral, quanto maior for a concentração de renda em uma parcela pequena da sociedade, maior será o nível de desigualdade indicado pelo coeficiente. O que esse indicador procura medir?",
                        "O coeficiente de Gini mede o grau de concentração ou desigualdade na distribuição de renda. Ele considera como a renda acumulada está distribuída entre a população: quanto mais concentrada em uma pequena parcela, maior tende a ser o índice de desigualdade.",
                        null
                    },
                    {
                        130, null, 27, "Médio",
                        "(Adaptada do Toda Matéria) O Índice de Desenvolvimento Humano (IDH) é utilizado para comparar condições de desenvolvimento entre países e regiões. Sua composição considera três dimensões fundamentais da vida da população: acesso à educação, condições de saúde e dimensão econômica, relacionada à renda. Quais são essas três dimensões?",
                        "O IDH considera educação, saúde e economia. A dimensão educacional envolve escolaridade e acesso ao ensino; a dimensão da saúde está relacionada à expectativa de vida; e a dimensão econômica utiliza a renda, representada pelo PIB per capita. O indicador combina essas dimensões para avaliar o desenvolvimento humano.",
                        null
                    }
                });

            migrationBuilder.InsertData(
                table: "Alternativas",
                columns: new[] { "Id", "Correta", "Ordem", "QuestaoId", "Texto" },
                values: new object[,]
                {
                    { 489, false, 1, 122, "A comprovação de que a identidade brasileira foi formada exclusivamente pela cultura europeia." },
                    { 490, true, 2, 122, "O apagamento da diversidade cultural por uma narrativa eurocêntrica e homogeneizadora." },
                    { 491, false, 3, 122, "A ausência de qualquer influência indígena ou africana na formação histórica do Brasil." },
                    { 492, false, 4, 122, "A substituição das culturas regionais por uma identidade nacional sem diferenças sociais." },

                    { 493, false, 1, 123, "A existência de uma comunidade étnica depende exclusivamente de vínculos sanguíneos comprovados." },
                    { 494, false, 2, 123, "A identidade étnica é determinada apenas pela localização geográfica de um grupo." },
                    { 495, true, 3, 123, "Uma crença subjetiva em uma origem comum pode criar vínculos comunitários, mesmo sem ancestralidade biológica comprovada." },
                    { 496, false, 4, 123, "Os costumes e as memórias de um grupo não influenciam a formação de identidades étnicas." },

                    { 497, true, 1, 124, "A inclusão e a valorização de diferentes culturas, com respeito às identidades das minorias." },
                    { 498, false, 2, 124, "A imposição dos costumes da maioria como condição para a unidade nacional." },
                    { 499, false, 3, 124, "A eliminação das diferenças culturais para evitar conflitos sociais." },
                    { 500, false, 4, 124, "A restrição da participação pública de grupos com tradições culturais distintas." },

                    { 501, false, 1, 125, "A uniformização linguística dos povos indígenas e o abandono de suas tradições." },
                    { 502, false, 2, 125, "A redução da diversidade cultural brasileira a uma única identidade nacional." },
                    { 503, true, 3, 125, "O reconhecimento e a visibilidade da diversidade linguística e cultural dos povos indígenas." },
                    { 504, false, 4, 125, "O desaparecimento das línguas indígenas em razão da ampliação dos registros censitários." },

                    { 505, false, 1, 126, "A neutralização da função ideológica dos meios de comunicação e a emancipação automática dos usuários." },
                    { 506, true, 2, 126, "A reprodução da massificação e da alienação em favor de interesses hegemônicos." },
                    { 507, false, 3, 126, "A eliminação de interesses econômicos na circulação de informações digitais." },
                    { 508, false, 4, 126, "A substituição da comunicação de massa por uma produção cultural totalmente independente do mercado." },

                    { 509, true, 1, 127, "Escravidão, castas, estamentos e classes." },
                    { 510, false, 2, 127, "Feudalismo, nacionalidade, religião e hereditariedade." },
                    { 511, false, 3, 127, "Castas, comuna, partidos e nacionalidade." },
                    { 512, false, 4, 127, "Escravidão, democracia, cidadania e divisão territorial." },

                    { 513, false, 1, 128, "Política, jurídica e econômica." },
                    { 514, true, 2, 128, "Econômica, social e política." },
                    { 515, false, 3, 128, "Cultural, religiosa e jurídica." },
                    { 516, false, 4, 128, "Pública, privada e comportamental." },

                    { 517, false, 1, 129, "A relação entre o crescimento populacional e a taxa de desemprego." },
                    { 518, false, 2, 129, "A proporção entre a produção agrícola e o comércio internacional." },
                    { 519, true, 3, 129, "O grau de concentração da renda entre os diferentes grupos de uma população." },
                    { 520, false, 4, 129, "A relação entre o produto interno bruto e o volume de exportações." },

                    { 521, false, 1, 130, "Segurança, habitação e infraestrutura." },
                    { 522, false, 2, 130, "Saúde, transportes e sustentabilidade." },
                    { 523, true, 3, 130, "Educação, saúde e economia, representada pela renda." },
                    { 524, false, 4, 130, "Segurança, religião e participação política." }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            for (var id = 489; id <= 524; id++)
            {
                migrationBuilder.DeleteData(
                    table: "Alternativas",
                    keyColumn: "Id",
                    keyValue: id);
            }

            for (var id = 122; id <= 130; id++)
            {
                migrationBuilder.DeleteData(
                    table: "Questoes",
                    keyColumn: "Id",
                    keyValue: id);
            }
        }
    }
}
