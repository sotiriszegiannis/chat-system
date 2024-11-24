using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using System.Threading.Tasks;
namespace Tcp
{
    public class Server
    {
        private Socket _listenerSocket;
        private List<EndPointHandler> _endPointHandlers = new List<EndPointHandler>();

        public Server()
        {
            _listenerSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        }
        public void RegisterEndPoint(string endPoint, Func<string, Task> handler)
        {
            _endPointHandlers.Add(new EndPointHandler(endPoint, handler));
        }
        public async Task StartListening()
        {
            IPEndPoint ipEnd = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 9000);
            _listenerSocket.Bind(ipEnd);
            _listenerSocket.Listen(5);

            Console.WriteLine("Server is listening on 127.0.0.1:9000");

            while (true)
            {
                Socket clientSocket = _listenerSocket.Accept();
                Console.WriteLine("Client connected.");

                // Handle client communication in a separate method or thread
                await HandleClient(clientSocket);
            }
        }

        private async Task HandleClient(Socket clientSocket)
        {
            byte[] buffer = new byte[20400];

            try
            {
                int bytesRead = clientSocket.Receive(buffer);
                string receivedData = System.Text.Encoding.UTF8.GetString(buffer, 0, bytesRead);

                //find which endpoint the client is trying to reach by deserializing the received data into a TcpRequest object
                TcpRequest request = JsonSerializer.Deserialize<TcpRequest>(receivedData);
                if (request == null)
                {
                    Console.WriteLine("Invalid request.");
                    return;
                }
                EndPointHandler handler = _endPointHandlers?.FirstOrDefault(x => x.EndPoint == request.EndPoint);
                if (handler != null)
                {
                    await handler.Handler(request.Json);
                }

                Console.WriteLine("Received: " + receivedData);

                // Optionally, send a response back
                string response = "Data received.";
                clientSocket.Send(System.Text.Encoding.UTF8.GetBytes(response));
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                clientSocket.Close();
                Console.WriteLine("Client disconnected.");
            }
        }
    }
}
