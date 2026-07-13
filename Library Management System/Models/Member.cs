using Library_Management_System.InterFaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Management_System.Models
{
    internal class Member :  ISearchable
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public DateTime  JoinDate { get; set; }
        Book[] BorrowedBooks {  get; set; }

        public virtual string GetInfo()
        { return $"Member: {Name}, Email: {Email}, Join Date: {JoinDate}"; }
        public bool MatchesQuery(string query)
        {
            return Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                   Email.Contains(query, StringComparison.OrdinalIgnoreCase);
        }
    }
}
