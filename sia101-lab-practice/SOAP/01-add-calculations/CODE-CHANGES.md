# Exact code changes

Make these changes in the listed order. Search for the exact **Before** code in the existing file and replace it with **After**. Do not paste the entire manifest into a C# file. If a change adds a new file, copy its entire content.

## 1. `lab3/IT4bSoapServer.asmx.cs`

**Before**

```csharp
        [WebMethod]
        public string Login(string username, string password)
```

**After**

```csharp
        [WebMethod]
        public double RectangleArea(double width, double height)
        {
            if (double.IsNaN(width) || double.IsInfinity(width) || width < 0 ||
                double.IsNaN(height) || double.IsInfinity(height) || height < 0)
                throw ClientFault("Dimensions must be finite and nonnegative.");

            var area = width * height;
            if (double.IsInfinity(area))
                throw ClientFault("Area is too large.");
            return area;
        }

        [WebMethod]
        public double FahrenheitToCelsius(double fahrenheit)
        {
            if (double.IsNaN(fahrenheit) || double.IsInfinity(fahrenheit))
                throw ClientFault("Enter a finite temperature.");
            return (fahrenheit - 32) / 9 * 5;
        }

        [WebMethod]
        public string Login(string username, string password)
```

## 2. `lab3/calculation-demo.php`

Create this file:

```php
<?php
require __DIR__ . '/getallproducts.php';
try {
    $soap = productSoap();
    $area = $soap->RectangleArea(['width' => 5, 'height' => 4]);
    $temp = $soap->FahrenheitToCelsius(['fahrenheit' => 212]);
    echo 'Area: ' . htmlspecialchars((string) $area->RectangleAreaResult);
    echo '<br>Celsius: ' . htmlspecialchars((string) $temp->FahrenheitToCelsiusResult);
} catch (SoapFault $e) {
    http_response_code(502);
    echo 'SOAP request failed: ' . htmlspecialchars($e->getMessage());
}
```
