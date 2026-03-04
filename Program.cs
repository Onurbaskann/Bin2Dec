using System;

Console.Write("Bir binary sayı giriniz (örnek: 1011 veya 0b1011): ");

var input = Console.ReadLine();
var binaryString = input?.Trim();

if (string.IsNullOrWhiteSpace(binaryString))
{
    Console.WriteLine("Geçersiz giriş! Lütfen sadece 0 ve 1 kullanın.");
}
else
{
    // 0b/0B öneki destekle
    if (binaryString.StartsWith("0b", StringComparison.OrdinalIgnoreCase))
        binaryString = binaryString.Substring(2);

    bool valid = true;
    for (int k = 0; k < binaryString.Length; k++)
    {
        char c = binaryString[k];
        if (c != '0' && c != '1')
        {
            valid = false;
            break;
        }
    }

    if (!valid)
    {
        Console.WriteLine("Geçersiz giriş! Lütfen sadece 0 ve 1 kullanın.");
    }
    else if (binaryString.Length == 0)
    {
        Console.WriteLine("Geçersiz giriş! En az bir basamak girin.");
    }
    else if (binaryString.Length > 63)
    {
        Console.WriteLine("Bu sayı 63 bitten uzun. long türünü aşar. İstersen BigInteger ile sürümünü yazabilirim.");
    }
    else
    {
        long decimalValue = 0;
        int len = binaryString.Length;

        for (int i = 0; i < len; i++)
        {
            int bit = binaryString[i] - '0';
            int power = (len - 1) - i;
            if (bit == 1) decimalValue += 1L << power;
        }

        Console.WriteLine($"Onluk (decimal) karşılığı: {decimalValue}");

        if (decimalValue % 2 == 0)
            Console.WriteLine("Bu sayı çifttir.");
        else
            Console.WriteLine("Bu sayı tektir.");
    }
}

Console.WriteLine("\nProgramı kapatmak için bir tuşa basın...");
Console.ReadKey();
