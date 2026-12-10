using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RotaVest.Migrations
{
    public partial class AdicionarQuestoesGeografia : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Questoes",
                columns: new[] { "Id", "Ano", "ConteudoId", "Dificuldade", "Enunciado", "Explicacao", "Vestibular" },
                values: new object[,]
                {
                    {
                        99, null, 22, "Médio",
                        "(UFG, adaptada) Aplicativos de navegação instalados em smartphones utilizam tecnologias que permitem identificar a posição do usuário, traçar rotas e registrar lugares visitados. O funcionamento desses serviços depende de um sistema de referência que possibilita localizar pontos na superfície terrestre. Qual elemento cartográfico constitui a base desse sistema de localização?",
                        "A localização utiliza a rede de coordenadas geográficas, formada por linhas de latitude e longitude relacionadas aos paralelos e meridianos. Integradas aos sistemas de posicionamento por satélite, essas coordenadas permitem determinar a posição de pontos na superfície terrestre.",
                        "UFG"
                    },
                    {
                        100, null, 22, "Médio",
                        "(ENEM, adaptada) Ao longo da história, os mapas foram produzidos para atender a diferentes interesses. Em muitos contextos, as representações cartográficas registraram principalmente informações consideradas importantes pelos grupos que detinham o poder, contribuindo para organizar e controlar territórios. De acordo com essa interpretação, a cartografia pode atuar como instrumento de:",
                        "O texto relaciona a produção de mapas ao exercício do poder sobre o território. Ao selecionar quais informações serão representadas e como serão organizadas, a cartografia pode apoiar estratégias de controle territorial e a manutenção da hegemonia de determinados grupos ou Estados.",
                        "ENEM"
                    },
                    {
                        101, null, 22, "Fácil",
                        "(UECE, adaptada) A Terra possui uma superfície aproximadamente esférica, mas os mapas são representações planas. A passagem da superfície curva do planeta para um plano produz deformações, que podem ser classificadas, por exemplo, como conformes, equivalentes, equidistantes ou azimutais. Qual sistema cartográfico permite realizar essa representação?",
                        "As projeções cartográficas são sistemas de representação que transferem informações da superfície curva da Terra para um plano. Como essa transformação envolve deformações, diferentes projeções preservam determinadas propriedades, como formas, áreas, distâncias ou direções, em detrimento de outras.",
                        "UECE"
                    },
                    {
                        102, null, 22, "Médio",
                        "(Einstein, adaptada) Um projeto de mapeamento em uma região impactada pela construção de um complexo industrial e portuário reuniu informações fornecidas pelas comunidades locais. O trabalho registrou áreas desapropriadas, lugares de pertencimento e conflitos territoriais que não apareciam adequadamente nos mapas oficiais. Nesse contexto, qual é a principal contribuição da cartografia social?",
                        "A cartografia social incorpora a perspectiva das comunidades na representação do espaço. Ela permite identificar formas de ocupação, registrar memórias e conflitos e contribuir para a compreensão e a demarcação de territórios em disputa.",
                        "Einstein"
                    },
                    {
                        103, null, 22, "Médio",
                        "(Acafe, adaptada) Dois mapas representam diferentes áreas: o primeiro utiliza escala numérica de 1:100.000.000 e o segundo, escala de 1:100.000. Considerando a relação entre escala, área representada e nível de detalhamento, qual afirmação está correta?",
                        "A escala 1:100.000.000 é menor que a escala 1:100.000, pois cada unidade no mapa corresponde a uma distância muito maior na realidade. Por isso, o primeiro mapa representa uma área mais ampla e apresenta menos detalhes. Em geral, quanto menor a escala, maior a área abrangida e menor o nível de detalhamento.",
                        "Acafe"
                    },
                    {
                        104, null, 23, "Fácil",
                        "A globalização é um processo de integração econômica e social que intensifica as trocas de mercadorias, serviços, informações e conhecimentos entre diferentes regiões do mundo. Para que esses fluxos ocorram de maneira rápida e contínua, é necessário construir redes que conectem os territórios. Em quais setores se encontra uma das principais bases materiais desse processo?",
                        "A globalização depende do desenvolvimento dos meios de transporte e de comunicação. As redes de rodovias, ferrovias, portos, aeroportos e telecomunicações permitem a circulação de pessoas, mercadorias, capitais e informações entre diferentes regiões do planeta.",
                        null
                    },
                    {
                        105, null, 23, "Médio",
                        "As atividades industriais globalizadas utilizam tecnologias avançadas e dependem cada vez mais da produção e circulação de conhecimentos. Nesse contexto, empresas de informática e de desenvolvimento de tecnologias ocupam posição de destaque na economia mundial. Esse destaque está associado principalmente à valorização de qual setor?",
                        "A globalização contemporânea está associada ao período técnico-científico-informacional, no qual ciência, tecnologia e informação influenciam diretamente a produção e a comercialização. Por isso, empresas ligadas à produção de conhecimento, como as de informática, assumem grande importância econômica.",
                        null
                    },
                    {
                        106, null, 23, "Médio",
                        "A globalização ampliou a integração dos mercados e a circulação de mercadorias e informações. Entretanto, esse processo não ocorre de forma igual em todas as regiões: alguns territórios dispõem de infraestrutura, tecnologia e recursos econômicos, enquanto outros permanecem menos conectados às redes mundiais. Uma consequência dessa integração desigual é a:",
                        "A globalização não beneficia nem integra todos os territórios da mesma maneira. Regiões com infraestrutura limitada e menor capacidade de inserção econômica podem ficar à margem dos fluxos globais, o que contribui para acentuar desigualdades econômicas e regionais.",
                        null
                    },
                    {
                        107, null, 23, "Médio",
                        "Uma empresa multinacional projeta seus produtos em um país, fabrica componentes em diferentes regiões do mundo e realiza a montagem final em outro território, escolhidos conforme custos, infraestrutura e disponibilidade de fornecedores. Essa organização da produção é uma característica da economia globalizada conhecida como:",
                        "A fragmentação da produção industrial ocorre quando diferentes etapas da fabricação são distribuídas por países ou regiões distintas. Essa estratégia permite às empresas aproveitar fatores locacionais mais vantajosos, como custos, infraestrutura e disponibilidade de fornecedores, reduzindo despesas de operação.",
                        null
                    }
                });

            migrationBuilder.InsertData(
                table: "Alternativas",
                columns: new[] { "Id", "Correta", "Ordem", "QuestaoId", "Texto" },
                values: new object[,]
                {
                    { 397, false, 1, 99, "Escala cartográfica, que determina a proporção entre as distâncias reais e as representadas no mapa." },
                    { 398, false, 2, 99, "Projeção cartográfica, que define a forma de representação da superfície terrestre em um plano." },
                    { 399, true, 3, 99, "Rede de coordenadas geográficas, que permite localizar pontos por meio de latitudes e longitudes." },
                    { 400, false, 4, 99, "Rosa dos ventos, que estabelece a posição exata de cada ponto da superfície terrestre." },

                    { 401, false, 1, 100, "Preservação de espaços naturais, sem relação com decisões políticas." },
                    { 402, false, 2, 100, "Revalorização de culturas locais, independentemente da organização territorial." },
                    { 403, true, 3, 100, "Sustentação de hegemonias territoriais e exercício do poder sobre determinadas áreas." },
                    { 404, false, 4, 100, "Eliminação das fronteiras políticas e das disputas entre os Estados." },

                    { 405, false, 1, 101, "Escalas cartográficas." },
                    { 406, false, 2, 101, "Coordenadas geográficas." },
                    { 407, false, 3, 101, "Fusos horários." },
                    { 408, true, 4, 101, "Projeções cartográficas." },

                    { 409, false, 1, 102, "Ampliar a valorização imobiliária e atrair investimentos sem considerar os moradores locais." },
                    { 410, false, 2, 102, "Estabelecer exclusivamente limites administrativos para a cobrança de impostos." },
                    { 411, true, 3, 102, "Identificar formas de ocupação e auxiliar na compreensão e demarcação de territórios em disputa." },
                    { 412, false, 4, 102, "Substituir os relatos das comunidades por mapas que apresentem apenas dados físicos naturais." },

                    { 413, false, 1, 103, "A escala 1:100.000.000 é maior e apresenta mais detalhes do que a escala 1:100.000." },
                    { 414, true, 2, 103, "A escala 1:100.000.000 é menor, representa uma área mais ampla e apresenta menos detalhes." },
                    { 415, false, 3, 103, "As duas escalas representam a mesma área e apresentam o mesmo nível de detalhamento." },
                    { 416, false, 4, 103, "A escala 1:100.000 é menor porque possui um denominador numérico inferior." },

                    { 417, false, 1, 104, "Protecionismo econômico e redução das relações comerciais internacionais." },
                    { 418, true, 2, 104, "Desenvolvimento dos meios de transporte e de comunicação." },
                    { 419, false, 3, 104, "Emprego exclusivo de técnicas tradicionais de produção agrícola." },
                    { 420, false, 4, 104, "Concentração de todas as atividades industriais nos países emergentes." },

                    { 421, true, 1, 105, "Produção de conhecimento e desenvolvimento tecnológico, como nas empresas de informática." },
                    { 422, false, 2, 105, "Exploração de bens primários, sem incorporação de tecnologia aos processos produtivos." },
                    { 423, false, 3, 105, "Produção artesanal voltada exclusivamente para mercados locais." },
                    { 424, false, 4, 105, "Extração de recursos minerais como principal atividade da economia informacional." },

                    { 425, false, 1, 106, "Distribuição uniforme da renda e eliminação das desigualdades regionais." },
                    { 426, false, 2, 106, "Melhoria automática da qualidade de vida em todas as regiões periféricas." },
                    { 427, true, 3, 106, "Acentuação das desigualdades econômicas e regionais entre diferentes territórios." },
                    { 428, false, 4, 106, "Redução dos fluxos de mercadorias e informações entre os países." },

                    { 429, true, 1, 107, "Fragmentação da produção industrial." },
                    { 430, false, 2, 107, "Concentração de todas as etapas produtivas em uma única unidade fabril." },
                    { 431, false, 3, 107, "Substituição das redes internacionais por sistemas produtivos exclusivamente locais." },
                    { 432, false, 4, 107, "Formação de grandes estoques como principal estratégia de redução dos custos." }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            for (var id = 397; id <= 432; id++)
            {
                migrationBuilder.DeleteData(
                    table: "Alternativas",
                    keyColumn: "Id",
                    keyValue: id);
            }

            for (var id = 99; id <= 107; id++)
            {
                migrationBuilder.DeleteData(
                    table: "Questoes",
                    keyColumn: "Id",
                    keyValue: id);
            }
        }
    }
}
