using Library_Management_System.InterFaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Library_Management_System.Models
{
    public class Book : LibraryItem, ISearchable
    {
    
        public string Author { get; set; }
        public int Year { get; set; }
        public string Genre { get; set; }
        public bool IsAvailable { get; set; } = true;
        public override string GetInfo()
        {
            return $"Book: {Title}, Author: {Author}, Year: {Year}, Genre: {Genre}, Added Date: {AddedDate} ,IsAvailable {IsAvailable}";
        }
        public bool MatchesQuery(string query)
        {
            return Title.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                   Author.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                   Genre.Contains(query, StringComparison.OrdinalIgnoreCase);
        }
    }
}
