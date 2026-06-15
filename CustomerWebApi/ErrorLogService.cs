using System.Text.Json;

namespace CustomerWebApi
{
    public class ErrorLogService
    {
       private readonly IConfiguration _configuration;

        public ErrorLogService(IConfiguration configuration)
        {
            _configuration = configuration;
        }



        public async Task<bool> WriteToErrorLog(string message = null, Exception ex = null, object model = null)
        {
            bool logToFileEnabled = _configuration?.GetValue<bool>("Logging:LogToFileEnabled") ?? false;

            if (!logToFileEnabled)
                return false;

            var monthYear = DateTime.Now.ToString("MM-yyyy");
            string logDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs", monthYear);
            string logFilePath = Path.Combine(logDirectory, "ErrorLogFile.txt");

            try
            {
                if (!Directory.Exists(logDirectory))
                    Directory.CreateDirectory(logDirectory);

                using (StreamWriter streamWriter = new StreamWriter(logFilePath, true))
                {
                    await streamWriter.WriteLineAsync();
                    await streamWriter.WriteLineAsync($"Date/Time: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                    await streamWriter.WriteLineAsync("=============================================================");

                    // Message
                    await streamWriter.WriteLineAsync("Message: " + (string.IsNullOrWhiteSpace(message) ? "N/A" : message));

                    // Exception
                    if (ex != null)
                    {
                        await streamWriter.WriteLineAsync("Exception Message: " + (ex.Message ?? "N/A"));
                        await streamWriter.WriteLineAsync("Stack Trace: " + (ex.StackTrace ?? "N/A"));
                    }

                    //Model
                    if (model != null)
                    {
                        try
                        {
                            string modelJson = JsonSerializer.Serialize(model, new JsonSerializerOptions
                            {
                                WriteIndented = true,
                                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
                            });

                            await streamWriter.WriteLineAsync("Model Data:");
                            await streamWriter.WriteLineAsync(modelJson);
                        }
                        catch (Exception modelEx)
                        {
                            await streamWriter.WriteLineAsync("Model Data: Serialization Failed");
                            await streamWriter.WriteLineAsync("Serialization Error: " + modelEx.Message);
                        }
                    }

                    await streamWriter.WriteLineAsync("=============================================================");
                }

                return true;
            }
            catch (IOException ioEx)
            {
                Console.WriteLine("Logging failed: " + ioEx.Message);
                await Task.Delay(1000);
                return false;
            }
        }
    }
}

