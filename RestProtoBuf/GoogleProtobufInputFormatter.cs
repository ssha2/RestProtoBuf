using System.Buffers;
using System.IO.Pipelines;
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

    /*public override async Task<InputFormatterResult> ReadRequestBodyAsync(InputFormatterContext context)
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
    }*/
    public override async Task<InputFormatterResult> ReadRequestBodyAsync(InputFormatterContext context)
    {
        var type = context.ModelType;
        if (!typeof(IMessage).IsAssignableFrom(type))
            return await InputFormatterResult.FailureAsync();
        //  PipeReader >  HttpContext
        var reader = context.HttpContext.Request.BodyReader;
        var message = (IMessage)Activator.CreateInstance(type)!;
        while (true)
        {
      
            ReadResult result = await reader.ReadAsync();
            ReadOnlySequence<byte> buffer = result.Buffer;
            try
            { 
                if (result.IsCompleted)
                {
                    // merge из ReadOnlySequence без это хрени context.HttpContext.Request.Body.CopyToAsync(ms)
                    message.MergeFrom(buffer);
                
                    // прибили
                    reader.AdvanceTo(buffer.End);
                    break;
                }
            }
            finally
            {
                if (!result.IsCompleted) reader.AdvanceTo(buffer.Start, buffer.End);
            }
        }
        return await InputFormatterResult.SuccessAsync(message);
    }
}