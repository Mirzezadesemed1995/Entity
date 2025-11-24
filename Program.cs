namespace ConsoleApp16
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Car car = new Car("Zeekr", 300);
            Rent rent = new Rent();

            try
            {
                Console.WriteLine("Nece gunluk icareye goturmek istiyirsiz");
                int days = int.Parse(Console.ReadLine());
                rent.Rentservice(car, days);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine("Xeta: " +ex.Message);
                throw;
            }
            catch(ArgumentException ex)
            {
                Console.WriteLine("Xeta :" + ex.Message);
                throw;
            }
            finally
            {
                Console.WriteLine("proses bitdi");
            }
        }
    }
}
