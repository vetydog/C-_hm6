namespace C__hm6
{
    internal class Program
    {
        //Task 3
        class Book
        {
            public string Title { get; set; }
            public string Author { get; set; }

            public Book(string title, string author)
            {
                Title = title;
                Author = author;
            }

            public override string ToString()
            {
                return $"{Title} - {Author}";
            }

            public static bool operator ==(Book a, Book b)
            {
                if (ReferenceEquals(a, b)) return true;
                if (a is null || b is null) return false;

                return a.Title == b.Title && a.Author == b.Author;
            }

            public static bool operator !=(Book a, Book b)
            {
                return !(a == b);
            }
        }
        class BookList
        {
            private Book[] books;
            private int count;

            public int Count {
                get { return count; }
            }

            public BookList(int size = 100)
            {
                books = new Book[size];
                count = 0;
            }

            public static BookList operator +(BookList list, Book book)
            {
                if (!list.Contains(book))
                    list.books[list.count++] = book;

                return list;
            }
            public static BookList operator -(BookList list, Book book)
            {
                for (int i = 0; i < list.count; i++)
                {
                    if (list.books[i] == book)
                    {
                        for (int j = i; j < list.count - 1; j++)
                            list.books[j] = list.books[j + 1];

                        list.books[list.count - 1] = null;
                        list.count--;
                        break;
                    }
                }

                return list;
            }
            public bool Contains(Book book)
            {
                for (int i = 0; i < count; i++)
                    if (books[i] == book)
                        return true;

                return false;
            }
            public Book this[int index]
            {
                get
                {
                    if (index < 0 || index >= count)
                        return null;

                    return books[index];
                }
            }
            public void Print()
            {
                Console.WriteLine("\nBook List:");
                for (int i = 0; i < count; i++)
                    Console.WriteLine($"{i}. {books[i]}");
            }
        }

        class TemperatureArray
        {
            int[] _temperatureArray;
            public TemperatureArray() {
                _temperatureArray = new int[7];
            }
            public int this[int index]
            {
                get
                {
                    if (index < 0 || index > 7)
                        return 0;

                    return _temperatureArray[index];
                }
                set {
                    if (index >= 0 && index < _temperatureArray.Length)
                        _temperatureArray[index] = value;
                }
            }

            public double AVGTemp()
            {
                double avg =0;
                for(int i= 0; i < 7; i++)
                {
                    avg += _temperatureArray[i];
                }
                return avg / 7;
            }
        }

        //Task 5
        class Fraction
        {
            private int _numerator;
            private int _denominator;

            public int Numerator
            {
                get { return _numerator; }
                set { _numerator = value; }
            }

            public int Denominator
            {
                get { return _denominator; }
                set
                {
                    if (value == 0)
                        throw new ArgumentException("Denominator cannot be zero");

                    _denominator = value;
                }
            }

            public Fraction(int numerator, int denominator)
            {
                Numerator = numerator;
                Denominator = denominator;
                Reduce();
            }

            private static int GCD(int a, int b)
            {
                a = Math.Abs(a);
                b = Math.Abs(b);

                while (b != 0)
                {
                    int temp = b;
                    b = a % b;
                    a = temp;
                }

                return a == 0 ? 1 : a;
            }
            public void Reduce()
            {
                int gcd = GCD(_numerator, _denominator);
                _numerator /= gcd;
                _denominator /= gcd;

                if (_denominator < 0)
                {
                    _numerator *= -1;
                    _denominator *= -1;
                }
            }
            public static Fraction operator +(Fraction a, Fraction b)
            {
                return new Fraction(
                    a.Numerator * b.Denominator + b.Numerator * a.Denominator,
                    a.Denominator * b.Denominator
                );
            }
            public static Fraction operator -(Fraction a, Fraction b)
            {
                return new Fraction(
                    a.Numerator * b.Denominator - b.Numerator * a.Denominator,
                    a.Denominator * b.Denominator
                );
            }
            public static Fraction operator *(Fraction a, Fraction b)
            {
                return new Fraction(
                    a.Numerator * b.Numerator,
                    a.Denominator * b.Denominator
                );
            }


            public static Fraction operator /(Fraction a, Fraction b)
            {
                return new Fraction(
                    a.Numerator * b.Denominator,
                    a.Denominator * b.Numerator
                );
            }


            public static bool operator ==(Fraction a, Fraction b)
            {
                return a.Numerator * b.Denominator ==
                       b.Numerator * a.Denominator;
            }


            public static bool operator !=(Fraction a, Fraction b)
            {
                return !(a == b);
            }

            public override bool Equals(object obj)
            {
                if (obj is Fraction f)
                    return this == f;

                return false;
            }

            public override int GetHashCode()
            {
                return HashCode.Combine(Numerator, Denominator);
            }

            public override string ToString()
            {
                return $"{Numerator}/{Denominator}";
            }
        }

        class Product
        {
            private string _name;
            private int _quantity;
            private double _price;

            public string Name
            {
                get {return _name; }
                set { _name = value; }
            }

            public int Quantity
            {
                get { return _quantity; }
                set
                {
                    if (value < 0)
                        _quantity = 0;
                    else
                        _quantity = value;
                }
            }

            public double Price
            {
                get { return _price; }
                set { _price = value; }
            }

            public Product(string name, int quantity, double price)
            {
                Name = name;
                Quantity = quantity;
                Price = price;
            }

            public static Product operator +(Product p, int value)
            {
                return new Product(p.Name, p.Quantity + value, p.Price);
            }

            public static Product operator -(Product p, int value)
            {
                return new Product(p.Name, p.Quantity - value, p.Price);
            }

            public static bool operator ==(Product a, Product b)
            {
                return a.Price == b.Price;
            }

            public static bool operator !=(Product a, Product b)
            {
                return !(a == b);
            }

            public static bool operator >(Product a, Product b)
            {
                return a.Quantity > b.Quantity;
            }

            public static bool operator <(Product a, Product b)
            {
                return a.Quantity < b.Quantity;
            }

            public override bool Equals(object obj)
            {
                if (obj is Product p)
                    return this.Price == p.Price;

                return false;
            }

            public override int GetHashCode()
            {
                return Price.GetHashCode();
            }

            public override string ToString()
            {
                return $"{Name}: {Quantity} pcs, {Price} price";
            }
        }

        static void Main(string[] args)
        {
            //Task 3
            BookList list = new BookList();

            list += new Book("1984", "George Orwell");
            list += new Book("Harry Potter", "J.K. Rowling");
            list += new Book("Clean Code", "Robert Martin");

            list.Print();

            Console.WriteLine("\nRemove Harry Potter...");
            list -= new Book("Harry Potter", "J.K. Rowling");

            list.Print();

            Console.WriteLine("\nCheck index 0:");
            Console.WriteLine(list[0]);

            Console.WriteLine("\nContains 1984:");
            Console.WriteLine(list.Contains(new Book("1984", "George Orwell")));

            //Task 4
            TemperatureArray week = new TemperatureArray();
            week[0] = 10; 
            week[1] = 12;
            week[2] = 14;
            week[3] = 13;
            week[4] = 11;
            week[5] = 9;
            week[6] = 8; 

            Console.WriteLine("Temperature on Wednesday: " + week[2]);

            Console.WriteLine("Average temperature for the week: " + week.AVGTemp());

            //Task 5
            Fraction a = new Fraction(1, 2);
            Fraction b = new Fraction(3, 4);

            Fraction sum = a + b;
            Fraction diff = a - b;
            Fraction mul = a * b;
            Fraction div = a / b;

            Console.WriteLine($"a = {a}");
            Console.WriteLine($"b = {b}");

            Console.WriteLine($"a + b = {sum}");
            Console.WriteLine($"a - b = {diff}");
            Console.WriteLine($"a * b = {mul}");
            Console.WriteLine($"a / b = {div}");

            Console.WriteLine($"a == b ? {a == b}");

            //TASK 6

            Product p1 = new Product("Apple", 10, 2.5);
            Product p2 = new Product("Banana", 5, 2.5);
            Product p3 = new Product("Orange", 20, 3.0);

            p1 = p1 + 5;
            p2 = p2 - 2;

            Console.WriteLine(p1);
            Console.WriteLine(p2);


            Console.WriteLine(p1 == p2); 


            Console.WriteLine(p1 > p3);  
            Console.WriteLine(p3 > p2); 
        }
    }
}
