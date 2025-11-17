using MongoDB.Driver;

// caminho para BD remoto
var bookDB = new MongoClient("mongodb+srv://evertontps_db_user:2lFSdcBw51P0Wwud@interacaomongo.qrk5kce.mongodb.net/");

// Cria/Acessa o banco de dados
var database = bookDB.GetDatabase("BookDB");

// Cria/Acessa as collections
var collectionAuthors = database.GetCollection<Author>("Authors");
var collectionBooks = database.GetCollection<Book>("Books");

int opcao = 0;
do
{
    Console.Clear();
    Console.WriteLine(" |-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=|");
    Console.WriteLine(" |                >      Autores & Livros      <                |");
    Console.WriteLine(" |--------------------------------------------------------------|");
    Console.WriteLine(" | [ 1 ] Cadastrar Autor + Livro   |   [ 2 ] Adicionar Livro    |");
    Console.WriteLine(" | [ 3 ] Exibir Autores & Livros   |   [ 4 ] Atualizar Autor    |");
    Console.WriteLine(" | [ 5 ] Deletar Autor             |   [ 6 ] Deletar Livro      |");
    Console.WriteLine(" | [ 7 ] Sair                                                   |");
    Console.WriteLine(" |-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=|");
    Console.WriteLine();
    Console.Write("  >>> Informe o menu desejado: ");
    string entrada = Console.ReadLine()!;
    bool conversao = int.TryParse(entrada, out opcao);
    Console.WriteLine();

    switch (opcao)
    {
        case 1:
            CadastrarAutorLivro();
            break;
        case 2:
            AdicionarLivro();
            break;
        case 3:
            break;
        case 4:
            break;
        case 5:
            break;
        case 6:
            break;
        case 7:
            break;
        default:
            Console.WriteLine("Opção Inválida. Tente novamente.");
            break;
    }
    if (opcao == 7)
        break;
    if (opcao != 1)
    {
        Console.Write("\nPressione Enter para prosseguir ");
        Console.ReadLine();
    }
} while (opcao != 7);





void CadastrarAutorLivro()
{
    Console.Write("\nInforme o nome do Autor(a): ");
    string name = Console.ReadLine()!;
    while (string.IsNullOrEmpty(name))
    {
        Console.Write("O nome não pode ser vazio. Tente novamente: ");
        name = Console.ReadLine()!;
    }

    Console.Write("\nInforme o país de origem: ");
    string country = Console.ReadLine()!;
    while (string.IsNullOrEmpty(country))
    {
        Console.Write("O país não pode ser vazio. Tente novamente: ");
        country = Console.ReadLine()!;
    }

    Author author = new Author(name, country);
    collectionAuthors.InsertOneAsync(author);

    Console.WriteLine("\nAutor cadastrado com sucesso!");
    Console.Write("\nPressione Enter para prosseguir ");
    Console.ReadLine();
}


void AdicionarLivro()
{
    Console.Write("\nInforme o Título do livro: ");
    string title = Console.ReadLine()!;
    while (string.IsNullOrEmpty(title))
    {
        Console.Write("O título não pode ser vazio. Tente novamente: ");
        title = Console.ReadLine()!;
    }

    Console.Write("\nInforme o Id do Autor: ");
    string idAuthor = Console.ReadLine()!;
    while (string.IsNullOrEmpty(idAuthor))
    {
        Console.Write("O Id não pode ser vazio. Tente novamente: ");
        idAuthor = Console.ReadLine()!;
    }

    Console.Write("\nInforme o ano da publicação: ");
    string entrada = Console.ReadLine()!;
    bool conversao = int.TryParse(entrada, out int year);


    Book book = new Book(title, idAuthor, year);
    collectionBooks.InsertOneAsync(book);

    Console.WriteLine("\nLivro Adicionado com sucesso!");
    Console.Write("\nPressione Enter para prosseguir ");
    Console.ReadLine();
}


