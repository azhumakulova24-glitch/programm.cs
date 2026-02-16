using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter product name: ");
        string productName = Console.ReadLine();

        Console.Write("Enter quantity: ");
        int quantity = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter price per item: ");
        double price = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter discount percentage: ");
        double discountPercent = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter delivery distance (km): ");
        double distance = Convert.ToDouble(Console.ReadLine());

        Console.Write("Enter first letter of payment method: ");
        char paymentLetter = Convert.ToChar(Console.ReadLine());

        Console.Write("Is express delivery? (true/false): ");
        bool express = Convert.ToBoolean(Console.ReadLine());

        double totalPrice = quantity * price;
        double discountAmount = totalPrice * discountPercent / 100;
        double finalPrice = totalPrice - discountAmount;

        Console.WriteLine("Product Name: " + productName);
        Console.WriteLine("Quantity: " + quantity);
        Console.WriteLine("Price per item: " + price);
        Console.WriteLine("Discount %: " + discountPercent);
        Console.WriteLine("Delivery Distance: " + distance);
        Console.WriteLine("Payment Method: " + paymentLetter);
        Console.WriteLine("Express Delivery: " + express);

        Console.WriteLine("Type of productName: " + productName.GetType());
        Console.WriteLine("Type of quantity: " + quantity.GetType());
        Console.WriteLine("Type of price: " + price.GetType());

        Console.WriteLine("Total price: " + totalPrice);
        Console.WriteLine("Discount amount: " + discountAmount);
        Console.WriteLine("Final price: " + finalPrice);
    }
}

