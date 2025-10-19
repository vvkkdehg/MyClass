namespace MyClass
{
    public class Person2
    {
        private string Name { get; set; }

        public Person2(string name)
        {
            Name = name;
        }
        public void Print()
        {
            Console.WriteLine("Hello");
        }
    }
}
