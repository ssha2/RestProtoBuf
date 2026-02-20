using Google.Protobuf;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.Net.Http.Headers;
namespace RestProtoBuf;

public class GoogleProtobufOutputFormatter : OutputFormatter
{
    public GoogleProtobufOutputFormatter()
    {
        // Tell ASP.NET Core this formatter handles application/x-protobuf
        SupportedMediaTypes.Add(MediaTypeHeaderValue.Parse("application/x-protobuf"));
    }

    // Ensure we only try to format types that implement IMessage (Google Protobuf models)
    protected override bool CanWriteType(Type? type)
    {
        return type != null && typeof(IMessage).IsAssignableFrom(type);
    }

    public override async Task WriteResponseBodyAsync(OutputFormatterWriteContext context)
    {
        var response = context.HttpContext.Response;
        
        // Cast the object returned by the controller to an IMessage
        if (context.Object is IMessage message)
        {
            // Write the Protobuf binary directly to the response body
            await response.Body.WriteAsync(message.ToByteArray());
        }
    }
}