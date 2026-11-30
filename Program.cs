// =========================================================================
// SISTEMA DE GERENCIAMENTO DA OFICINA DO MOSES - GTA VI
// Padrao moderno C# 10+ (Top-Level Statements - sem class Program / Main)
// =========================================================================

// =========================================================================
// CONSTANTES DO SISTEMA (Requisito 15: Uso de constantes)
// =========================================================================
const int MAX_VEICULOS = 50;
const int MAX_OPERADORES = 10;
const double PERCENTUAL_BASE_OPERADOR = 0.30; // 30% para Jason e 30% para Lucia
const double BONUS_INTACTO_OPERADOR = 0.025;  // +2.5% para cada se carro vier intacto
const double MARGEM_MINIMA_MOSES = 2000.00;   // Lucro minimo aceitavel pelo Moses

// =========================================================================
// CONJUNTO DE DADOS 1: VEICULOS RECEBIDOS (Arrays Paralelos - Req. 4 e 15)
// Contemplando os 4 tipos obrigatorios: string, int, double, bool (Req. 5)
// =========================================================================
string[] placas = new string[MAX_VEICULOS];
string[] modelos = new string[MAX_VEICULOS];
int[] condicoes = new int[MAX_VEICULOS];         // 1: Intacto, 2: Arranhado, 3: Batido
int[] integridades = new int[MAX_VEICULOS];      // 0 a 100%
bool[] rastreadorAtivo = new bool[MAX_VEICULOS]; // true = Policia rastreando
double[] valoresEstimados = new double[MAX_VEICULOS];
double[] custosReparo = new double[MAX_VEICULOS];
double[] pagamentosJason = new double[MAX_VEICULOS];
double[] pagamentosLucia = new double[MAX_VEICULOS];
double[] margensMoses = new double[MAX_VEICULOS];
bool[] vendidos = new bool[MAX_VEICULOS];        // false = No patio, true = Vendido
int[] indicesEntregador = new int[MAX_VEICULOS]; // Liga o veiculo ao operador

int totalVeiculos = 0; // Contador de veiculos cadastrados

// =========================================================================
// CONJUNTO DE DADOS 2: OPERADORES / ENTREGADORES (Requisito 4)
// =========================================================================
string[] nomesOperadores = new string[MAX_OPERADORES];
int[] entregasRealizadas = new int[MAX_OPERADORES];
int[] nivelProcurado = new int[MAX_OPERADORES];    // 1 a 5 estrelas
double[] totalRecebido = new double[MAX_OPERADORES];
bool[] ativoNaOperacao = new bool[MAX_OPERADORES];

int totalOperadores = 0; // Contador de operadores

// Pre-cadastro inicial da dupla protagonista do Capitulo 2 (Jason e Lucia)
InicializarOperadoresPadrao(nomesOperadores, entregasRealizadas, nivelProcurado,
                            totalRecebido, ativoNaOperacao, ref totalOperadores);

int opcaoMenu;

// =========================================================================
// LACO PRINCIPAL DO MENU (Requisito 3.1 e 10: do-while + switch)
// =========================================================================
do
{
    opcaoMenu = ExibirMenu();

    switch (opcaoMenu)
    {
        case 1:
            CadastrarOperador(nomesOperadores, entregasRealizadas, nivelProcurado,
                              totalRecebido, ativoNaOperacao, ref totalOperadores);
            break;

        case 2:
            ReceberVeiculo(placas, modelos, condicoes, integridades, rastreadorAtivo,
                           valoresEstimados, custosReparo, pagamentosJason, pagamentosLucia,
                           margensMoses, vendidos, indicesEntregador, ref totalVeiculos,
                           nomesOperadores, entregasRealizadas, totalRecebido,
                           ativoNaOperacao, totalOperadores);
            break;

        case 3:
            ListarDados(placas, modelos, condicoes, integridades, valoresEstimados,
                        custosReparo, pagamentosJason, pagamentosLucia, margensMoses,
                        vendidos, indicesEntregador, totalVeiculos,
                        nomesOperadores, entregasRealizadas, nivelProcurado,
                        totalRecebido, ativoNaOperacao, totalOperadores);
            break;

        case 4:
            PesquisarVeiculo(placas, modelos, condicoes, valoresEstimados,
                             margensMoses, vendidos, totalVeiculos);
            break;

        case 5:
            ConcluirVendaVeiculo(placas, modelos, margensMoses, vendidos, totalVeiculos);
            break;

        case 6:
            GerarRelatorios(placas, modelos, valoresEstimados, custosReparo,
                            pagamentosJason, pagamentosLucia, margensMoses,
                            vendidos, totalVeiculos);
            break;

        case 0:
            Console.WriteLine("\nEncerrando o sistema da Oficina do Moses... Ate logo!");
            break;

        default:
            Console.WriteLine("\n[ERRO] Opcao invalida! Tente novamente.");
            break;
    }

    if (opcaoMenu != 0)
    {
        Console.WriteLine("\nPressione qualquer tecla para voltar ao menu...");
        Console.ReadKey();
    }

} while (opcaoMenu != 0);


// =========================================================================
// FUNCOES LOCAIS DO SISTEMA (Requisito 13: void, retorno, parametros, arrays)
// =========================================================================

// FUNCAO 1: Pre-cadastra Jason e Lucia para facilitar os testes iniciais
void InicializarOperadoresPadrao(string[] nomes, int[] entregas, int[] estrelas,
                                 double[] recebido, bool[] ativos, ref int total)
{
    nomes[0] = "JASON";
    entregas[0] = 0;
    estrelas[0] = 2;
    recebido[0] = 0.0;
    ativos[0] = true;

    nomes[1] = "LUCIA";
    entregas[1] = 0;
    estrelas[1] = 2;
    recebido[1] = 0.0;
    ativos[1] = true;

    total = 2;
}

// FUNCAO 2: Exibe o menu principal e retorna a opcao validada (Req. 3.1 e 13)
int ExibirMenu()
{
    Console.Clear();

    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("               ★ ★ ★ ★ ☆ ☆                   ");
    Console.ForegroundColor = ConsoleColor.Blue;
    Console.WriteLine("      OFICINA DO MOSES - VICE CITY      ");
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("=-=-=-=-=-=-=-=-=-=--=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=");

    Console.ForegroundColor = ConsoleColor.Magenta;
    Console.WriteLine("1 - Cadastrar Novo Operador / Entregador");
    Console.WriteLine("2 - Receber e Avaliar Veiculo (Operacao Principal)");
    Console.WriteLine("3 - Listar Veiculos e Operadores");
    Console.WriteLine("4 - Pesquisar Veiculo (Placa ou Modelo)");
    Console.WriteLine("5 - Concluir Venda de Veiculo no Patio");
    Console.WriteLine("6 - Relatorios Gerenciais da Oficina");
    Console.WriteLine("0 - Sair");

    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("=-=-=-=-=-=-=-=-=-=--=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=");
    Console.ForegroundColor = ConsoleColor.Blue;
    Console.Write("Escolha uma opcao: ");

    int opcao;
    // Validacao para nao quebrar caso o usuario digite letras (Requisito 6)
    while (!int.TryParse(Console.ReadLine(), out opcao))
    {
        Console.Write("[AVISO] Digite apenas numeros validos: ");
    }

    Console.ResetColor();
    return opcao;
}

// FUNCAO 3: Cadastrar Operador (Conjunto de Dados 2 - Requisito 4)
void CadastrarOperador(string[] nomes, int[] entregas, int[] estrelas,
                       double[] recebido, bool[] ativos, ref int total)
{
    Console.Clear();
    Console.WriteLine("--- CADASTRAR NOVO OPERADOR ---");

    if (total >= MAX_OPERADORES)
    {
        Console.WriteLine("[ERRO] Limite maximo de operadores atingido!");
        return;
    }

    string nome;
    do
    {
        Console.Write("Nome do Operador: ");
        // Manipulacao de string 1: Trim() e ToUpper() (Requisito 7)
        nome = (Console.ReadLine() ?? "").Trim().ToUpper();

        if (nome.Length < 2)
        {
            Console.WriteLine("[ERRO] O nome deve ter pelo menos 2 letras.");
        }
    } while (nome.Length < 2);

    // Verifica duplicidade de operador usando laco for (Requisito 12)
    for (int i = 0; i < total; i++)
    {
        if (nomes[i] == nome)
        {
            Console.WriteLine("[ERRO] Este operador ja esta cadastrado!");
            return;
        }
    }

    int nivelPolicia;
    do
    {
        Console.Write("Nivel de Procurado pela Policia (1 a 5 estrelas): ");
    } while (!int.TryParse(Console.ReadLine(), out nivelPolicia) || nivelPolicia < 1 || nivelPolicia > 5);

    nomes[total] = nome;
    entregas[total] = 0;
    estrelas[total] = nivelPolicia;
    recebido[total] = 0.0;
    ativos[total] = true;
    total++;

    Console.WriteLine($"\n[SUCESSO] Operador {nome} cadastrado na equipe!");
}

// FUNCAO 4: Verifica se a placa ja existe no array (Requisito 12 e 13)
bool PlacaJaExiste(string[] placas, int total, string placaBuscada)
{
    for (int i = 0; i < total; i++)
    {
        if (placas[i] == placaBuscada)
        {
            return true;
        }
    }
    return false;
}

// FUNCAO 5: Calcula o custo de reparo conforme a condicao (Req. 9, 12 e 13)
double CalcularCustoReparo(double valorBase, int condicao)
{
    double percentualReparo = 0.0;

    switch (condicao)
    {
        case 1: // Intacto (integridade >= 85%)
            percentualReparo = 0.0;
            break;
        case 2: // Arranhado (integridade entre 50% e 84%)
            percentualReparo = 0.15; // 15% de desconto para funilaria
            break;
        case 3: // Batido (integridade entre 15% e 49%)
            percentualReparo = 0.35; // 35% de desconto para reparo pesado
            break;
    }

    return valorBase * percentualReparo;
}

// FUNCAO 6: Calcula repasse de Jason, Lucia e Margem do Moses (Req. 13 e 15)
double CalcularRepasseEMargem(double valorBase, double custoReparo, int condicao,
                              out double pagJason, out double pagLucia)
{
    double valorLiquido = valorBase - custoReparo;

    // Operador ternario: se condicao == 1 (Intacto), aplica bonus de +2.5% para cada
    double percentualCada = (condicao == 1)
        ? (PERCENTUAL_BASE_OPERADOR + BONUS_INTACTO_OPERADOR)
        : PERCENTUAL_BASE_OPERADOR;

    pagJason = valorLiquido * percentualCada;
    pagLucia = valorLiquido * percentualCada;

    double margemMoses = valorLiquido - (pagJason + pagLucia);
    return margemMoses;
}

// FUNCAO 7: OPERACAO PRINCIPAL - Receber e Avaliar Veiculo (Requisito 11)
void ReceberVeiculo(string[] placas, string[] modelos, int[] condicoes,
                    int[] integridades, bool[] rastreadorAtivo,
                    double[] valoresEstimados, double[] custosReparo,
                    double[] pagamentosJason, double[] pagamentosLucia,
                    double[] margensMoses, bool[] vendidos,
                    int[] indicesEntregador, ref int totalVeiculos,
                    string[] nomesOperadores, int[] entregasRealizadas,
                    double[] totalRecebido, bool[] ativoNaOperacao,
                    int totalOperadores)
{
    Console.Clear();
    Console.WriteLine("--- RECEBER E AVALIAR VEICULO NA OFICINA ---");

    if (totalVeiculos >= MAX_VEICULOS)
    {
        Console.WriteLine("[ERRO] Patio da oficina lotado!");
        return;
    }

    // 1. Leitura e Validacao da Placa (Manipulacao de Strings: Trim, ToUpper, StartsWith, Length)
    string placa;
    bool placaValida = false;
    do
    {
        Console.Write("Digite a placa (7 caracteres, ex: VC-2026): ");
        placa = (Console.ReadLine() ?? "").Trim().ToUpper();

        if (placa.Length != 7 || !placa.StartsWith("VC"))
        {
            Console.WriteLine("[ERRO] Formato invalido! A placa deve ter 7 caracteres e comecar com 'VC'.");
        }
        else if (PlacaJaExiste(placas, totalVeiculos, placa))
        {
            Console.WriteLine("[ERRO] Regra de Negocio: Ja existe um veiculo com esta placa no patio!");
            return;
        }
        else
        {
            placaValida = true;
        }
    } while (!placaValida);

    // 2. Modelo do Veiculo
    string modelo;
    do
    {
        Console.Write("Modelo do veiculo (ex: Pfister Comet S2): ");
        modelo = (Console.ReadLine() ?? "").Trim();
    } while (modelo.Length == 0);

    // 3. Verificacao de Rastreador Policial (Regra de Negocio 1)
    Console.Write("O veiculo possui rastreador policial ativo? (S/N): ");
    string respRastreador = (Console.ReadLine() ?? "").Trim().ToUpper();
    bool temRastreador = (respRastreador == "S");

    if (temRastreador)
    {
        Console.WriteLine("\n[ALERTA VERMELHO] Veiculo QUENTE com rastreador policial!");
        Console.WriteLine("Moses recusou o veiculo para evitar invasao na oficina.");
        return;
    }

    // 4. Integridade do Veiculo (0 a 100%)
    int integridade;
    do
    {
        Console.Write("Percentual de integridade do veiculo (0 a 100): ");
    } while (!int.TryParse(Console.ReadLine(), out integridade) || integridade < 0 || integridade > 100);

    // Regra de Negocio 1: Perda total abaixo de 15%
    if (integridade < 15)
    {
        Console.WriteLine("\n[RECUSADO] Integridade abaixo de 15% (Perda Total). Nao vale o conserto!");
        return;
    }

    // Classificacao automatica da condicao usando if / else if / else (Requisito 9)
    int condicao;
    if (integridade >= 85)
    {
        condicao = 1; // Intacto
    }
    else if (integridade >= 50)
    {
        condicao = 2; // Arranhado
    }
    else
    {
        condicao = 3; // Batido
    }

    // 5. Valor Base de Mercado
    double valorBase;
    do
    {
        Console.Write("Valor estimado de mercado do veiculo intacto (R$): ");
    } while (!double.TryParse(Console.ReadLine(), out valorBase) || valorBase <= 0);

    // 6. Escolha de quem liderou a entrega
    Console.WriteLine("\nQuem trouxe o veiculo?");
    for (int i = 0; i < totalOperadores; i++)
    {
        Console.WriteLine($"{i + 1} - {nomesOperadores[i]}");
    }
    int escolhaOp;
    do
    {
        Console.Write("Escolha o numero do operador: ");
    } while (!int.TryParse(Console.ReadLine(), out escolhaOp) || escolhaOp < 1 || escolhaOp > totalOperadores);

    int idxOp = escolhaOp - 1;

    // 7. Processamento Financeiro (Regras 3 e 4)
    double custoReparo = CalcularCustoReparo(valorBase, condicao);
    double pagJason, pagLucia;
    double margemMoses = CalcularRepasseEMargem(valorBase, custoReparo, condicao,
                                                out pagJason, out pagLucia);

    // Regra de Negocio 4: Trava de margem minima do Moses
    if (margemMoses < MARGEM_MINIMA_MOSES)
    {
        Console.WriteLine($"\n[NEGOCIO INAVIAVEL] A margem do Moses seria de apenas R$ {margemMoses:F2}.");
        Console.WriteLine($"O minimo exigido pela oficina e R$ {MARGEM_MINIMA_MOSES:F2}. Operacao cancelada!");
        return;
    }

    // Exibicao do resumo da avaliacao antes de gravar
    Console.WriteLine("\n--- RESUMO DA AVALIACAO DO MOSES ---");
    Console.WriteLine($"Condicao classificada : {(condicao == 1 ? "Intacto (Bonus ativo!)" : condicao == 2 ? "Arranhado" : "Batido")}");
    Console.WriteLine($"Valor Base Estimado   : R$ {valorBase:F2}");
    Console.WriteLine($"Custo de Reparo       : R$ {custoReparo:F2}");
    Console.WriteLine($"Pagamento para Jason  : R$ {pagJason:F2}");
    Console.WriteLine($"Pagamento para Lucia  : R$ {pagLucia:F2}");
    Console.WriteLine($"Margem Liquida Moses  : R$ {margemMoses:F2}");

    // Gravacao nos arrays paralelos
    placas[totalVeiculos] = placa;
    modelos[totalVeiculos] = modelo;
    condicoes[totalVeiculos] = condicao;
    integridades[totalVeiculos] = integridade;
    rastreadorAtivo[totalVeiculos] = temRastreador;
    valoresEstimados[totalVeiculos] = valorBase;
    custosReparo[totalVeiculos] = custoReparo;
    pagamentosJason[totalVeiculos] = pagJason;
    pagamentosLucia[totalVeiculos] = pagLucia;
    margensMoses[totalVeiculos] = margemMoses;
    vendidos[totalVeiculos] = false;
    indicesEntregador[totalVeiculos] = idxOp;
    totalVeiculos++;

    // Atualiza estatisticas dos operadores (Jason = indice 0, Lucia = indice 1)
    entregasRealizadas[idxOp]++;
    totalRecebido[0] += pagJason;
    totalRecebido[1] += pagLucia;

    Console.WriteLine("\n[SUCESSO] Veiculo registrado no patio da Oficina do Moses!");
}

// FUNCAO 8: Listagem de Veiculos e Operadores (for + foreach + ternario)
void ListarDados(string[] placas, string[] modelos, int[] condicoes,
                 int[] integridades, double[] valoresEstimados,
                 double[] custosReparo, double[] pagamentosJason,
                 double[] pagamentosLucia, double[] margensMoses,
                 bool[] vendidos, int[] indicesEntregador, int totalVeiculos,
                 string[] nomesOperadores, int[] entregasRealizadas,
                 int[] nivelProcurado, double[] totalRecebido,
                 bool[] ativoNaOperacao, int totalOperadores)
{
    Console.Clear();
    Console.WriteLine("=== EQUIPE DE OPERADORES CADASTRADOS ===");
    // Uso de foreach exigido no Requisito 10
    int contadorOp = 0;
    foreach (string nome in nomesOperadores)
    {
        if (contadorOp >= totalOperadores) break;
        Console.WriteLine($"- {nome} | Entregas: {entregasRealizadas[contadorOp]} | Procurado: {nivelProcurado[contadorOp]} estrela(s) | Acumulado: R$ {totalRecebido[contadorOp]:F2}");
        contadorOp++;
    }

    Console.WriteLine("\n=== VEICULOS NO PATIO DA OFICINA DO MOSES ===");
    if (totalVeiculos == 0)
    {
        Console.WriteLine("Nenhum veiculo cadastrado ate o momento.");
        return;
    }

    for (int i = 0; i < totalVeiculos; i++)
    {
        // Uso de operador ternario (Requisito 15)
        string status = vendidos[i] ? "VENDIDO" : "NO PATIO";
        string textoCondicao = (condicoes[i] == 1) ? "Intacto" : (condicoes[i] == 2 ? "Arranhado" : "Batido");

        Console.WriteLine($"[{i + 1}] Placa: {placas[i]} | Modelo: {modelos[i]} ({textoCondicao} - {integridades[i]}%)");
        Console.WriteLine($"    Trazido por: {nomesOperadores[indicesEntregador[i]]} | Status: {status}");
        Console.WriteLine($"    Estimado: R$ {valoresEstimados[i]:F2} | Reparo: R$ {custosReparo[i]:F2} | Jason: R$ {pagamentosJason[i]:F2} | Lucia: R$ {pagamentosLucia[i]:F2} | Margem Moses: R$ {margensMoses[i]:F2}");
        Console.WriteLine("----------------------------------------------------------------------------------");
    }
}

// FUNCAO 9: Pesquisa por Placa ou Modelo (Requisito 7 e 8: Contains/ToLower)
void PesquisarVeiculo(string[] placas, string[] modelos, int[] condicoes,
                      double[] valoresEstimados, double[] margensMoses,
                      bool[] vendidos, int totalVeiculos)
{
    Console.Clear();
    Console.WriteLine("--- PESQUISAR VEICULO ---");

    if (totalVeiculos == 0)
    {
        Console.WriteLine("Nenhum veiculo cadastrado para pesquisa.");
        return;
    }

    Console.Write("Digite a placa ou parte do nome do modelo: ");
    string termo = (Console.ReadLine() ?? "").Trim().ToLower();

    bool encontrou = false;
    Console.WriteLine("\nResultados encontrados:");

    for (int i = 0; i < totalVeiculos; i++)
    {
        // Manipulacao de string: ToLower() e Contains() (Requisito 7)
        if (placas[i].ToLower().Contains(termo) || modelos[i].ToLower().Contains(termo))
        {
            string status = vendidos[i] ? "VENDIDO" : "DISPONIVEL NO PATIO";
            Console.WriteLine($"- Placa: {placas[i]} | Modelo: {modelos[i]} | Valor: R$ {valoresEstimados[i]:F2} | Margem Moses: R$ {margensMoses[i]:F2} | [{status}]");
            encontrou = true;
        }
    }

    if (!encontrou)
    {
        Console.WriteLine("Nenhum veiculo encontrado com esse termo.");
    }
}

// FUNCAO 10: Concluir Venda de Veiculo (Requisito 11 e Regra de Negocio 6)
void ConcluirVendaVeiculo(string[] placas, string[] modelos, double[] margensMoses,
                          bool[] vendidos, int totalVeiculos)
{
    Console.Clear();
    Console.WriteLine("--- CONCLUIR VENDA DE VEICULO ---");

    if (totalVeiculos == 0)
    {
        Console.WriteLine("Nenhum veiculo cadastrado.");
        return;
    }

    Console.Write("Informe a placa do veiculo vendido (ex: VC-2026): ");
    string placaBusca = (Console.ReadLine() ?? "").Trim().ToUpper();

    for (int i = 0; i < totalVeiculos; i++)
    {
        if (placas[i] == placaBusca)
        {
            // Regra de Negocio 6: Nao vender veiculo ja vendido
            if (vendidos[i])
            {
                Console.WriteLine("[AVISO] Este veiculo ja foi vendido anteriormente!");
                return;
            }

            vendidos[i] = true;
            Console.WriteLine($"\n[VENDA CONCLUIDA] O veiculo {modelos[i]} ({placas[i]}) foi repassado ao comprador!");
            Console.WriteLine($"Lucro realizado pelo Moses: R$ {margensMoses[i]:F2}");
            return;
        }
    }

    Console.WriteLine("[ERRO] Placa nao encontrada no sistema.");
}

// FUNCAO 11: Relatorios Gerenciais (8 Informacoes Processadas - Req. 14)
void GerarRelatorios(string[] placas, string[] modelos, double[] valoresEstimados,
                     double[] custosReparo, double[] pagamentosJason,
                     double[] pagamentosLucia, double[] margensMoses,
                     bool[] vendidos, int totalVeiculos)
{
    Console.Clear();
    Console.WriteLine("==================================================");
    Console.WriteLine("       RELATORIOS GERENCIAIS - OFICINA MOSES      ");
    Console.WriteLine("==================================================");

    if (totalVeiculos == 0)
    {
        Console.WriteLine("Nao ha dados suficientes para gerar relatorios.");
        return;
    }

    // Contadores e Acumuladores (Requisito 15)
    int qtdDisponiveis = 0;
    int qtdVendidos = 0;
    double somaEstimado = 0;
    double somaReparos = 0;
    double somaJason = 0;
    double somaLucia = 0;
    double somaMargemMoses = 0;

    double maiorMargem = margensMoses[0];
    int idxMaior = 0;

    double menorMargem = margensMoses[0];
    int idxMenor = 0;

    for (int i = 0; i < totalVeiculos; i++)
    {
        if (vendidos[i])
            qtdVendidos++;
        else
            qtdDisponiveis++;

        somaEstimado += valoresEstimados[i];
        somaReparos += custosReparo[i];
        somaJason += pagamentosJason[i];
        somaLucia += pagamentosLucia[i];
        somaMargemMoses += margensMoses[i];

        if (margensMoses[i] > maiorMargem)
        {
            maiorMargem = margensMoses[i];
            idxMaior = i;
        }

        if (margensMoses[i] < menorMargem)
        {
            menorMargem = margensMoses[i];
            idxMenor = i;
        }
    }

    double mediaLucro = somaMargemMoses / totalVeiculos;

    // Exibicao dos 8 indicadores exigidos no Requisito 14
    Console.WriteLine($"1. Total de veiculos recebidos      : {totalVeiculos}");
    Console.WriteLine($"2. Status do patio                  : {qtdDisponiveis} disponivel(is) | {qtdVendidos} vendido(s)");
    Console.WriteLine($"3. Valor total estimado da frota    : R$ {somaEstimado:F2}");
    Console.WriteLine($"4. Custo total com reparos          : R$ {somaReparos:F2}");
    Console.WriteLine($"5. Total acumulado pago ao Jason    : R$ {somaJason:F2}");
    Console.WriteLine($"6. Total acumulado pago a Lucia     : R$ {somaLucia:F2}");
    Console.WriteLine($"7. Lucro total Moses / Media/carro  : R$ {somaMargemMoses:F2} (Media: R$ {mediaLucro:F2})");
    Console.WriteLine($"8. Maior margem encontrada          : {modelos[idxMaior]} ({placas[idxMaior]}) -> R$ {maiorMargem:F2}");
    Console.WriteLine($"   Menor margem encontrada          : {modelos[idxMenor]} ({placas[idxMenor]}) -> R$ {menorMargem:F2}");
    Console.WriteLine("==================================================");
}
