using SampleWebhook.Abstractions;
using System.Dynamic;
using System.Text.Json;

namespace SampleWebhook.Services;

public sealed class CallHookService(ILogger<CallHookService> logger)
{
    public async Task<ApiResponse<object>> CallHookHandle(ExpandoObject messageCallHook, CancellationToken cancellationToken)
    {
        if (messageCallHook == null)
        {
            logger.LogInformation("ExpandoObject là null");
            return new ApiResponse<object>(1, "fail", null, "Message hook is null or empty");
        }

        string json = JsonSerializer.Serialize(messageCallHook, new JsonSerializerOptions { WriteIndented = true });

        logger.LogInformation($"Process handle hook message: {json}");

        var dict = (IDictionary<string, object>)messageCallHook;

        string callId = string.Empty;
        if (dict.ContainsKey("call_id"))
        {
            callId = dict["call_id"].ToString();
        }

        return new ApiResponse<object>(0, "success", new { call_id = callId }, "Process event hook successfully.");
    }
}
