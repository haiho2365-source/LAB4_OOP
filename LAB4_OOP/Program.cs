using System;
using System.Collections.Generic;

namespace Lab04_Abstract
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            List<AVecto> listVectors = new List<AVecto>();
            Random rnd = new Random();

            // Tạo ngẫu nhiên 5 vector
            for (int i = 0; i < 5; i++)
            {
                if (rnd.Next(0, 2) == 0)
                    listVectors.Add(new Vector2D(rnd.Next(1, 10), rnd.Next(1, 10)));
                else
                    listVectors.Add(new Vector3D(rnd.Next(1, 10), rnd.Next(1, 10), rnd.Next(1, 10)));
            }

            Console.WriteLine("--- DANH SÁCH VECTOR ---");
            foreach (AVecto v in listVectors)
            {
                v.ShowInfo();
                Console.WriteLine("   Modulus: " + v.Modulus());
            }

            // Test cộng phần tử đầu tiên với phần tử thứ 2
            if (listVectors.Count >= 2)
            {
                Console.WriteLine("\n--- TEST CỘNG 2 VECTOR ĐẦU TIÊN ---");
                AVecto v1 = listVectors[0];
                AVecto v2 = listVectors[1];

                Console.Write("V1: "); v1.ShowInfo();
                Console.Write("V2: "); v2.ShowInfo();

                AVecto sum = v1.Add(v2);
                if (sum != null)
                {
                    Console.Write("=> Tổng: "); sum.ShowInfo();
                }
                else
                {
                    Console.WriteLine("=> Không thể cộng do khác số chiều (2D và 3D).");
                }
            }
            Console.ReadLine();
        }
    }
}