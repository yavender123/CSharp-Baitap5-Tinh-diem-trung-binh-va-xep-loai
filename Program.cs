using System;
class Bai5
{
    static void Main(string[] args)
    {
        //Loi khoi dau
        Console.WriteLine($"Hello!");

        //Nhap diem toan
        Console.WriteLine($"Nhap diem toan: ");
        double toan = double.Parse(Console.ReadLine()!);

        //Nhap diem ly
        Console.WriteLine($"Nhap diem ly: ");
        double ly = double.Parse(Console.ReadLine()!);

        //Nhap diem van
        Console.WriteLine($"Nhap diem van: ");
        double van = double.Parse(Console.ReadLine()!);

        //Nhap diem hoa
        Console.WriteLine($"Nhap diem hoa: ");
        double hoa = double.Parse(Console.ReadLine()!);

        //Tinh diem trung binh
        double diemtrungbinh = (toan + ly + van + hoa) /4;
        Console.WriteLine($"Diem trung binh: {diemtrungbinh}");

        //Xep loai
        if (diemtrungbinh >= 8)
        Console.WriteLine($"Xep loai gioi");
        else if (diemtrungbinh >= 6.5)
        Console.WriteLine($"Xep loai kha");
        else if (diemtrungbinh >= 5)
        Console.WriteLine($"Xep loai trung binh");
        else
        Console.WriteLine("Xep loai yeu");
    }
}