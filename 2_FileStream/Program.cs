using System.Runtime.InteropServices;

namespace _2_FileStream
{
	internal class Program
	{
		static void Main(string[] args)
		{
			//Example01();
			//Example02();
			//Example03();
			//Example04();
			//Example05();
			//Example06();
			//Example07();
			//Example08();
			//Example09();
			//Example10();

			Console.ReadKey();
		}

		// FileStream Class
		static void Example01()
		{
			string path = "C:\\Users\\Dell\\Desktop\\sample.txt";

			using (var fs = new FileStream(path, FileMode.Open, FileAccess.ReadWrite))
			{
				Console.WriteLine($"Length: {fs.Length} Byte(s)");
				Console.WriteLine($"CanRead: {fs.CanRead}");
				Console.WriteLine($"CanWrite: {fs.CanWrite}");
				Console.WriteLine($"CanSeek: {fs.CanSeek}");
				Console.WriteLine($"CanTimeout: {fs.CanTimeout}");
				Console.WriteLine($"Position: {fs.Position}");
				fs.WriteByte(65); // A
				Console.WriteLine($"Position: {fs.Position}");
				fs.WriteByte(66); // B
				fs.WriteByte(13); // Enter

				for (byte i = 65; i < 123; i++)
				{
					fs.WriteByte(i);
				}
			}
		}

		static void Example02()
		{
			string path = "C:\\Users\\Dell\\Desktop\\sample.txt";

			using (var fsr = new FileStream(path, FileMode.Open, FileAccess.ReadWrite))
			{
				byte[] data = new byte[fsr.Length];
				int numBytesToRead = (int)fsr.Length;
				int numBytesRead = 0;

				while(numBytesToRead > 0)
				{
					int n = fsr.Read(data, numBytesRead, numBytesToRead);

					if (n == 0)
						break;

					numBytesToRead -= n;
					numBytesRead += n;
				}

				foreach(var b in data)
				{
					Console.WriteLine((char)b);
				}
				
				var newPath = "C:\\Users\\Dell\\Desktop\\sample1.txt";

				using (var fsw = new FileStream(newPath, FileMode.OpenOrCreate, FileAccess.ReadWrite))
				{
					fsw.Write(data, 0, data.Length);
				}
			}
		}

		static void Example03()
		{
			string path = "C:\\Users\\Dell\\Desktop\\sample2.txt";

			using (var fs = new FileStream(path, FileMode.OpenOrCreate, FileAccess.ReadWrite))
			{
				fs.Seek(20, SeekOrigin.Begin);
				fs.WriteByte(65); // A
				fs.Position = 0;

				for(int i = 0; i < fs.Length; i++)
				{
					Console.WriteLine(fs.ReadByte());
				}
			}
		}

		// StreamWriter and StreamReader Classes
		static void Example04()
		{
			string path = "C:\\Users\\Dell\\Desktop\\sample3.txt";

			using (var sw = new StreamWriter(path))
			{
				sw.WriteLine("This");
				sw.WriteLine("Lesson");
				sw.WriteLine("Is");
				sw.WriteLine("Hard");
				sw.WriteLine();
				sw.Write("I am Saif");
			}
		}

		static void Example05()
		{
			string path = "C:\\Users\\Dell\\Desktop\\sample3.txt";

			using (var sr = new StreamReader(path))
			{
				while(sr.Peek() > 0)
				{
					Console.Write((char)sr.Read());
				}
			}
		}

		static void Example06()
		{
			string path = "C:\\Users\\Dell\\Desktop\\sample3.txt";

			using (var sr = new StreamReader(path))
			{
				string? line;
				while ((line = sr.ReadLine()) is not null)
				{
					Console.WriteLine(line);
				}
			}
		}

		// File Class
		static void Example07()
		{
			string path = "C:\\Users\\Dell\\Desktop\\sample4.txt";

			string[] lines =
			{
				"Saif",
				"Mohamed",
				"Fatma"
			};

			File.WriteAllLines(path, lines);
		}

		static void Example08()
		{
			string path = "C:\\Users\\Dell\\Desktop\\sample5.txt";

			string text = "Saif loves C# a lot";

			File.WriteAllText(path, text);
		}

		static void Example09()
		{
			string path = "C:\\Users\\Dell\\Desktop\\sample4.txt";

			var result = File.ReadAllLines(path);

			foreach(var line in result)
			{
				Console.WriteLine(line);
			}
		}

		static void Example10()
		{
			string path = "C:\\Users\\Dell\\Desktop\\sample5.txt";

			var result = File.ReadAllText(path);

			Console.WriteLine(result);
		}
	}
}
