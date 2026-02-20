using WebApiContrib.Core.Formatter.Protobuf;
using RestProtoBuf;

var builder = WebApplication.CreateBuilder(args);

// Initialize the Protobuf options
var protobufOptions = new ProtobufFormatterOptions();


builder.Services.AddControllers(options =>
{
    // Fixes the 406 error by providing a way to "output" Protobuf
    options.InputFormatters.Add(new GoogleProtobufInputFormatter());
    options.OutputFormatters.Add(new GoogleProtobufOutputFormatter());
    
    // Optional: Set this to true to force 406 errors when formats don't match
    options.ReturnHttpNotAcceptable = true; 
});

var app = builder.Build();
app.MapControllers();
app.Run();