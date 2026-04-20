using System.Data.Common;
using System.Diagnostics;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace CloudEvent;

public class CloudEventExt
{
    public string? specversion { get; set; }
    public string? source { get; set; }
    public string? id { get; set; }
    public DateTime time { get; set; }
    public string? datacontenttype { get; set; }
    public string? data { get; set; }
    public string? corelationid { get; set; }
    public string? subject { get; set; }
}
public class SendCloudEvent
{
    static async Task Main()
    {
        //var OrderData = "<order><orderId>123</orderId><status>created</status></order>";
        //var orderData = "{ \"orderId\": 123, \"status\": \"created\" }";
        //var orderData = "<order><orderId>123</orderId><status>created</status></order>";
        var orderData = @"{""formatVersion"": ""1.0"",""fleet"": {""fleetId"": ""Fleet-001"",""fleetLabel"": { ""en"": ""City Metro Fleet"", ""fr-FR"": ""Flotte Métro Ville"" }{""eventId"": ""evt - 9f3c2a7d - 4b21 - 4e91 - a7e1 - 83a921d6b204"",""eventType"": ""TRAIN_STATUS_UPDATE"", ""description"": ""Byte→String→Byte test 🚆⚠️✅ — includes accents é ñ ü, symbols ©®™, currency ₹€¥, and escapes \\n \\t"",  ""source"": {  ""system"": ""TRAIN_CORE™"",""region"": ""IN-SOUTH/தமிழ்நாடு"", ""generatedAt"": ""2026-04-15T07:18:38Z"", ""schemaVersion"": ""3.2.1+β""}}}";
        //var orderData = @"<fleet fleetId=""Fleet-001""> <operator operatorId=""MainOperator"" enabled=""true"" /></fleet><TrainId>TR-2269123456</TrainId><TrainName>Rajdhāni Expréss 🚄</TrainName><Description>Byte→String→Byte test 🚆⚠️✅ — accents é ñ ü, symbols ©®™, currency ₹ € ¥, scripts தமிழ் हिन्दी 中文</Description>";
        //var imagePath = @"image.png";
        //byte[] imageBytes = File.ReadAllBytes(imagePath);
        //var orderData = Convert.ToBase64String(imageBytes);
        
        var metadata = new Dictionary<string, string>
        {
            ["ce-specversion"] = "1.0",
            ["ce-source"] = "/myapp/orders",
            ["ce-id"] = Guid.NewGuid().ToString(),
            ["ce-time"] = DateTime.UtcNow.ToString("O"),
            ["ce-datacontenttype"] = "application/json",
            ["ce-corelationid"] = Guid.NewGuid().ToString()
        };

        var query = string.Join("&", metadata.Select(kv => $"metadata.{kv.Key}={Uri.EscapeDataString(kv.Value)}"));
        string daprUrl = $"http://localhost:3500/v1.0/publish/rabbitmq-pubsub/orders?metadata.rawPayload=true&{query}";

        Console.WriteLine($"Dapr URL: {daprUrl}");
        Console.WriteLine($"Order Data: {orderData}");

        using var client = new HttpClient();
        var content = new StringContent(orderData, Encoding.UTF8, "application/json");

        HttpResponseMessage response = await client.PostAsync(daprUrl, content);
        if (response.IsSuccessStatusCode)
        {
            Console.WriteLine("CloudEvent sent successfully.");
        }
        else
        {
            Console.WriteLine($"Failed to send CloudEvent. Status code: {response.StatusCode}");
        }
    }
}
