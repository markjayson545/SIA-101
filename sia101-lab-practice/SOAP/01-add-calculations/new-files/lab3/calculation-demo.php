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
