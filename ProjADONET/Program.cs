using Microsoft.Data.SqlClient;
using ProjADONET;

var connection = new SqlConnection(DBConnection.GetConnectionString());

#region CRUD - Create
connection.Open();

var pessoa = new Pessoa("Tsu Ling", "99864571200", new DateOnly(1983, 3, 29));

var sqlInsertPessoa = $"INSERT INTO Pessoas (nome, cpf, dataNascimento) VALUES (@Nome, @CPF, @DataNascimento);" +
                        $"SELECT SCOPE_IDENTITY();";

var command = new SqlCommand(sqlInsertPessoa, connection);

command.Parameters.AddWithValue("@Nome", pessoa.Nome);
command.Parameters.AddWithValue("@CPF", pessoa.Cpf);
command.Parameters.AddWithValue("@DataNascimento", pessoa.DataNascimento);

int pessoaId = Convert.ToInt32(command.ExecuteScalar());

var telefone = new Telefone("16", "999661121", "Celular", pessoaId);

var sqlInsertTelefone = $"INSERT INTO Telefones (ddd, numero, tipo, pessoaId) VALUES (@Ddd, @Numero, @Tipo, @PessoaId)";

command = new SqlCommand(sqlInsertTelefone, connection);

command.Parameters.AddWithValue("@Ddd", telefone.Ddd);
command.Parameters.AddWithValue("Numero", telefone.Numero);
command.Parameters.AddWithValue("@Tipo", telefone.Tipo);
command.Parameters.AddWithValue("@PessoaId", telefone.PessoaId);

command.ExecuteNonQuery();

var endereco = new Endereco("Avendida Borteli Agot", null, "Praça", "Jardim Primavera", "Iperó", "SP", "14773-123", pessoaId);

var sqlInsertEndereco = $"INSERT INTO Enderecos (logradouro, numero, complemento, bairro, cidade, estado, cep, pessoaId) " +
                        $"VALUES (@Logradouro, @Numero, @Complemento, @Bairro, @Cidade, @Estado, @Cep, @PessoaId)";

command = new SqlCommand(sqlInsertEndereco, connection);

command.Parameters.AddWithValue("@Logradouro", endereco.Logradouro);
if (endereco.Numero is null)
    command.Parameters.AddWithValue("@Numero", DBNull.Value);
else
    command.Parameters.AddWithValue("@Numero", endereco.Numero);
if (endereco.Complemento is null)
    command.Parameters.AddWithValue("@Complemento", DBNull.Value);
else
    command.Parameters.AddWithValue("@Complemento", endereco.Complemento);
command.Parameters.AddWithValue("@Bairro", endereco.Bairro);
command.Parameters.AddWithValue("@Cidade", endereco.Cidade);
command.Parameters.AddWithValue("@Estado", endereco.Estado);
command.Parameters.AddWithValue("@Cep", endereco.Cep);
command.Parameters.AddWithValue("@PessoaId", endereco.PessoaId);

command.ExecuteNonQuery();

connection.Close();
#endregion

#region CRUD - Read
connection.Open();

var sqlSelectPessoas = "SELECT p.id, p.nome, p.cpf, p.dataNascimento, " +
                        "t.id, t.ddd, t.numero, t.tipo, " +
                        "e.id, e.logradouro, e.numero, e.complemento, e.bairro, e.cidade, e.estado, e.cep " +
                        "FROM Pessoas p " +
                        "LEFT JOIN Telefones t ON p.id = t.pessoaId " +
                        "LEFT JOIN Enderecos e ON p.id = e.pessoaId " +
                        "ORDER BY p.id";

command = new SqlCommand(sqlSelectPessoas, connection);

var reader  = command.ExecuteReader();

List<Pessoa> pessoas = new List<Pessoa>();
while (reader.Read())
{
    if (pessoas.Count == 0 || pessoas.Last().Id != reader.GetInt32(0)) 
    { 
        var pessoaLida = new Pessoa(
            reader.GetString(1),
            reader.GetString(2),
            DateOnly.FromDateTime(reader.GetDateTime(3))
            );
        pessoaLida.setId(reader.GetInt32(0));

        pessoas.Add(pessoaLida);
    }
    if (!reader.IsDBNull(5))
    {
        var telefoneLido = new Telefone(reader.GetString(5), reader.GetString(6), reader.GetString(7), reader.GetInt32(0));
        telefoneLido.SetId(reader.GetInt32(4));

        pessoas.Last().Telefones.Add(telefoneLido);
    }
    if (!reader.IsDBNull(8))
    {
        int? numero = (reader.IsDBNull(10)) ? null : reader.GetInt32(10);

        string? complemento = (reader.IsDBNull(11)) ? null : reader.GetString(11);

        var enderecoLido = new Endereco(reader.GetString(9), numero, complemento, reader.GetString(12), reader.GetString(13), reader.GetString(14), reader.GetString(15), reader.GetInt32(0));
        enderecoLido.SetId(reader.GetInt32(8));

        pessoas.Last().Enderecos.Add(enderecoLido);
    }
}
reader.Close();

foreach (var pessoaLida in pessoas)
{
    Console.WriteLine(pessoaLida);
    Console.WriteLine("------------------------------------------------------------------------------------------");
}

connection.Close();
#endregion

#region CRUD - Update
connection.Open();

var sqlUpdatePessoa = "UPDATE Pessoas SET nome = @Nome WHERE id = @Id";

command = new SqlCommand(sqlUpdatePessoa, connection);

command.Parameters.AddWithValue("@Nome", "Felipe Silva");
command.Parameters.AddWithValue("@Id", 1);

command.ExecuteNonQuery();

connection.Close();
#endregion

#region CRUD - Delete
connection.Open();

var sqlDeletePessoa = "DELETE FROM Pessoas WHERE id = @Id";

command = new SqlCommand(sqlDeletePessoa, connection);
command.Parameters.AddWithValue("@Id", 3);

command.ExecuteNonQuery();

connection.Close();
#endregion