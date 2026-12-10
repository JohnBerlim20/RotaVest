using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RotaVest.Migrations
{
    public partial class AdicionarQuestoesFisica : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Questoes",
                columns: new[] { "Id", "Ano", "ConteudoId", "Dificuldade", "Enunciado", "Explicacao", "Vestibular" },
                values: new object[,]
                {
                    {
                        70, null, 16, "Médio",
                        "Ana começou a correr em linha reta às 8h, mantendo velocidade constante de 8 km/h. Beatriz iniciou a corrida às 8h15min, no mesmo sentido, com velocidade constante de 10 km/h. Considerando que ambas partiram do mesmo ponto, a que horas Beatriz alcançará Ana?",
                        "Nos primeiros 15 minutos, Ana percorreu 8 × 0,25 = 2 km. A partir das 8h15min, Beatriz se aproxima com velocidade relativa de 10 - 8 = 2 km/h. Portanto, ela precisa de 2 ÷ 2 = 1 hora para alcançar Ana. Uma hora depois das 8h15min é 9h15min.",
                        null
                    },
                    {
                        71, null, 16, "Fácil",
                        "Um carro trafega em uma estrada reta. Sua velocidade aumenta de 20 m/s para 30 m/s durante um intervalo de 10 segundos. Considerando essa variação, qual é a aceleração escalar média do veículo nesse intervalo?",
                        "A aceleração média é dada pela variação da velocidade dividida pelo intervalo de tempo: a = (v_f - v_i) / Δt. Substituindo os valores, a = (30 - 20) / 10 = 10 / 10 = 1 m/s².",
                        null
                    },
                    {
                        72, 2018, 16, "Fácil",
                        "(IFPR - 2018, adaptada) Um veículo se desloca em uma rodovia a 108 km/h. Durante 4 segundos, o motorista desvia a atenção para o celular, mas o veículo mantém a velocidade constante. Qual distância o carro percorre nesse intervalo?",
                        "Primeiro, convertemos a velocidade para metros por segundo: 108 ÷ 3,6 = 30 m/s. No movimento uniforme, a distância é d = v × Δt. Assim, d = 30 × 4 = 120 m.",
                        "IFPR"
                    },
                    {
                        73, 2017, 16, "Médio",
                        "(PUC/RJ - 2017, adaptada) Uma bola é lançada verticalmente para cima a partir do solo com velocidade inicial v e atinge altura máxima h. Em uma segunda tentativa, a velocidade inicial é aumentada em 3v, passando a ser 4v. Desprezando a resistência do ar e considerando a mesma gravidade, qual será a nova altura máxima?",
                        "Na subida vertical, a altura máxima é proporcional ao quadrado da velocidade inicial: h = v² / (2g). Se a velocidade passa de v para 4v, a nova altura será (4v)² / (2g) = 16v² / (2g), ou seja, 16 vezes a altura inicial. Portanto, a nova altura é 16h.",
                        "PUC/RJ"
                    },
                    {
                        74, 2016, 16, "Médio",
                        "(UECE - 2016, 2ª fase, adaptada) Considere dois movimentos: uma pedra em queda livre, próxima à superfície da Terra e sem resistência do ar, e uma criança em um carrossel que gira com velocidade angular constante. Sobre o módulo da aceleração em cada movimento, qual afirmação está correta?",
                        "Na queda livre, a aceleração tem módulo aproximadamente constante e igual a g. No movimento circular uniforme do carrossel, a aceleração centrípeta tem módulo v²/r, que também permanece constante quando a rapidez e o raio são constantes. Embora a direção do vetor aceleração centrípeta mude continuamente, os módulos das duas acelerações são constantes.",
                        "UECE"
                    },
                    {
                        75, 2016, 16, "Fácil",
                        "(UFLA - 2016, adaptada) Uma pedra é lançada verticalmente para cima. Enquanto ela está subindo, desprezando a resistência do ar, o que acontece com o módulo de sua velocidade e com sua aceleração?",
                        "Durante a subida, a gravidade atua para baixo, em sentido contrário ao movimento. Por isso, o módulo da velocidade diminui até chegar a zero no ponto mais alto. A aceleração gravitacional permanece constante, com módulo aproximado de 9,8 m/s² e sentido para baixo.",
                        "UFLA"
                    },
                    {
                        76, 2016, 16, "Médio",
                        "(IFMG - 2016, adaptada) Uma onda de rejeitos, com extensão de 20 km, desloca-se por um rio e precisa atravessar completamente um trecho urbano de 25 km. A velocidade média da onda é de 0,25 m/s. Considerando o tempo contado a partir da chegada da frente da onda ao início do trecho urbano, quanto tempo será necessário para que toda a onda atravesse a cidade?",
                        "Para a onda atravessar completamente o trecho urbano, sua frente precisa percorrer a extensão da onda somada ao comprimento da cidade: 20 + 25 = 45 km. Convertendo a velocidade: 0,25 m/s × 3,6 = 0,9 km/h. O tempo é Δt = 45 / 0,9 = 50 horas.",
                        "IFMG"
                    },
                    {
                        77, null, 17, "Fácil",
                        "(IF-GO, adaptada) Durante a natação, um nadador empurra a água para trás com as mãos. Em resposta, a água exerce uma força sobre o nadador, impulsionando-o para frente. Qual lei de Newton explica essa interação?",
                        "A situação exemplifica a Terceira Lei de Newton, também chamada Lei da Ação e Reação. Quando o nadador exerce uma força sobre a água, a água exerce simultaneamente outra força de mesma intensidade e direção, mas de sentido oposto, sobre o nadador. As forças atuam em corpos diferentes.",
                        "IF-GO"
                    },
                    {
                        78, null, 17, "Médio",
                        "(UNIFICADO-RJ, adaptada) Um objeto de peso 100 N está apoiado sobre o piso de um elevador. O elevador desce, mas está freando; portanto, sua aceleração é vertical e dirigida para cima, com módulo de 0,1 m/s². Considere g = 10 m/s². Qual é a intensidade da força normal exercida pelo piso sobre o objeto durante a frenagem?",
                        "Do peso P = mg, obtemos m = 100 / 10 = 10 kg. Como a aceleração é para cima, aplicamos a segunda lei de Newton no eixo vertical: N - P = ma. Logo, N = 100 + 10 × 0,1 = 101 N.",
                        "UNIFICADO-RJ"
                    },
                    {
                        79, null, 17, "Médio",
                        "(UEA, adaptada) Um objeto de massa m desloca-se horizontalmente com velocidade inicial v₀. Uma força resultante constante de intensidade F atua na mesma direção do movimento e faz sua velocidade passar a v após um intervalo de tempo t. Considerando a segunda lei de Newton, qual expressão permite determinar a massa do objeto?",
                        "Pela segunda lei de Newton, F = ma. Como a aceleração média nesse intervalo é a = (v - v₀) / t, substituímos na expressão: F = m(v - v₀) / t. Isolando a massa, obtemos m = F × t / (v - v₀).",
                        "UEA"
                    },
                    {
                        80, null, 17, "Médio",
                        "Analise as afirmações sobre a inércia e as leis de Newton: I. A massa é uma medida quantitativa da inércia. II. Na ausência de força resultante, um corpo em movimento retilíneo uniforme tende a manter seu movimento. III. O movimento retilíneo uniforme corresponde a uma situação de equilíbrio dinâmico. IV. Um corpo em movimento uniforme possui aceleração constante diferente de zero. Assinale a alternativa que apresenta a afirmação incorreta.",
                        "A afirmação IV está incorreta. No movimento retilíneo uniforme, a velocidade é constante em módulo, direção e sentido; portanto, a aceleração é nula. As afirmações I, II e III estão corretas: a massa quantifica a inércia, e um corpo sem força resultante mantém seu estado de repouso ou de movimento retilíneo uniforme.",
                        null
                    }
                });

            migrationBuilder.InsertData(
                table: "Alternativas",
                columns: new[] { "Id", "Correta", "Ordem", "QuestaoId", "Texto" },
                values: new object[,]
                {
                    { 281, false, 1, 70, "8h45min." },
                    { 282, false, 2, 70, "9h00min." },
                    { 283, true, 3, 70, "9h15min." },
                    { 284, false, 4, 70, "9h30min." },

                    { 285, true, 1, 71, "1 m/s²." },
                    { 286, false, 2, 71, "2 m/s²." },
                    { 287, false, 3, 71, "3 m/s²." },
                    { 288, false, 4, 71, "5 m/s²." },

                    { 289, false, 1, 72, "108 m." },
                    { 290, true, 2, 72, "120 m." },
                    { 291, false, 3, 72, "146 m." },
                    { 292, false, 4, 72, "168 m." },

                    { 293, false, 1, 73, "2h." },
                    { 294, false, 2, 73, "4h." },
                    { 295, false, 3, 73, "8h." },
                    { 296, true, 4, 73, "16h." },

                    { 297, false, 1, 74, "A aceleração da pedra varia, enquanto a aceleração da criança é nula." },
                    { 298, false, 2, 74, "A pedra cai com aceleração nula, enquanto a criança possui aceleração constante." },
                    { 299, false, 3, 74, "As acelerações da pedra e da criança são sempre nulas." },
                    { 300, true, 4, 74, "As duas acelerações possuem módulos constantes." },

                    { 301, false, 1, 75, "A velocidade diminui e a aceleração também diminui." },
                    { 302, false, 2, 75, "A velocidade diminui e a aceleração aumenta." },
                    { 303, false, 3, 75, "A velocidade permanece constante e a aceleração diminui." },
                    { 304, true, 4, 75, "A velocidade diminui e a aceleração permanece constante." },

                    { 305, false, 1, 76, "10 horas." },
                    { 306, true, 2, 76, "50 horas." },
                    { 307, false, 3, 76, "80 horas." },
                    { 308, false, 4, 76, "20 horas." },

                    { 309, false, 1, 77, "Lei da Inércia, pois o nadador mantém seu estado de movimento sem interação com a água." },
                    { 310, true, 2, 77, "Lei da Ação e Reação, pois a água exerce no nadador uma força de mesma intensidade e sentido oposto à força que ele exerce nela." },
                    { 311, false, 3, 77, "Segunda Lei de Newton, pois a força exercida pela água é sempre maior que a força exercida pelo nadador." },
                    { 312, false, 4, 77, "Lei da Gravitação Universal, pois a água atrai o nadador para frente." },

                    { 313, true, 1, 78, "101 N." },
                    { 314, false, 2, 78, "99 N." },
                    { 315, false, 3, 78, "110 N." },
                    { 316, false, 4, 78, "90 N." },

                    { 317, false, 1, 79, "m = (v - v₀) / (F × t)." },
                    { 318, true, 2, 79, "m = (F × t) / (v - v₀)." },
                    { 319, false, 3, 79, "m = F × (v - v₀) / t." },
                    { 320, false, 4, 79, "m = v × t / (F - v₀)." },

                    { 321, false, 1, 80, "Apenas a afirmação I." },
                    { 322, false, 2, 80, "Apenas as afirmações II e III." },
                    { 323, true, 3, 80, "Apenas a afirmação IV." },
                    { 324, false, 4, 80, "As afirmações I, II, III e IV." }
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            for (var id = 281; id <= 324; id++)
            {
                migrationBuilder.DeleteData(
                    table: "Alternativas",
                    keyColumn: "Id",
                    keyValue: id);
            }

            for (var id = 70; id <= 80; id++)
            {
                migrationBuilder.DeleteData(
                    table: "Questoes",
                    keyColumn: "Id",
                    keyValue: id);
            }
        }
    }
}
