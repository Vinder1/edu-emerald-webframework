// Список ключевых слов C# (упрощённый, можно дополнить)
const CSHARP_KEYWORDS = new Set([
    'abstract', 'as', 'base', 'bool', 'break', 'byte', 'case', 'catch', 'char', 'checked', 'class', 'const', 'continue',
    'decimal', 'default', 'delegate', 'do', 'double', 'else', 'enum', 'event', 'explicit', 'extern', 'false', 'finally',
    'fixed', 'float', 'for', 'foreach', 'goto', 'if', 'implicit', 'in', 'int', 'interface', 'internal', 'is', 'lock',
    'long', 'namespace', 'new', 'null', 'object', 'operator', 'out', 'override', 'params', 'private', 'protected',
    'public', 'readonly', 'ref', 'return', 'sbyte', 'sealed', 'short', 'sizeof', 'stackalloc', 'static', 'string',
    'struct', 'switch', 'this', 'throw', 'true', 'try', 'typeof', 'uint', 'ulong', 'unchecked', 'unsafe', 'ushort',
    'using', 'virtual', 'void', 'volatile', 'while', 'add', 'alias', 'ascending', 'async', 'await', 'by', 'descending',
    'dynamic', 'equals', 'from', 'get', 'global', 'group', 'init', 'into', 'join', 'let', 'nameof', 'notnull', 'on',
    'orderby', 'partial', 'remove', 'select', 'set', 'unmanaged', 'value', 'var', 'when', 'where', 'with', 'yield'
]);

const SITE_ZAPRIVACHENNIE_WORDS = new Set([
    'repo', 'amber', 'signup', 'api', 'amberSignup'
]);

export function validateCSharpProjectName(name) {
    const errors = [];

    if (!name) {
        errors.push("Имя проекта не может быть пустым.");
        return errors; // Ранний выход
    }

    // Проверка длины
    if (name.length < 1 || name.length > 100) {
        errors.push("Имя проекта должно быть от 1 до 100 символов.");
    }

    // Проверка на недопустимые символы и начало с цифры
    if (!/^[a-zA-Z_][a-zA-Z0-9_-]*$/.test(name)) {
        errors.push("Имя проекта может содержать только латинские буквы, цифры, '_' и '-' и должно начинаться с буквы.");
    }

    // Проверка на точки
    if (name.includes('.')) {
        errors.push("Имя проекта не может содержать точки.");
    }

    if (SITE_ZAPRIVACHENNIE_WORDS.has(name.toLowerCase())) {
        errors.push(`Слово ${name} запривачено, его использовать нельзя`);
    }

    // Проверка на ключевые слова
    if (CSHARP_KEYWORDS.has(name.toLowerCase())) {
        errors.push(`Имя проекта не может быть ключевым словом C#: ${name}.`);
    }

    return errors;
}