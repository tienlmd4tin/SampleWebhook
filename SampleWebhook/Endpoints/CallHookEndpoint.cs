using SampleWebhook.Services;
using System.Dynamic;

namespace SampleWebhook.Endpoints;

public static class CallHookEndpoint
{
    public static void MapCallHookEndpoint(this IEndpointRouteBuilder builder)
    {
        const string tag = "Api";
        var group = builder.MapGroup("api/event-hook");

        group.MapPost("/receive",
                async (ExpandoObject messageCall, CallHookService services,
                    CancellationToken cancellationToken) =>
                {
                    var accountInfo = await services.CallHookHandle(messageCall, cancellationToken);

                    return Results.Ok(accountInfo);
                })
            .WithTags(tag);
    }
}
