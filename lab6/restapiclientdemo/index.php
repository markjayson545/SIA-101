<?php
require __DIR__ . '/api.php';
session_name('sia101_lab6');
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

function forgetLogin(): void
{
    unset($_SESSION['token'], $_SESSION['username']);
    session_regenerate_id(true);
    $_SESSION['csrf'] = bin2hex(random_bytes(32));
}

$token = $_SESSION['token'] ?? null;
$error = '';
$notice = $_SESSION['notice'] ?? '';
unset($_SESSION['notice']);
if ($_SERVER['REQUEST_METHOD'] === 'POST') {
    if (!hash_equals($_SESSION['csrf'], (string) ($_POST['csrf'] ?? ''))) {
        http_response_code(400);
        exit('Invalid form token.');
    }

    $action = $_POST['action'] ?? '';
    try {
        if ($action === 'login' && $token === null) {
            $user = api('POST', '/api/auth/login', ['username' => trim((string) ($_POST['username'] ?? '')),
                'password' => $_POST['password'] ?? '']);
            session_regenerate_id(true);
            $_SESSION['csrf'] = bin2hex(random_bytes(32));
            $_SESSION['token'] = $user['token'];
            $_SESSION['username'] = $user['username'];
            back();
        }
        if ($token !== null) {
            $id = (int) ($_POST['id'] ?? 0);
            if ($action === 'logout') {
                api('POST', '/api/auth/logout', token: $token);
                forgetLogin();
                back();
            }
            if ($action === 'delete') {
                api('DELETE', '/api/Movies/' . $id, token: $token);
                $_SESSION['notice'] = 'Movie deleted.';
                back();
            }
            if ($action === 'save') {
                $data = ['title' => $_POST['title'] ?? '', 'genre' => $_POST['genre'] ?? '',
                    'releaseDate' => $_POST['releaseDate'] ?? ''];
                api($id > 0 ? 'PUT' : 'POST', $id > 0 ? '/api/Movies/' . $id : '/api/Movies', $data, $token);
                $_SESSION['notice'] = 'Movie saved.';
                back();
            }
        }
    } catch (RuntimeException $exception) {
        if ($exception->getCode() === 401 && $token !== null) {
            forgetLogin();
            $token = null;
            if ($action === 'logout') {
                back();
            }
        }
        $error = $action === 'login' && in_array($exception->getCode(), [400, 401], true)
            ? 'Incorrect username or password.' : $exception->getMessage();
    }
}

$query = trim((string) ($_GET['q'] ?? ''));
$id = (int) ($_GET['edit'] ?? 0);
$movies = [];
$editor = null;
if ($token !== null) {
    try {
        $movies = api('GET', '/api/Movies' . ($query === '' ? '' : '?' . http_build_query(['title' => $query])), token: $token);
        if ($id > 0) {
            $editor = api('GET', '/api/Movies/' . $id, token: $token);
        }
    } catch (RuntimeException $exception) {
        $error = $exception->getMessage();
        if ($exception->getCode() === 401) {
            forgetLogin();
            $token = null;
        }
    }
}

require __DIR__ . '/header.php';
?>
<main class="py-4">
    <h1>Movie Inventory</h1>
    <?php if ($error !== ''): ?><p class="alert alert-danger" role="alert"><?= h($error) ?></p><?php endif; ?>
    <?php if ($notice !== ''): ?><p class="alert alert-success" role="status"><?= h($notice) ?></p><?php endif; ?>
    <?php if ($token === null): ?>
    <h2>Sign in</h2>
    <form method="post" class="row g-3 mb-4 align-items-end">
        <input type="hidden" name="csrf" value="<?= h($_SESSION['csrf']) ?>">
        <label class="col-md-3">Username <input name="username" maxlength="50" class="form-control" autocomplete="username" required></label>
        <label class="col-md-3">Password <input name="password" maxlength="256" type="password" class="form-control" autocomplete="current-password" required></label>
        <div class="col-auto"><button name="action" value="login" class="btn btn-primary">Sign in</button></div>
    </form>
    <?php else: ?>
    <div class="d-flex justify-content-between align-items-center my-3">
        <h2>Welcome, <?= h($_SESSION['username']) ?></h2>
        <form method="post">
            <input type="hidden" name="csrf" value="<?= h($_SESSION['csrf']) ?>">
            <button name="action" value="logout" class="btn btn-outline-primary">Log out</button>
        </form>
    </div>
    <form method="get" class="row g-3 mb-4 align-items-end">
        <label class="col-md-4">Search by title <input name="q" class="form-control" value="<?= h($query) ?>"></label>
        <div class="col-auto"><button class="btn btn-primary">Search</button></div>
        <div class="col-auto"><a href="index.php">Reset</a></div>
    </form>
    <h2><?= $editor ? 'Edit movie #' . (int) $editor['id'] : 'Add movie' ?></h2>
    <form method="post" class="row g-3 mb-4 align-items-end">
        <input type="hidden" name="csrf" value="<?= h($_SESSION['csrf']) ?>">
        <input type="hidden" name="id" value="<?= (int) ($editor['id'] ?? 0) ?>">
        <label class="col-md-3">Title <input name="title" maxlength="200" class="form-control" value="<?= h($editor['title'] ?? '') ?>" required></label>
        <label class="col-md-3">Genre <input name="genre" maxlength="100" class="form-control" value="<?= h($editor['genre'] ?? '') ?>" required></label>
        <label class="col-md-3">Release date <input name="releaseDate" type="date" class="form-control" value="<?= h(substr($editor['releaseDate'] ?? '', 0, 10)) ?>" required></label>
        <div class="col-auto"><button name="action" value="save" class="btn btn-primary">Save</button></div>
        <?php if ($editor): ?><div class="col-auto"><a href="index.php">Cancel</a></div><?php endif; ?>
    </form>
    <h2>Movies</h2>
    <div class="table-responsive">
        <table class="table">
            <thead><tr><th>ID</th><th>Title</th><th>Genre</th><th>Release date</th><th>Actions</th></tr></thead>
            <tbody>
            <?php foreach ($movies as $movie): ?>
                <tr>
                    <td><?= (int) $movie['id'] ?></td><td><?= h($movie['title']) ?></td>
                    <td><?= h($movie['genre']) ?></td><td><?= h(substr($movie['releaseDate'], 0, 10)) ?></td>
                    <td>
                        <a href="?edit=<?= (int) $movie['id'] ?>&amp;q=<?= h(rawurlencode($query)) ?>">Edit</a>
                        <form method="post" class="d-inline ms-2">
                            <input type="hidden" name="csrf" value="<?= h($_SESSION['csrf']) ?>">
                            <input type="hidden" name="id" value="<?= (int) $movie['id'] ?>">
                            <button name="action" value="delete" class="btn btn-outline-danger btn-sm">Delete</button>
                        </form>
                    </td>
                </tr>
            <?php endforeach; ?>
            <?php if (!$movies): ?><tr><td colspan="5">No movies found.</td></tr><?php endif; ?>
            </tbody>
        </table>
    </div>
    <?php endif; ?>
</main>
<?php require __DIR__ . '/footer.php'; ?>
