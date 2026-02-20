using System;
using System.IO;
using Google.Protobuf;
using RestProtoBuf.Models; // Ensure this matches your PoC namespace


namespace RestProtoBuf
{
    class Program
    {
        static void Main()
        {
            var request = new UserRequest { SessionId = "ABSBSBSBSB11111",SomeText = "TestForTest"};

            string path = @"C:\Workspace\RestProtoBuf\RestProtoBuf\user_request.bin";

            using (var stream = File.Create(path))
            {
                request.WriteTo(stream);
            }
            Console.WriteLine($"Binary file generated at {path}");
        }
    }
}