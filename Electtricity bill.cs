using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter electricity consumption in KW: ");
        double kw = double.Parse(Console.ReadLine());
        double bill = 0;

        if (kw < 0)
        {
            Console.WriteLine("Invalid consumption!");
            return;
        }
        else if (kw <= 50)
        {
            bill = kw * 0.68;
        }
        else if (kw <= 100)
        {
            bill = (50 * 0.68) + ((kw - 50) * 0.95);
        }
        else if (kw <= 200)
        {
            bill = (50 * 0.68) + (50 * 0.95) + ((kw - 100) * 1.15);
        }
        else if (kw <= 350)
        {
            bill = (50 * 0.68) + (50 * 0.95) + (100 * 1.15) + ((kw - 200) * 1.72);
        }
        else if (kw <= 650)
        {
            bill = (50 * 0.68) + (50 * 0.95) + (100 * 1.15) + (150 * 1.72) + ((kw - 350) * 2.18);
        }
        else if (kw <= 1000)
        {
            bill = (50 * 0.68) + (50 * 0.95) + (100 * 1.15) + (150 * 1.72) + (300 * 2.18) + ((kw - 650) * 2.40);
        }
        else // أكثر من 1000 وحدة: سعر ثابت 2.74 على إجمالي الاستهلاك
        {
            bill = kw * 2.74;
        }

        double fixedFee = 15.0; // الرسم الثابت الموضح في الفاتورة
        double totalPrice = bill + fixedFee;

        Console.WriteLine($"\nConsumption Cost: {bill:F2} EGP");
        Console.WriteLine($"Fixed Fee: {fixedFee:F2} EGP");
        Console.WriteLine($"Total Price: {totalPrice:F2} EGP");
    }
}
