using System;
class Program
{
    static void Main()
    {
        Console.Write("Enter your 14-digit National ID: ");
        string id = Console.ReadLine();

        // التأكد إن الرقم مكون من 14 خانة
        if (id.Length != 14)
        {
            Console.WriteLine("Invalid National ID! Must be 14 digits.");
             return;
        }

        // 1. استخراج تاريخ الميلاد
        char centuryDigit = id[0];
        string yearPrefix = (centuryDigit == '2') ? "19" : (centuryDigit == '3') ? "20" : "21";
        string year = yearPrefix + id.Substring(1, 2);
        string month = id.Substring(3, 2);
        string day = id.Substring(5, 2);

        // 2. استخراج محافظة الميلاد
        string govCode = id.Substring(7, 2);
        string governorate = "";

        switch (govCode)
        {
            case "01": governorate = "Cairo"; break;
            case "02": governorate = "Alexandria"; break;
            case "03": governorate = "Port Said"; break;
            case "04": governorate = "Suez"; break;
            case "11": governorate = "Damietta"; break;
            case "12": governorate = "Dakahlia"; break;
            case "13": governorate = "Sharqia"; break;
            case "14": governorate = "Qalyubia"; break;
            case "15": governorate = "Kafr El Sheikh"; break;
            case "16": governorate = "Gharbia"; break;
            case "17": governorate = "Monufia"; break;
            case "18": governorate = "Beheira"; break;
            case "19": governorate = "Ismailia"; break;
            case "21": governorate = "Giza"; break;
            case "22": governorate = "Beni Suef"; break;
            case "23": governorate = "Fayoum"; break;
            case "24": governorate = "Minya"; break;
            case "25": governorate = "Asyut"; break;
            case "26": governorate = "Sohag"; break;
            case "27": governorate = "Qena"; break;
            case "28": governorate = "Aswan"; break;
            case "29": governorate = "Luxor"; break;
            case "31": governorate = "Red Sea"; break;
            case "32": governorate = "New Valley"; break;
            case "33": governorate = "Matrouh"; break;
            case "34": governorate = "North Sinai"; break;
            case "35": governorate = "South Sinai"; break;
            case "88": governorate = "Outside Egypt"; break;
            default: governorate = "Unknown"; break;
        }

        // 3. الرقم التسلسلي والنوع (ذكر أم أنثى)
        string serialNumber = id.Substring(9, 4);
        int genderDigit = int.Parse(id[12].ToString());
        string gender = (genderDigit % 2 == 0) ? "Female" : "Male";

        // 4. رقم التحقق (الخانة الأخيرة)
        char checkDigit = id[13];

        // طباعة النتائج
        Console.WriteLine($"\n1. Gender: {gender}");
        Console.WriteLine($"2. Birth Date: {day}/{month}/{year}");
        Console.WriteLine($"3. Governorate of Birth: {governorate}");
        Console.WriteLine($"4. Serial Number: {serialNumber}");
        Console.WriteLine($"5. Verification Number: {checkDigit}");
    }
}
