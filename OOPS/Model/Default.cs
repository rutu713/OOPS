using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace OOPS.Model
{
    //public class Person
    //{
    //    private int age;
    //    public string Name { get; set; }

    //    public string City { get; set; }
    //    public int Age { get; set; }

    //    // Default Constructor
    //    public Person()
    //    {
    //        Name = "John Doe";
    //        Age = 30;
    //        City = "New York";

    //    }

    //    public void DisplayPersonDetails()
    //    {
    //        Console.WriteLine($"Person[Name:{Name}, Age:{Age}, City:{City}]");
    //    }

    //    public override string ToString()
    //    {
    //        return $"Person[Name:{Name}, Age:{Age}, City:{City}]";
    //    }

    //}

    //================================================================================================================
    //================================================================================================================

    //public class Student
    //{
    //    private int studentId;
    //    public string studentName { get; set; }
    //    public string course { get; set; }
    //    public int marks { get; set; }

    //    public int StudentId
    //    {
    //        get { return studentId; }
    //        set { studentId = value; }
    //    }

    // Default Constructor
    //public Student()
    //{
    //    studentId = 1;
    //    studentName = "Arohi";
    //    course = "Computer Science";
    //    marks = 80;
    //}

    //public void DisplayStudentDetails()
    //{
    //    Console.WriteLine($"Student[ID:{studentId},Name:{studentName},Course:{course},Marks:{marks}]");
    //}

    //public bool IsPass() => marks > 34;

    //public override string ToString()
    //{
    //    return $"Student[ID:{studentId},Name:{studentName},Course:{course},Marks:{marks}]";
    //}

    //}

    //===============================================================================================================================================================================================
    //==============================================================================================================================================================================================

    //public class College
    //{
    //    public int collegeId { get; set; }
    //    public string collegeName { get; set; }
    //    public string location { get; set; }
    //    public string grade { get; set; }


    //    // Default Constructor
    //    public College()
    //    {
    //        collegeId = 101;
    //        collegeName = "ABC College";
    //        location = "New York";
    //        grade = "A";
    //    }

    //    public void DisplayCollegeDetails()
    //    {
    //        Console.WriteLine($"College[ID:{collegeId},Name:{collegeName},Location:{location},Grade:{grade}]");
    //    }

    //    public override string ToString()
    //    {
    //        return $"College[ID:{collegeId},Name:{collegeName},Location:{location},Grade:{grade}]";
    //    }
    //===============================================================================================================================
    //===============================================================================================================================

    //public class Watch
    //{

    //    public string brand { get; set; }
    //    public string model { get; set; }
    //    public decimal price { get; set; }
    //    public string color { get; set; }

    //    decimal discountprice;


    // Default Constructor

    //    public Watch()
    //    {
    //        brand = "Rolex";
    //        model = "Submariner";
    //        price = 7500.00M;
    //        color = "Black";


    //    }
    //    public decimal Discount(int percent)
    //    {
    //        discountprice = price - (price * (decimal)(percent / 100.0));
    //        return discountprice;
    //    }

    //    public void DisplayWatchDetails()
    //    {
    //        Console.WriteLine($"Watch[Brand:{brand}, Model:{model}, Price:{price}, Color:{color},DiscountPrice:{discountprice}]");
    //    }

    //    public override string ToString()
    //    {
    //        return $"Watch[Brand:{brand}, Model:{model}, Price:{price}, Color:{color},DiscountPrice:{discountprice}]";
    //    }
    //}
    //===============================================================================================================================
    //===============================================================================================================================

    //    public class Mobile
    //    {
    //        public string mobileName { get; set; }
    //        public string model { get; set; }
    //        public int price { get; set; }
    //        public string color { get; set; }
    //        decimal discountprice;

    //        public decimal Discount(int percent)
    //        {
    //            discountprice = price - (price * (decimal)(percent / 100.0));
    //            return discountprice;
    //        }

    //        public Mobile()
    //        {
    //            mobileName = "Samsung";
    //            model = "Galaxy S24";
    //            price = 80000;
    //            color = "Grey";
    //        }

    //        public void DisplayMobileDetails()
    //        {
    //            Console.WriteLine($"Mobile[MobileName:{mobileName},Mode:{model},Price:{price},Color:{color},DiscountPrice:{discountprice}]");
    //        }

    //        public override string ToString()
    //        {
    //            return $"Mobile[MobileName:{mobileName}, Mode: {model}, Price: {price}, Color: {color}, DiscountPrice: {discountprice}]";
    //        }

    //    }
    //==============================================================================================================================================
    //==============================================================================================================================================

    //public class Laptop
    //{
    //    public string brand {  get; set; }
    //    public string model { get; set; }
    //    public decimal price { get;set;}
    //    public string processor {  get; set; }


    //    public Laptop()
    //    {
    //        brand = "ThinkPad";
    //        model = "ThinkPad X1 Carbon";
    //        price = 550000;
    //        processor = "Intel i7";
    //    }
    //    public void DisplayLaptopDetails()
    //    {
    //        Console.WriteLine($"Laptop[Brand:{brand},Model:{model},Price:{price},Processor:{processor}]");
    //    }
    //    public override string ToString()
    //    {
    //        return $"Laptop[Brand: { brand},Model: { model},Price: { price},Processor: { processor}]";
    //    }
    //}
    //=========================================================================================================================
    //========================================================================================================================

    //public class Table
    //{
    //    public double length { get; set; }
    //    public double width { get; set; }

    //    public Table()
    //    {
    //        length = 5.0;
    //        width = 7.0;
    //    }

    //    public double Area()
    //    {
    //        return length * width;
    //    }

    //    public void DisplayTableDetails()
    //    {
    //        Console.WriteLine($"Table[Length:{length}, Width:{width}, Area:{Area()}]");
    //    }

    //    public override string ToString()
    //    {
    //        return $"Table[Length:{length}, Width:{width}, Area:{Area()}]";
    //    }
    //}
    //=====================================================================================================
    //===================================================================================================

    //public class Customer
    //{
    //    public int customerId { get; set; }
    //    public string customerName { get; set; }
    //    public string customerAddress { get; set; }

    //    public Customer()
    //    {
    //        customerId = 1001;
    //        customerName = "John Doe";
    //        customerAddress = "Cityville";
    //    }

    //    public void DisplayCustomerDetails()
    //    {
    //        Console.WriteLine(
    //            $"Customer[Id:{customerId}, Name:{customerName}, Address:{customerAddress}]"
    //        );
    //    }

    //    public override string ToString()
    //    {
    //        return $"Customer[Id:{customerId}, Name:{customerName}, Address:{customerAddress}]";
    //    }
    //}
    //========================================================================================






    //public class Invoice
    //{
    //    public int invoiceId { get; set; }
    //    public string customerName { get; set; }
    //    public string product { get; set; }
    //    public decimal amount { get; set; }
    //    public string dueDate { get; set; }

    //    public Invoice()
    //    {
    //        invoiceId = 5001;
    //        customerName = "Alice";
    //        product = "Laptop-Charger";
    //        amount = 1500.75m;
    //        dueDate = "2024-12-31";
    //    }

    //    public void DisplayInvoiceDetails()
    //    {
    //        Console.WriteLine(
    //            $"Invoice[Id:{invoiceId}, Customer:{customerName}, Product:{product}, Amount:{amount}, DueDate:{dueDate}]"
    //        );
    //    }

    //    public override string ToString()
    //    {
    //        return $"Invoice[Id:{invoiceId}, Customer:{customerName}, Product:{product}, Amount:{amount}, DueDate:{dueDate}]";
    //    }
    //}
    //========================================================================================================================================
    ////========================================================================================================================================
    //public class Book
    //{
    //    public string title { get; set; }
    //    public string author { get; set; }
    //    public string publisher { get; set; }
    //    public decimal price { get; set; }
    //    public Book()
    //    {
    //        title = "The Great Gatsby";
    //        author = "F. Scott Fitzgerald";
    //        publisher = "Scribner";
    //        price = 10.99m;
    //    }
    //    public void DisplayBookDetails()
    //    {
    //        Console.WriteLine($"Book[Title:{title}, Author:{author}, Publisher:{publisher}, Price:{price}]");
    //    }
    //    public override string ToString()
    //    {
    //        return $"Book[Title:{title}, Author:{author}, Publisher:{publisher}, Price:{price}]";
    //    }
    //}
    //==========================================================================================================================================
    //==========================================================================================================================================

    //public class Room
    //{
    //    public int roomNumber { get; set; }
    //    public string type { get; set; }
    //    public decimal price { get; set; }

    //    public Room()
    //    {
    //        roomNumber = 101;
    //        type = "Deluxe";
    //        price = 2500;
    //    }

    //    public void DisplayRoom()
    //    {
    //        Console.WriteLine($"Room[No:{roomNumber}, Type:{type}, Price:{price}]");
    //    }

    //    public override string ToString()
    //    {
    //        return $"Room[No:{roomNumber}, Type:{type}, Price:{price}]";
    //    }
    //}
    //===================================================================================================================

    //public class Account
    //{
    //    public int accountNo { get; set; }
    //    public string name { get; set; }
    //    public decimal balance { get; set; }

    //    public Account()
    //    {
    //        accountNo = 10001;
    //        name = "Rutuja";
    //        balance = 50000;
    //    }

    //    public void DisplayAccount()
    //    {
    //        Console.WriteLine($"Account[No:{accountNo}, Name:{name}, Balance:{balance}]");
    //    }

    //    public override string ToString()
    //    {
    //        return $"Account[No:{accountNo}, Name:{name}, Balance:{balance}]";
    //    }
    //}
    //====================================================================================================================
    //public class Circle
    //{
    //    public double radius { get; set; }

    //    public Circle()
    //    {
    //        radius = 7;
    //    }

    //    public double Area()
    //    {
    //        return 3.14 * radius * radius;
    //    }

    //    public void DisplayCircle()
    //    {
    //        Console.WriteLine($"Circle[Radius:{radius}, Area:{Area()}]");
    //    }

    //    public override string ToString()
    //    {
    //        return $"Circle[Radius:{radius}, Area:{Area()}]";
    //    }
    //}
    //==============================================================================================================

    //public class Movie
    //{
    //    public string title { get; set; }
    //    public string language { get; set; }
    //    public int year { get; set; }

    //    public Movie()
    //    {
    //        title = "Inception";
    //        language = "English";
    //        year = 2010;
    //    }

    //    public void DisplayMovie()
    //    {
    //        Console.WriteLine($"Movie[Title:{title}, Language:{language}, Year:{year}]");
    //    }

    //    public override string ToString()
    //    {
    //        return $"Movie[Title:{title}, Language:{language}, Year:{year}]";
    //    }
    //}
    //============================================================================================================
    //public class Country
    //{
    //    public string name { get; set; }
    //    public string capital { get; set; }
    //    public long population { get; set; }

    //    public Country()
    //    {
    //        name = "India";
    //        capital = "New Delhi";
    //        population = 1400000000;
    //    }

    //    public void DisplayCountry()
    //    {
    //        Console.WriteLine($"Country[Name:{name}, Capital:{capital}, Population:{population}]");
    //    }

    //    public override string ToString()
    //    {
    //        return $"Country[Name:{name}, Capital:{capital}, Population:{population}]";
    //    }
    //}
    //==============================================================================================

    //public class Company
    //{
    //    public string companyName { get; set; }
    //    public string location { get; set; }

    //    public Company()
    //    {
    //        companyName = "Infosys";
    //        location = "Pune";
    //    }

    //    public void DisplayCompany()
    //    {
    //        Console.WriteLine($"Company[Name:{companyName}, Location:{location}]");
    //    }

    //    public override string ToString()
    //    {
    //        return $"Company[Name:{companyName}, Location:{location}]";
    //    }
    //}
    //==============================================================================================
    //public class Bike
    //{
    //    public string brand { get; set; }
    //    public string model { get; set; }
    //    public int price { get; set; }

    //    public Bike()
    //    {
    //        brand = "Yamaha";
    //        model = "R15";
    //        price = 180000;
    //    }

    //    public void DisplayBike()
    //    {
    //        Console.WriteLine($"Bike[Brand:{brand}, Model:{model}, Price:{price}]");
    //    }

    //    public override string ToString()
    //    {
    //        return $"Bike[Brand:{brand}, Model:{model}, Price:{price}]";
    //    }
    //}



























}






































