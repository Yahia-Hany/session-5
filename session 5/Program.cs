using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Text;

namespace session_5
{
    internal class Program
    {
        //1-
        //enum WeekDays
        //{
        //    monday ,
        //    tuesday ,
        //    wednesday ,
        //    thursday ,
        //    friday ,
        //    saturday ,
        //    sunday ,
        //}


        //2-
        //public struct Person 
        //{
        //    public string Name { get; set; }
        //    public int Age { get; set; }
        //}

        //3-
        //public enum Seasons
        //{
        //    spring,
        //    summer,
        //    autumn,
        //    winter
        //}

        //5-
        //public enum Colors
        //{
        //        red, 
        //        green,
        //        blue
        //}

        //7-
        //public struct Person
        //{
        //    public string Name { get; set; }
        //    public int Age { get; set; }
        //}
        static void Main(string[] args)
        {
            //1-
            //Console.WriteLine("the days of the week is:");
            //foreach (WeekDays days in Enum.GetValues(typeof(WeekDays)))
            //{
            //    Console.WriteLine(days.ToString());
            //}


            //2-
            //Person[] people = new Person[]
            //{
            //    new Person {Name = "Yahia", Age = 22 },
            //    new Person {Name = "Ahmed" , Age = 26},
            //    new Person {Name = "Hany" , Age = 53 }
            //};
            //foreach (Person person in people)
            //{
            //    Console.WriteLine(person.Name);
            //    Console.WriteLine(person.Age);
            //}

            //3-
            //Console.WriteLine("enter the season");
            //string input = Console.ReadLine();
            //if (Enum.TryParse(input, true, out Seasons season))
            //{
            //    switch (season)
            //    {
            //        case Seasons.spring:
            //            Console.WriteLine("spring from march to may"); break;
            //        case Seasons.summer:
            //            Console.WriteLine("summer from june to august"); break;
            //        case Seasons.autumn:
            //            Console.WriteLine("autumn from September to November"); break;
            //        case Seasons.winter:
            //            Console.WriteLine("winter from December to February"); break;

            //    }
            //}
            //else { Console.WriteLine("the name of season is wrong"); }


            //5-
            //Console.WriteLine("enter the color");
            //string color = Console.ReadLine();
            //if (color == "red" || color == "green" || color == "blue")
            //{
            //    Console.WriteLine($"{color} is prime color");

            //}
            //else
            //{
            //    Console.WriteLine($"{color} is not prime color");
            //}


            //7-
            //Person[] people = new Person[]
            //{
            //    new Person {Name = "Yahia", Age = 22 },
            //    new Person {Name = "Ahmed" , Age = 26},
            //    new Person {Name = "Hany" , Age = 53 }
            //};
            //Person oldest = people[0];

            //for (int i = 1; i < 3; i++)
            //{
            //    if (people[i].Age > oldest.Age)
            //    {
            //        oldest = people[i];
            //    }
            //}

            //Console.WriteLine("The oldest person is:");
            //Console.WriteLine($"Name: {oldest.Name}, Age: {oldest.Age}");
        }
        }
    }

