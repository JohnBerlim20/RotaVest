using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RotaVest.Migrations
{
    public partial class AdicionarQuestoesFilosofia : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Questoes",
                columns: new[] { "Id", "Ano", "ConteudoId", "Dificuldade", "Enunciado", "Explicacao", "Vestibular" },
                values: new object[,]
                {
                    {
                        89, 2012, 25, "Médio",
                        "(VUNESP - 2012, adaptada) Um artigo discute o preconceito e observa que nem todo julgamento prévio possui a mesma natureza: algumas antecipações podem funcionar como cautela diante de situações desconhecidas, enquanto outras atribuem características depreciativas e hostis a pessoas ou grupos considerados diferentes. Segundo essa reflexão, qual atitude contribui para superar os preconceitos que produzem comportamentos agressivos?",
                        "A superação do preconceito exige reflexão crítica e capacidade de distinguir julgamentos prévios que podem funcionar como cautela de preconceitos que desqualificam pessoas e grupos. O ponto central não é aceitar indiscriminadamente qualquer julgamento, mas reconhecer e combater aqueles que sustentam hostilidade e discriminação.",
                        "VUNESP"
                    },
                    {
                        90, 2017, 25, "Médio",
                        "(ENEM - 2017, adaptada) Uma pessoa precisa de dinheiro emprestado e sabe que não conseguirá pagar. Mesmo assim, considera prometer o pagamento em uma data futura para conseguir o empréstimo. De acordo com a ética de Immanuel Kant, por que essa promessa não pode ser considerada moralmente correta?",
                        "Para Kant, uma ação deve poder ser convertida em uma regra universal, válida para todos em situações semelhantes. Se todos prometessem pagar sabendo que não cumpririam a promessa, a confiança nesse tipo de compromisso deixaria de existir. Portanto, a máxima da falsa promessa não pode ser universalizada e contraria o dever moral.",
                        "ENEM"
                    },
                    {
                        91, null, 25, "Médio",
                        "Leia a ideia apresentada por Aristóteles em Ética a Nicômaco: a virtude é uma disposição de caráter relacionada à escolha e consiste numa mediania determinada pela razão prática. Segundo essa concepção, em que consiste a virtude ética?",
                        "Para Aristóteles, a virtude ética corresponde à justa medida entre dois extremos: o excesso e a falta. Essa mediania não é necessariamente uma média matemática, pois depende da situação e deve ser definida pela razão prática. A virtude é, portanto, uma disposição para escolher de maneira equilibrada.",
                        null
                    },
                    {
                        92, 2014, 25, "Médio",
                        "(VUNESP - 2014, adaptada) Um debate sobre testes de medicamentos em animais apresenta dois aspectos: de um lado, o sofrimento dos animais submetidos aos experimentos; de outro, a possibilidade de que esses testes contribuam para desenvolver tratamentos que salvem vidas humanas. Sob o ponto de vista filosófico, qual problema ético está no centro dessa discussão?",
                        "O debate envolve a legitimidade do domínio humano sobre a natureza e sobre outros seres vivos. A questão exige refletir sobre os limites morais da intervenção humana, considerando tanto o sofrimento dos animais quanto os possíveis benefícios científicos e médicos para a sociedade.",
                        "VUNESP"
                    },
                    {
                        93, null, 25, "Médio",
                        "Um texto define tolerância como a disposição para admitir que outras pessoas tenham maneiras diferentes de pensar, agir e sentir. Entretanto, apresenta um limite: aceitar uma prática violenta contra um grupo vulnerável significaria tolerar a própria intolerância. Qual conclusão é coerente com essa reflexão ética?",
                        "A tolerância implica respeitar diferenças de pensamento e comportamento, mas não exige aceitar práticas que negam a dignidade e os direitos de outras pessoas. Uma atitude intolerante não deve ser legitimada em nome da tolerância, pois isso permitiria que a própria convivência respeitosa fosse destruída.",
                        null
                    },
                    {
                        94, null, 24, "Fácil",
                        "(Adaptada do Toda Matéria) A Filosofia Antiga surgiu entre os gregos por volta do século VII a.C. e costuma ser organizada em três períodos principais. Quais são esses períodos, considerando a divisão apresentada nos estudos introdutórios de Filosofia?",
                        "A divisão apresentada compreende o período pré-socrático, marcado pela investigação racional da natureza; o período socrático, voltado também para questões relativas ao ser humano; e o período helenístico, no qual se destacam reflexões sobre o bem viver e a tranquilidade da vida. Alguns estudiosos também distinguem um período de sistematização associado especialmente a Aristóteles.",
                        null
                    },
                    {
                        95, null, 24, "Médio",
                        "(Adaptada do Toda Matéria) Na organização da cidade ideal proposta por Platão, as funções sociais correspondem à parte da alma que predomina em cada grupo. A alma racional relaciona-se à sabedoria; a irascível, à coragem; e a concupiscível, aos desejos e necessidades. Qual correspondência entre parte da alma e função na cidade está correta?",
                        "Na cidade ideal de Platão, os governantes são associados à alma racional, pois devem conduzir a cidade com sabedoria. Os guardiões ou soldados são associados à alma irascível, ligada à coragem. Artesãos e comerciantes relacionam-se à parte concupiscível, ligada aos desejos e às necessidades materiais.",
                        null
                    },
                    {
                        96, null, 24, "Médio",
                        "(Adaptada do Toda Matéria) Aristóteles organiza o conhecimento em três grandes categorias: saber prático, saber produtivo e saber teórico. Analise as afirmações: I. Ética e política pertencem ao saber prático. II. A Física pertence ao saber produtivo. III. As ciências naturais e a ontologia pertencem ao saber produtivo. IV. Física, Matemática e Filosofia integram o saber teórico. V. Poética e Retórica são exemplos de saber produtivo. Quais afirmações estão corretas?",
                        "Estão corretas I, IV e V. O saber prático inclui ética e política, pois orienta a ação. O saber teórico busca o conhecimento, incluindo Física, Matemática e Filosofia. O saber produtivo está relacionado à criação ou produção de algo, categoria em que se inserem Poética e Retórica. Por isso, II e III estão incorretas.",
                        null
                    },
                    {
                        97, null, 24, "Médio",
                        "(Adaptada do Toda Matéria) Uma corrente da Filosofia Antiga questiona a possibilidade de alcançar certezas definitivas sobre a realidade. Diante de argumentos opostos que parecem igualmente defensáveis, seus representantes recomendam suspender o julgamento para evitar afirmações dogmáticas. Qual corrente filosófica apresenta essa posição?",
                        "A posição é característica do ceticismo. Diante da dificuldade de estabelecer uma verdade definitiva, o cético recomenda a epokhé, isto é, a suspensão do juízo. Essa atitude está relacionada à busca da ataraxia, entendida como tranquilidade da alma diante das incertezas.",
                        null
                    },
                    {
                        98, null, 24, "Médio",
                        "(Adaptada do Toda Matéria) Aristóteles propõe quatro causas para explicar a existência e a transformação dos seres: material, formal, eficiente e final. Considerando essas definições, assinale a alternativa INCORRETA.",
                        "A alternativa incorreta é a que atribui à causa eficiente a pergunta “o que é?”. Essa pergunta corresponde à causa formal, que define a forma ou a essência de algo. A causa material indica de que algo é feito; a eficiente identifica o agente que produz a mudança; e a final aponta sua finalidade ou propósito.",
                        null
                    }
                });

            migrationBuilder.InsertData(
                table: "Alternativas",
                columns: new[] { "Id", "Correta", "Ordem", "QuestaoId", "Texto" },
                values: new object[,]
                {
                    { 357, true, 1, 89, "Analisar criticamente os julgamentos prévios, distinguindo cautela de preconceitos que difundem hostilidade e discriminação." },
                    { 358, false, 2, 89, "Adotar todos os julgamentos prévios como verdades, pois eles fazem parte da convivência social." },
                    { 359, false, 3, 89, "Substituir a reflexão individual por uma regra que proíba qualquer opinião sobre diferenças culturais." },
                    { 360, false, 4, 89, "Separar as pessoas em grupos de amigos e inimigos para evitar conflitos sociais." },

                    { 361, false, 1, 90, "A promessa é moralmente correta sempre que permite resolver uma necessidade imediata." },
                    { 362, false, 2, 90, "As consequências favoráveis para quem pede o empréstimo justificam a quebra do compromisso." },
                    { 363, true, 3, 90, "A máxima da falsa promessa não pode ser universalizada sem comprometer a própria confiança nos compromissos." },
                    { 364, false, 4, 90, "A moral depende apenas dos resultados práticos, independentemente da intenção e do dever." },

                    { 365, false, 1, 91, "Na escolha permanente de um dos extremos, seja o excesso, seja a falta." },
                    { 366, true, 2, 91, "Na justa medida entre o excesso e a falta, determinada pela razão prática." },
                    { 367, false, 3, 91, "Na busca do prazer imediato, mesmo quando isso prejudica outras pessoas." },
                    { 368, false, 4, 91, "Na obediência automática aos costumes, sem reflexão sobre as ações." },

                    { 369, true, 1, 92, "À legitimidade do domínio humano sobre a natureza e aos limites éticos da intervenção sobre outros seres vivos." },
                    { 370, false, 2, 92, "À disputa entre partidos políticos pelo controle das instituições científicas." },
                    { 371, false, 3, 92, "À defesa de que toda pesquisa científica deve ser interrompida, independentemente de seus métodos." },
                    { 372, false, 4, 92, "À garantia do direito de propriedade das empresas farmacêuticas sobre os animais utilizados." },

                    { 373, false, 1, 93, "A tolerância exige aceitar qualquer prática, mesmo quando ela viola a dignidade de outras pessoas." },
                    { 374, false, 2, 93, "A tolerância e a intolerância são atitudes equivalentes nas relações sociais." },
                    { 375, true, 3, 93, "Respeitar diferenças não significa legitimar ações intolerantes ou violentas contra outras pessoas." },
                    { 376, false, 4, 93, "A convivência ética depende de impedir a manifestação de qualquer diferença de pensamento." },

                    { 377, false, 1, 94, "Período clássico, medieval e moderno." },
                    { 378, true, 2, 94, "Período pré-socrático, socrático e helenístico." },
                    { 379, false, 3, 94, "Período patrístico, escolástico e iluminista." },
                    { 380, false, 4, 94, "Período pré-socrático, medieval e renascentista." },

                    { 381, false, 1, 95, "A alma racional corresponde aos artesãos e comerciantes, pois está ligada aos desejos materiais." },
                    { 382, true, 2, 95, "A alma irascível corresponde aos guardiões, pois está ligada à coragem necessária à defesa da cidade." },
                    { 383, false, 3, 95, "A alma concupiscível corresponde aos governantes, pois representa a sabedoria política." },
                    { 384, false, 4, 95, "A alma irascível corresponde aos governantes, pois representa o conhecimento racional." },

                    { 385, true, 1, 96, "I, IV e V." },
                    { 386, false, 2, 96, "I, II e III." },
                    { 387, false, 3, 96, "II, III e IV." },
                    { 388, false, 4, 96, "I, II, IV e V." },

                    { 389, false, 1, 97, "Estoicismo, que defende a busca do prazer como finalidade da vida." },
                    { 390, false, 2, 97, "Epicurismo, que recomenda a suspensão de todo conhecimento científico." },
                    { 391, true, 3, 97, "Ceticismo, que propõe a suspensão do juízo diante da incerteza." },
                    { 392, false, 4, 97, "Platonismo, que considera os sentidos a única fonte de conhecimento verdadeiro." },

                    { 393, false, 1, 98, "A causa final responde à pergunta sobre a finalidade ou o propósito de algo." },
                    { 394, true, 2, 98, "A causa eficiente responde à pergunta “o que é?” e define a essência de um objeto." },
                    { 395, false, 3, 98, "A causa material indica os elementos que compõem fisicamente um ser ou objeto." },
                    { 396, false, 4, 98, "A causa eficiente identifica o agente que produziu ou transformou algo." }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            for (var id = 357; id <= 396; id++)
            {
                migrationBuilder.DeleteData(
                    table: "Alternativas",
                    keyColumn: "Id",
                    keyValue: id);
            }

            for (var id = 89; id <= 98; id++)
            {
                migrationBuilder.DeleteData(
                    table: "Questoes",
                    keyColumn: "Id",
                    keyValue: id);
            }
        }
    }
}
