using Unit8_SRP_F24.Contracts;

namespace Unit8_SRP_F24;

public class AdjustTradeDataProvider : ITradeDataProvider
{
    private readonly ITradeDataProvider baseProvider;

    public AdjustTradeDataProvider(ITradeDataProvider baseProvider)
    {
        this.baseProvider = baseProvider;
    }

    public async Task<IEnumerable<string>> ReadTradeDataAsync()
    {
        // Read trade data asynchronously from the original provider
        IEnumerable<string> tradeData = await baseProvider.ReadTradeDataAsync();

        List<string> adjustedTradeData = new List<string>();

        // Replace every occurrence of GBP with EUR
        foreach (string line in tradeData)
        {
            adjustedTradeData.Add(line.Replace("GBP", "EUR"));
        }

        return adjustedTradeData;
    }
}