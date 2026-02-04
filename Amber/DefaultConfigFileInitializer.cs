namespace Amber
{
    public class DefaultConfigFileInitializer
    {
        public static void Initialize(string path)
        {
            if (!File.Exists(path))
            {
                File.WriteAllText(path,
                """
                {
                    "DbConnection" : "Host=localhost;Username=postgres;Password=password;Database=db",
                    "SecretKey" : "213b7725622bc8bfc1136090b1499215",
                    "PageRenderWorkingDirectory" : "public/html/rendered/",
                    "UserDataDirectory" : "public/repo",
                    "DockerEnabled": "true"
                }
                """);
            }
        }
    }
}