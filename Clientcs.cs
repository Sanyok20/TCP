using System.Net.Sockets;
using System.Text;

namespace Cleint
{
    internal class Program
    {
        static async Task Main()
        {
            TcpClient client = new TcpClient();

            await client.ConnectAsync("127.0.0.1", 5000);

            Console.WriteLine("Підключено до сервера");

            NetworkStream stream = client.GetStream();

            while (true)
            {
                Console.WriteLine("\nEnter - отримати цитату");
                Console.WriteLine("exit - вихід");

                string command = Console.ReadLine()!;

                byte[] request = Encoding.UTF8.GetBytes(command);
                await stream.WriteAsync(request, 0, request.Length);

                if (command.ToLower() == "exit")
                    break;

                byte[] buffer = new byte[1024];
                int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);

                string quote =
                    Encoding.UTF8.GetString(buffer, 0, bytesRead);

                Console.WriteLine($"\nЦитата: {quote}");
            }

            client.Close();
        }
    }
}
