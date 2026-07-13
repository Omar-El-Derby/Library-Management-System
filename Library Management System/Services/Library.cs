using Library_Management_System.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Management_System.Services
{
    internal class Library
    {
        private Book[] books = new Book[100];
        private Member[] members = new Member[100];
        private BorrowRecord[] borrowRecords = new BorrowRecord[100];

        private int bookCount = 0;
        private int memberCount = 0;
        private int borrowRecordCount = 0;


        public void AddBook()
        {
        }

        public void RegisterMember()
        {
        }

        public void BorrowBook()
        {
        }

        public void ReturnBook()
        {
        }

        public void SearchCatalog()
        {
        }

        public void ViewAvailableBooks()
        {
        }

        public void MemberBorrowingHistory()
        {
        }

        public void LateReturnReport()
        {
        }
    }
}