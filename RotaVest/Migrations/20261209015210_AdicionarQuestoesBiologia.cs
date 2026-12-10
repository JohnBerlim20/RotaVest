using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RotaVest.Migrations
{
    public partial class AdicionarQuestoesBiologia : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Questoes",
                columns: new[] { "Id", "Ano", "ConteudoId", "Dificuldade", "Enunciado", "Explicacao", "Vestibular" },
                values: new object[,]
                {
                    {
                        55, null, 14, "Fácil",
                        "A Biologia Celular, também chamada de Citologia, estuda a estrutura e o funcionamento das células. Com base na organização celular, uma célula eucarionte apresenta quais componentes básicos?",
                        "As células eucariontes apresentam membrana plasmática, citoplasma e núcleo delimitado por membrana. O núcleo abriga o material genético, enquanto o citoplasma contém as organelas responsáveis por diferentes atividades celulares.",
                        null
                    },
                    {
                        56, null, 14, "Médio",
                        "Segundo a teoria celular, analise as afirmações: I. Os seres vivos são constituídos por uma ou mais células. II. A célula é a unidade estrutural e funcional dos seres vivos. III. No interior das células ocorrem atividades essenciais à vida. IV. Novas células surgem a partir de células preexistentes. Quais afirmações estão corretas?",
                        "As quatro afirmações estão corretas e sintetizam princípios da teoria celular. A célula é a unidade básica dos organismos, abriga processos fundamentais à vida e novas células são formadas pela divisão de células preexistentes.",
                        null
                    },
                    {
                        57, null, 14, "Fácil",
                        "As células eucariontes possuem organelas especializadas, cada uma desempenhando funções específicas. As mitocôndrias, por exemplo, são responsáveis principalmente por qual processo?",
                        "As mitocôndrias realizam a respiração celular, processo que libera energia a partir de moléculas orgânicas e permite a produção de ATP, utilizado nas atividades da célula. A síntese de proteínas ocorre nos ribossomos, a digestão intracelular nos lisossomos e o processamento de substâncias no complexo golgiense.",
                        null
                    },
                    {
                        58, null, 14, "Fácil",
                        "As células apresentam substâncias orgânicas e inorgânicas. Entre os carboidratos, alguns desempenham função energética, enquanto outros têm função estrutural. Nas células vegetais, qual estrutura possui função estrutural associada à celulose?",
                        "A parede celular vegetal é formada principalmente por celulose, um polissacarídeo com função estrutural que contribui para a sustentação e a proteção da célula. Outros carboidratos também podem atuar como reserva energética, como o amido nos vegetais.",
                        null
                    },
                    {
                        59, null, 14, "Difícil",
                        "(UNIFESP, adaptada) Analise as afirmações sobre organização e divisão celular: I. As células do corpo humano apresentam maior semelhança com células heterotróficas, como as das amebas, do que com algas unicelulares fotossintetizantes. II. A meiose ocorre em células diploides e pode produzir células-filhas haploides. III. As células procariontes possuem todas as organelas citoplasmáticas das eucariontes, diferenciando-se apenas pela ausência de núcleo delimitado. Assinale a alternativa correta.",
                        "As afirmações I e II estão corretas. As células humanas são heterotróficas, assim como as amebas, enquanto as algas citadas realizam fotossíntese. Na meiose, uma célula diploide pode originar células haploides. A afirmação III está incorreta porque os procariontes não possuem organelas membranosas típicas das células eucariontes nem núcleo delimitado por membrana.",
                        "UNIFESP"
                    },
                    {
                        60, null, 14, "Médio",
                        "(UFPB, adaptada) Apesar das diferenças entre células procariontes e eucariontes, existem estruturas presentes nos dois tipos celulares. Quais componentes são encontrados tanto em células procariontes quanto em eucariontes?",
                        "A membrana plasmática delimita a célula e controla a entrada e a saída de substâncias. Os ribossomos realizam a síntese de proteínas. Essas duas estruturas estão presentes tanto em células procariontes quanto em eucariontes. Mitocôndrias e lisossomos, por sua vez, não são encontrados em procariontes.",
                        "UFPB"
                    },
                    {
                        61, null, 14, "Difícil",
                        "(UFMS, adaptada) Analise as relações entre organelas e funções celulares: I. Os lisossomos realizam a respiração celular. II. O complexo golgiense modifica, armazena e participa da secreção de substâncias. III. O retículo endoplasmático participa do transporte intracelular de substâncias. IV. Os ribossomos realizam a síntese de proteínas. Quais afirmações estão corretas?",
                        "Estão corretas as afirmações II, III e IV. O complexo golgiense modifica, armazena e direciona substâncias; o retículo endoplasmático participa da síntese e do transporte de materiais; e os ribossomos são responsáveis pela síntese proteica. A respiração celular ocorre principalmente nas mitocôndrias, não nos lisossomos.",
                        "UFMS"
                    },
                    {
                        62, null, 14, "Médio",
                        "(Fuvest-SP, adaptada) As células vegetais possuem estruturas que não estão presentes nas células animais. Entre as características que distinguem uma célula vegetal típica, destacam-se a presença de parede celular e de cloroplastos. Qual alternativa relaciona corretamente essas estruturas a suas funções?",
                        "A parede celular, constituída principalmente por celulose, confere proteção e sustentação. Os cloroplastos contêm clorofila e realizam a fotossíntese, processo que utiliza água, gás carbônico e energia luminosa para produzir matéria orgânica e liberar oxigênio.",
                        "Fuvest-SP"
                    },
                    {
                        63, null, 15, "Médio",
                        "(UFC, adaptada) A erva-de-passarinho e algumas bromélias podem crescer sobre outras plantas. A erva-de-passarinho retira água e sais minerais da planta hospedeira, enquanto as bromélias utilizam a outra planta apenas como suporte, sem retirar seus nutrientes. Essas relações ecológicas são, respectivamente:",
                        "A erva-de-passarinho estabelece uma relação de parasitismo, pois retira recursos da planta hospedeira e causa prejuízo a ela. As bromélias que apenas utilizam outra planta como apoio estabelecem epifitismo, uma forma de inquilinismo em que o organismo utiliza outro como suporte, sem retirar nutrientes dele.",
                        "UFC"
                    },
                    {
                        64, null, 15, "Médio",
                        "(ITA, adaptada) No ciclo do carbono, organismos fotossintetizantes retiram dióxido de carbono da atmosfera e incorporam esse carbono à matéria orgânica. Para favorecer o armazenamento de carbono nos ecossistemas por períodos mais longos, qual medida é mais adequada?",
                        "Evitar o desmatamento e estimular o reflorestamento contribui para manter e ampliar o estoque de carbono na vegetação e nos solos. As plantas retiram CO2 da atmosfera pela fotossíntese e incorporam o carbono à matéria orgânica; a destruição das florestas reduz esse armazenamento e pode liberar carbono.",
                        "ITA"
                    },
                    {
                        65, null, 15, "Médio",
                        "(Fuvest, adaptada) O nitrogênio é essencial para a formação de proteínas e ácidos nucleicos. Embora seja abundante na atmosfera na forma de N2, a maior parte dos seres vivos não consegue utilizá-lo diretamente. Qual grupo de organismos desempenha papel fundamental na entrada do nitrogênio atmosférico nos ecossistemas?",
                        "Bactérias fixadoras de nitrogênio convertem o N2 atmosférico em compostos nitrogenados que podem ser incorporados aos ecossistemas e utilizados na formação de moléculas orgânicas. Esse processo, chamado fixação biológica do nitrogênio, é uma etapa fundamental do ciclo desse elemento.",
                        "Fuvest"
                    },
                    {
                        66, null, 15, "Médio",
                        "(PUC, adaptada) As cianobactérias são organismos procariontes capazes de realizar fotossíntese. Algumas espécies também realizam fixação biológica do nitrogênio. Essas características contribuem para sua capacidade de produzir matéria orgânica porque elas conseguem:",
                        "As cianobactérias realizam fotossíntese, utilizando CO2 para produzir matéria orgânica. Algumas espécies também fixam o nitrogênio atmosférico (N2), transformando-o em formas que podem ser incorporadas a compostos nitrogenados. Por isso, a alternativa correta associa a fixação de CO2 e N2 à produção de matéria orgânica.",
                        "PUC"
                    },
                    {
                        67, null, 15, "Médio",
                        "(Vunesp, adaptada) Considere três cadeias alimentares: I. vegetação → insetos → anfíbios → cobras; II. vegetação → coelho → gavião; III. fitoplâncton → zooplâncton → peixes → tubarão. Em qual cadeia há maior disponibilidade de energia para o nível trófico mais elevado?",
                        "A cadeia II possui menos transferências entre níveis tróficos: produtor, consumidor primário e consumidor secundário. A cada transferência, parte da energia é dissipada, principalmente na forma de calor. Assim, cadeias mais curtas tendem a disponibilizar maior quantidade de energia aos consumidores dos níveis mais elevados.",
                        "Vunesp"
                    },
                    {
                        68, null, 15, "Fácil",
                        "(UnB, adaptada) Em Ecologia, diferentes termos descrevem a organização dos seres vivos e sua relação com o ambiente. Como é denominado o local ou conjunto de condições ambientais em que uma determinada espécie vive?",
                        "O habitat é o local onde uma espécie vive, incluindo as condições ambientais associadas a esse espaço. População é o conjunto de indivíduos da mesma espécie em uma área; comunidade reúne populações de espécies diferentes; e ecossistema inclui os seres vivos e os componentes físicos e químicos do ambiente.",
                        "UnB"
                    },
                    {
                        69, null, 15, "Fácil",
                        "(UERJ, adaptada) Uma reportagem publicada em 30/08/2010 descreveu um incêndio que destruía pastagens e matas em Mato Grosso e mencionou a morte de bovinos na área atingida. Em uma cadeia alimentar de pastagem, o gado pode ser classificado como consumidor primário porque:",
                        "O consumidor primário alimenta-se diretamente dos produtores. Em uma cadeia alimentar de pastagem, o capim e outras plantas são produtores, enquanto o gado se alimenta da vegetação e, portanto, ocupa o nível de consumidor primário.",
                        "UERJ"
                    }
                });

            migrationBuilder.InsertData(
                table: "Alternativas",
                columns: new[] { "Id", "Correta", "Ordem", "QuestaoId", "Texto" },
                values: new object[,]
                {
                    { 221, false, 1, 55, "Parede celular, ribossomos e citoplasma." },
                    { 222, false, 2, 55, "Citoplasma, material genético e parede celular." },
                    { 223, true, 3, 55, "Membrana plasmática, citoplasma e núcleo definido." },
                    { 224, false, 4, 55, "Cápsula, membrana plasmática e DNA." },

                    { 225, false, 1, 56, "Apenas I e II." },
                    { 226, false, 2, 56, "Apenas I, II e III." },
                    { 227, false, 3, 56, "Apenas II, III e IV." },
                    { 228, true, 4, 56, "I, II, III e IV." },

                    { 229, false, 1, 57, "Síntese de proteínas." },
                    { 230, true, 2, 57, "Respiração celular e produção de ATP." },
                    { 231, false, 3, 57, "Digestão intracelular de substâncias." },
                    { 232, false, 4, 57, "Armazenamento e modificação de proteínas para secreção." },

                    { 233, false, 1, 58, "No hialoplasma celular." },
                    { 234, false, 2, 58, "Na membrana plasmática." },
                    { 235, false, 3, 58, "No peroxissomo." },
                    { 236, true, 4, 58, "Na parede celular." },

                    { 237, false, 1, 59, "Apenas I." },
                    { 238, false, 2, 59, "Apenas II." },
                    { 239, true, 3, 59, "I e II apenas." },
                    { 240, false, 4, 59, "I, II e III." },

                    { 241, false, 1, 60, "Membrana plasmática e mitocôndrias." },
                    { 242, false, 2, 60, "Mitocôndrias e ribossomos." },
                    { 243, false, 3, 60, "Ribossomos e lisossomos." },
                    { 244, true, 4, 60, "Membrana plasmática e ribossomos." },

                    { 245, false, 1, 61, "I e II apenas." },
                    { 246, false, 2, 61, "I e IV apenas." },
                    { 247, true, 3, 61, "II, III e IV." },
                    { 248, false, 4, 61, "I, II, III e IV." },

                    { 249, false, 1, 62, "Parede celular, responsável pela respiração, e mitocôndrias, responsáveis pela fotossíntese." },
                    { 250, true, 2, 62, "Parede celular, que oferece sustentação, e cloroplastos, que realizam a fotossíntese." },
                    { 251, false, 3, 62, "Lisossomos, que realizam fotossíntese, e ribossomos, que formam a parede celular." },
                    { 252, false, 4, 62, "Centríolos, que armazenam água, e mitocôndrias, que produzem clorofila." },

                    { 253, true, 1, 63, "Parasitismo e epifitismo." },
                    { 254, false, 2, 63, "Epifitismo e holoparasitismo." },
                    { 255, false, 3, 63, "Predatismo e competição interespecífica." },
                    { 256, false, 4, 63, "Inquilinismo com retirada de nutrientes e mutualismo obrigatório." },

                    { 257, false, 1, 64, "Controlar as atividades vulcânicas e impedir a ocorrência de fenômenos naturais." },
                    { 258, false, 2, 64, "Converter florestas em áreas agrícolas para ampliar a produção de alimentos." },
                    { 259, true, 3, 64, "Evitar o desmatamento e estimular o reflorestamento." },
                    { 260, false, 4, 64, "Reduzir a biodiversidade para diminuir a quantidade de organismos que respiram." },

                    { 261, false, 1, 65, "Algas marinhas, por absorverem diretamente o nitrogênio atmosférico." },
                    { 262, false, 2, 65, "Animais, por transformarem o nitrogênio do ar em proteínas." },
                    { 263, true, 3, 65, "Bactérias, especialmente as que realizam a fixação biológica do nitrogênio." },
                    { 264, false, 4, 65, "Fungos, por converterem diretamente o N2 em oxigênio." },

                    { 265, true, 1, 66, "Fixar CO2 pela fotossíntese e, em algumas espécies, também N2 pela fixação biológica." },
                    { 266, false, 2, 66, "Absorver cálcio e nitrogênio diretamente das rochas, sem realizar fotossíntese." },
                    { 267, false, 3, 66, "Fixar hidrogênio atmosférico e transformá-lo diretamente em glicose." },
                    { 268, false, 4, 66, "Degradar qualquer tipo de matéria orgânica e inorgânica para obter energia." },

                    { 269, false, 1, 67, "Apenas na cadeia I." },
                    { 270, false, 2, 67, "Apenas nas cadeias I e III." },
                    { 271, true, 3, 67, "Apenas na cadeia II." },
                    { 272, false, 4, 67, "Nas cadeias I, II e III, igualmente." },

                    { 273, true, 1, 68, "Habitat." },
                    { 274, false, 2, 68, "População." },
                    { 275, false, 3, 68, "Comunidade." },
                    { 276, false, 4, 68, "Nicho ecológico." },

                    { 277, true, 1, 69, "Porque se alimenta diretamente dos produtores, como o capim." },
                    { 278, false, 2, 69, "Porque produz seu próprio alimento por meio da fotossíntese." },
                    { 279, false, 3, 69, "Porque se alimenta exclusivamente de consumidores secundários." },
                    { 280, false, 4, 69, "Porque realiza a decomposição da matéria orgânica do solo." }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            for (var id = 221; id <= 280; id++)
            {
                migrationBuilder.DeleteData(
                    table: "Alternativas",
                    keyColumn: "Id",
                    keyValue: id);
            }

            for (var id = 55; id <= 69; id++)
            {
                migrationBuilder.DeleteData(
                    table: "Questoes",
                    keyColumn: "Id",
                    keyValue: id);
            }
        }
    }
}
