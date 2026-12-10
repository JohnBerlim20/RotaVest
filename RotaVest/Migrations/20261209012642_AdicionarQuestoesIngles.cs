using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RotaVest.Migrations
{
    public partial class AdicionarQuestoesIngles : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Questoes",
                columns: new[] { "Id", "Ano", "ConteudoId", "Dificuldade", "Enunciado", "Explicacao", "Vestibular" },
                values: new object[,]
                {
                    {
                        27, 2018, 5, "Médio",
                        "TEXT I\nKhan Academy is a non-profit organization that offers free educational materials to learners anywhere.\n\nTEXT II\nA commentator argues that online lessons do not necessarily transform education when they simply reproduce a model in which teachers speak and students listen. He defends creating better learning experiences, not merely doing the same things more efficiently.\n\n(ENEM - 2018, adaptada) Qual é a intenção principal do autor do Texto II ao comentar a proposta da Khan Academy?",
                        "O Texto II questiona a ideia de que a educação melhora apenas porque a transmissão de conteúdo se torna mais eficiente. O autor defende uma transformação mais profunda das práticas de ensino e aprendizagem, propondo experiências educacionais melhores, e não somente a reprodução do modelo tradicional em plataformas digitais.",
                        "ENEM"
                    },
                    {
                        28, 2018, 5, "Fácil",
                        "San Francisco has many people living on the streets who have little or no access to showers. To address this problem, a local project turns retired city buses into mobile shower stations, aiming to offer thousands of showers each week.\n\n(ENEM - 2018, adaptada) Qual é o principal objetivo do projeto descrito no texto?",
                        "O texto apresenta um projeto que transforma ônibus desativados em estações móveis de banho. A iniciativa busca ampliar o acesso à higiene pessoal para pessoas em situação de rua, que enfrentam dificuldades para encontrar locais adequados para tomar banho.",
                        "ENEM"
                    },
                    {
                        29, 2018, 5, "Médio",
                        "In George Orwell's novel 1984, two characters discuss where the past exists. One says that it is preserved in written records and in human memory. The other points out that the Party controls every record and memory, and claims that it can therefore control the past.\n\n(ENEM - 2018, adaptada) De acordo com o texto, o poder do Estado totalitário é exercido principalmente por meio do(a):",
                        "O trecho relaciona o controle do passado ao domínio dos registros e das memórias. Ao controlar as informações documentadas e aquilo de que as pessoas se lembram, o Partido consegue interferir na maneira como a história é conhecida e compreendida.",
                        "ENEM"
                    },
                    {
                        30, 2018, 5, "Médio",
                        "Some people tell the poet not to write in English because it is not her first language. She responds that the variety of English she uses, shaped by Indian influences, belongs to her and expresses her feelings, wishes and hopes.\n\n(ENEM - 2018, adaptada) O posicionamento da poeta em relação à língua inglesa demonstra que ela:",
                        "A poeta reconhece a língua inglesa como parte de sua identidade, mesmo que não seja sua língua materna e que sua forma de utilizá-la receba influências indianas. Ela afirma sua liberdade de expressão e mostra que a língua também pode representar sua experiência cultural e pessoal.",
                        "ENEM"
                    },
                    {
                        31, null, 6, "Fácil",
                        "Complete the sentence with the correct form of the verb in Simple Present: She ___ her pet. (love)",
                        "A alternativa correta é 'loves'. O Simple Present é utilizado para expressar hábitos, rotinas e fatos. Como o sujeito 'she' está na terceira pessoa do singular, acrescentamos -s ao verbo: 'She loves her pet'.",
                        null
                    },
                    {
                        32, null, 6, "Fácil",
                        "Complete the sentence with the correct form of the verb in Present Continuous: They ___ the book now. (read)",
                        "A alternativa correta é 'are reading'. O Present Continuous descreve uma ação que está acontecendo no momento da fala. Sua estrutura é o verbo to be no presente (am, is ou are) seguido do verbo principal com -ing. Como o sujeito é 'they', usamos 'are'.",
                        null
                    },
                    {
                        33, null, 6, "Médio",
                        "Read the sentence: 'My friends traveled to New York yesterday.' Which alternative presents its correct interrogative form in Simple Past?",
                        "A alternativa correta é 'Did your friends travel to New York yesterday?'. Na forma interrogativa do Simple Past, utiliza-se o auxiliar 'did' antes do sujeito e o verbo principal retorna à forma base, sem a terminação -ed. Portanto, não se deve usar 'traveled' depois de 'did'.",
                        null
                    },
                    {
                        34, null, 6, "Médio",
                        "Which sentence is in the Past Continuous and describes an action in progress in the past?",
                        "A alternativa correta é 'We were watching TV'. O Past Continuous é formado pelo verbo to be no passado (was/were) seguido do verbo principal com -ing. Como o sujeito é 'we', utiliza-se 'were': 'were watching'.",
                        null
                    },
                    {
                        35, null, 6, "Fácil",
                        "Complete the sentence in Simple Future using WILL + the base form of the verb: I ___ dinner tomorrow. (cook)",
                        "A alternativa correta é 'will cook'. O Simple Future pode ser formado por will + verbo na forma base. A expressão 'tomorrow' indica que a ação ocorrerá no futuro: 'I will cook dinner tomorrow'.",
                        null
                    },
                    {
                        36, null, 6, "Médio",
                        "Read the sentence: 'They had already gone when she arrived.' What is the function of the Past Perfect in this sentence?",
                        "O Past Perfect indica uma ação que aconteceu antes de outra ação também situada no passado. Na frase, 'they had already gone' informa que eles já tinham saído antes de 'she arrived' (ela chegar). Sua estrutura é had + particípio passado do verbo principal.",
                        null
                    }
                });

            migrationBuilder.InsertData(
                table: "Alternativas",
                columns: new[] { "Id", "Correta", "Ordem", "QuestaoId", "Texto" },
                values: new object[,]
                {
                    { 109, true, 1, 27, "Criticar uma concepção de ensino limitada à transmissão de informações e defender experiências de aprendizagem melhores." },
                    { 110, false, 2, 27, "Elogiar a substituição completa das escolas por plataformas digitais." },
                    { 111, false, 3, 27, "Defender que os estudantes aprendam somente por meio de aulas expositivas." },
                    { 112, false, 4, 27, "Afirmar que o acesso gratuito aos materiais é o único objetivo importante da educação." },

                    { 113, false, 1, 28, "Oferecer emprego aos moradores de rua na manutenção de ônibus municipais." },
                    { 114, true, 2, 28, "Ampliar o acesso a banhos e à higiene pessoal para pessoas em situação de rua." },
                    { 115, false, 3, 28, "Transformar ônibus desativados em abrigos permanentes para turistas." },
                    { 116, false, 4, 28, "Substituir os serviços de transporte público por veículos particulares." },

                    { 117, false, 1, 29, "Pela proibição de manifestações culturais e artísticas." },
                    { 118, false, 2, 29, "Pela eliminação de todas as formas de comunicação entre os cidadãos." },
                    { 119, true, 3, 29, "Pelo domínio dos registros históricos e das memórias das pessoas." },
                    { 120, false, 4, 29, "Pela preservação de diferentes versões da história sem interferência política." },

                    { 121, false, 1, 30, "Acredita que somente a língua materna pode expressar sentimentos verdadeiros." },
                    { 122, true, 2, 30, "Reconhece a língua inglesa que utiliza como parte de sua identidade cultural e pessoal." },
                    { 123, false, 3, 30, "Rejeita qualquer influência de sua cultura de origem sobre a língua inglesa." },
                    { 124, false, 4, 30, "Defende que todos os escritores devem utilizar exclusivamente o inglês padrão." },

                    { 125, false, 1, 31, "love" },
                    { 126, true, 2, 31, "loves" },
                    { 127, false, 3, 31, "loving" },
                    { 128, false, 4, 31, "loved" },

                    { 129, false, 1, 32, "read" },
                    { 130, false, 2, 32, "reads" },
                    { 131, false, 3, 32, "reading" },
                    { 132, true, 4, 32, "are reading" },

                    { 133, false, 1, 33, "Do your friends travel to New York yesterday?" },
                    { 134, false, 2, 33, "Do your friends traveled to New York yesterday?" },
                    { 135, true, 3, 33, "Did your friends travel to New York yesterday?" },
                    { 136, false, 4, 33, "Did your friends traveled to New York yesterday?" },

                    { 137, false, 1, 34, "We watch TV." },
                    { 138, true, 2, 34, "We were watching TV." },
                    { 139, false, 3, 34, "We are watching TV." },
                    { 140, false, 4, 34, "We had watched TV." },

                    { 141, false, 1, 35, "I am cook dinner tomorrow." },
                    { 142, false, 2, 35, "I cooked dinner tomorrow." },
                    { 143, true, 3, 35, "I will cook dinner tomorrow." },
                    { 144, false, 4, 35, "I cooks dinner tomorrow." },

                    { 145, false, 1, 36, "Indica uma ação que está acontecendo no momento da fala." },
                    { 146, true, 2, 36, "Indica uma ação passada que ocorreu antes de outra ação também passada." },
                    { 147, false, 3, 36, "Indica um hábito que continua acontecendo no presente." },
                    { 148, false, 4, 36, "Indica uma ação futura que será concluída em um momento determinado." }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            for (var id = 109; id <= 148; id++)
            {
                migrationBuilder.DeleteData(
                    table: "Alternativas",
                    keyColumn: "Id",
                    keyValue: id);
            }

            for (var id = 27; id <= 36; id++)
            {
                migrationBuilder.DeleteData(
                    table: "Questoes",
                    keyColumn: "Id",
                    keyValue: id);
            }
        }
    }
}
