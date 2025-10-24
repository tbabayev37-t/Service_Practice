using System;

namespace Service_Practice
{
    public class UserService
    {
        private User[] users;
        public UserService()
        {
            users = new User[]
            {
                new User(1, "Tuncay", "tuncay37@gmail.com"),
                new User(2, "Ali", "aaagazade21@gmail.com"),
                new User(3, "Abbas", "whoisabas31@gmail.com"),
                new User(4, "Elmin", "elmincr777@gmail.com"),
                new User(5, "Kenan", "knnaliyev89@gmail.com"),
            };
        }

        public void Create(User user)
        {
            for (int i = 0; i < users.Length; i++)
            {
                if (user.ID == users[i].ID)
                {
                    Console.WriteLine($"{user.ID} artiq movcuddur.");
                    return;
                }
            }
            User[] newusers = new User[users.Length + 1];
            for(int i=0; i<users.Length; i++)
            {
                newusers[i] = users[i];
            }

            newusers[users.Length] = user;
            //newusers[newusers.Length-1] = user;
            users = newusers;
            Console.WriteLine($"Yeni istifadeci elave olundu: {user.Name}");
        }
        public User[] GetUsers()
        {
            return users;
        }
        public void Delete(int id)
        {
            int findUser = -1;

            // Silinəcək user-in indeksini tap
            for (int i = 0; i < users.Length; i++)
            {
                if (users[i].ID == id)
                {
                    findUser = i;
                    break;
                }
            }

            if (findUser == -1)
            {
                Console.WriteLine("Istifadeci tapilmadi");
                return;
            }

            // Yeni array bir element az olacaq
            User[] NewUsers = new User[users.Length - 1];

            // Yeni array-i doldur, yalnız silinəni keç
            for (int i = 0, j = 0; i < users.Length; i++)
            {
                if (i != findUser)
                {
                    NewUsers[j++] = users[i]; // j yeni array-in indeksi
                }
            }

            users = NewUsers;
            Console.WriteLine("Istifadeci silindi");
        }

    }
}
