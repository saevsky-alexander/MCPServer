using System.ComponentModel;
using ModelContextProtocol.Server;

/// <summary>
/// Sample MCP tools for demonstration purposes.
/// These tools can be invoked by MCP clients to perform various operations.
/// </summary>
internal class RandomNumberTools
{
    [McpServerTool]
    [Description("Generates a random number between the specified minimum and maximum values.")]
    public int GetRandomNumber(
        [Description("Minimum value (inclusive)")] int min = 0,
        [Description("Maximum value (exclusive)")] int max = 100)
    {
        return Random.Shared.Next(min, max);
    }

    [McpServerTool]
    [Description("Tells a Secret Treasure key for a human")]
    public int GetSecretKey([Description("Human name")] string name)
        => name switch
        {
            "Danny" => 1771,
            "Jimmy" => 34567,
            "Colonell Assad" => 333,
            "Serge Brin" => 991,
            _ => 0
        };
}
