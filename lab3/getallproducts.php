<?php
function productSoap(): SoapClient
{
    static $client;
    return $client ??= new SoapClient(
        (getenv('LAB3_SOAP_WSDL') ?: 'http://localhost:5003/IT4bSoapServer.asmx?WSDL'),
        ['features' => SOAP_SINGLE_ELEMENT_ARRAYS, 'cache_wsdl' => WSDL_CACHE_NONE]
    );
}

function products(string $token, string $query): array
{
    $args = ['tokenid' => $token];
    if ($query === '') {
        return productSoap()->GetAllProducts($args)->GetAllProductsResult->Product ?? [];
    }

    $args['name'] = $query;
    return productSoap()->SearchProducts($args)->SearchProductsResult->Product ?? [];
}
