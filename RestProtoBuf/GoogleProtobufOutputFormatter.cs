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

    // public override async Task WriteResponseBodyAsync(OutputFormatterWriteContext context)
    // {
    //     var response = context.HttpContext.Response;
    //     
    //     // Cast the object returned by the controller to an IMessage
    //     if (context.Object is IMessage message)
    //     {
    //         // Write the Protobuf binary directly to the response body
    //         await response.Body.WriteAsync(message.ToByteArray());
    //     }
    // }
    

    public override async Task WriteResponseBodyAsync(OutputFormatterWriteContext context)
    {
        var response = context.HttpContext.Response;
    
        if (context.Object is IMessage message)
        {
            response.ContentType = "application/x-protobuf";

            int messageSize = message.CalculateSize();
      
            byte[] rentedBuffer = System.Buffers.ArrayPool<byte>.Shared.Rent(messageSize);

            try
            {
        
                Span<byte> preciseSpan = rentedBuffer.AsSpan(0, messageSize);
      
                message.WriteTo(preciseSpan);

                //  в поток именно  заполненные байты
                await response.Body.WriteAsync(rentedBuffer.AsMemory(0, messageSize));
            }
            finally
            {
         
                System.Buffers.ArrayPool<byte>.Shared.Return(rentedBuffer);
            }
        }
    }

}