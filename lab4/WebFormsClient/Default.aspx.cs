using System;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using System.Web.Services.Protocols;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace ProductWebForms
{
    public partial class Inventory : Page
    {
        protected PlaceHolder LoginPanel, InventoryPanel;
        protected Literal ErrorText, Notice, Greeting, EditorTitle;
        protected TextBox Username, Password, Query, ProductName, Price, Stock;
        protected LinkButton CancelButton;
        protected Repeater Rows;
        protected HtmlTableRow EmptyRow;

        private string Token => Session["token"] as string;
        private int EditId => (int?)ViewState["edit"] ?? 0;

        protected override void OnInit(EventArgs e)
        {
            ViewStateUserKey = (string)(Session["viewKey"] ?? (Session["viewKey"] = Guid.NewGuid().ToString()));
            base.OnInit(e);
        }

        protected void LogIn(object sender, EventArgs e)
        {
            Call(soap =>
            {
                var name = Username.Text.Trim();
                Session["token"] = soap.Login(name, Password.Text);
                Session["username"] = name;
                Session["viewKey"] = Guid.NewGuid().ToString();
                Response.Redirect("Default.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            });
        }

        protected void LogOut(object sender, EventArgs e)
        {
            if (Token == null)
                return;

            Call(soap =>
            {
                soap.Logout(Token);
                Session.Abandon();
                Response.Redirect("Default.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            });
        }

        protected void Search(object sender, EventArgs e)
        {
            ViewState["query"] = Query.Text.Trim();
            ClearEditor();
        }

        protected void Cancel(object sender, EventArgs e) => ClearEditor();

        protected void Save(object sender, EventArgs e)
        {
            if (Token == null)
                return;

            if (!Regex.IsMatch(Price.Text, @"\A\d{1,16}(?:\.\d{1,2})?\z") ||
                !decimal.TryParse(Price.Text, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var price) ||
                !int.TryParse(Stock.Text, NumberStyles.None, CultureInfo.InvariantCulture, out var stock))
            {
                ErrorText.Text = "Enter a valid price and stock count.";
                return;
            }

            Call(soap =>
            {
                if (EditId == 0)
                    soap.AddProduct(ProductName.Text, price, stock, Token);
                else
                    soap.UpdateProduct(EditId, ProductName.Text, price, stock, Token);

                ClearEditor();
                Notice.Text = "Product saved.";
            });
        }

        protected void RowCommand(object sender, RepeaterCommandEventArgs e)
        {
            if (Token == null || !int.TryParse(e.CommandArgument as string, out var id))
                return;

            Call(soap =>
            {
                if (e.CommandName == "Delete")
                {
                    soap.DeleteProduct(id, Token);
                    if (EditId == id)
                        ClearEditor();
                    Notice.Text = "Product deleted.";
                }
                else if (e.CommandName == "Edit")
                {
                    var product = ReadProducts(soap).FirstOrDefault(item => item.ProductId == id);
                    if (product == null)
                    {
                        ErrorText.Text = "Product not found.";
                        return;
                    }

                    ViewState["edit"] = id;
                    ProductName.Text = product.Name;
                    Price.Text = product.Price.ToString("0.00", CultureInfo.InvariantCulture);
                    Stock.Text = product.Stock.ToString(CultureInfo.InvariantCulture);
                }
            });
        }

        protected override void OnPreRender(EventArgs e)
        {
            if (!Response.IsRequestBeingRedirected && Token != null)
            {
                Call(soap =>
                {
                    var rows = ReadProducts(soap);
                    Rows.DataSource = rows;
                    Rows.DataBind();
                    EmptyRow.Visible = rows.Length == 0;
                });
            }

            InventoryPanel.Visible = Token != null;
            LoginPanel.Visible = !InventoryPanel.Visible;
            Greeting.Text = Session["username"] as string;
            EditorTitle.Text = EditId == 0 ? "Add product" : $"Edit product #{EditId}";
            CancelButton.Visible = EditId != 0;
            base.OnPreRender(e);
        }

        private Product[] ReadProducts(ProductSoap soap)
        {
            var query = ViewState["query"] as string;
            return (string.IsNullOrEmpty(query) ? soap.GetAllProducts(Token) : soap.SearchProducts(query, Token)) ?? Array.Empty<Product>();
        }

        private void ClearEditor()
        {
            ViewState.Remove("edit");
            ProductName.Text = Price.Text = Stock.Text = "";
        }

        private void Call(Action<ProductSoap> action)
        {
            try
            {
                using (var soap = new ProductSoap())
                    action(soap);
            }
            catch (SoapException exception)
            {
                var message = new[] { "Incorrect username or password.", "Please sign in.", "Product not found.",
                    "Search text must be 50 characters or fewer.", "Enter a product name" }
                    .FirstOrDefault(exception.Message.Contains);
                ErrorText.Text = message == "Enter a product name"
                    ? "Enter a name, a nonnegative price with up to two decimal places, and a nonnegative stock count."
                    : message ?? "The product service could not complete the request.";

                if (message == "Please sign in.")
                {
                    Session.Remove("token");
                    Session.Remove("username");
                }
            }
            catch (WebException)
            {
                ErrorText.Text = "The product service is unavailable.";
            }
        }
    }
}
