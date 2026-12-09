using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;

namespace IT4BSoapServer
{
    public class DataAccess
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["ProductDB"].ConnectionString;

        public Guid? Authenticate(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || username.Length > 50 ||
                string.IsNullOrEmpty(password) || password.Length > 256)
                return null;

            using (var connection = Open())
            {
                User user = null;
                using (var command = new SqlCommand("SELECT UserId, Password FROM dbo.Users WHERE Username = @name", connection))
                {
                    command.Parameters.Add("@name", SqlDbType.NVarChar, 50).Value = username;
                    using (var reader = command.ExecuteReader())
                        if (reader.Read() && !reader.IsDBNull(1))
                            user = new User { UserId = reader.GetGuid(0), Password = reader.GetString(1) };
                }

                if (user == null || !VerifyPassword(password, user.Password))
                    return null;

                var token = new Token { TokenId = Guid.NewGuid(), UserId = user.UserId };
                using (var command = new SqlCommand(
                    "INSERT dbo.Tokens (TokenId, UserId, Status, DateCreated) VALUES (@token, @user, N'Logged In', SYSUTCDATETIME())", connection))
                {
                    command.Parameters.Add("@token", SqlDbType.UniqueIdentifier).Value = token.TokenId;
                    command.Parameters.Add("@user", SqlDbType.UniqueIdentifier).Value = token.UserId;
                    command.ExecuteNonQuery();
                }

                return token.TokenId;
            }
        }

        public void Logout(Guid token)
        {
            using (var connection = Open())
            using (var command = new SqlCommand(
                "UPDATE dbo.Tokens SET Status = N'Logged Out', DateUpdated = SYSUTCDATETIME() WHERE TokenId = @token AND Status = N'Logged In'", connection))
            {
                command.Parameters.Add("@token", SqlDbType.UniqueIdentifier).Value = token;
                command.ExecuteNonQuery();
            }
        }

        public List<Product> GetProducts(Guid token, string name)
        {
            return WithToken(token,
                "SELECT ProductId, Name, Price, Stock FROM dbo.Products WHERE (@name = N'' OR CHARINDEX(@name, Name) > 0) ORDER BY ProductId",
                command =>
                {
                    command.Parameters.Add("@name", SqlDbType.NVarChar, 50).Value = name;
                    var products = new List<Product>();
                    using (var reader = command.ExecuteReader())
                        while (reader.Read())
                            products.Add(new Product
                            {
                                ProductId = reader.GetInt32(0),
                                Name = reader.IsDBNull(1) ? "" : reader.GetString(1),
                                Price = reader.IsDBNull(2) ? 0 : reader.GetDecimal(2),
                                Stock = reader.IsDBNull(3) ? 0 : reader.GetInt32(3)
                            });

                    return products;
                });
        }

        public int AddProduct(Guid token, Product product)
        {
            return WithToken(token,
                "INSERT dbo.Products (Name, Price, Stock) OUTPUT inserted.ProductId VALUES (@name, @price, @stock)", command =>
                {
                    SetProductFields(command, product);
                    return (int)command.ExecuteScalar();
                });
        }

        public bool UpdateProduct(Guid token, Product product)
        {
            return WithToken(token,
                "UPDATE dbo.Products SET Name = @name, Price = @price, Stock = @stock WHERE ProductId = @id", command =>
                {
                    command.Parameters.Add("@id", SqlDbType.Int).Value = product.ProductId;
                    SetProductFields(command, product);
                    return command.ExecuteNonQuery() == 1;
                });
        }

        public bool DeleteProduct(Guid token, int id)
        {
            return WithToken(token, "DELETE dbo.Products WHERE ProductId = @id", command =>
            {
                command.Parameters.Add("@id", SqlDbType.Int).Value = id;
                return command.ExecuteNonQuery() == 1;
            });
        }

        private T WithToken<T>(Guid token, string sql, Func<SqlCommand, T> run)
        {
            using (var connection = Open())
            using (var transaction = connection.BeginTransaction(IsolationLevel.RepeatableRead))
            {
                using (var check = new SqlCommand(
                    "SELECT 1 FROM dbo.Tokens WHERE TokenId = @token AND Status = N'Logged In'", connection, transaction))
                {
                    check.Parameters.Add("@token", SqlDbType.UniqueIdentifier).Value = token;
                    if (check.ExecuteScalar() == null)
                        throw IT4bSoapServer.ClientFault("Please sign in.");
                }

                using (var command = new SqlCommand(sql, connection, transaction))
                {
                    var result = run(command);
                    transaction.Commit();
                    return result;
                }
            }
        }

        private SqlConnection Open()
        {
            var connection = new SqlConnection(connectionString);
            try
            {
                connection.Open();
                return connection;
            }
            catch
            {
                connection.Dispose();
                throw;
            }
        }

        private static void SetProductFields(SqlCommand command, Product product)
        {
            command.Parameters.Add("@name", SqlDbType.NVarChar, 50).Value = product.Name;
            var price = command.Parameters.Add("@price", SqlDbType.Decimal);
            price.Precision = 18;
            price.Scale = 2;
            price.Value = product.Price;
            command.Parameters.Add("@stock", SqlDbType.Int).Value = product.Stock;
        }

        private static bool VerifyPassword(string password, string stored)
        {
            if (string.IsNullOrEmpty(stored))
                return false;

            byte[] bytes;
            try { bytes = Convert.FromBase64String(stored); }
            catch (FormatException) { return false; }
            if (bytes.Length != 48)
                return false;

            var salt = new byte[16];
            Array.Copy(bytes, salt, salt.Length);
            using (var derive = new Rfc2898DeriveBytes(password, salt, 600000, HashAlgorithmName.SHA256))
            {
                var actual = derive.GetBytes(32);
                var difference = 0;
                for (var index = 0; index < actual.Length; index++)
                    difference |= actual[index] ^ bytes[salt.Length + index];

                return difference == 0;
            }
        }
    }
}
