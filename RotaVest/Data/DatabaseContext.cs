using Microsoft.EntityFrameworkCore;
using RotaVest.Models;

namespace RotaVest.Data
{
    public class DatabaseContext : DbContext
    {
        public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }

        public DbSet<AreaConhecimento> AreasConhecimento { get; set; }

        public DbSet<Disciplina> Disciplinas { get; set; }

        public DbSet<Conteudo> Conteudos { get; set; }

        public DbSet<Questao> Questoes { get; set; }

        public DbSet<Alternativa> Alternativas { get; set; }

        public DbSet<Tentativa> Tentativas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<AreaConhecimento>().HasData(
                new AreaConhecimento
                {
                    Id = 1,
                    Nome = "Linguagens",
                    Descricao = "Estudos de comunicação, expressão, idiomas e manifestações artísticas."
                },
                new AreaConhecimento
                {
                    Id = 2,
                    Nome = "Matemática",
                    Descricao = "Estudos de raciocínio lógico, cálculos e conhecimentos matemáticos."
                },
                new AreaConhecimento
                {
                    Id = 3,
                    Nome = "Ciências da Natureza",
                    Descricao = "Estudos dos fenômenos naturais, dos seres vivos e da matéria."
                },
                new AreaConhecimento
                {
                    Id = 4,
                    Nome = "Ciências Humanas",
                    Descricao = "Estudos da sociedade, história, espaço geográfico e pensamento humano."
                }
            );

            modelBuilder.Entity<Disciplina>().HasData(
                new Disciplina { Id = 1, Nome = "Português", Descricao = "Língua portuguesa, interpretação e gramática.", AreaConhecimentoId = 1 },
                new Disciplina { Id = 2, Nome = "Literatura", Descricao = "Literatura brasileira e estrangeira.", AreaConhecimentoId = 1 },
                new Disciplina { Id = 3, Nome = "Inglês", Descricao = "Língua inglesa e interpretação textual.", AreaConhecimentoId = 1 },
                new Disciplina { Id = 4, Nome = "Espanhol", Descricao = "Língua espanhola e interpretação textual.", AreaConhecimentoId = 1 },
                new Disciplina { Id = 5, Nome = "Artes", Descricao = "História da arte e manifestações artísticas.", AreaConhecimentoId = 1 },

                new Disciplina { Id = 6, Nome = "Matemática", Descricao = "Álgebra, geometria, estatística e raciocínio lógico.", AreaConhecimentoId = 2 },

                new Disciplina { Id = 7, Nome = "Biologia", Descricao = "Estudo dos seres vivos e dos processos biológicos.", AreaConhecimentoId = 3 },
                new Disciplina { Id = 8, Nome = "Física", Descricao = "Estudo dos fenômenos físicos e suas aplicações.", AreaConhecimentoId = 3 },
                new Disciplina { Id = 9, Nome = "Química", Descricao = "Estudo da matéria, suas propriedades e transformações.", AreaConhecimentoId = 3 },

                new Disciplina { Id = 10, Nome = "História", Descricao = "Estudo das sociedades e dos acontecimentos históricos.", AreaConhecimentoId = 4 },
                new Disciplina { Id = 11, Nome = "Geografia", Descricao = "Estudo do espaço geográfico e das relações humanas e naturais.", AreaConhecimentoId = 4 },
                new Disciplina { Id = 12, Nome = "Filosofia", Descricao = "Estudo do pensamento filosófico e das questões fundamentais.", AreaConhecimentoId = 4 },
                new Disciplina { Id = 13, Nome = "Sociologia", Descricao = "Estudo das relações sociais e da organização da sociedade.", AreaConhecimentoId = 4 }
            );


            modelBuilder.Entity<Conteudo>().HasData(
                new Conteudo { Id = 1, Nome = "Interpretação de texto", Descricao = "Compreensão, interpretação e análise textual.", DisciplinaId = 1 },
                new Conteudo { Id = 2, Nome = "Gêneros textuais", Descricao = "Características e finalidades dos gêneros textuais.", DisciplinaId = 1 },

                new Conteudo { Id = 3, Nome = "Escolas literárias", Descricao = "Movimentos e períodos da literatura.", DisciplinaId = 2 },
                new Conteudo { Id = 4, Nome = "Modernismo brasileiro", Descricao = "Características e principais autores do Modernismo.", DisciplinaId = 2 },

                new Conteudo { Id = 5, Nome = "Interpretação textual", Descricao = "Reading comprehension e interpretação de textos.", DisciplinaId = 3 },
                new Conteudo { Id = 6, Nome = "Tempos verbais", Descricao = "Principais tempos verbais da língua inglesa.", DisciplinaId = 3 },

                new Conteudo { Id = 7, Nome = "Compreensão de textos", Descricao = "Interpretação de textos em língua espanhola.", DisciplinaId = 4 },
                new Conteudo { Id = 8, Nome = "Verbos e conjugações", Descricao = "Tempos e modos verbais da língua espanhola.", DisciplinaId = 4 },

                new Conteudo { Id = 9, Nome = "História da arte", Descricao = "Movimentos artísticos e suas características.", DisciplinaId = 5 },
                new Conteudo { Id = 10, Nome = "Arte brasileira", Descricao = "Manifestações artísticas e cultura brasileira.", DisciplinaId = 5 },

                new Conteudo { Id = 11, Nome = "Funções", Descricao = "Funções do primeiro e segundo grau e suas aplicações.", DisciplinaId = 6 },
                new Conteudo { Id = 12, Nome = "Geometria plana", Descricao = "Figuras planas, áreas e perímetros.", DisciplinaId = 6 },
                new Conteudo { Id = 13, Nome = "Probabilidade e estatística", Descricao = "Análise de dados, médias e probabilidade.", DisciplinaId = 6 },

                new Conteudo { Id = 14, Nome = "Citologia", Descricao = "Estrutura, funcionamento e organização celular.", DisciplinaId = 7 },
                new Conteudo { Id = 15, Nome = "Ecologia", Descricao = "Ecossistemas, cadeias alimentares e relações ecológicas.", DisciplinaId = 7 },

                new Conteudo { Id = 16, Nome = "Cinemática", Descricao = "Movimento, velocidade e aceleração.", DisciplinaId = 8 },
                new Conteudo { Id = 17, Nome = "Leis de Newton", Descricao = "Fundamentos da dinâmica e suas aplicações.", DisciplinaId = 8 },

                new Conteudo { Id = 18, Nome = "Estrutura atômica", Descricao = "Composição e propriedades dos átomos.", DisciplinaId = 9 },
                new Conteudo { Id = 19, Nome = "Ligações químicas", Descricao = "Ligações iônicas, covalentes e metálicas.", DisciplinaId = 9 },

                new Conteudo { Id = 20, Nome = "Brasil Colonial", Descricao = "Colonização, economia e sociedade colonial.", DisciplinaId = 10 },
                new Conteudo { Id = 21, Nome = "Brasil República", Descricao = "Formação e transformações da República brasileira.", DisciplinaId = 10 },

                new Conteudo { Id = 22, Nome = "Cartografia", Descricao = "Mapas, escalas, coordenadas e orientação geográfica.", DisciplinaId = 11 },
                new Conteudo { Id = 23, Nome = "Globalização", Descricao = "Integração econômica, política e cultural mundial.", DisciplinaId = 11 },

                new Conteudo { Id = 24, Nome = "Filosofia antiga", Descricao = "Pensamento filosófico grego e seus principais representantes.", DisciplinaId = 12 },
                new Conteudo { Id = 25, Nome = "Ética", Descricao = "Valores morais, comportamento e reflexão ética.", DisciplinaId = 12 },

                new Conteudo { Id = 26, Nome = "Cultura e sociedade", Descricao = "Cultura, identidade e relações sociais.", DisciplinaId = 13 },
                new Conteudo { Id = 27, Nome = "Desigualdade social", Descricao = "Estratificação, classes sociais e desigualdades.", DisciplinaId = 13 }
            );


            modelBuilder.Entity<Questao>().HasData(
                new Questao
                {
                    Id = 1,
                    Enunciado = "Considere a função f(x) = 2x + 3. Qual é o valor de f(4)?",
                    Explicacao = "Para calcular f(4), substituímos x por 4 na expressão: f(4) = 2 × 4 + 3 = 8 + 3 = 11.",
                    Dificuldade = "Fácil",
                    ConteudoId = 11
                },
                new Questao
                {
                    Id = 2,
                    Enunciado = "Considere a função f(x) = 3x - 12. Qual valor de x torna f(x) igual a zero?",
                    Explicacao = "Para encontrar a raiz da função, fazemos f(x) = 0. Assim, 3x - 12 = 0, logo 3x = 12 e x = 4.",
                    Dificuldade = "Fácil",
                    ConteudoId = 11
                }
            );

            modelBuilder.Entity<Alternativa>().HasData(
                new Alternativa
                {
                    Id = 1,
                    Texto = "8",
                    Correta = false,
                    Ordem = 1,
                    QuestaoId = 1
                },
                new Alternativa
                {
                    Id = 2,
                    Texto = "11",
                    Correta = true,
                    Ordem = 2,
                    QuestaoId = 1
                },
                new Alternativa
                {
                    Id = 3,
                    Texto = "14",
                    Correta = false,
                    Ordem = 3,
                    QuestaoId = 1
                },
                new Alternativa
                {
                    Id = 4,
                    Texto = "7",
                    Correta = false,
                    Ordem = 4,
                    QuestaoId = 1
                },

                new Alternativa
                {
                    Id = 5,
                    Texto = "3",
                    Correta = false,
                    Ordem = 1,
                    QuestaoId = 2
                },
                new Alternativa
                {
                    Id = 6,
                    Texto = "4",
                    Correta = true,
                    Ordem = 2,
                    QuestaoId = 2
                },
                new Alternativa
                {
                    Id = 7,
                    Texto = "-4",
                    Correta = false,
                    Ordem = 3,
                    QuestaoId = 2
                },
                new Alternativa
                {
                    Id = 8,
                    Texto = "12",
                    Correta = false,
                    Ordem = 4,
                    QuestaoId = 2
                }
            );
        }
    }
}
