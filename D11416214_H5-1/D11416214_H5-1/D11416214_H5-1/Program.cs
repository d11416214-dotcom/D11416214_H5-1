namespace D11416214_H5_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Person p = new Person();

            Console.WriteLine(p.name);

            Person pl = new Person("帶入後參數的名字");

            Console.WriteLine(pl.name);

            Student std = new Student();

            Console.WriteLine(std.name);

            Student std1 = new Student("主程式視帶入參數的名字");

            Console.WriteLine(std1.name);
        }
    }
}
