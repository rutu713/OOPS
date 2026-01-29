//using System;

//namespace Program
//{

//public class Employee
//{
//    //employee related Data Memeber
//    public int id = 101;
//    public string name = "Mahi";
//    public decimal salary = 30000;

//    public decimal IncreamentSalary(double per)
//    {
//        salary = salary + (salary * (decimal)(per / 100));
//        return salary;
//    }

//    public void DisplayEmployeeDetails()
//    {
//        Console.WriteLine("Employee ID: " + id);
//        Console.WriteLine("Employee Name: " + name);
//        Console.WriteLine("Employee Salary: " + salary);
//    }
//}

//public class Program
//{
//    public static void Main(string[] args)
//    {
//        int a = 10;
//        string b = "Hello";
//        decimal c = 20.5m;

//        Employee emp=new Employee();
//        Employee emp2=new Employee();

//        emp.DisplayEmployeeDetails();
//        emp2.DisplayEmployeeDetails();


//        emp2.salary = 60000;
//        emp2.name = "Ravi";
//        emp2.id = 102;
//        Console.WriteLine("After Updation of Employee 2 Details");

//        Console.WriteLine("=============================");
//           Console.WriteLine($"Salary after Increament:{emp.IncreamentSalary(10)}");
//        emp.DisplayEmployeeDetails();


//    }
//}
//==================================================================================================================
//==================================================================================================================

//using System;

//namespace Program
//{
//    public class Person
//    {
//        public string Name = "Rutuja";
//        public int Age = 23;
//        public string City = "Pune";

//        public void DisplayPersonDetails()
//        {
//            Console.WriteLine("Person Name: " + Name);
//            Console.WriteLine("Person Age: " + Age);
//            Console.WriteLine("Person City: " + City);
//        }

//      public static void Main(string[] args)
//        {
//            Person p= new Person();
//            p.DisplayPersonDetails();
//        }
//    }

//}

//=====================================================================================================================
//=====================================================================================================================

using System;
namespace Program
{
    //public class Student
    //{
    //    public int studentId = 101;
    //    public string studentName = "Arohi";
    //    public string course = "B.Tech";
    //    public int marks = 75;

    //    public string ResultStatus()
    //    {
    //        return marks >= 35 ? "Pass" : "Fail";
    //    }

    //    public void DisplayStudentDetails()
    //    {
    //        Console.WriteLine("Student ID: " + studentId);
    //        Console.WriteLine("Student Name: " + studentName);
    //        Console.WriteLine("Course: " + course);
    //        Console.WriteLine("Marks: " + marks);
    //        Console.WriteLine("Result Status: " + ResultStatus());
    //    }
    //}

    // public  class Program
    //{
    //   public static void Main(string[] args)
    //    {
    //        Student student = new Student();
    //        student.DisplayStudentDetails();

    //    }
    //}

    //==============================================================================================================
    //==============================================================================================================


    //public class College
    //{
    //    public int collegeId = 111;
    //    public string collegeName = "ABC College";
    //    public string location = "Mumbai";
    //    public string grade = "A";

    //    public void DisplayCollegeDetails()
    //    {
    //        Console.WriteLine("College ID: " + collegeId);
    //        Console.WriteLine("College Name: " + collegeName);
    //        Console.WriteLine("Location: " + location);
    //        Console.WriteLine("Grade: " + grade);
    //    }
    //}

    // public class Program
    //{
    //    public static void Main(string[]args)
    //    {
    //        College c = new College();
    //        c.DisplayCollegeDetails();

    //    }
    //}
    ///==============================================================================================================
    /////==============================================================================================================
    ///

    //public class Watch
    //{
    //    public string brand = "Fastrack";
    //    public string model = "Analog";
    //    public decimal price = 2500m;
    //    public string color = "Black";

    //    public decimal Discount(int percent)
    //    {
    //        price = price - (price * (decimal)(percent / 100.0));
    //        return price;
    //    }

    //    public void DisplayWatchDetails()
    //    {
    //        Console.WriteLine("Watch Brand: " + brand);
    //        Console.WriteLine("Watch Model: " + model);
    //        Console.WriteLine("Watch Price: " + price);
    //        Console.WriteLine("Watch Color: " + color);
    //    }
    //}

    //public class Program
    //{
    //    public static void Main(string[] args)
    //    {
    //        Watch w = new Watch();
    //        w.DisplayWatchDetails();
    //        Console.WriteLine("Price after Discount: " + w.Discount(20));
    //        //w.DisplayWatchDetails();
    //    }
    //}
    //=====================================================================================================================
    //=====================================================================================================================

    //public class Mobile
    //{
    //   public string mobileName = "Samsung Galaxy S21";
    //   public string model = "SM-G991B/DS";
    //   public int price = 35000;
    //   public string color = "Phantom Gray";

    //    public int ApplyDiscount(int percent)
    //    {
    //        price = price - (price * percent / 100);
    //        return price;
    //    }

    //    public void DisplayMobileDetails()
    //    {
    //        Console.WriteLine("Mobile Name: " + mobileName);
    //        Console.WriteLine("Model: " + model);
    //        Console.WriteLine("Price: " + price);
    //        Console.WriteLine("Color: " + color);
    //    }

    // }

    //public class Program
    //{
    //    public static void Main(string[] args)
    //    {
    //        Mobile m = new Mobile();
    //        m.DisplayMobileDetails();
    //        Console.WriteLine("Price after Discount: " + m.ApplyDiscount(15));
    //    }
    //}

    //===============================================================================================================
    //===============================================================================================================

    //public class Laptop
    //{
    //    public string brand = "Lenovo";
    //    public string model = "ThinkPad X1 Carbon";
    //    public decimal price = 550000;
    //    public string processor = "Intel i7";

    //    public decimal ApplyDiscount(double percent)
    //    {
    //        price = price - (price * (decimal)(percent / 100));
    //        return price;
    //    }

    //    public void DisplayLaptopDetails()
    //    {
    //        Console.WriteLine("Laptop Brand: " + brand);
    //        Console.WriteLine("Laptop Model: " + model);
    //        Console.WriteLine("Laptop Price: " + price);
    //        Console.WriteLine("Laptop Processor: " + processor);
    //    }
    //}

    //public class Program
    //{
    //    public static void Main(string[] args)
    //    {
    //        Laptop l = new Laptop();
    //        l.DisplayLaptopDetails();
    //        Console.WriteLine("Price after Discount: " + l.ApplyDiscount(10));
    //    }
    //}

    //=============================================================================================================
    //===========================================================================================================

    //public class Table
    //{
    //    public double length = 5.0;
    //    public double width = 7.0;

    //    public double Area()
    //    {
    //        return length * width;
    //    }
    //    public void DisplayTableDetails()
    //    {
    //        Console.WriteLine("Table Length: " + length);
    //        Console.WriteLine("Table Width: " + width);
    //        //Console.WriteLine("Table Area: " + Area());
    //    }
    //}

    //public class Program
    //{
    //    public static void Main(string[] args)
    //    {
    //        Table t = new Table();
    //        t.DisplayTableDetails();
    //        Console.WriteLine("Area of the Table: " + t.Area());
    //    }
    //}
    //=============================================================================================================
    //=============================================================================================================

    //public class Product
    //{
    //    public int Id = 001;
    //    public string productName = "Buds";
    //    public string modelName = "Boat Airdopes 441";
    //    public decimal price = 2999m;

    //    public void DisplayProductDetails()
    //    {
    //        Console.WriteLine("Product ID:" + Id);
    //        Console.WriteLine("Product Name:" + productName);
    //        Console.WriteLine("Model Name:" + modelName);
    //        Console.WriteLine("Product Price:" + price);
    //    }

    //}

    //public class Program
    //{
    //    public static void Main(string[] args)
    //    {
    //        Product p = new Product();
    //        p.DisplayProductDetails();
    //    }
    //}
    //===============================================================================================================
    //=================================================================================================================


    //public class Customer
    //{
    //    public int customerId = 1001;
    //    public string customerName = "John Doe";
    //    public string customerAddress= "Cityville";

    //    public void DisplayCustmorDetails()
    //    {
    //        Console.WriteLine("Customer ID: " + customerId);
    //        Console.WriteLine("Customer Name: " + customerName);
    //        Console.WriteLine("Customer Address: " + customerAddress);
    //    }

    //}

    //public class Program
    //{
    //    public static void Main(string[] args)
    //    {
    //        Customer c = new Customer();
    //        c.DisplayCustmorDetails();
    //    }
    //}
    //================================================================================================================
    //===============================================================================================================

    //public class Invoice
    //{
    //    public int invoiceId = 5001;
    //    public string customerName = "Alice";
    //    public string product = "Laptop-Charger";
    //    public decimal amount = 1500.75m;
    //    public string dueDate = "2024-12-31";

    //    public void DisplayInvoiceDetails()
    //    {
    //        Console.WriteLine("Invoice ID: " + invoiceId);
    //        Console.WriteLine("Customer Name: " + customerName);
    //        Console.WriteLine("Amount: " + amount);
    //        Console.WriteLine("Product: " + product);
    //        Console.WriteLine("Due Date: " + dueDate);
    //    }
    //}
    //public class Program
    //{
    //    public static void Main(string[]args)
    //    {
    //        System.Console.WriteLine("Invoice Details:");

    //        Invoice i=new Invoice();
    //        i.DisplayInvoiceDetails();
    //    }
    //}

    //===============================================================================================================
    //==============================================================================================================


    // Above code using of constructor and below is there main method

    using OOPS.Model;

    public class Program
    {
        public static void Main(string[] args)
        {     //1.Person
              // Person p = new Person();
              // p.DisplayPersonDetails();
              //====================================================
              //2.Student
              //Student s = new Student();
              //s.DisplayStudentDetails();
              //Console.WriteLine(s.IsPass());
              //====================================================
              //3.College
              //College c = new College();
              //c.DisplayCollegeDetails();  
              //====================================================
              // 4.Watch
              //Watch w = new Watch();
              //w.Discount(10);
              //w.DisplayWatchDetails();
              //===================================================
              //5.Mobile
              //Mobile m = new Mobile();
              //m.Discount(10);
              //m.DisplayMobileDetails();
              //===================================================
              //6.Laptop
              //Laptop p = new Laptop();
              //p.DisplayLaptopDetails();
              //===================================================
              //7.Table
              //Table t = new Table();
              //t.DisplayTableDetails();
              //Console.WriteLine("Area of the Table: " + t.Area());
              //====================================================
              //8.Product
              //Product p = new Product();
              //p.DisplayProductDetails();
              //===============================================
              //9.customer
              //Customer c = new Customer();
              //c.DisplayCustomerDetails();
              //===========================================
              //10.Invoice
              //Invoice i = new Invoice();
              //i.DisplayInvoiceDetails();
              //=============================================
              //11.Book
              //Book b = new Book();
              //b.DisplayBookDetails();
              //==============================================
              //12Room
              //Room r = new Room();
              //r.DisplayRoom();
              //===============================================
              //13 Account
              //Account a = new Account();
              //a.DisplayAccount();
              //======================================================
              //  //14 Circle
              //Circle c = new Circle();

            //Console.WriteLine(c);          // ToString auto call
            //                               // or
            //Console.WriteLine(c.ToString());
            //============================================================
            //15Movie
            //Movie m = new Movie();

            //Console.WriteLine(m.ToString());
            //==============================================================
            //16 Country
            //Country c = new Country();
            //Console.WriteLine(c.ToString());
            //==============================================================
            //17 Company
            //Company c = new Company();
            //Console.WriteLine(c.ToString());
            //==============================================================
            //18 Bike
            //Bike b = new Bike();

            //Console.WriteLine(b.ToString());
            //==================================================================

























        }
    }
    































}









