namespace _1_IDisposableDesignPattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
			// 1) not recommended
			//CurrencyService currencyService = new CurrencyService();
			//var result = currencyService.GetCurrencies();
			//currencyService.Dispose();
			//Console.WriteLine(result);


			// 2) recommended
			//CurrencyService? currencyService = null;
			//try
			//{
			//	currencyService = new CurrencyService();
			//	var result = currencyService.GetCurrencies();
			//	Console.WriteLine(result);
			//} 
			//catch(Exception)
			//{
			//	Console.WriteLine("Error");
			//}
			//finally
			//{
			//	currencyService?.Dispose();
			//}


			// 3) more recommended (using statement)
			//using (CurrencyService currencyService = new CurrencyService())
			//{
			//	var result = currencyService.GetCurrencies();
			//	Console.WriteLine(result);
			//}


			// 4) more recommended (using statement with no blocks → C# 8+)
			//using CurrencyService currencyService = new CurrencyService();
			//var result = currencyService.GetCurrencies();
			//Console.WriteLine(result);

			Console.ReadKey();
        }
    }

    class CurrencyService : IDisposable
    {
        private readonly HttpClient _httpClient;
        private bool _disposed = false;

        public CurrencyService()
        {
            _httpClient = new HttpClient();
		}

		~CurrencyService()
		{
			Dispose(false);
		}

		public void Dispose()
		{
			Dispose(true);
			GC.SuppressFinalize(this); // not call the finalizer
		}

		// disposing : true (dispose managed + unmanaged resources)      
		// disposing : false (dispose unmanaged resources)
		protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    // dispose managed resources
                    _httpClient.Dispose();
				}
                // dispose unmanged resources

                _disposed = true;
			}
        }

		public string GetCurrencies()
        {
            var url = "https://coinbase.com/api/v2/currencies";
            var result = _httpClient.GetStringAsync(url).Result;
            return result;
        }
    }
}
