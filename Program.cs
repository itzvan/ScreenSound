// Screen Sound
string mensagemDeBoasVindas = "Boas vindas ao Screen Sound";
//List<string> ListaDasBandas = new List<string>(); // Cria uma listar vazia para bandas
//List<string>  ListaDasBandas = new List<string>{"B-52","U2"}; ///Cria uma lista com conteúdo para bandas

Dictionary<string, List<int>>bandasRegistradas = new Dictionary<string, List<int>>();//Cria um dicionario
bandasRegistradas.Add("Linkin Park", new List<int> { 10, 8, 6 });//Registra no dicionario com notas
bandasRegistradas.Add("The Beatles", new List<int> ());//Registro no dicionario sem notas

void ExibirLogo()
{
    // a @,Verbatim Lite(Verbatim literal), mostra a string completa
    Console.WriteLine(@"██████╗░█████╗░██████╗░███████╗███████╗███╗░░██╗  ░██████╗░█████╗░██╗░░░██╗███╗░░██╗██████╗░
██╔════╝██╔══██╗██╔══██╗██╔════╝██╔════╝████╗░██║  ██╔════╝██╔══██╗██║░░░██║████╗░██║██╔══██╗
╚█████╗░██║░░╚═╝██████╔╝█████╗░░█████╗░░██╔██╗██║  ╚█████╗░██║░░██║██║░░░██║██╔██╗██║██║░░██║
░╚═══██╗██║░░██╗██╔══██╗██╔══╝░░██╔══╝░░██║╚████║  ░╚═══██╗██║░░██║██║░░░██║██║╚████║██║░░██║
██████╔╝╚█████╔╝██║░░██║███████╗███████╗██║░╚███║  ██████╔╝╚█████╔╝╚██████╔╝██║░╚███║██████╔╝
╚═════╝░░╚════╝░╚═╝░░╚═╝╚══════╝╚══════╝╚═╝░░╚══╝  ╚═════╝░░╚════╝░░╚═════╝░╚═╝░░╚══╝╚═════╝░");
    exibirTituloDaOpcao($"Olá, {0}!, {mensagemDeBoasVindas}");
    /*Console.WriteLine("****************************");
    Console.WriteLine("Olá, {0}!", mensagemDeBoasVindas);
    //Console.WriteLine(mensagemDeBoasVindas);
    Console.WriteLine("*********************");*/
}
void ExibirOpcoesDoMenu(){
    ExibirLogo();
    //Opções
    Console.WriteLine("\nDigite 1 para registrar uma banda");
    Console.WriteLine("Digite 2 para mostrar todas as bandas");
    Console.WriteLine("Digite 3 para avaliar uma banda");
    Console.WriteLine("Digite 4 para exibir a média de uma banda");
    Console.WriteLine("Digite -1 para sair");
    //Usa console Write para ficar na mesma linha
    Console.Write("\nDigite sua opção: ");
    string opcaoEscolhida=Console.ReadLine()!;//A exclamao impede o acesso ao valor NULL
    int opcaoEscolhidaNumerica = int.Parse(opcaoEscolhida); // converte a String em Inteiro
    /*if(opcaoEscolhidaNumerica == 1){
    Console.WriteLine("Você digitou a opção " + opcaoEscolhida);
     else if (opcaoEscolhidaNumerica == 2)
    {
    ConsoleWriteLine("Você digitou a opção " + opcaoEscolhida)
    }*/

    switch (opcaoEscolhidaNumerica){
        case 1:
            RegistrarBanda();
            break;
        case 2:
            MostrarBandasRegistradas();
            break;
        case 3:
            AvaliarUmaBanda();
            break;
        case 4:
            exibirMedia();
            break;
        case -1:
            Console.WriteLine("Tchau ;)");
            break;
        default:
            Console.WriteLine("Opção Invalida");
            break;
        }
}
void RegistrarBanda(){
    Console.Clear();//Limpa a Tela
    exibirTituloDaOpcao("Registro das bandas");
    /*Console.WriteLine("\n*********************");
    Console.WriteLine("Registro da Banda");
    Console.WriteLine("*********************\n");*/
    Console.Write("Digite o nome da Banda que deseja registrar: ");
    string nomeDaBanda = Console.ReadLine()!;
    //ListaDasBandas.Add(nomeDaBanda);//Adiciona nome da Banda na lista
    bandasRegistradas.Add(nomeDaBanda, new List<int>());//Adiciona o nome da Banda ao dicionario
    Console.WriteLine($"A banda {nomeDaBanda} foi registrada");
    Thread.Sleep(2000);//Espera por 2 milisegundos, 2s
    Console.Clear();
    ExibirOpcoesDoMenu();
}
void MostrarBandasRegistradas(){
    Console.Clear();
    exibirTituloDaOpcao("Registro das bandas");
    /*
    Console.WriteLine("\n*********************");
    Console.WriteLine("Exibir Bandas Registradas");
    Console.WriteLine("*********************\n");
    */
    /*
    for (int i = 0; i < ListaDasBandas.Count; i++)//Uso do for para contar os elementos da lista(<list>.Count)
    {
        Console.WriteLine($"Banda:{ListaDasBandas[i]}");
    }
    */
    //Usando foreach
    /*foreach (string banda in ListaDasBandas)//foreach quarda o elemnto da variavel para pecorrer uma lista, mas não usa indice para busca, com prudencia.
    {
        Console.WriteLine($"Banda: {banda}");
    }*/

    ///FOREACH para dicinario
     foreach (string banda in bandasRegistradas.Keys)//foreach para Dicionario, Keys,chaves, seriam o nome das bandas
    {
        Console.WriteLine($"Banda: {banda}");
    }
    Console.WriteLine("Digite uma tecla para voltar ao menu principal");
    Console.ReadKey();// Registra qualquer tecla leva ao menu principal
    Console.Clear();
    ExibirOpcoesDoMenu();    
}
void exibirTituloDaOpcao(string titulo)
{
    int quantidadeDeLetras = titulo.Length;//Length mede o número de caracteres
    string asteriscos = string.Empty.PadLeft(quantidadeDeLetras, '*');//Empty - cria uma string vazia e a 
    // função PadLeft() pede dois argumentos a esquerda, a quantidade de caracteres e o caracter(lembrando que sendo um caracter se deve usar aspa simples)
    Console.WriteLine(asteriscos);
    Console.WriteLine(titulo);
    Console.WriteLine(asteriscos + "\n"); // o + "\n"Pular uma linha concatenada
}
//Avaliar Banda
void  AvaliarUmaBanda()

{
    //digite qual banda deseja avaliar
    // se a banda existir no dicionario >> atribuir uma nota
    // senão, volta ao menu principal
    Console.Clear();
    exibirTituloDaOpcao("Avaliar Banda");
    Console.Write("Digite o nome da Banda que deseja Avaliar: ");
    string nomeDaBanda = Console.ReadLine()!;
    if (bandasRegistradas.ContainsKey(nomeDaBanda))//ContainsKey - Verifica o valor da Chave
    {
        Console.Write($"qual a nota {nomeDaBanda} merece: ");
        int nota = int.Parse(Console.ReadLine()!);//Recebe o valor exceto null
        bandasRegistradas[nomeDaBanda].Add(nota);//Aqui indexa o dicionatrio, acha, a chave dentro do colchete, bandasRegistradas[nomeDaBanda], e depois adiciona o valor na lista o valor inteiro, Add(nota)
        Console.WriteLine($"A nota {nota} foi registrada com sucesso para a {nomeDaBanda} ");
        Thread.Sleep(4000);
        Console.Clear();
        ExibirOpcoesDoMenu();
    }
    else
    {
        Console.WriteLine($"\nA {nomeDaBanda} não foi encontrada");
        Console.WriteLine($"Digite uma tecla para voltar ao menu principal");
        Console.ReadKey();
        Console.Clear();
        ExibirOpcoesDoMenu();
    }

   
}
void exibirMedia()
{
    Console.Clear();
    exibirTituloDaOpcao("Exibir Media das Bandas");
    Console.Write("Digite o nome da Banda que deseja Avaliar: ");
    string nomeDaBanda = Console.ReadLine()!;
    //Verifica se a banda está no dicionario
    if (bandasRegistradas.ContainsKey(nomeDaBanda))
    {   //Se sim ,atribui o valor a lista notasDaBanda e imprime a media
        List<int> notasDaBanda = bandasRegistradas[nomeDaBanda];
        Console.WriteLine($"\nA média da banda {nomeDaBanda} é {notasDaBanda.Average()}.");//Average()Caucula a media
        Console.WriteLine("Digite uma tecla para voltar ao menu principal.");
        Console.ReadKey();
        Console.Clear();
        ExibirOpcoesDoMenu();
    }
    else
    {
        Console.WriteLine($"\nA {nomeDaBanda} não foi encontrada");
        Console.WriteLine($"Digite uma tecla para voltar ao menu principal");
        Console.ReadKey();
        Console.Clear();
        ExibirOpcoesDoMenu();
    }
}
ExibirOpcoesDoMenu();
