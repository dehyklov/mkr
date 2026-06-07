using System;

class MessagePublisher
{
	public event Action<string> MessageSent;

	public void Send(string message)
	{
		MessageSent?.Invoke(message);
	}
}

class FileLogger
{
	private readonly string path = "logPD24.txt";

	public void Subscribe(MessagePublisher publisher)
	{
		publisher.MessageSent += Log;
	}

	private void Log(string message)
	{
		string line = $"[{DateTime.Now}] {message}";
		File.AppendAllText(path, line + Environment.NewLine);
	}
}

class Task2
{
	static void Main()
	{
		var publisher = new MessagePublisher();
		var logger = new FileLogger();

		logger.Subscribe(publisher);

		for (int i = 0; i < 4; i++)
		{
			Console.Write("¬вед≥ть текст: ");
			string input = Console.ReadLine();

			publisher.Send(input);
		}
	}
}
