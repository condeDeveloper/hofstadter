# Hofstadter e o prêmio de Conway

Em 1988, numa palestra, John Conway apresentou a sequência

```
a(1) = a(2) = 1,   a(n) = a(a(n-1)) + a(n - a(n-1))
```

e ofereceu US$ 10.000 a quem achasse o ponto `p` a partir do qual `a(n)/n` fica
sempre a menos de **1/20** de 1/2. Colin Mallows achou: **p = 1489**.

Este repositório calcula essa sequência e as três de Douglas Hofstadter (G, H e
Q, de *Gödel, Escher, Bach*) e mais a figura-figura, varrendo **todos** os termos
até 2^24 (Conway), 10 milhões (G e Q) e 1 milhão (figura-figura). Um juiz
separado confere tudo contra a fórmula fechada e contra os arquivos publicados
na OEIS.

## Como rodar

```bash
dotnet test testes/Hofstadter.Testes/Hofstadter.Testes.csproj -c Release
dotnet run --project ferramentas/Medidor/Medidor.csproj -c Release -- mallows
dotnet run --project ferramentas/Medidor/Medidor.csproj -c Release -- oitavas
dotnet run --project ferramentas/Medidor/Medidor.csproj -c Release -- q
dotnet run --project ferramentas/Medidor/Medidor.csproj -c Release -- g
dotnet run --project ferramentas/Medidor/Medidor.csproj -c Release -- figura
dotnet run --project ferramentas/Medidor/Medidor.csproj -c Release -- juiz
```

## As sequências

| sequência | regra | OEIS |
|---|---|---|
| G | `G(0) = 0, G(n) = n - G(G(n-1))` | A005206 |
| H | `H(0) = 0, H(n) = n - H(H(H(n-1)))` | A005374 |
| Q | `Q(1) = Q(2) = 1, Q(n) = Q(n-Q(n-1)) + Q(n-Q(n-2))` | A005185 |
| Conway | `a(1) = a(2) = 1, a(n) = a(a(n-1)) + a(n-a(n-1))` | A004001 |
| figura-figura | `R(n) = R(n-1) + S(n-1)`, S = o que não está em R | A005228 |

Todas são calculadas de baixo para cima, num vetor. A Q é a estranha: ninguém
provou que ela está definida para todo `n`. Se um dia `Q(n-1)` passar de `n-1`, a
recorrência pede um índice que não existe. O código não devolve número nesse
caso: lança exceção. Até 10 milhões não lançou.

## O juiz

`Juiz.cs` não chama nada de `Sequencias.cs`:

- **G pela fórmula fechada**, `G(n) = piso((n+1)/φ)`, em conta inteira: o maior
  `k` com `(2k + n + 1)² ≤ 5 (n+1)²`. O `double` só dá o chute.
- **Impressão digital da OEIS**: soma e hash polinomial (base 1.000.003, módulo
  2^61 − 1) dos termos 1 a 10.000 de cada b-file publicado. Os números foram
  calculados a partir dos arquivos baixados, não destas sequências. Um teste
  troca dois termos sem mudar a soma e confere que o hash pega.
- **Segunda implementação**: Q numa lista que cresce, com índice 1 de verdade, e
  Conway de cima para baixo, com pilha explícita e dicionário.

```
A005185 Q                bate
A004001 Conway           bate
A005374 H                bate
A005228 figura-figura    bate
Q por lista contra Q por vetor ate 1.000.000: 0 divergencias
Conway de cima para baixo contra o vetor, 1052 pontos ate 2^20: 0 divergencias
G ate 10.000.000: 0 divergencias com piso((n+1)/phi)
```

## O prêmio, medido

O último `n` até 2^24 em que `|a(n)/n − 1/2| ≥ 1/m`:

```
    m     ultimo n    quantos n violam   a ultima oitava ja ficou abaixo?
    2            1              1        sim
    4            1              1        sim
   10           25             10        sim
   20        1.489            341        sim
   30      758.765        176.604        sim
   40   13.724.318      7.751.328        nao: a varredura nao alcanca o fim
   50   14.659.501     10.659.380        nao: a varredura nao alcanca o fim
```

A última coluna é a honestidade da tabela. Para 1/40 e 1/50, o maior desvio da
última oitava medida (0,03012) ainda passa do limite. O "último n" dessas linhas
é só o último dentro da varredura, não o número de Mallows delas.

O maior `2a(n) − n` em cada oitava `[2^k, 2^(k+1))`:

```
 k          onde    2a(n)-n    a(n)/n - 1/2
 8           370         44       0,05946
 9           719         79       0,05494
10         1.487        149       0,05010
11         2.897        275       0,04746
...
20     1.539.766     99.296       0,03224
21     3.020.252    191.674       0,03173
22     6.165.980    376.430       0,03052
23    12.104.720    729.146       0,03012
```

A tabela inteira, de `k = 1` a 23, está presa no `MedidasTestes`.

## O que isto mediu

1. **Para 1/20, o último desvio é em n = 1.489, como Mallows achou, e é a 341ª
   violação.** O pico da oitava 10 fica em 1.487, com 0,05010, por um fio acima
   de 1/20. Para 1/30, a sequência só se acalma depois de **758.765**.
2. **Em 2^24 termos, `a(n)` nunca fica abaixo de `n/2`**: o desvio é sempre para
   cima. Nas 24 potências de 2, `a(2^k) = 2^(k−1)` exatamente, e o pico de cada
   oitava cai sem exceção da segunda em diante.
3. **A Q desce 4.992.973 vezes em 10 milhões de termos, mas repete o termo
   anterior só 356 vezes.** Ela fica acima de `n/2` em 4.986.650 termos (49,87%).
   O maior valor é 5.283.114, em n = 9.939.860. Depois de n = 1.000, a razão
   `Q(n)/n` mais alta é 0,61377 (n = 1.569) e a mais baixa é 0,38673 (n = 1.673),
   a só 104 de distância.
4. **G fica parada (`G(n) = G(n−1)`) exatamente `piso(n/φ²)` vezes**: 381.966 em
   1 milhão e 3.819.660 em 10 milhões, sem uma divergência da fórmula fechada. A
   figura-figura com 1 milhão de termos cobre os 1.001.383 inteiros até `S(n−1)`
   uma vez cada, sem buraco nem repetição.

## O que as medidas me corrigiram

- **Errei o critério do prêmio por um fator 2.** Escrevi `m·|2a(n) − n| ≥ n`, que
  mede `|a(n)/n − 1/2| ≥ 1/(2m)`. O 1.489 de Mallows apareceu na linha de 1/10, e
  a de 1/20 dizia 13.724.318. O certo é `m·|2a(n) − n| ≥ 2n`. A coluna de fração
  das oitavas tinha o mesmo erro: mostrava `2a(n)/n − 1`, o dobro do desvio.
- **A primeira figura-figura tentou alocar um vetor até `R(n)`.** Com 100 mil
  termos são uns 5 bilhões de posições, e o .NET recusou. Só os inteiros até
  `S(n−1)` precisam de marca.

## Licença

MIT.
