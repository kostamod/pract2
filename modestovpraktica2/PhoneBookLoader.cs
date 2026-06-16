using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace modestovpraktica2
{
    
   public static class PhoneBookLoader
    {
        public static void Load(PhoneBook phoneBook, string fileName) // загрузка
        {
            if (!File.Exists(fileName)) return;
            var lines = File.ReadAllLines(fileName);
            foreach (var line in lines)
            {
                var parts = line.Split(';');
                if (parts.Length >= 2)
                    phoneBook.Add(parts[0], parts[1]);
            }
        }

        public static void Save(PhoneBook phoneBook, string fileName) //сохранить
        {
            var lines = phoneBook.Contacts.Select(c => $"{c.Name};{c.Phone}");
            File.WriteAllLines(fileName, lines);
        }
    }
}