using Dapper;
using Microsoft.Data.SqlClient;

class Program
{
    static void Main(string[] args)
    {
        const string connectionString = "Server=localhost,1433;Database=BiblotecaDB;User ID=sa;Password=1q2w3e4r@#$;TrustServerCertificate=True";

        using (var connection = new SqlConnection(connectionString))
        {
            connection.Open();
            // executeInsertManyUsers(connection);
            // seakLastLivro(connection);
            // executeProcedureAddLivro(connection);
            // readProcedureListBooks(connection, 2);
            // queryMultiple(connection);
            // buscarPeloNome(connection, "Usuario");
            transactionOfEmprestimo(connection);

        }
    }


    static void executeInsertManyUsers(SqlConnection connection)
    {
        var usuarios = new List<Usuarios>{
            new Usuarios { Nome = "Pablo", Email = "pabloarruda@gmail.com" },
            new Usuarios { Nome = "Appelsoft", Email = "appelsoft@gmail.com" }
        };

        var sql = @"
            INSERT INTO
                [Usuarios]([Nome], [Email])
            VALUES (@Nome, @Email)";

        var affectedRows = connection.Execute(sql, usuarios);

        Console.WriteLine($"{affectedRows}");
    }

    static void seakLastLivro(SqlConnection connection)
    {
        var sql = @"
        SELECT
             MAX([Livros].Id) AS [UltimoLivro]
        FROM
            [Livros]
            ";

        var ultimoLivro = connection.Execute(sql);

        Console.WriteLine($"{ultimoLivro}");
    }

    static void executeProcedureAddLivro(SqlConnection connection)
    {
        var paramthers = new
        {
            Titulo = "A morte de Ivan Ilitch",
            AnoPublicacao = 1890,
            IdAutor = 2
        };

        var affectedRows = connection.Execute(
            "spInserirLivro",
            paramthers,
            commandType: System.Data.CommandType.StoredProcedure
        );

        Console.WriteLine($"-----{affectedRows}-----");

    }

    static void readProcedureListBooks(SqlConnection connection, int oIdAutor)
    {
        var paramthers = new
        {
            IdAutor = oIdAutor
        };

        var livrosPorAutor = connection.Query<Livros>(
            "spBuscarLivrosPorAutor",
            paramthers,
            commandType: System.Data.CommandType.StoredProcedure
        ).ToList();

        foreach (var livro in livrosPorAutor)
        {
            Console.WriteLine($"{livro.Id} - {livro.Titulo} - {livro.IdAutor}");
        }
    }

    static void queryMultiple(SqlConnection connection)
    {
        var sqlQuery = "SELECT * FROM [Livros]; SELECT * FROM [Autores]";

        using (var multi = connection.QueryMultiple(sqlQuery))
        {
            var livros = multi.Read<Livros>();
            var autores = multi.Read<Autores>();

            foreach (var livro in livros)
            {
                Console.WriteLine($"{livro.Id} -- {livro.Titulo} ");
            }

            foreach (var autor in autores)
            {
                Console.WriteLine($"{autor.Id} -- {autor.Nome} ");

            }
        }
    }

    static void buscarPeloNome(SqlConnection connection, string nome)
    {
        var sqlBuscarNome = $@"
            SELECT
                *
            FROM 
                [Usuarios]
            WHERE
                [Nome] LIKE '%{nome}%'
            ";

        var usuarios = connection.Query<Usuarios>(sqlBuscarNome);

        foreach (var usuario in usuarios)
        {
            Console.WriteLine($"{usuario.Id} -- {usuario.Nome}");
        }
    }

    static void transactionOfEmprestimo(SqlConnection connection)
    {
        var emprestimo = new Emprestimos();
        emprestimo.IdUsuario = 3;
        emprestimo.IdLivro = 2;
        emprestimo.DataEmprestimo = DateTime.Now;
        emprestimo.DataDevolucao = DateTime.Now.AddDays(7);

            var insertSql = $@"
            INSERT INTO
                [Emprestimos](
                IdUsuario,
                IdLivro,
                DataEmprestimo,
                DataDevolucao)
            VALUES
                (@IdUsuario,
                 @IdLivro,
                 @DataEmprestimo,
                 @DataDevolucao)
                ";

        using (var transaction = connection.BeginTransaction())
        {
            var affectedRows = connection.Execute(insertSql, new
            {
                emprestimo.IdLivro,
                emprestimo.IdUsuario,
                emprestimo.DataEmprestimo,
                emprestimo.DataDevolucao
            }, transaction);

            transaction.Commit();

            Console.WriteLine(affectedRows);

        }
        
        
    }
}