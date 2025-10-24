namespace ChildrenCenter.Data
{
    public static class ConnectionConfig
    {
        public static string Host { get; set; } = "localhost";
        public static string Database { get; set; } = "children_center";
        public static string Username { get; set; } = "postgres";
        public static string Password { get; set; } = "0907"; // Default, should be changed by admin

        public static string GetConnectionString()
        {
            if (string.IsNullOrEmpty(Host) || string.IsNullOrEmpty(Database) || string.IsNullOrEmpty(Username))
            {
                // Return a clearly invalid or empty string if essential parts are missing
                // This helps in identifying configuration issues early.
                return ""; 
            }
            return $"Host={Host};Database={Database};Username={Username};Password={Password};Timeout=15;"; // Added Timeout
        }

        // In a real application, you might add methods here to save/load these settings
        // from a configuration file (e.g., app.config, JSON file, or registry).
        // For simplicity in this environment, settings are in-memory for the session.
        public static void SaveSettings(string host, string database, string username, string password)
        {
            Host = host;
            Database = database;
            Username = username;
            Password = password;
            // Here you would typically write to a config file.
        }

        public static void LoadSettings()
        {
            // Here you would typically read from a config file.
            // For now, it uses the hardcoded defaults.
        }
    }
}
