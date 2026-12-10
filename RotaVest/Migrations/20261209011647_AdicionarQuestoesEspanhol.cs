using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RotaVest.Migrations
{
    public partial class AdicionarQuestoesEspanhol : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Questoes",
                columns: new[] { "Id", "Ano", "ConteudoId", "Dificuldade", "Enunciado", "Explicacao", "Vestibular" },
                values: new object[,]
                {
                    {
                        19, 2018, 7, "Médio",
                        "(ENEM - 2018, adaptada) Em manifestações realizadas na Espanha, jovens ocuparam ruas e praças e divulgaram frases de protesto como ‘La llaman crisis, pero es estafa’ e ‘No falta dinero: sobran ladrones’. Ao reproduzir diretamente essas frases, qual é a intenção do enunciador?",
                        "A reprodução direta das frases permite que as reivindicações dos manifestantes sejam apresentadas com suas próprias palavras. Assim, o enunciador dá visibilidade e voz ao movimento popular, em vez de apenas descrevê-lo indiretamente.",
                        "ENEM"
                    },
                    {
                        20, 2018, 7, "Médio",
                        "(ENEM - 2018, adaptada) Em um trecho de ‘Crónica de una muerte anunciada’, a mãe de Santiago Nasar era conhecida por interpretar sonhos, mas não identificou neles nenhum ‘augurio aciago’ relacionado ao filho. Considerando o contexto, o que essa expressão significa?",
                        "A expressão ‘augurio aciago’ significa mau presságio ou mau agouro. No contexto do romance, refere-se aos sinais de um destino trágico que a mãe de Santiago não conseguiu reconhecer nos sonhos do filho.",
                        "ENEM"
                    },
                    {
                        21, 2016, 7, "Médio",
                        "(ENEM - 2016, adaptada) No texto ‘Inestabilidad estable’, o autor questiona a ideia de que seja possível alcançar uma estabilidade duradoura em uma sociedade submetida a mudanças constantes. O que o título, formado por dois termos contraditórios, expressa?",
                        "O título combina ‘inestabilidad’ (instabilidade) e ‘estable’ (estável) para construir um paradoxo. A ideia é mostrar que a própria instabilidade se tornou permanente: a sociedade vive em transformação contínua, fazendo da mudança uma condição constante.",
                        "ENEM"
                    },
                    {
                        22, 2015, 7, "Médio",
                        "(ENEM - 2015, adaptada) No texto ‘Emigrantes’, são apresentadas duas atitudes possíveis diante da experiência migratória: manter os vínculos emocionais com a pátria de origem ou integrar-se à nova cultura. Entretanto, o autor afirma que raramente é possível escolher uma dessas atitudes de forma absoluta. Qual dilema é vivenciado pelo emigrante?",
                        "O texto apresenta o sentimento de pertencer a dois mundos. O emigrante mantém referências de sua origem, mas também passa a viver em uma nova cultura. Como geralmente não consegue se integrar completamente a apenas um desses universos, enfrenta uma condição de pertencimento dividido, situada entre as duas realidades.",
                        "ENEM"
                    },
                    {
                        23, null, 8, "Médio",
                        "(UPF - adaptada) Na frase ‘Es importante que la educación sea accesible a todos’, em qual tempo e modo verbal está conjugada a forma ‘sea’?",
                        "‘Sea’ é a forma da terceira pessoa do singular do presente do subjuntivo do verbo ‘ser’. O subjuntivo é empregado em contextos que expressam, entre outras possibilidades, desejo, dúvida, recomendação ou avaliação, como ocorre na construção ‘Es importante que...’.",
                        "UPF"
                    },
                    {
                        24, 2009, 8, "Médio",
                        "(PUC-RJ - 2009, adaptada) Na frase ‘No cupo más gente en la sala’, a forma verbal ‘cupo’ está conjugada no pretérito perfecto simple. Qual é o infinitivo correspondente?",
                        "‘Cupo’ é uma forma irregular do pretérito perfecto simple, na terceira pessoa do singular, do verbo ‘caber’. Portanto, o infinitivo correspondente é ‘caber’, que significa ter espaço suficiente ou poder ser acomodado em determinado lugar.",
                        "PUC-RJ"
                    },
                    {
                        25, null, 8, "Fácil",
                        "Leia a frase: ‘Camila no se movió del café porque esperaba que él apareciera’. Qual relação de sentido é estabelecida pela conjunção ‘porque’?",
                        "A conjunção ‘porque’ introduz a causa ou o motivo de uma ação. Na frase, Camila permaneceu no café porque tinha esperança de que a pessoa esperada aparecesse; portanto, a oração apresenta a razão pela qual ela não se moveu.",
                        null
                    },
                    {
                        26, null, 8, "Médio",
                        "Leia: ‘Aunque las redes sociales facilitan la comunicación, también pueden afectar la privacidad. Por consiguiente, conviene establecer límites en su uso’. As expressões ‘aunque’ e ‘por consiguiente’ estabelecem, respectivamente, quais relações de sentido?",
                        "‘Aunque’ é uma conjunção concessiva: apresenta uma circunstância que não impede a ideia principal, isto é, apesar de facilitarem a comunicação, as redes também podem afetar a privacidade. ‘Por consiguiente’ é uma locução conjuntiva consecutiva ou ilativa, pois introduz uma conclusão ou consequência do que foi apresentado anteriormente.",
                        null
                    }
                });

            migrationBuilder.InsertData(
                table: "Alternativas",
                columns: new[] { "Id", "Correta", "Ordem", "QuestaoId", "Texto" },
                values: new object[,]
                {
                    { 77, false, 1, 19, "Provocar os manifestantes e desqualificar suas reivindicações." },
                    { 78, true, 2, 19, "Dar voz ao movimento popular e divulgar suas reivindicações." },
                    { 79, false, 3, 19, "Defender que os protestos não possuem relação com a situação econômica." },
                    { 80, false, 4, 19, "Apresentar as frases como decisões oficiais do governo espanhol." },

                    { 81, false, 1, 20, "Uma lembrança feliz que anuncia uma mudança positiva." },
                    { 82, false, 2, 20, "Uma interpretação dos sonhos que modifica os acontecimentos futuros." },
                    { 83, true, 3, 20, "Um mau presságio relacionado ao destino trágico de Santiago." },
                    { 84, false, 4, 20, "Uma referência aos lugares visitados por Santiago durante os sonhos." },

                    { 85, false, 1, 21, "A permanência dos valores defendidos pelas gerações anteriores." },
                    { 86, false, 2, 21, "A possibilidade de impedir as mudanças por meio da estabilidade financeira." },
                    { 87, false, 3, 21, "A oposição entre a vida rural e o desenvolvimento tecnológico." },
                    { 88, true, 4, 21, "A instabilidade constante de uma sociedade marcada por mudanças contínuas." },

                    { 89, true, 1, 22, "O sentimento de pertencer a dois mundos sem se integrar completamente a apenas um deles." },
                    { 90, false, 2, 22, "A necessidade de abandonar definitivamente a cultura de origem." },
                    { 91, false, 3, 22, "A impossibilidade de aprender os costumes do país de destino." },
                    { 92, false, 4, 22, "A dificuldade de encontrar emprego durante a experiência migratória." },

                    { 93, false, 1, 23, "Pretérito imperfecto do indicativo." },
                    { 94, false, 2, 23, "Presente do indicativo." },
                    { 95, true, 3, 23, "Presente do subjuntivo." },
                    { 96, false, 4, 23, "Pretérito perfecto simple do indicativo." },

                    { 97, false, 1, 24, "Coger." },
                    { 98, true, 2, 24, "Caber." },
                    { 99, false, 3, 24, "Cubrir." },
                    { 100, false, 4, 24, "Cumplir." },

                    { 101, false, 1, 25, "Condição." },
                    { 102, false, 2, 25, "Finalidade." },
                    { 103, false, 3, 25, "Concessão." },
                    { 104, true, 4, 25, "Causa." },

                    { 105, true, 1, 26, "Concessão e consequência." },
                    { 106, false, 2, 26, "Causa e finalidade." },
                    { 107, false, 3, 26, "Condição e oposição." },
                    { 108, false, 4, 26, "Adição e temporalidade." }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            for (var id = 77; id <= 108; id++)
            {
                migrationBuilder.DeleteData(
                    table: "Alternativas",
                    keyColumn: "Id",
                    keyValue: id);
            }

            for (var id = 19; id <= 26; id++)
            {
                migrationBuilder.DeleteData(
                    table: "Questoes",
                    keyColumn: "Id",
                    keyValue: id);
            }
        }
    }
}
