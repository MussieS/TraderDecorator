using Unit8_SRP_F24.Contracts;

namespace Unit8_SRP_F24;

public class URLTradeDataProvider : ITradeDataProvider
{
    private readonly string url;
    private readonly ILogger logger;

    public URLTradeDataProvider(string url, ILogger logger)
    {
        this.url = url;
        this.logger = logger;
    }

    public async Task<IEnumerable<string>> ReadTradeDataAsync()
    {
        logger.LogMessage("Reading trade data from URL: " + url);

        List<string> tradeData = new List<string>();

        using (HttpClient client = new HttpClient())
        {
            // Await the HTTP request without blocking the thread
            HttpResponseMessage response = await client.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                logger.LogMessage("Error fetching trade data from URL: " 
                    + url + ". Status code: " + response.StatusCode);
            }

            // Read the stream asynchronously
            using (Stream stream = await response.Content.ReadAsStreamAsync())
            using (StreamReader reader = new StreamReader(stream))
            {
                string? line;

                // Read each line asynchronously
                while ((line = await reader.ReadLineAsync()) != null)
                {
                    tradeData.Add(line);
                }
            }
        }

        return tradeData;
    }
}