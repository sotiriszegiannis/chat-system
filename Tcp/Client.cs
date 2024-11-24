using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Tcp
{
    public class Client
    {
        public async Task Send(TcpRequest tcpRequest)
        {
            string serverIp = "127.0.0.1"; // Replace with your server's IP
            int serverPort = 9000;        // Replace with your server's port

            try
            {
                // Create a TCP client and connect asynchronously
                using (TcpClient client = new TcpClient())
                {
                    await client.ConnectAsync(serverIp, serverPort);
                    Console.WriteLine("Connected to server.");

                    // Get the network stream
                    using (NetworkStream stream = client.GetStream())
                    {
                        // serialize the TcpRequest object to a JSON string
                        string payload = JsonSerializer.Serialize(tcpRequest);
                        byte[] data = Encoding.UTF8.GetBytes(payload);

                        // Send the payload asynchronously
                        await stream.WriteAsync(data, 0, data.Length);
                        Console.WriteLine($"Payload sent: {payload}");

                        // Optionally, receive a response
                        byte[] buffer = new byte[1024];
                        int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                        string response = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                        Console.WriteLine($"Response from server: {response}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
