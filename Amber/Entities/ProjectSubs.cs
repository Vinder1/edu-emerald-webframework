namespace Amber.Entities
{
    public static class ProjectSubs
    {
        private static Dictionary<string, Action<string>> _subs = [];
        private static Dictionary<string, Lock> _locks = [];
        public static void SubscribeOnProject(string path, Action<string> action)
        {
            try
            {
                if (_subs.TryGetValue(path, out var subs))
                    subs += action;
                else
                {
                    _subs.Add(path, action);
                    _locks.Add(path, new Lock());
                }

            }
            catch { }
        }

        public static void UnSubscribeOnProject(string path, Action<string> action)
        {
            lock (_locks[path]) // Добавлен lock для согласованности
            {
                if (_subs.TryGetValue(path, out var subs))
                {
                    subs -= action;
                    if (subs == null) // Проверяем, не стал ли делегат null
                    {
                        _subs.Remove(path); // Удаляем ключ, если больше нет обработчиков
                    }
                    else
                    {
                        _subs[path] = subs; // Обновляем словарь с новым делегатом
                    }
                }
                // Если ключ не найден, ничего не делаем
            }
        }

        public static void Invoke(string path, string s)
        {
            Action<string>? action;
            lock (_locks[path])
            {
                if (_subs.TryGetValue(path, out var subs))
                {
                    action = subs;
                }
                else
                {
                    action = null;
                }
            }
            action?.Invoke(s);
        }
    }
}