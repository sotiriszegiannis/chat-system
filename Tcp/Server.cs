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
            var response = new TcpResponse();
            try
            {
                int bytesRead = clientSocket.Receive(buffer);
                string receivedData = System.Text.Encoding.UTF8.GetString(buffer, 0, bytesRead);

                //find which endpoint the client is trying to reach by deserializing the received data into a TcpRequest object
                TcpRequest request = JsonSerializer.Deserialize<TcpRequest>(receivedData);
                if (request == null)
                {
                    Console.WriteLine("Invalid request.");
                    response.Error = "Invalid request.";
                }
                else
                {
                    EndPointHandler handler = _endPointHandlers?.FirstOrDefault(x => x.EndPoint == request.EndPoint);
                    if (handler != null)
                    {
                        await handler.Handler(request.Json);
                        response.IsSuccess = true;
                    }
                }                
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                response.IsSuccess = false;
                response.Error = ex.Message;
            }
            finally
            {
                clientSocket.Send(System.Text.Encoding.UTF8.GetBytes(JsonSerializer.Serialize(response)));
                clientSocket.Close();
                Console.WriteLine("Client disconnected.");
            }
        }
    }
}
