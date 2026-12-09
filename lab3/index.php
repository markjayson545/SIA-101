<?php
require __DIR__ . '/getallproducts.php';
session_name('sia101_lab3');
session_start(['cookie_httponly' => true, 'cookie_samesite' => 'Lax']);
$_SESSION['csrf'] ??= bin2hex(random_bytes(32));

function h($value): string
{
    return htmlspecialchars((string) $value, ENT_QUOTES | ENT_SUBSTITUTE, 'UTF-8');
}

function back(): void
{
    header('Location: index.php', true, 303);
    exit;
}

function soapMessage(SoapFault $error): string
{
    foreach (['Incorrect username or password.', 'Please sign in.', 'Product not found.',
        'Search text must be 50 characters or fewer.', 'Enter a product name'] as $message) {
        if (str_contains($error->getMessage(), $message)) {
            return $message === 'Enter a product name'
                ? 'Enter a name, a nonnegative price with up to two decimal places, and a nonnegative stock count.'
                : $message;
        }
    }
    return 'The product service could not complete the request.';
}

$token = $_SESSION['token'] ?? '';
$error = '';
$notice = $_SESSION['notice'] ?? '';
unset($_SESSION['notice']);
if ($_SERVER['REQUEST_METHOD'] === 'POST') {
    if (!hash_equals($_SESSION['csrf'], (string) ($_POST['csrf'] ?? ''))) {
        http_response_code(400);
        exit('Invalid form token.');
    }

    try {
        $action = $_POST['action'] ?? '';
        if ($action === 'login' && $token === '') {
            $username = trim((string) ($_POST['username'] ?? ''));
            $reply = productSoap()->Login(['username' => $username, 'password' => $_POST['password'] ?? '']);
            session_regenerate_id(true);
            $_SESSION['csrf'] = bin2hex(random_bytes(32));
            $_SESSION['token'] = $reply->LoginResult;
            $_SESSION['username'] = $username;
            back();
        }
        if ($token !== '') {
            $args = ['tokenid' => $token, 'productId' => (int) ($_POST['id'] ?? 0)];
            switch ($action) {
                case 'logout':
                    productSoap()->Logout(['tokenid' => $token]);
                    unset($_SESSION['token'], $_SESSION['username']);
                    session_regenerate_id(true);
                    $_SESSION['csrf'] = bin2hex(random_bytes(32));
                    back();
                case 'save':
                    $price = (string) ($_POST['price'] ?? '');
                    $stock = filter_var($_POST['stock'] ?? null, FILTER_VALIDATE_INT, ['options' => ['min_range' => 0, 'max_range' => 2147483647]]);
                    if (!preg_match('/\A\d{1,16}(?:\.\d{1,2})?\z/', $price) || $stock === false) {
                        throw new InvalidArgumentException('Enter a valid price and stock count.');
                    }
                    $args += ['name' => $_POST['name'] ?? '', 'price' => $price, 'stock' => $stock];
                    if ($args['productId'] === 0) {
                        unset($args['productId']);
                        productSoap()->AddProduct($args);
                    } else {
                        productSoap()->UpdateProduct($args);
                    }
                    $_SESSION['notice'] = 'Product saved.';
                    back();
                case 'delete':
                    productSoap()->DeleteProduct($args);
                    $_SESSION['notice'] = 'Product deleted.';
                    back();
            }
        }
    } catch (SoapFault $exception) {
        $error = soapMessage($exception);
    } catch (InvalidArgumentException $exception) {
        $error = $exception->getMessage();
    }
}

$query = trim((string) ($_GET['q'] ?? ''));
$rows = [];
$edit = null;
if ($token !== '') {
    try {
        $rows = products($token, $query);
        foreach ($rows as $row) {
            if ($row->ProductId === (int) ($_GET['edit'] ?? 0)) {
                $edit = $row;
                break;
            }
        }
    } catch (SoapFault $exception) {
        $error = soapMessage($exception);
        if ($error === 'Please sign in.') {
            unset($_SESSION['token'], $_SESSION['username']);
            $token = '';
        }
    }
}
?>
<!doctype html>
<html lang="en">
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<title>Product Inventory</title>
<link rel="stylesheet" href="products.css">
<main>
    <h1>Product Inventory</h1>
    <?php if ($error !== ''): ?><p class="error" role="alert"><?= h($error) ?></p><?php endif; ?>
    <?php if ($notice !== ''): ?><p role="status"><?= h($notice) ?></p><?php endif; ?>
    <?php if ($token === ''): ?>
        <h2>Sign in</h2>
        <form method="post" class="fields">
            <input type="hidden" name="csrf" value="<?= h($_SESSION['csrf']) ?>">
            <label>Username <input name="username" maxlength="50" autocomplete="username" required></label>
            <label>Password <input name="password" type="password" maxlength="256" autocomplete="current-password" required></label>
            <button name="action" value="login">Sign in</button>
        </form>
    <?php else: ?>
        <div class="bar">
            <h2>Welcome, <?= h($_SESSION['username']) ?></h2>
            <form method="post">
                <input type="hidden" name="csrf" value="<?= h($_SESSION['csrf']) ?>">
                <button name="action" value="logout">Log out</button>
            </form>
        </div>
        <form method="get" class="fields">
            <label>Search by name <input name="q" maxlength="50" value="<?= h($query) ?>"></label>
            <button>Search</button>
            <a href="index.php">Reset</a>
        </form>
        <h2><?= $edit ? 'Edit product #' . (int) $edit->ProductId : 'Add product' ?></h2>
        <form method="post" class="fields">
            <input type="hidden" name="csrf" value="<?= h($_SESSION['csrf']) ?>">
            <input type="hidden" name="id" value="<?= h($edit->ProductId ?? 0) ?>">
            <label>Name <input name="name" maxlength="50" value="<?= h($edit->Name ?? '') ?>" required></label>
            <label>Price <input name="price" type="number" min="0" step="0.01" value="<?= h($edit->Price ?? '') ?>" required></label>
            <label>Stock <input name="stock" type="number" min="0" max="2147483647" value="<?= h($edit->Stock ?? '') ?>" required></label>
            <button name="action" value="save">Save</button>
            <?php if ($edit): ?><a href="index.php">Cancel</a><?php endif; ?>
        </form>
        <h2>Products</h2>
        <div class="table-scroll">
            <table>
                <thead><tr><th>ID</th><th>Name</th><th>Price</th><th>Stock</th><th>Actions</th></tr></thead>
                <tbody>
                <?php foreach ($rows as $product): ?>
                    <tr>
                        <td><?= (int) $product->ProductId ?></td><td><?= h($product->Name) ?></td>
                        <td><?= h($product->Price) ?></td><td><?= (int) $product->Stock ?></td>
                        <td class="actions">
                            <a href="?edit=<?= (int) $product->ProductId ?>&amp;q=<?= h(rawurlencode($query)) ?>">Edit</a>
                            <form method="post">
                                <input type="hidden" name="csrf" value="<?= h($_SESSION['csrf']) ?>">
                                <input type="hidden" name="id" value="<?= (int) $product->ProductId ?>">
                                <button name="action" value="delete">Delete</button>
                            </form>
                        </td>
                    </tr>
                <?php endforeach; ?>
                <?php if (!$rows): ?><tr><td colspan="5">No products found.</td></tr><?php endif; ?>
                </tbody>
            </table>
        </div>
    <?php endif; ?>
</main>
</html>
