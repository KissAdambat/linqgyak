using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace linqgyak
{
    internal class Program
    {
        public class Order
        {
            public string CustomerName { get; set; }
            public int Amount { get; set; }
            public Order(string customerName, int amount)
            {
                CustomerName = customerName;
                Amount = amount;
            }
        }

        public class Person
        {
            public string Name { get; set; }
            public int Age { get; set; }
            public string Address { get; set; }

            public Person(string name, int age, string address)
            {
                Name = name;
                Age = age;
                Address = address;
            }
        }
        public static List<int> numbers = new List<int>
        {
            1, 5, 8, 12, 17, 20, 25, 30
        };
        public static List<string> words = new List<string>
        {
            "alma", "körte", "banán", "szilva", "eper", "kiwi"
        };
        public static List<Person> people = new List<Person>
        {
            new Person("Anna", 25, "Budapest"),
            new Person("Béla", 17, "Miskolc"),
            new Person("Csilla", 32, "Debrecen"),
            new Person("Dávid", 40, "Miskolc"),
            new Person("Eszter", 29, "Győr"),
            new Person("Ferenc", 17, "Budapest")
        };
        public static List<string> felhasznalonevek = new List<string>{};
        public static List<string> felhasznaloneveletkor = new List<string> { };
        public static void elsokettokihagy()
        {
            var elso2kihagy = numbers.Skip(2);
            Console.WriteLine("Az első két szám kihagyása után: " + string.Join(", ", elso2kihagy));
        }

        public static void elsoharomlegkisebb()
        {
            var elso3legkisebb = numbers.OrderBy(n => n).Take(3);
            Console.WriteLine("Az első három legkisebb szám: " + string.Join(", ", elso3legkisebb));
        }
        public static void pozitivszamok()
        {
            bool mindenpozitiv = numbers.All(n => n > 0);
            Console.WriteLine("Minden szám pozitív-e: " + mindenpozitiv);
        }
        public static void vane20nagyobbszam()
        {
            bool vane = numbers.Any(n => n > 20);
            Console.WriteLine("Van-e 20-nál nagyobb szám: " + vane);
        }
        public static void koltes()
        {
            var totalSpending = from p in people
                                join o in new List<Order>
                                {
                                    new Order("Anna", 5000),
                                    new Order("Anna", 3000),
                                    new Order("Csilla", 12000),
                                    new Order("Dávid", 8000)
                                }
                                on p.Name equals o.CustomerName
                                group o by p.Name into g
                                select new { CustomerName = g.Key, TotalAmount = g.Sum(o => o.Amount) };
            Console.WriteLine("Költés: " + totalSpending);
        }
        public static void nemrendelt()
        {
            var leftOuterJoin = from p in people
                                join o in new List<Order>
                                {
                                    new Order("Anna", 5000),
                                    new Order("Anna", 3000),
                                    new Order("Csilla", 12000),
                                    new Order("Dávid", 8000)
                                }
                                on p.Name equals o.CustomerName into ordersGroup
                                from o in ordersGroup.DefaultIfEmpty()
                                select new { p.Name, Amount = o != null ? o.Amount : 0 };
            var customersWithoutOrders = leftOuterJoin.Where(x => x.Amount == 0);
            Console.WriteLine("Nem rendelt: " + customersWithoutOrders);
        }
        public static void rendeles()
        {
            var orders = new List<Order>
{
            new Order("Anna", 5000),
            new Order("Anna", 3000),
            new Order("Csilla", 12000),
            new Order("Dávid", 8000)
        };
            var innerJoin = people.Join(
                orders,
                p => p.Name,
                o => o.CustomerName,
                (p, o) => new { p.Name, o.Amount });
            Console.WriteLine("Renedeles"+ innerJoin);
        }
        public static void csoportositas()
        {
            var groupedByFirstLetter = words.GroupBy(w => w[0]);
            Console.WriteLine("Első betű szerint" + groupedByFirstLetter);
        }
        public static void varoslakok()
        {
            var ms = people.Count(p => p.Address == "Miskolc");
            Console.WriteLine("Miskolci lakosok száma: " + ms);

            var bp = people.Count(p => p.Address == "Budapest");
            Console.WriteLine("Budapesti lakosok száma: " + bp);
            var db = people.Count(p => p.Address == "Debrecen");
            Console.WriteLine("Debrecen lakosok száma: " + db);

            var gy = people.Count(p => p.Address == "Győr");
            Console.WriteLine("Győr lakosok száma: " + gy);
        }
        public static void eletkorszerintcsoport()
        {
            var groupByAge = people.GroupBy(p => p.Age);
            Console.WriteLine("Életkor szerinti csoportosítás: " + groupByAge);
        }
        public static void varosszerint()
        {
            var groupByCity = people.GroupBy(p => p.Address);
            Console.WriteLine("Város szerinti csoportosítás: " + groupByCity);
        }
        public static void atlageletkor()
        {
            double averageAge = people.Average(p => p.Age);
            Console.WriteLine("Az átlagéletkor: " + averageAge);
        }
        public static void abetu()
        {
            var countA = words.Count(w => w.Contains('a'));
            Console.WriteLine("Az 'a' betűt tartalmazó szavak száma: " + countA);
        }
        public static void legnagyobb()
        {
            int max = numbers.Max();
            Console.WriteLine("A legnagyobb szám: " + max);
        }
        public static void ossze()
        {
            int sum = numbers.Sum();
            Console.WriteLine("A számok összege: " + sum);
        }
        public static void felhasznaloneveletkor2()
        {
            foreach (var person in people)
            {
                var username = person.Name + person.Age;
                felhasznaloneveletkor.Add(username);
            }
            Console.WriteLine(felhasznaloneveletkor);
        }
        public static void felhasznalonev()
        {
            foreach (var person in people)
            {
                var username = person.Name;
                felhasznalonevek.Add(username);
            }
            Console.WriteLine(felhasznalonevek);
        }

        public static void nagybetus()
        {
            var upperWords = words.Select(word => word.ToUpper());
            Console.WriteLine("Nagybetűs szavak: " + string.Join(", ", upperWords));
        }
        public static void abc_szerint_rendez()
        {
            words.Sort();
            Console.WriteLine("ABC sorrendben: " + string.Join(", ", words));
        }
        public static void eletkorszerint_rendez()
        {
            var sortedPeople = people.OrderBy(p => p.Age);
            Console.WriteLine("Életkor szerint rendezve: " + sortedPeople);
        }
        public static void csokkeno_szamok()
        {
            var sortedNumbers = numbers.OrderByDescending(n => n);
            Console.WriteLine("Csökkenő sorrendben: " + sortedNumbers);
        }
        public static void novekvo_szamok()
        {
            var sortedNumbers = numbers.OrderBy(n => n);
            Console.WriteLine("Növekvő sorrendben: " + sortedNumbers);
        }
        public static void idosebbmint18()
        {
            var adults = people.Where(p => p.Age > 18);
            Console.WriteLine("Felnőttek"+adults);
        }
        public static void nagyobbszavak()
        {
            var result = from word in words
                         where word.Length > 4
                         select word;
            foreach (var word in result)
            {
                Console.WriteLine("Ez a szó hosszabb mint 4 karakter: " + word);
            }
        }
        public static void tiznelnagyobbak()
        {
            var result = from number in numbers
                         where number > 10
                         select number;
            foreach (var number in result)
            {
                Console.WriteLine("Ez a szám nagyobb mint 10: " + number);
            }
        }
        public static void parosszamok_szama()
        {
            var result = from number in numbers
                         where number % 2 == 0
                         select number;
            foreach (var number in result)
            {
               Console.WriteLine("Ez a szám is benne van a listában:" +number); ;
            }
        }
        static void Main(string[] args)
        {
            parosszamok_szama();
            tiznelnagyobbak();
            nagyobbszavak();
            idosebbmint18();
            novekvo_szamok();
            csokkeno_szamok();
            eletkorszerint_rendez();
            abc_szerint_rendez();
            nagybetus();
            felhasznalonev();
            felhasznaloneveletkor2();
            ossze();
            legnagyobb();
            abetu();
            atlageletkor();
            varosszerint();
            eletkorszerintcsoport();
            varoslakok();
            csoportositas();
            rendeles();
            nemrendelt();
            koltes();
            vane20nagyobbszam();
            pozitivszamok();
            elsoharomlegkisebb();
        }
    }
}
