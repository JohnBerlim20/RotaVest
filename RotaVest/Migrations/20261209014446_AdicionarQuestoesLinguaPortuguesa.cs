using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RotaVest.Migrations
{
    public partial class AdicionarQuestoesLinguaPortuguesa : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Questoes",
                columns: new[] { "Id", "Ano", "ConteudoId", "Dificuldade", "Enunciado", "Explicacao", "Vestibular" },
                values: new object[,]
                {
                    {
                        47, null, 2, "Médio",
                        "Leia o trecho: \"A ciência política organiza a vida coletiva e orienta as demais áreas do conhecimento para que contribuam ao bem comum. Por isso, as decisões públicas devem considerar as necessidades da sociedade.\" O texto apresenta uma ideia central e utiliza argumentos para defender uma posição sobre a importância da ciência política. Considerando sua finalidade comunicativa, a que gênero textual ele corresponde?",
                        "O trecho apresenta uma posição sobre a importância da ciência política e a sustenta por meio de justificativas. Essa presença de uma tese e de argumentos caracteriza o texto de opinião, cujo objetivo é expor e defender um ponto de vista sobre determinado assunto.",
                        null
                    },
                    {
                        48, 2007, 2, "Fácil",
                        "(ENEM - 2007, adaptada) Em uma questão sobre gêneros textuais, é apresentada uma carta de Mário de Andrade dirigida a Carlos Drummond. Considere este trecho adaptado para fins didáticos: \"Carlos, fiquei surpreso com seu entusiasmo pela candidatura. Confesso que tenho dúvidas e gostaria de conversar melhor sobre o assunto. Escrevo porque nossa amizade permite que eu compartilhe minhas opiniões com franqueza. Um abraço, seu amigo.\" Qual característica permite identificar esse gênero como uma carta pessoal?",
                        "A carta pessoal é dirigida a alguém com quem o remetente mantém uma relação de proximidade. A presença de vocativo, marcas de pessoalidade, manifestação de opinião e despedida informal são características desse gênero. O texto apresenta uma comunicação direta entre pessoas conhecidas.",
                        "ENEM"
                    },
                    {
                        49, null, 2, "Fácil",
                        "Leia a descrição de uma cena inspirada no romance O primo Basílio, de Eça de Queirós: \"Luísa estava sentada à mesa, usando um roupão escuro. Seus cabelos claros estavam presos no alto da cabeça, e os anéis em seus dedos brilhavam enquanto ela apoiava o cotovelo e observava o jornal.\" Considerando a construção do trecho, qual é sua finalidade predominante?",
                        "A finalidade predominante é descrever. O trecho apresenta detalhes da aparência, das roupas, dos cabelos e dos gestos da personagem. Esses elementos ajudam o leitor a construir uma imagem da cena e da personagem, em vez de apresentar uma sequência de acontecimentos.",
                        null
                    },
                    {
                        50, null, 2, "Médio",
                        "Leia o trecho de um editorial: \"A circulação de notícias falsas prejudica o debate público e pode causar danos concretos à sociedade. Para enfrentar esse problema, é necessário verificar a origem das informações, consultar fontes confiáveis e responsabilizar quem produz conteúdos fraudulentos de forma deliberada.\" Considerando a finalidade e a organização das ideias, qual tipologia textual predomina nesse gênero?",
                        "O editorial apresenta uma posição institucional ou argumentativa sobre um tema de interesse coletivo e utiliza justificativas para defender essa posição. Por isso, predomina a tipologia dissertativo-argumentativa, que organiza uma tese e argumentos para influenciar a opinião do leitor.",
                        null
                    },
                    {
                        51, 2014, 1, "Difícil",
                        "(FUVEST - 2014, adaptada) Leia o trecho: \"A chamada 'civilização pós-moderna' trouxe avanços tecnológicos. O chamado 'livre jogo do mercado' ampliou determinadas desigualdades, enquanto o 'resto do mundo' passou a ser tratado como uma categoria à parte.\" No texto, as aspas são utilizadas com diferentes intenções. Considere, respectivamente, as expressões 'civilização pós-moderna', 'livre jogo do mercado' e 'resto do mundo'. Qual sequência apresenta as funções das aspas em cada caso?",
                        "Na primeira expressão, as aspas indicam ressalva ou distanciamento do autor em relação ao uso do termo. Na segunda, destacam uma expressão própria do vocabulário da economia, funcionando como jargão de uma área. Na terceira, assinalam uma expressão de caráter pejorativo que o autor não assume como sua. Portanto, a sequência é restrição, jargão e sentido pejorativo não assumido.",
                        "FUVEST"
                    },
                    {
                        52, 2012, 1, "Médio",
                        "(ENEM - 2012, adaptada) Leia o texto: \"José de Alencar (1829-1877), autor de O guarani e Iracema, destacou-se na literatura brasileira e também atuou como jornalista, dramaturgo, advogado e político. Parte de seu acervo, até então pouco conhecido, seria digitalizada para ampliar o acesso do público a seus escritos.\" Com base nas informações apresentadas, qual é uma das principais contribuições da digitalização desse acervo?",
                        "A digitalização amplia o acesso público às obras e contribui para preservar a memória linguística e a identidade nacional. A importância de José de Alencar ultrapassa seus romances mais conhecidos, pois sua produção registra aspectos da língua, da cultura e da história brasileiras.",
                        "ENEM"
                    },
                    {
                        53, 2016, 1, "Médio",
                        "(UERJ - 2016/1, adaptada) Leia o argumento: \"Todo abacate é verde. O Incrível Hulk é verde. Logo, o Incrível Hulk é um abacate.\" O raciocínio apresenta uma conclusão que não decorre necessariamente das duas afirmações anteriores, pois outros elementos além dos abacates também podem ser verdes. Qual procedimento caracteriza esse tipo de sofisma?",
                        "O argumento comete uma generalização indevida, pois parte de uma característica comum a todos os abacates e conclui, equivocadamente, que qualquer elemento com essa característica pertence ao mesmo grupo. O fato de todos os abacates serem verdes não significa que tudo o que é verde seja um abacate.",
                        "UERJ"
                    },
                    {
                        54, 2013, 1, "Médio",
                        "(FATEC - 2013, adaptada) Leia o texto: \"Ao trocar de celular, o narrador tenta aprender a utilizar o aparelho consultando um manual extenso. As instruções, em vez de facilitar a tarefa, tornam-se tão numerosas e confusas que ele compara o material a um labirinto. Mais tarde, ao tentar configurar outros equipamentos, enfrenta dificuldades semelhantes.\" Considerando a experiência relatada, qual conclusão pode ser inferida pelo leitor?",
                        "O narrador critica manuais cujas instruções são tão complexas que não ajudam o usuário a compreender e utilizar os aparelhos. O texto utiliza humor e situações cotidianas para mostrar que informações excessivas ou pouco claras podem tornar improdutivo um material que deveria facilitar o uso dos equipamentos.",
                        "FATEC"
                    }
                });

            migrationBuilder.InsertData(
                table: "Alternativas",
                columns: new[] { "Id", "Correta", "Ordem", "QuestaoId", "Texto" },
                values: new object[,]
                {
                    { 189, false, 1, 47, "Texto narrativo, pois apresenta uma sequência de acontecimentos envolvendo personagens." },
                    { 190, true, 2, 47, "Texto de opinião, pois apresenta um ponto de vista sustentado por argumentos." },
                    { 191, false, 3, 47, "Texto injuntivo, pois orienta o leitor por meio de instruções e comandos." },
                    { 192, false, 4, 47, "Texto descritivo, pois se limita a caracterizar um espaço físico ou uma pessoa." },

                    { 193, true, 1, 48, "É dirigida a uma pessoa conhecida e apresenta marcas de proximidade e expressão pessoal." },
                    { 194, false, 2, 48, "É destinada a um público amplo e apresenta linguagem impessoal e institucional." },
                    { 195, false, 3, 48, "Tem como finalidade principal divulgar produtos e convencer consumidores." },
                    { 196, false, 4, 48, "Apresenta instruções obrigatórias para a realização de uma atividade." },

                    { 197, false, 1, 49, "Narrar uma sequência de acontecimentos que modifica a situação da personagem." },
                    { 198, true, 2, 49, "Descrever características físicas, vestimentas e gestos da personagem." },
                    { 199, false, 3, 49, "Defender uma opinião sobre os hábitos e as escolhas da personagem." },
                    { 200, false, 4, 49, "Ensinar o leitor a reproduzir as ações realizadas pela personagem." },

                    { 201, false, 1, 50, "Narrativo, pois organiza os fatos em uma sequência temporal e apresenta personagens." },
                    { 202, false, 2, 50, "Descritivo, pois apresenta exclusivamente características de pessoas e lugares." },
                    { 203, true, 3, 50, "Dissertativo-argumentativo, pois defende uma posição por meio de argumentos." },
                    { 204, false, 4, 50, "Injuntivo, pois apresenta uma sequência de ordens para executar uma tarefa." },

                    { 205, true, 1, 51, "Ressalva ou distanciamento do termo; jargão de uma área do conhecimento; sentido pejorativo não assumido pelo autor." },
                    { 206, false, 2, 51, "Sentido pejorativo; ressalva do autor; citação de fala de personagem." },
                    { 207, false, 3, 51, "Jargão de uma área; sentido pejorativo; indicação de título de obra." },
                    { 208, false, 4, 51, "Citação literal; indicação de ironia; destaque de palavra estrangeira." },

                    { 209, false, 1, 52, "Substituir a leitura das obras originais por resumos produzidos digitalmente." },
                    { 210, true, 2, 52, "Preservar a memória linguística e a identidade nacional, ampliando o acesso aos escritos do autor." },
                    { 211, false, 3, 52, "Restringir o acesso às obras aos pesquisadores especializados em literatura." },
                    { 212, false, 4, 52, "Demonstrar que a produção de José de Alencar se limitou à atividade política." },

                    { 213, false, 1, 53, "Enumeração incorreta, pois apresenta uma lista incompleta de características." },
                    { 214, true, 2, 53, "Generalização indevida, pois conclui que tudo o que é verde pertence ao grupo dos abacates." },
                    { 215, false, 3, 53, "Contradição temporal, pois mistura acontecimentos de épocas diferentes." },
                    { 216, false, 4, 53, "Falsa causa, pois atribui um acontecimento a outro sem relação comprovada." },

                    { 217, false, 1, 54, "Os equipamentos atuais são impossíveis de utilizar, mesmo quando possuem funções simples." },
                    { 218, false, 2, 54, "Os usuários devem aprender todas as funções dos aparelhos antes de começar a utilizá-los." },
                    { 219, true, 3, 54, "Manuais com instruções excessivas ou pouco claras podem confundir e deixar de cumprir sua função de orientar." },
                    { 220, false, 4, 54, "A tecnologia deve ser abandonada, pois os equipamentos antigos eram sempre mais eficientes." }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            for (var id = 189; id <= 220; id++)
            {
                migrationBuilder.DeleteData(
                    table: "Alternativas",
                    keyColumn: "Id",
                    keyValue: id);
            }

            for (var id = 47; id <= 54; id++)
            {
                migrationBuilder.DeleteData(
                    table: "Questoes",
                    keyColumn: "Id",
                    keyValue: id);
            }
        }
    }
}
