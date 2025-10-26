using System.Runtime.InteropServices.Marshalling;

class Group
{
    string name_grop ;
    string specifator_grop ;
    int number_curs;
    string[] student;
    public Group()
    {
        name_grop = "Grop_student";
        specifator_grop = "Teachers";
        number_curs = 3;
        student = ["Andrii,", "Bogdan,", "Dmitro,", "Ivan,", "Oleksandr,", "Serhii."];
    }

    public Group(string name_grop, string specifator_grop, int number_curs, string[] student)
    {
        this.name_grop = name_grop;
        this.specifator_grop = specifator_grop;
        this.number_curs = number_curs;
        this.student = student;
    }
    void ShowStudents()
    {
        foreach (string ar in student)
        {
            Console.Write(ar);
        }
    }

    void Program() {
        Console.WriteLine(name_grop);
        Console.WriteLine(specifator_grop);
        Console.WriteLine(number_curs);
}



    static void Main() 
    {
        Group group = new Group();
        group.Program();
        group.ShowStudents();
    }
}