using System.Data.Common;
using System.Diagnostics;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace CloudEvent;

public class CloudEventSerializedExt
{
    public string? specversion { get; set; }
    public string? source { get; set; }
    public string? id { get; set; }
    public DateTime time { get; set; }
    public string? datacontenttype { get; set; }
    public object? data { get; set; }
    public string? corelationid { get; set; }
    public string? subject { get; set; }
}

public class SendCloudEventSerialized
{
    static async Task Main()
    {
        var orderData = @"{""formatVersion"": ""1.0"",""fleet"": {""fleetId"": ""Fleet-001"",""fleetLabel"": { ""en"": ""City Metro Fleet"", ""fr-FR"": ""Flotte Métro Ville"" }}, ""eventId"": ""evt - 9f3c2a7d - 4b21 - 4e91 - a7e1 - 83a921d6b204"",""eventType"": ""TRAIN_STATUS_UPDATE"", ""description"": ""Byte→String→Byte test 🚆⚠️✅ — includes accents é ñ ü, symbols ©®™, currency ₹ € ¥, scripts தமிழ் हिन्दी 中文"",  ""source"": {  ""system"": ""TRAIN_CORE™"",""region"": ""IN-SOUTH/தமிழ்நாடு"", ""generatedAt"": ""2026-04-15T07:18:38Z"", ""schemaVersion"": ""3.2.1+β""}}}}";

        //var dataObject = JsonSerializer.Deserialize<object>(orderData);

        var cloudevent = new CloudEventExt
        {
            specversion = "1.0",
            source = "/myapp/orders",
            id = Guid.NewGuid().ToString(),
            time = DateTime.UtcNow,
            datacontenttype = "application/json",
            data = orderData,
            corelationid = Guid.NewGuid().ToString(),
            subject = null
        };

        var options = new JsonSerializerOptions
        {
            WriteIndented = false,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        var cloudeventjson = JsonSerializer.Serialize(cloudevent, options);
        Console.WriteLine($"CloudEvent JSON: {cloudeventjson}");

        using var client = new HttpClient();
        var content = new StringContent(cloudeventjson, Encoding.UTF8, "application/cloudevent+json");
        string daprUrl = "http://localhost:3500/v1.0/publish/rabbitmq-pubsub/orders";

        HttpResponseMessage response = await client.PostAsync(daprUrl, content);
        if (response.IsSuccessStatusCode)
        {
            Console.WriteLine("CloudEvent sent successfully.");
        }
        else
        {
            string responseContent = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Failed to send CloudEvent. Status code: {response.StatusCode}, Response: {responseContent}");
        }
    }
}