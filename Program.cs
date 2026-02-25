//Task 1
// Фарки байни List ва Array дар он аст ки
// Array дарози дорад ва онро каму зиёд яъне иваз кардан намешавад.
// List дарози надорад мо метавонем ба он илова ё ин ки удалит кунем 
// Бо истифода аз Add() ва RemoveAt().
// Array тезтар кор мекунад ва чои камтарро мегирад.

//TASk 2

// inheritance яке аз принсипхои асосии OOP мебошад.
// Як класс хусусияти класи дигарро гирад (field, propertie, metod) меросгири меноманд.
//класе ки аз он мерос мегиранд Base class меноманд ва класеки мерос мегирад Derived Class меноманд.
//private бошад мерос намегиранд.   

//Task 3

// Вакте метод дар хар объект хархел кор дигархел кор ичро мекунад онро палиморфизм меноманд.
// Полиморфизм бо методи Virtual кор мекунад.
// Ин метод имкон медихад ки вазифаи методхоро да 
// дигарчо иваз кунем, инро дар класси Base менависем ва дар класси Child бо Override иваз мекунем.

//TAsk 4

// Класи Абстрактний классест ки аз он объект сохтан намешавад 
// ва танхо барои мерос додан аст.

// Дар он метавонем хам абстрактний методхо ва хам методхои одди созем.
// Абстрактний методхо методхое мебошанд ки body надоранд.
// Ва онхоро бояд дар класси Child бо override иваз кунем.

//TASK 5

Animal cat = new Cat("Cat");
cat.Greet();

Dog dog1 = new Dog("Dog1");
Dog dog2 = new Dog("Dog2");

dog1.Greet();
dog1.Greet(dog2);

BigDog b_Dog1 = new BigDog("Big Dog1");
BigDog b_Dog2 = new BigDog("Big Dog2");

b_Dog1.Greet();          

b_Dog1.Greet(dog1);      
b_Dog2.Greet(b_Dog2);

abstract class Animal
{
    string _name;

    public Animal(string name)
    {
        _name = name;
    }

    public abstract void Greet();
}

class Cat : Animal
{
    public Cat(string name) : base(name) { }

    public override void Greet()
    {
        Console.WriteLine("Meow");
    }
}

class Dog : Animal
{
    public Dog(string name) : base(name) { }

    public override void Greet()
    {
        Console.WriteLine("Woof");
    }
    public void Greet(Dog another)
    {
        Console.WriteLine("Woooof");
    }
}

class BigDog : Dog
{
    public BigDog(string name) : base(name) { }

    public override void Greet()
    {
        Console.WriteLine("Wooow");
    }

    public new void Greet(Dog another)
    {
        Console.WriteLine("Woooooow");
    }

    public void Greet(BigDog another)
    {
        Console.WriteLine("Wooooooooow");
    }
}

//TASK 6



// Student student1 = new Student("Yahyo", "Dushanbe", "Programmer", 2, 5000);
// Console.WriteLine(student1);

// System.Console.WriteLine();

// Staff student2 = new Staff("Ardasher", "Dushanbe", "School #2", 30000);
// Console.WriteLine(student2);



// class Person
// {
//     string _name;
//     string _address;

//     public Person(string name, string address)
//     {
//         _name = name;
//         _address = address;
//     }

//     public string GetName()
//     {
//         return _name;
//     }

//     public string GetAddress()
//     {
//         return _address;
//     }

//     public void SetAddress(string address)
//     {
//         _address = address;
//     }

//     public override string ToString()
//     {
//         return $"Person[name = {_name}, adress = {_address}";
//     }
// }

// class Student : Person
// {
//     string _program;
//     int _year;
//     double _fee;

//     public Student(string name, string address, string program, int year, double fee)
//         : base(name, address)
//     {
//         _program = program;
//         _year = year;
//         _fee = fee;
//     }

//     public string GetProgram()
//     {
//         return _program;
//     }
//     public void SetProgram(string program)
//     {
//         _program = program;
//     }

//     public int GetYear()
//     {
//       return _year;  
//     } 
//     public void SetYear(int year)
//     {
//         _year = year;
//     }

//     public double GetFee()
//     {
//         return _fee;
//     }
//     public void SetFee(double fee)
//     {
//         _fee = fee;
//     }

//     public override string ToString()
//     {
//         return $"Student[{base.ToString()}, program = {_program}, year = {_year}, fee = {_fee}]";
//     }
// }

// class Staff : Person
// {
//     string _school;
//     double _pay;

//     public Staff(string name, string address, string school, double pay)
//         : base(name, address)
//     {
//         _school = school;
//         _pay = pay;
//     }

//     public string GetSchool()
//     {
//         return _school;
//     }
//     public void SetSchool(string school)
//     {
//         _school = school;
//     }
//     public double GetPay()
//     {
//         return _pay;
//     }
//     public void SetPay(double pay)
//     {
//         _pay = pay;
//     }
//     public override string ToString()
//     {
//         return $"Staff[{base.ToString()}, school = {_school}, pay={_pay}]";
//     }
// }

//Task 7

// List<int> list = new List<int>() {1, 0, 5, -4, 5, 10 ,-80, 24, 0, -4, 100, 24, 45, 6, -1};

// int max = int.MinValue;

// for (int i=0; i<list.Count; i++)
// {
//     if (list[i]>max) max=list[i];

// }
// System.Console.WriteLine(max);

// for (int i = 0; i < list.Count; i++)
// {
//     for (int j = i + 1; j < list.Count; j++)
//     {
//         if (list[i] == list[j])
//         {
//             list.RemoveAt(j);
//             j--; 
//         }
//     }
// }

// for (int i=0; i<list.Count; i++)
// {
//     if (list[i] < 0)

//     list[i]=0;

// }

// list.Sort();

// foreach (var i in list)
// {
//     System.Console.WriteLine(i);
// }
