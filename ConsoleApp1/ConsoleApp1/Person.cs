namespace ConsoleApp1
{
    class Person
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public virtual string Department { get; set; }

        public override string ToString()
        {
            return  ($"id = {Id}\nName = {Name}\nDepartment = {Department}");
        }



    }
}
