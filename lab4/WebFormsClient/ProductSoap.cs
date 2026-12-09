using System.Configuration;
using System.Web.Services;
using System.Web.Services.Description;
using System.Web.Services.Protocols;

namespace ProductWebForms
{
    [WebServiceBinding(Name = "IT4bSoapServerSoap", Namespace = Contract)]
    public class ProductSoap : SoapHttpClientProtocol
    {
        public const string Contract = "http://tempuri.org/";

        public ProductSoap()
        {
            Url = ConfigurationManager.AppSettings["ProductSoapUrl"];
            Timeout = 25000;
        }

        [SoapDocumentMethod(Contract + "Login", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
        public string Login(string username, string password) => (string)Invoke(nameof(Login), new object[] { username, password })[0];

        [SoapDocumentMethod(Contract + "Logout", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
        public void Logout(string tokenid) => Invoke(nameof(Logout), new object[] { tokenid });

        [SoapDocumentMethod(Contract + "GetAllProducts", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
        public Product[] GetAllProducts(string tokenid) => (Product[])Invoke(nameof(GetAllProducts), new object[] { tokenid })[0];

        [SoapDocumentMethod(Contract + "SearchProducts", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
        public Product[] SearchProducts(string name, string tokenid) => (Product[])Invoke(nameof(SearchProducts), new object[] { name, tokenid })[0];

        [SoapDocumentMethod(Contract + "AddProduct", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
        public int AddProduct(string name, decimal price, int stock, string tokenid) =>
            (int)Invoke(nameof(AddProduct), new object[] { name, price, stock, tokenid })[0];

        [SoapDocumentMethod(Contract + "UpdateProduct", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
        public void UpdateProduct(int productId, string name, decimal price, int stock, string tokenid) =>
            Invoke(nameof(UpdateProduct), new object[] { productId, name, price, stock, tokenid });

        [SoapDocumentMethod(Contract + "DeleteProduct", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
        public void DeleteProduct(int productId, string tokenid) => Invoke(nameof(DeleteProduct), new object[] { productId, tokenid });
    }

    public class Product
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
    }
}
