using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace modestovpraktica2
{
    public class PhoneBook
    {
        public ObservableCollection<Contact> Contacts { get; set; } = new ObservableCollection<Contact>();

        public void Add(string name,string phone) //перегрузка 
        {
            Contacts.Add(new Contact { Name = name, Phone = phone });
        }

        public void Add(Contact contact) => Contacts.Add(contact);

        // перегруз объект
        public void Remove(Contact contact) => Contacts.Remove(contact);


        //перегруз по индексу 
        public void Remove(int index)
        {
            if (index >= 0 && index < Contacts.Count)
                Contacts.RemoveAt(index);
        }

        //поиск по имени 
        public ObservableCollection<Contact> Search(string name)
        {
            var filtered = Contacts.Where(c => c.Name.ToLower().Contains(name.ToLower())).ToList();
            return new ObservableCollection<Contact>(filtered);
        }
    }
}
