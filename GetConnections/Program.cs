using System.Net.NetworkInformation;

const string ListeningConnectionType = "LISTENING";
const string EstablishedConnectionType = "ESTABLISHED";

int connectionType = 0;
bool isRetry = false;

do
{
	if (isRetry)
	{
		Console.WriteLine("\nПопробуйте выбрать еще раз");
	}
	Console.WriteLine("Выберите тип соединений для отображения:");
	Console.BackgroundColor = ConsoleColor.DarkRed;
	Console.WriteLine("0 - Все соединения (TCP и UDP)");
	Console.BackgroundColor = ConsoleColor.DarkGreen;
	Console.WriteLine("1 - TCP ESTABLISHED");
	Console.BackgroundColor = ConsoleColor.DarkBlue;
	Console.WriteLine("2 - TCP LISTENING");
	Console.BackgroundColor = ConsoleColor.DarkYellow;
	Console.WriteLine("3 - UDP");
	Console.ResetColor();
	Console.Write("\nВведите номер: ");
	var res = int.TryParse(Console.ReadLine(), out connectionType);
	isRetry = !res || connectionType > 3 || connectionType < 0;
} while (isRetry);
Console.WriteLine();

var ipProperties = IPGlobalProperties.GetIPGlobalProperties();

if (connectionType == 0 || connectionType == 1)
{
	var establishedTcpConnections = ipProperties.GetActiveTcpConnections().Where(x => x.State == TcpState.Established);
	Console.ForegroundColor = ConsoleColor.Green;
	foreach (var conn in establishedTcpConnections)
	{
		Console.WriteLine("{0,-5} {1,-25} {2,-25} {3,-15}", "TCP", conn.LocalEndPoint.ToString(), conn.RemoteEndPoint.ToString(), EstablishedConnectionType);
	}
}

if (connectionType == 0 || connectionType == 2)
{
	Console.ForegroundColor = ConsoleColor.Blue;
	var listeningTcpConnections = ipProperties.GetActiveTcpListeners();
	foreach (var conn in listeningTcpConnections)
	{
		Console.WriteLine($"{"TCP",-5} {conn.Address}:{conn.Port,-10} {ListeningConnectionType}");
	}
}

if (connectionType == 0 || connectionType == 3)
{
	Console.ForegroundColor = ConsoleColor.Yellow;
	var udpListeners = ipProperties.GetActiveUdpListeners();
	foreach (var listener in udpListeners)
	{
		Console.WriteLine($"{"UDP",-5} {listener.Address}:{listener.Port,-10} {ListeningConnectionType}");
	}
}

Console.ResetColor();