<%@ Page Language="C#" CodeBehind="Default.aspx.cs" Inherits="ProductWebForms.Inventory" %>
<!doctype html>
<html lang="en">
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title>Product Inventory</title>
    <link rel="stylesheet" href="products.css">
</head>
<body>
<main>
    <h1>Product Inventory</h1>
    <form runat="server">
        <p class="error" role="alert"><asp:Literal ID="ErrorText" runat="server" Mode="Encode" /></p>
        <p role="status"><asp:Literal ID="Notice" runat="server" Mode="Encode" /></p>
        <asp:PlaceHolder ID="LoginPanel" runat="server">
            <h2>Sign in</h2>
            <asp:Panel runat="server" CssClass="fields" DefaultButton="LoginButton">
                <label>Username <asp:TextBox ID="Username" runat="server" MaxLength="50" autocomplete="username" /></label>
                <label>Password <asp:TextBox ID="Password" runat="server" TextMode="Password" MaxLength="256" autocomplete="current-password" /></label>
                <asp:Button ID="LoginButton" runat="server" Text="Sign in" OnClick="LogIn" />
            </asp:Panel>
        </asp:PlaceHolder>
        <asp:PlaceHolder ID="InventoryPanel" runat="server" Visible="false">
            <div class="bar">
                <h2>Welcome, <asp:Literal ID="Greeting" runat="server" Mode="Encode" /></h2>
                <asp:Button runat="server" Text="Log out" OnClick="LogOut" />
            </div>
            <asp:Panel runat="server" CssClass="fields" DefaultButton="SearchButton">
                <label>Search by name <asp:TextBox ID="Query" runat="server" MaxLength="50" /></label>
                <asp:Button ID="SearchButton" runat="server" Text="Search" OnClick="Search" />
                <a href="Default.aspx">Reset</a>
            </asp:Panel>
            <h2><asp:Literal ID="EditorTitle" runat="server" Mode="Encode" /></h2>
            <asp:Panel runat="server" CssClass="fields" DefaultButton="SaveButton">
                <label>Name <asp:TextBox ID="ProductName" runat="server" MaxLength="50" /></label>
                <label>Price <asp:TextBox ID="Price" runat="server" TextMode="Number" min="0" step="0.01" /></label>
                <label>Stock <asp:TextBox ID="Stock" runat="server" TextMode="Number" min="0" max="2147483647" /></label>
                <asp:Button ID="SaveButton" runat="server" Text="Save" OnClick="Save" />
                <asp:LinkButton ID="CancelButton" runat="server" Text="Cancel" OnClick="Cancel" />
            </asp:Panel>
            <h2>Products</h2>
            <div class="table-scroll">
                <table>
                    <thead><tr><th>ID</th><th>Name</th><th>Price</th><th>Stock</th><th>Actions</th></tr></thead>
                    <tbody>
                    <asp:Repeater ID="Rows" runat="server" OnItemCommand="RowCommand">
                        <ItemTemplate>
                            <tr>
                                <td><%#: Eval("ProductId") %></td><td><%#: Eval("Name") %></td>
                                <td><%#: Eval("Price", "{0:0.00}") %></td><td><%#: Eval("Stock") %></td>
                                <td class="actions">
                                    <asp:LinkButton runat="server" Text="Edit" CommandName="Edit" CommandArgument='<%# Eval("ProductId") %>' />
                                    <asp:Button runat="server" Text="Delete" CommandName="Delete" CommandArgument='<%# Eval("ProductId") %>' />
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                    <tr id="EmptyRow" runat="server"><td colspan="5">No products found.</td></tr>
                    </tbody>
                </table>
            </div>
        </asp:PlaceHolder>
    </form>
</main>
</body>
</html>
