using MongoDB.Driver;


// caminho para BD local
var bookDB = new MongoClient("mongodb://localhost:27017");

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
            await CadastrarAuthor(collectionAuthors);
            await AdicionarBook(collectionAuthors, collectionBooks);
            break;
        case 2:
            await AdicionarBook(collectionAuthors, collectionBooks);
            break;
        case 3:
            await Exibir(collectionAuthors, collectionBooks);
            break;
        case 4:
            await AtualizarAuthor(collectionAuthors);
            break;
        case 5:
            await DeletarAuthor(collectionAuthors, collectionBooks);
            break;
        case 6:
            await DeletarBook(collectionBooks);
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



static async Task CadastrarAuthor(IMongoCollection<Author> collectionAuthors)
{
    Console.WriteLine("=-=-= >   Autor   < =-=-=\n");
    Console.Write("Informe o nome do Autor(a): ");
    string name = Console.ReadLine()!;
    while (string.IsNullOrEmpty(name))
    {
        Console.Write("\n O nome não pode ser vazio. Tente novamente: ");
        name = Console.ReadLine()!;
    }

    Console.Write("\nInforme o país de origem: ");
    string country = Console.ReadLine()!;
    while (string.IsNullOrEmpty(country))
    {
        Console.Write("\n O país não pode ser vazio. Tente novamente: ");
        country = Console.ReadLine()!;
    }

    Author author = new Author(name, country);
    await collectionAuthors.InsertOneAsync(author);

    Console.WriteLine("\n >>> Autor cadastrado com sucesso!\n");
}


static async Task AdicionarBook(IMongoCollection<Author> collectionAuthors, IMongoCollection<Book> collectionBooks)
{
    if (!await collectionAuthors.Find(x => true).AnyAsync())
    {
        Console.Write(" Acão inválida! Cadastre um autor primeiro.\n\nPressione qualquer tecla para retornar ");
        Console.Read();
        return;
    }
    Console.WriteLine("=-=-= >   Livro   < =-=-=\n");
    Console.Write("Informe o Título do livro: ");
    string title = Console.ReadLine()!;
    while (string.IsNullOrEmpty(title))
    {
        Console.Write("\n O título não pode ser vazio. Tente novamente: ");
        title = Console.ReadLine()!;
    }

    Console.Write("\nInforme o nome do Autor para coleta do ID: ");
    string nameAuthor = Console.ReadLine()!;
    var author = await collectionAuthors.Find(a => a.Name == nameAuthor).FirstOrDefaultAsync();
    while (author == null)
    {
        Console.Write("\n Autor não encontrado.\n Tente novamente ou tecle [9] para sair: ");
        nameAuthor = Console.ReadLine()!;
        if (nameAuthor == "9")
            return;
        author = await collectionAuthors.Find(a => a.Name == nameAuthor).FirstOrDefaultAsync();
    }

    Console.Write("\nInforme o ano da publicação: ");
    string entrada = Console.ReadLine()!;
    int year;

    while (!int.TryParse(entrada, out year))
    {
        Console.Write(" Ano inválido. Tente novamente: ");
        entrada = Console.ReadLine()!;
    }


    Book book = new Book(title.Trim(), author.Id, year);
    await collectionBooks.InsertOneAsync(book);

    Console.WriteLine("\n >>> Livro Adicionado com sucesso!");
    Console.Write("\nPressione Enter para prosseguir ");
    Console.ReadLine();
}


static async Task Exibir(IMongoCollection<Author> collectionAuthors, IMongoCollection<Book> collectionBooks)
{
    var authors = await collectionAuthors.Find(a => true).ToListAsync();

    if (!authors.Any())
    {
        Console.Write(" Acão inválida! Não há registros para serem exibidos.\n\nPressione qualquer tecla para retornar ");
        Console.Read();
        return;
    }

    Console.WriteLine("=-=-= >   Autores $ Livros  < =-=-=\n");

    var books = await collectionBooks.Find(b => true).ToListAsync();

    foreach (var autor in authors)
    {
        Console.WriteLine(autor);
        Console.WriteLine();
        var livrosDoAutor = books.Where(b => b.AuthorId == autor.Id).ToList();

        foreach (var livro in livrosDoAutor)
        {
            Console.WriteLine(livro);
            Console.WriteLine();
        }
        Console.WriteLine("=-=-=-=-=-=-=-=-=-=-=-=-=-=-=-=\n");
    }
}


static async Task AtualizarAuthor(IMongoCollection<Author> collectionAuthors)
{
    if (!await collectionAuthors.Find(x => true).AnyAsync())
    {
        Console.Write(" Acão inválida! Não há registros para serem atualizados.\n\nPressione qualquer tecla para retornar ");
        Console.Read();
        return;
    }
    Console.Write("Informe o nome do autor que deseja atualizar: ");
    string nome = Console.ReadLine()!;

    var autor = await collectionAuthors.Find(a => a.Name == nome).FirstOrDefaultAsync();

    if (autor == null)
    {
        Console.WriteLine("\n Autor não encontrado.");
        return;
    }

    Console.Write("Novo país de origem: ");
    string novoPais = Console.ReadLine()!;

    var update = Builders<Author>.Update.Set(a => a.Country, novoPais);

    await collectionAuthors.UpdateOneAsync(a => a.Id == autor.Id, update);

    Console.WriteLine("\n >>> Autor atualizado com sucesso!");
}


static async Task DeletarAuthor(IMongoCollection<Author> collectionAuthors, IMongoCollection<Book> collectionBooks)
{
    Console.Write("Informe o nome do autor que deseja deletar: ");
    string nome = Console.ReadLine()!;

    var autor = await collectionAuthors.Find(a => a.Name == nome).FirstOrDefaultAsync();

    if (autor == null)
    {
        Console.WriteLine("\n Autor não encontrado.");
        return;
    }

    await collectionAuthors.DeleteOneAsync(a => a.Id == autor.Id);

    await collectionBooks.DeleteManyAsync(b => b.AuthorId == autor.Id);

    Console.WriteLine("\n >>> Autor e seus livros foram deletados com sucesso!");
}


static async Task DeletarBook(IMongoCollection<Book> collectionBooks)
{
    Console.Write("Informe o título do livro que deseja deletar: ");
    string titulo = Console.ReadLine()!;

    var livro = await collectionBooks.Find(b => b.Title == titulo).FirstOrDefaultAsync();

    if (livro == null)
    {
        Console.WriteLine("\n Livro não encontrado.");
        return;
    }

    await collectionBooks.DeleteOneAsync(b => b.Id == livro.Id);

    Console.WriteLine("\n >>> Livro deletado com sucesso!");
}