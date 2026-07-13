using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Management_System.Models
{
    internal class BorrowRecord
    {
        public int Id { get; set; }

        public Book Book { get; set; }

        public Member Member { get; set; }

        public DateTime BorrowDate { get; set; }

        public DateTime ReturnDate { get; set; }
        public bool IsLate()
        {
            return (ReturnDate - BorrowDate).TotalDays > 14;
        }
    }
}
