using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Server
{
    internal class Program
    {
        static List<string> quotes = new()
    {
        "Успіх — це рух від невдачі до невдачі без втрати ентузіазму.",
        "Знання — сила.",
        "Ніколи не здавайся.",
        "Мрії працюють лише тоді, коли працюєш ти.",
        "Кожен день — нова можливість."
    };

        static Random random = new();

        static async Task Main()
        {
            TcpListener server = new TcpListener(IPAddress.Any, 5000);
            server.Start();

            Console.WriteLine("Сервер запущено на порту 5000");

            Console.WriteLine("Набір цитат : ");

            foreach (string quote in quotes)
            {
                Console.WriteLine($"- {quote}");
            }

            while (true)
            {
                TcpClient client = await server.AcceptTcpClientAsync();

                Console.WriteLine($"Клієнт {client.Client.RemoteEndPoint} підключився о {DateTime.Now}");

                _ = Task.Run(() => HandleClient(client));
            }
        }

        static async Task HandleClient(TcpClient client)
        {
            try
            {
                using NetworkStream stream = client.GetStream();

                byte[] buffer = new byte[1024];

                while (true)
                {
                    int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);

                    if (bytesRead == 0)
                        break;

                    string request = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                    if (request.Trim().ToLower() == "exit")
                        break;

                    string quote = quotes[random.Next(quotes.Count)];

                    byte[] data = Encoding.UTF8.GetBytes(quote);
                    await stream.WriteAsync(data, 0, data.Length);
                }
            }
            catch
            {
                Console.WriteLine("Клієнт від'єднався");
            }
            finally
            {
                Console.WriteLine($"Клієнт {client.Client.RemoteEndPoint} від'єднався");
                client.Close();
            }
        }
    }
}
