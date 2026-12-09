<?php
function api(string $method, string $path, ?array $data = null): array
{
    $baseUrl = getenv('LAB5_API_URL') ?: 'http://localhost:5005';
    $request = curl_init(rtrim($baseUrl, '/') . $path);
    $headers = ['Accept: application/json'];
    if ($data !== null) {
        $headers[] = 'Content-Type: application/json';
        curl_setopt($request, CURLOPT_POSTFIELDS, json_encode($data, JSON_THROW_ON_ERROR));
    }

    curl_setopt_array($request, [
        CURLOPT_CUSTOMREQUEST => $method,
        CURLOPT_HTTPHEADER => $headers,
        CURLOPT_RETURNTRANSFER => true,
        CURLOPT_CONNECTTIMEOUT => 3,
        CURLOPT_TIMEOUT => 15,
    ]);

    $response = curl_exec($request);
    if ($response === false) {
        throw new RuntimeException('The movie API is unavailable.');
    }

    $status = curl_getinfo($request, CURLINFO_RESPONSE_CODE);
    $body = json_decode($response, true);
    if ($status >= 400) {
        $message = match ($status) {
            400 => 'Check the title, genre, and release date.',
            404 => 'Movie not found.',
            default => 'The movie API could not complete the request.',
        };
        throw new RuntimeException($message, $status);
    }

    return is_array($body) ? $body : [];
}
