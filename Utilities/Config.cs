using System;

namespace DGCloudTest.Utilities
{
    public static class Config
    {
        public static string AppBaseUrl => GetRequiredEnvVar("APP_BASE_URL");
        public static string AppUsername => GetRequiredEnvVar("APP_USERNAME");
        public static string AppPassword => GetRequiredEnvVar("APP_PASSWORD");
        public static bool IsLocalSetup => GetEnvVar("IS_LOCAL_SETUP")?.ToLower() == "true";
        public static string SelGridHubUrl => GetEnvVar("SEL_GRID_HUB_URL");

        private static string GetRequiredEnvVar(string key)
        {
            var value = Environment.GetEnvironmentVariable(key);
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new Exception($"CRITICAL ERROR: Environment variable '{key}' is NOT set. Please check your .env file or environment settings.");
            }
            return value;
        }

        private static string GetEnvVar(string key)
        {
            return Environment.GetEnvironmentVariable(key);
        }

        /// <summary>
        /// Call this once at the very beginning of your test suite (e.g. in BaseTest Setup)
        /// to ensure all critical configurations are present before the browser even opens.
        /// </summary>
        public static void Validate()
        {
            // Just accessing the properties will trigger the validation
            _ = AppBaseUrl;
            _ = AppUsername;
            _ = AppPassword;
            
            Logger.Info("[Config] All required environment variables validated successfully.");
        }
    }
}
