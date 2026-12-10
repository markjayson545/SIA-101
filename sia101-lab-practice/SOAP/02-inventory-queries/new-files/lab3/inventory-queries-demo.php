<?php
require __DIR__ . '/getallproducts.php';
session_name('sia101_lab3');
session_start(['cookie_httponly' => true, 'cookie_samesite' => 'Lax']);
$token = $_SESSION['token'] ?? '';
if ($token === '') {
    http_response_code(401);
    exit('Sign in at <a href="index.php">the inventory page</a> first.');
}
$max = filter_var($_GET['max'] ?? 3, FILTER_VALIDATE_INT, ['options' => ['min_range' => 0, 'max_range' => 2147483647]]);
if ($max === false) {
    http_response_code(400);
    exit('Invalid maximum stock.');
}
try {
    $soap = productSoap();
    $reply = $soap->GetLowStockProducts(['maximumStock' => $max, 'tokenid' => $token]);
    $rows = $reply->GetLowStockProductsResult->Product ?? [];
    $value = $soap->GetInventoryValue(['tokenid' => $token])->GetInventoryValueResult;
    echo '<h1>Inventory summary</h1><p>Total value: ' . htmlspecialchars((string) $value) . '</p>';
    echo '<h2>Stock at or below ' . $max . '</h2><ul>';
    foreach ($rows as $product) {
        echo '<li>' . htmlspecialchars((string) $product->Name) . ' — ' . (int) $product->Stock . '</li>';
    }
    echo '</ul><a href="index.php">Back</a>';
} catch (SoapFault $e) {
    http_response_code(400);
    echo 'Request failed. Check your token and service.';
}
