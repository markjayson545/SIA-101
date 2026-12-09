using System;
using System.Collections.Generic;
using System.Web.Services;
using System.Web.Services.Protocols;

namespace IT4BSoapServer
{
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    public class IT4bSoapServer : WebService
    {
        private readonly DataAccess dataAccess = new DataAccess();

        [WebMethod]
        public string HelloWorld() => "Hello World";

        [WebMethod]
        public double CelciusToFar(double tempcel) => (tempcel * 9 / 5) + 32;

        [WebMethod]
        public double ComputeProduct(double number, double multiplier) => number * multiplier;

        [WebMethod]
        public string Login(string username, string password)
        {
            var token = dataAccess.Authenticate(username, password);
            return token?.ToString() ?? throw ClientFault("Incorrect username or password.");
        }

        [WebMethod]
        public void Logout(string tokenid) => dataAccess.Logout(ParseToken(tokenid));

        [WebMethod]
        public List<Product> GetAllProducts(string tokenid) => SearchProducts("", tokenid);

        [WebMethod]
        public List<Product> SearchProducts(string name, string tokenid)
        {
            if (name != null && name.Length > 50)
                throw ClientFault("Search text must be 50 characters or fewer.");

            return dataAccess.GetProducts(ParseToken(tokenid), name ?? "");
        }

        [WebMethod]
        public int AddProduct(string name, decimal price, int stock, string tokenid)
        {
            return dataAccess.AddProduct(ParseToken(tokenid), ValidateProduct(0, name, price, stock));
        }

        [WebMethod]
        public void UpdateProduct(int productId, string name, decimal price, int stock, string tokenid)
        {
            if (!dataAccess.UpdateProduct(ParseToken(tokenid), ValidateProduct(productId, name, price, stock)))
                throw ClientFault("Product not found.");
        }

        [WebMethod]
        public void DeleteProduct(int productId, string tokenid)
        {
            if (!dataAccess.DeleteProduct(ParseToken(tokenid), productId))
                throw ClientFault("Product not found.");
        }

        private static Guid ParseToken(string value)
        {
            return Guid.TryParse(value, out var token) ? token : throw ClientFault("Please sign in.");
        }

        private static Product ValidateProduct(int id, string name, decimal price, int stock)
        {
            name = name?.Trim();
            if (string.IsNullOrEmpty(name) || name.Length > 50 || price < 0 ||
                price > 9999999999999999.99m || decimal.Round(price, 2) != price || stock < 0)
                throw ClientFault("Enter a product name (1–50 characters), a nonnegative price to two decimal places, and a nonnegative stock count.");

            return new Product { ProductId = id, Name = name, Price = price, Stock = stock };
        }

        internal static SoapException ClientFault(string message) => new SoapException(message, SoapException.ClientFaultCode);
    }
}
