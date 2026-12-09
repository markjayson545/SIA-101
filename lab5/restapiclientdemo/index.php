<?php
require __DIR__ . '/api.php';
session_name('sia101_lab5');
session_start();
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

$error = '';
$notice = $_SESSION['notice'] ?? '';
unset($_SESSION['notice']);
if ($_SERVER['REQUEST_METHOD'] === 'POST') {
    if (!hash_equals($_SESSION['csrf'], (string) ($_POST['csrf'] ?? ''))) {
        http_response_code(400);
        exit('Invalid form token.');
    }

    try {
        $id = (int) ($_POST['id'] ?? 0);
        $action = $_POST['action'] ?? '';
        if ($action === 'delete') {
            api('DELETE', '/api/Movies/' . $id);
            $_SESSION['notice'] = 'Movie deleted.';
            back();
        }
        if ($action === 'save') {
            $data = ['title' => $_POST['title'] ?? '', 'genre' => $_POST['genre'] ?? '',
                'releaseDate' => $_POST['releaseDate'] ?? ''];
            api($id > 0 ? 'PUT' : 'POST', $id > 0 ? '/api/Movies/' . $id : '/api/Movies', $data);
            $_SESSION['notice'] = 'Movie saved.';
            back();
        }
    } catch (RuntimeException $exception) {
        $error = $exception->getMessage();
    }
}

$query = trim((string) ($_GET['q'] ?? ''));
$id = (int) ($_GET['edit'] ?? 0);
$movies = [];
$editor = null;
try {
    $movies = api('GET', '/api/Movies' . ($query === '' ? '' : '?' . http_build_query(['title' => $query])));
    if ($id > 0) {
        $editor = api('GET', '/api/Movies/' . $id);
    }
} catch (RuntimeException $exception) {
    $error = $exception->getMessage();
}

require __DIR__ . '/header.php';
?>
<main class="py-4">
    <h1>Movie Inventory</h1>
    <?php if ($error !== ''): ?><p class="alert alert-danger" role="alert"><?= h($error) ?></p><?php endif; ?>
    <?php if ($notice !== ''): ?><p class="alert alert-success" role="status"><?= h($notice) ?></p><?php endif; ?>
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
</main>
<?php require __DIR__ . '/footer.php'; ?>
