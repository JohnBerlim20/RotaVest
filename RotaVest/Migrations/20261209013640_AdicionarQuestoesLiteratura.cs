using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RotaVest.Migrations
{
    public partial class AdicionarQuestoesLiteratura : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Questoes",
                columns: new[] { "Id", "Ano", "ConteudoId", "Dificuldade", "Enunciado", "Explicacao", "Vestibular" },
                values: new object[,]
                {
                    {
                        37, null, 3, "Fácil",
                        "Leia a descrição de uma cantiga de Dom Dinis: a voz poética, apresentada como feminina, procura notícias do amado e dirige às flores uma pergunta repetida. As estrofes retomam estruturas semelhantes e terminam com um refrão.\n\nA partir dessas características, qual gênero do Trovadorismo está representado?",
                        "Trata-se de uma cantiga de amigo. Nesse gênero, o eu lírico feminino expressa saudade ou lamento pela ausência do amado. O paralelismo e o refrão reforçam a musicalidade e a repetição características dessas composições.",
                        null
                    },
                    {
                        38, null, 3, "Médio",
                        "Leia a síntese do início de Os Lusíadas, de Luís de Camões: o poema anuncia a celebração dos navegadores portugueses que atravessaram mares desconhecidos, enfrentaram perigos e realizaram feitos considerados extraordinários.\n\nQual característica da estética classicista é evidenciada por esse projeto poético?",
                        "O poema retoma a tradição épica para celebrar feitos heroicos e a expansão portuguesa. Essa escolha dialoga com modelos greco-romanos, valorizados pelo Classicismo, assim como o tom elevado e a composição formalmente equilibrada.",
                        null
                    },
                    {
                        39, null, 3, "Médio",
                        "Leia a síntese do soneto Formosura de D. Ângela, de Gregório de Matos: o eu lírico descreve a mulher por imagens de anjo e de sol, mas a beleza que o atrai também desperta receio de perdição espiritual.\n\nQue característica do Barroco se destaca nesse conflito?",
                        "O conflito entre atração e temor moral expressa o dualismo barroco, especialmente a tensão entre corpo e alma, desejo e culpa. As imagens exageradas e contrastantes reforçam a intensidade desse dilema.",
                        null
                    },
                    {
                        40, null, 3, "Fácil",
                        "Leia a síntese do soneto Sou Pastor, de Cláudio Manuel da Costa: o eu lírico apresenta-se como pastor, descreve o campo e o convívio com rebanhos e transforma a natureza em espaço de expressão de suas dores amorosas.\n\nQual ideal do Arcadismo aparece nessa construção?",
                        "O texto apresenta o bucolismo, ideal árcade que representa a vida no campo como simples e harmoniosa. A paisagem natural e a figura do pastor remetem ao locus amoenus, o lugar ameno valorizado pelo movimento.",
                        null
                    },
                    {
                        41, null, 3, "Médio",
                        "Leia a síntese de um trecho de Iracema, de José de Alencar: a cena apresenta o pajé Araquém em um episódio ritual ligado a Tupã, com referências à natureza e ao imaginário indígena.\n\nComo esse tratamento contribui para o projeto indianista do Romantismo brasileiro?",
                        "O Indianismo incorpora referências ao universo indígena e o transforma em símbolo de origem e identidade nacional. Em Iracema, essa representação participa da construção romântica de uma imagem mítica do Brasil.",
                        null
                    },
                    {
                        42, null, 4, "Médio",
                        "Leia o trecho do poema O trovador, de Mário de Andrade: “um tupi tangendo um alaúde”. A imagem aproxima uma referência indígena brasileira de um instrumento associado à tradição musical europeia.\n\nConsiderando a busca modernista por uma identidade nacional, o que essa aproximação sugere?",
                        "A imagem reúne referências indígenas e europeias, sugerindo que a identidade brasileira se forma pelo encontro e pela transformação de diferentes matrizes culturais. Essa síntese dialoga com a proposta antropofágica da primeira fase modernista.",
                        "ENEM"
                    },
                    {
                        43, null, 4, "Médio",
                        "No poema Poética, de Manuel Bandeira, o eu lírico rejeita um estilo de poesia excessivamente comedido, preso a regras e convenções, e defende uma expressão mais livre. O texto encerra essa defesa com a ideia de não aceitar um lirismo que não seja libertador.\n\nQual proposta estética modernista está presente no poema?",
                        "O poema propõe um novo lirismo, livre de convenções rígidas e de modelos tradicionais. Essa postura representa a ruptura modernista com padrões formais e com uma poesia considerada excessivamente comportada.",
                        "ENEM"
                    },
                    {
                        44, null, 4, "Médio",
                        "No poema Pronominais, de Oswald de Andrade, uma construção prescrita pela gramática é contraposta à forma espontânea usada na fala cotidiana. O exercício também apresenta a observação de um gramático de que a colocação do pronome pode variar em situações familiares e informais.\n\nQue posição os dois textos assumem diante da regra de colocação pronominal?",
                        "Os textos relativizam a regra gramatical ao reconhecer que o uso da língua varia conforme a situação comunicativa. O poema valoriza formas brasileiras de expressão, enquanto o comentário admite usos próprios da conversação informal.",
                        "ENEM"
                    },
                    {
                        45, null, 4, "Médio",
                        "Leia a síntese de Confidência do Itabirano, de Carlos Drummond de Andrade: o eu lírico associa sua personalidade à cidade onde nasceu, recorda elementos de sua terra e demonstra que, mesmo distante, a memória desse lugar continua causando emoção.\n\nComo o poema articula a experiência individual e a realidade coletiva?",
                        "A identidade do eu lírico é construída em relação à cidade e à comunidade de origem. A experiência particular da memória local ganha dimensão humana mais ampla, articulando o individual e o coletivo.",
                        "ENEM"
                    },
                    {
                        46, null, 4, "Médio",
                        "Leia a síntese de um trecho de Ferreira Gullar: o eu lírico se apresenta como um homem comum e convoca outras pessoas a lutar por uma sociedade melhor, mencionando problemas sociais e a força de uma ação coletiva.\n\nQue função da poesia é destacada nesse texto?",
                        "A poesia assume caráter de mobilização coletiva e de intervenção social. O eu lírico utiliza a palavra poética para aproximar pessoas e estimular uma ação conjunta diante das desigualdades.",
                        "ENEM"
                    }
                });

            migrationBuilder.InsertData(
                table: "Alternativas",
                columns: new[] { "Id", "Correta", "Ordem", "QuestaoId", "Texto" },
                values: new object[,]
                {
                    { 149, true, 1, 37, "Cantiga de amigo, marcada pela voz feminina, pelo paralelismo e pelo refrão." },
                    { 150, false, 2, 37, "Cantiga de amor, centrada na exaltação de um herói guerreiro." },
                    { 151, false, 3, 37, "Cantiga de escárnio, caracterizada pela crítica indireta e pela sátira social." },
                    { 152, false, 4, 37, "Cantiga de maldizer, marcada por ataques diretos e linguagem ofensiva." },

                    { 153, false, 1, 38, "A valorização da subjetividade e dos conflitos psicológicos individuais." },
                    { 154, true, 2, 38, "A retomada da epopeia e a exaltação de feitos heroicos inspiradas na Antiguidade clássica." },
                    { 155, false, 3, 38, "A rejeição dos modelos greco-romanos e a preferência pela linguagem coloquial." },
                    { 156, false, 4, 38, "A representação exclusiva de temas religiosos e de conflitos entre corpo e alma." },

                    { 157, false, 1, 39, "A objetividade científica e a descrição fiel da realidade cotidiana." },
                    { 158, false, 2, 39, "A simplicidade pastoril e a valorização da vida no campo." },
                    { 159, true, 3, 39, "O dualismo entre desejo e culpa, reforçado por contrastes e imagens exageradas." },
                    { 160, false, 4, 39, "A idealização heroica do indígena como origem da nacionalidade." },

                    { 161, false, 1, 40, "O pessimismo e a idealização da morte como forma de escapar da realidade." },
                    { 162, true, 2, 40, "O bucolismo e a representação da natureza como espaço de simplicidade e harmonia." },
                    { 163, false, 3, 40, "A crítica à urbanização e a denúncia das relações de trabalho industrial." },
                    { 164, false, 4, 40, "A fragmentação da linguagem e a ruptura radical com todas as formas poéticas." },

                    { 165, false, 1, 41, "A descrição documental e científica dos costumes indígenas, sem idealização." },
                    { 166, false, 2, 41, "A rejeição de elementos locais para reproduzir exclusivamente modelos europeus." },
                    { 167, false, 3, 41, "A representação do indígena como personagem secundário sem relação com a identidade nacional." },
                    { 168, true, 4, 41, "A valorização do universo indígena como elemento simbólico da formação da identidade brasileira." },

                    { 169, false, 1, 42, "A defesa da substituição completa da cultura brasileira pelos padrões europeus." },
                    { 170, true, 2, 42, "A síntese entre matrizes culturais indígenas e europeias na construção da identidade nacional." },
                    { 171, false, 3, 42, "A separação definitiva entre manifestações culturais populares e eruditas." },
                    { 172, false, 4, 42, "A valorização exclusiva das tradições indígenas, sem contato com outras culturas." },

                    { 173, false, 1, 43, "A restauração das regras clássicas de composição e da métrica rígida." },
                    { 174, false, 2, 43, "A eliminação de qualquer manifestação lírica da literatura." },
                    { 175, true, 3, 43, "A criação de um lirismo mais livre, em ruptura com convenções literárias tradicionais." },
                    { 176, false, 4, 43, "A retomada da linguagem rebuscada e do formalismo parnasiano." },

                    { 177, false, 1, 44, "A defesa de que a língua deve ser usada apenas conforme a norma-padrão formal." },
                    { 178, true, 2, 44, "O reconhecimento de que o uso linguístico varia conforme o contexto e a situação comunicativa." },
                    { 179, false, 3, 44, "A afirmação de que não existem regras gramaticais em nenhuma situação." },
                    { 180, false, 4, 44, "A condenação de todas as formas de linguagem utilizadas na conversação cotidiana." },

                    { 181, false, 1, 45, "A descrição da cidade como espaço sem influência sobre a formação do indivíduo." },
                    { 182, false, 2, 45, "A oposição entre memória individual e qualquer forma de pertencimento coletivo." },
                    { 183, true, 3, 45, "A construção da identidade pessoal por meio da relação com a cidade e a comunidade de origem." },
                    { 184, false, 4, 45, "A substituição das lembranças pessoais por uma narrativa histórica impessoal." },

                    { 185, false, 1, 46, "A preservação da poesia como atividade distante dos problemas sociais." },
                    { 186, false, 2, 46, "A exaltação de conquistas individuais sem participação da coletividade." },
                    { 187, false, 3, 46, "A defesa de uma linguagem exclusivamente ornamental, sem intenção crítica." },
                    { 188, true, 4, 46, "A mobilização coletiva e a possibilidade de intervenção social por meio da poesia." }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            for (var id = 149; id <= 188; id++)
            {
                migrationBuilder.DeleteData(
                    table: "Alternativas",
                    keyColumn: "Id",
                    keyValue: id);
            }

            for (var id = 37; id <= 46; id++)
            {
                migrationBuilder.DeleteData(
                    table: "Questoes",
                    keyColumn: "Id",
                    keyValue: id);
            }
        }
    }
}
