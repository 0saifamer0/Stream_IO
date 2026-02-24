using System.IO.Compression;

namespace _3_DecoratorStream
{
	internal class Program
	{
		static void Main(string[] args)
		{
			using(var stream = File.Create("data.bin"))
			{
				using (var ds = new DeflateStream(stream, CompressionMode.Compress))
				{
					ds.WriteByte(65); // A
					ds.WriteByte(66); // B
				}
			}

			using (var stream = File.OpenRead("data.bin"))
			{
				using (var ds = new DeflateStream(stream, CompressionMode.Decompress))
				{
					for (int i = 0; i < stream.Length; i++)
					{
						Console.WriteLine(ds.ReadByte());
					}
				}
			}

			Console.ReadKey();
		}
	}
}
