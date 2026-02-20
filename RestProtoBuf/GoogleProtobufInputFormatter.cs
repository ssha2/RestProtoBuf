using Google.Protobuf;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.Net.Http.Headers;
namespace RestProtoBuf;

public class GoogleProtobufInputFormatter : InputFormatter
{
    public GoogleProtobufInputFormatter()
    {
        SupportedMediaTypes.Add(MediaTypeHeaderValue.Parse("application/x-protobuf"));
    }

    public override async Task<InputFormatterResult> ReadRequestBodyAsync(InputFormatterContext context)
    {
        var type = context.ModelType;
        if (!typeof(IMessage).IsAssignableFrom(type)) 
            return await InputFormatterResult.FailureAsync();

        // Initialize the Protobuf message object
        var message = (IMessage)Activator.CreateInstance(type)!;

        // Use a MemoryStream to copy the body for synchronous Protobuf parsing
        using (var ms = new MemoryStream())
        {
            await context.HttpContext.Request.Body.CopyToAsync(ms);
            ms.Seek(0, SeekOrigin.Begin);
        
            // Merge the binary data into the message object
            message.MergeFrom(ms.ToArray());
        }

        return await InputFormatterResult.SuccessAsync(message);
    }
}