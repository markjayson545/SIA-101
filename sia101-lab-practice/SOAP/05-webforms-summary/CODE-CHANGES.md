# Exact code changes

Make these changes in the listed order. Search for the exact **Before** code in the existing file and replace it with **After**. Do not paste the entire manifest into a C# file. If a change adds a new file, copy its entire content.

## 1. `lab4/SoapServer/IT4bSoapServer.asmx.cs`

**Before**

```csharp
        [WebMethod]
        public string Login(string username, string password)
```

**After**

```csharp
        [WebMethod]
        public decimal GetInventoryValue(string tokenid)
        {
            decimal total = 0;
            foreach (var product in GetAllProducts(tokenid))
                total += product.Price * product.Stock;
            return total;
        }

        [WebMethod]
        public string Login(string username, string password)
```

## 2. `lab4/WebFormsClient/ProductSoap.cs`

**Before**

```csharp
        [SoapDocumentMethod(Contract + "GetAllProducts",
```

**After**

```csharp
        [SoapDocumentMethod(Contract + "GetInventoryValue", Use = SoapBindingUse.Literal, ParameterStyle = SoapParameterStyle.Wrapped)]
        public decimal GetInventoryValue(string tokenid) =>
            (decimal)Invoke(nameof(GetInventoryValue), new object[] { tokenid })[0];

        [SoapDocumentMethod(Contract + "GetAllProducts",
```

## 3. `lab4/WebFormsClient/Default.aspx`

**Before**

```aspx
            <h2>Products</h2>
```

**After**

```aspx
            <asp:Button runat="server" Text="Show inventory value" OnClick="ShowInventoryValue" />
            <h2>Products</h2>
```

## 4. `lab4/WebFormsClient/Default.aspx.cs`

**Before**

```csharp
        protected void Search(object sender, EventArgs e)
```

**After**

```csharp
        protected void ShowInventoryValue(object sender, EventArgs e)
        {
            if (Token == null)
                return;

            Call(soap =>
            {
                var value = soap.GetInventoryValue(Token);
                Notice.Text = "Total inventory value: " + value.ToString("0.00", CultureInfo.InvariantCulture);
            });
        }

        protected void Search(object sender, EventArgs e)
```
