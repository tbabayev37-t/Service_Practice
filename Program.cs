using System;

namespace Service_Practice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            UserService userService = new UserService(); //cari istifadecileri gostermek
            Console.WriteLine("Baslangic istifadeciler: "); 
            User[] siyahi = userService.GetUsers(); 
            for(int i=0; i<siyahi.Length; i++)
            {
               Console.WriteLine($"{siyahi[i].ID} -{siyahi[i].Name} - {siyahi[i].Email}");
            }
            User newuser = new User(6, "Ramil", "Qenberov58@gmail.com"); // yeni user elave etmek
            userService.Create(newuser);
            Console.WriteLine("\nYenilenmis istifadeci siyahisi: ");
            siyahi = userService.GetUsers();
            for(int i=0;i<siyahi.Length; i++)
            {
                Console.WriteLine($"{siyahi[i].ID} -{siyahi[i].Name} - {siyahi[i].Email}");
            }

            int searchId = 3;    //Id -e gore istifadecini tapmaq
            User foundUser = null;
            siyahi= userService.GetUsers(); 
            for(int i=0; i< siyahi.Length; i++)
            {
                if (siyahi[i].ID == searchId)
                {
                    foundUser = siyahi[i];  break;
                }
            }
            Console.WriteLine($"\nID-si {searchId} istifadəçi tapıldı:");
            if( foundUser != null )
            {
                Console.WriteLine($"{foundUser.ID} - {foundUser.Name} ({foundUser.Email}");
            }
            else
            {
                Console.WriteLine("Istifadeci tapilmadi! ");
            }
            int deletId = 2;           //istifadecini silmek
            userService.Delete(deletId);
            Console.WriteLine($"\n{deletId}-ci istiadeci silindi");
            
            Console.WriteLine("\nSon istifadeci siyahisi: ");   //Son istifadeci siyahisini gostermek
            siyahi = userService.GetUsers();
            for (int i=0;i< siyahi.Length; i++)
            {
                Console.WriteLine($"{siyahi[i].ID} -{siyahi[i].Name} - {siyahi[i].Email}");
            }

        }
    }
}