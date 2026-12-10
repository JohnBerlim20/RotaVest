using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RotaVest.Migrations
{
    public partial class AdicionarQuestoesHistoria : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Questoes",
                columns: new[] { "Id", "Ano", "ConteudoId", "Dificuldade", "Enunciado", "Explicacao", "Vestibular" },
                values: new object[,]
                {
                    {
                        108, null, 20, "Médio",
                        "(VUNESP, adaptada) Durante o século XVI, o viajante alemão Hans Staden realizou viagens ao território que hoje corresponde ao Brasil. Em uma delas, trabalhou para os portugueses na região de Bertioga, foi capturado pelos Tupinambás e permaneceu como prisioneiro por vários meses. O relato de suas experiências foi publicado em seu país natal em 1557. Qual título ficou conhecido na edição brasileira dessa obra?",
                        "Os relatos das viagens e do período em que Hans Staden esteve entre os Tupinambás ficaram conhecidos no Brasil pelo título Duas viagens ao Brasil. A obra é uma fonte histórica sobre os contatos entre europeus e povos indígenas no início da colonização portuguesa.",
                        "VUNESP"
                    },
                    {
                        109, null, 20, "Fácil",
                        "(IBFC, adaptada) Em 1494, Portugal e Espanha assinaram um acordo que estabeleceu uma linha imaginária para dividir entre as duas Coroas as terras que poderiam ser encontradas durante as navegações atlânticas. Qual foi o nome desse tratado?",
                        "O Tratado de Tordesilhas foi assinado em 1494 por Portugal e Espanha. Ele estabeleceu uma linha imaginária a 370 léguas a oeste das ilhas de Cabo Verde, definindo áreas de exploração destinadas às duas monarquias ibéricas.",
                        "IBFC"
                    },
                    {
                        110, null, 20, "Médio",
                        "(AMEOSC, adaptada) Após dificuldades na administração das capitanias hereditárias, a Coroa portuguesa instituiu, em 1548, o Governo-Geral. O governador-geral tornou-se a principal autoridade da administração colonial, contando com funcionários responsáveis por diferentes áreas. Quais eram as principais áreas administrativas sob sua responsabilidade?",
                        "O Governo-Geral centralizou a administração colonial e atribuiu ao governador-geral responsabilidades relacionadas à Justiça, à Fazenda e à defesa militar. Para auxiliá-lo, foram estabelecidos cargos como ouvidor-mor, provedor-mor e capitão-mor, ligados respectivamente à Justiça, à Fazenda e à defesa.",
                        "AMEOSC"
                    },
                    {
                        111, null, 20, "Médio",
                        "(IBGP, adaptada) Em 1807, as tropas de Napoleão Bonaparte invadiram Portugal. A Coroa portuguesa havia se recusado a aderir ao Bloqueio Continental imposto pela França contra a Inglaterra. Diante da ameaça de invasão, a família real portuguesa transferiu-se para o Brasil em 1808. Qual acontecimento europeu motivou diretamente essa transferência?",
                        "A transferência da Corte portuguesa ocorreu em razão da invasão napoleônica de Portugal, em 1807. Como Portugal não aderiu ao Bloqueio Continental contra a Inglaterra, tornou-se alvo das tropas francesas. Para evitar a captura da família real e preservar o governo monárquico, a Corte foi transferida para o Brasil em 1808.",
                        "IBGP"
                    },
                    {
                        112, null, 20, "Fácil",
                        "A cidade de Salvador começou a ser construída em 1549, no contexto da implantação do Governo-Geral. O primeiro governador-geral português chegou à colônia naquele ano para organizar a administração e estabelecer a sede do governo. Quem foi esse governador-geral?",
                        "Tomé de Sousa foi o primeiro governador-geral do Brasil. Ele chegou em 1549 e participou da fundação de Salvador, que se tornou a sede do Governo-Geral e um importante centro administrativo da colonização portuguesa.",
                        null
                    },
                    {
                        113, null, 20, "Fácil",
                        "A Revolta de Beckman ocorreu entre 1684 e 1685 e foi organizada por integrantes da elite local que estavam insatisfeitos com aspectos do comércio e com a atuação das autoridades coloniais em relação à mão de obra indígena. Em qual capitania ocorreu esse movimento?",
                        "A Revolta de Beckman ocorreu no Maranhão, tendo como um de seus principais centros a cidade de São Luís. O movimento expressou a insatisfação de setores da elite local com questões relacionadas ao comércio da região e ao tratamento dado aos povos indígenas.",
                        null
                    },
                    {
                        114, null, 20, "Médio",
                        "Durante o período colonial, os franceses tentaram estabelecer núcleos de ocupação no território português na América, contestando a divisão estabelecida pelo Tratado de Tordesilhas. Esses projetos de colonização ficaram conhecidos por dois nomes. Quais foram eles?",
                        "Os franceses estabeleceram a França Antártica, na região da atual cidade do Rio de Janeiro, e a França Equinocial, na região do atual Maranhão. Essas tentativas de ocupação estavam relacionadas à contestação francesa da divisão territorial estabelecida entre Portugal e Espanha pelo Tratado de Tordesilhas.",
                        null
                    },
                    {
                        115, null, 21, "Fácil",
                        "O período conhecido como República da Espada corresponde aos primeiros anos da República brasileira, entre 1889 e 1894. Recebeu esse nome porque o país foi governado inicialmente por dois militares. Quais foram esses presidentes?",
                        "A República da Espada foi governada por Deodoro da Fonseca e Floriano Peixoto. O período começou com a Proclamação da República, em 1889, e terminou em 1894, quando Prudente de Morais assumiu a Presidência como primeiro presidente civil eleito pelo voto popular.",
                        null
                    },
                    {
                        116, null, 21, "Fácil",
                        "Durante a Era Vargas, foi criado um programa de rádio destinado a divulgar informações sobre as ações e realizações do governo. Criado em 1935, o programa ganhou importância durante o Estado Novo e passou a integrar a estrutura de comunicação oficial do regime. Qual era o nome desse programa?",
                        "O programa chamava-se Hora do Brasil. Criado em 1935, era utilizado para divulgar as realizações do governo de Getúlio Vargas. Durante o Estado Novo, ficou ligado ao Departamento de Imprensa e Propaganda (DIP), desempenhando funções informativas, culturais e cívicas.",
                        null
                    },
                    {
                        117, null, 21, "Médio",
                        "Em 1947, durante o governo de Eurico Gaspar Dutra, o Brasil aproximou-se diplomaticamente dos Estados Unidos e rompeu relações com a União Soviética, no contexto inicial da Guerra Fria. Nesse cenário, qual partido político brasileiro foi colocado na ilegalidade?",
                        "O Partido Comunista do Brasil (PCB) foi colocado na ilegalidade em 1947. A decisão ocorreu em um contexto de anticomunismo e alinhamento do governo Dutra aos Estados Unidos durante a Guerra Fria. Além do fechamento do partido, os mandatos de representantes eleitos por ele foram cassados.",
                        null
                    },
                    {
                        118, null, 21, "Médio",
                        "Em 13 de dezembro de 1968, durante o governo de Artur da Costa e Silva, uma reunião do Conselho de Segurança Nacional foi realizada no Palácio das Laranjeiras, no Rio de Janeiro. A decisão tomada nesse encontro ampliou o autoritarismo do regime militar e resultou na edição do Ato Institucional nº 5 (AI-5). Como ficou conhecida essa reunião?",
                        "A reunião ficou conhecida como Missa Negra. Realizada em 13 de dezembro de 1968, ela deliberou pelo endurecimento do regime militar e abriu caminho para a edição do AI-5, que ampliou os poderes do Executivo, restringiu direitos e intensificou a repressão política.",
                        null
                    },
                    {
                        119, null, 21, "Médio",
                        "Em 1985, Tancredo Neves venceu a eleição indireta realizada pelo Colégio Eleitoral para assumir a Presidência da República no processo de transição do regime militar para a democracia. Ele foi internado antes da posse e morreu em abril daquele ano, sem assumir o cargo. Quem venceu a eleição de 1985?",
                        "Tancredo Neves foi o candidato escolhido pelo Colégio Eleitoral em 1985, derrotando Paulo Maluf. Sua internação antes da posse e sua morte, em abril de 1985, fizeram com que o vice-presidente eleito, José Sarney, assumisse a Presidência. O episódio marcou a transição para o período democrático.",
                        null
                    },
                    {
                        120, null, 21, "Médio",
                        "O Plano Real foi implantado em 1994 com o objetivo de estabilizar a economia brasileira após um longo período de inflação elevada. O plano foi iniciado durante o governo de um presidente que assumiu após o impeachment de Fernando Collor. Durante qual governo teve início o Plano Real?",
                        "O Plano Real começou durante o governo de Itamar Franco, que assumiu a Presidência após o impeachment de Fernando Collor. A equipe econômica responsável pelo plano contou com a participação de Fernando Henrique Cardoso, então ministro da Fazenda. A implantação do plano contribuiu para controlar a inflação.",
                        null
                    },
                    {
                        121, null, 21, "Médio",
                        "Na década de 1920, jovens oficiais do Exército brasileiro organizaram movimentos de contestação às práticas políticas das oligarquias que dominavam a Primeira República. Esses militares criticavam aspectos do sistema político e defendiam mudanças na organização nacional. Como ficou conhecido esse movimento político e militar?",
                        "O movimento ficou conhecido como Tenentismo. Formado principalmente por jovens oficiais do Exército, expressava insatisfação com o domínio das oligarquias e com as práticas políticas da Primeira República. O movimento contribuiu para a crise do sistema oligárquico na década de 1920.",
                        null
                    }
                });

            migrationBuilder.InsertData(
                table: "Alternativas",
                columns: new[] { "Id", "Correta", "Ordem", "QuestaoId", "Texto" },
                values: new object[,]
                {
                    { 433, true, 1, 108, "Duas viagens ao Brasil." },
                    { 434, false, 2, 108, "O Karaíba." },
                    { 435, false, 3, 108, "Contos indígenas brasileiros." },
                    { 436, false, 4, 108, "A terra dos mil povos." },

                    { 437, true, 1, 109, "Tratado de Tordesilhas." },
                    { 438, false, 2, 109, "Tratado de Madri." },
                    { 439, false, 3, 109, "Tratado de Versalhes." },
                    { 440, false, 4, 109, "Tratado de Petrópolis." },

                    { 441, false, 1, 110, "Apenas a organização da produção agrícola e a distribuição de terras entre os colonos." },
                    { 442, true, 2, 110, "A administração e fiscalização de assuntos relacionados à Justiça, à Fazenda e aos militares." },
                    { 443, false, 3, 110, "A direção exclusiva das atividades religiosas e da catequização dos povos indígenas." },
                    { 444, false, 4, 110, "A extinção imediata de todas as capitanias hereditárias e dos cargos locais." },

                    { 445, false, 1, 111, "A independência das Treze Colônias e a formação dos Estados Unidos." },
                    { 446, false, 2, 111, "A Revolução Francesa e a queda definitiva da monarquia portuguesa." },
                    { 447, true, 3, 111, "A invasão napoleônica de Portugal após a recusa portuguesa em aderir ao Bloqueio Continental." },
                    { 448, false, 4, 111, "A expansão dos movimentos de independência nas colônias espanholas da América." },

                    { 449, false, 1, 112, "Mem de Sá." },
                    { 450, true, 2, 112, "Tomé de Sousa." },
                    { 451, false, 3, 112, "Duarte da Costa." },
                    { 452, false, 4, 112, "Marquês de Pombal." },

                    { 453, true, 1, 113, "Maranhão." },
                    { 454, false, 2, 113, "Pernambuco." },
                    { 455, false, 3, 113, "Bahia." },
                    { 456, false, 4, 113, "Rio de Janeiro." },

                    { 457, false, 1, 114, "França Meridional e Nova Paris." },
                    { 458, true, 2, 114, "França Antártica e França Equinocial." },
                    { 459, false, 3, 114, "Nova Lusitânia e França Ocidental." },
                    { 460, false, 4, 114, "França Setentrional e Nova Bretanha." },

                    { 461, false, 1, 115, "Prudente de Morais e Campos Sales." },
                    { 462, true, 2, 115, "Deodoro da Fonseca e Floriano Peixoto." },
                    { 463, false, 3, 115, "Hermes da Fonseca e Artur Bernardes." },
                    { 464, false, 4, 115, "Getúlio Vargas e Eurico Gaspar Dutra." },

                    { 465, true, 1, 116, "Hora do Brasil." },
                    { 466, false, 2, 116, "Voz do Povo." },
                    { 467, false, 3, 116, "Trabalho no Brasil." },
                    { 468, false, 4, 116, "Vargas e o Povo." },

                    { 469, false, 1, 117, "Partido Trabalhista Brasileiro (PTB)." },
                    { 470, false, 2, 117, "União Democrática Nacional (UDN)." },
                    { 471, true, 3, 117, "Partido Comunista do Brasil (PCB)." },
                    { 472, false, 4, 117, "Partido Social Democrático (PSD)." },

                    { 473, false, 1, 118, "Cúpula da Censura." },
                    { 474, true, 2, 118, "Missa Negra." },
                    { 475, false, 3, 118, "Linha Dura." },
                    { 476, false, 4, 118, "Quartel de 1968." },

                    { 477, false, 1, 119, "José Sarney." },
                    { 478, false, 2, 119, "Fernando Collor de Mello." },
                    { 479, true, 3, 119, "Tancredo Neves." },
                    { 480, false, 4, 119, "Ulysses Guimarães." },

                    { 481, false, 1, 120, "Fernando Collor de Mello." },
                    { 482, true, 2, 120, "Itamar Franco." },
                    { 483, false, 3, 120, "Fernando Henrique Cardoso." },
                    { 484, false, 4, 120, "José Sarney." },

                    { 485, false, 1, 121, "Positivismo." },
                    { 486, false, 2, 121, "Revolta da Armada." },
                    { 487, true, 3, 121, "Tenentismo." },
                    { 488, false, 4, 121, "Doutrina de Segurança Nacional." }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            for (var id = 433; id <= 488; id++)
            {
                migrationBuilder.DeleteData(
                    table: "Alternativas",
                    keyColumn: "Id",
                    keyValue: id);
            }

            for (var id = 108; id <= 121; id++)
            {
                migrationBuilder.DeleteData(
                    table: "Questoes",
                    keyColumn: "Id",
                    keyValue: id);
            }
        }
    }
}
