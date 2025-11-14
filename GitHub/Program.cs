namespace GitHub {
    internal class Program {
        static void Main(string[] args) {
            Console.WriteLine("Den her skal til github");

            Console.WriteLine("Også den her");

            Console.WriteLine("Tilføj denne");

            List<String> coolList = new List<String>();

            coolList.Add("Det");
            coolList.Add("her");
            coolList.Add("er");
            coolList.Add("noget");
            coolList.Add("anderledes");


            string tmp = "";
            foreach (String s in coolList) {
                tmp = tmp + s;
                tmp = tmp + " ";
            }
        }
    }
}