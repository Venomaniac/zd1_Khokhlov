using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace up1_wpf_Khokhlov
{
    public class Song
    {
        public string Author { get; set; }
        public string Title { get; set; }
        public string Filename { get; set; }

        public Song(string author, string title, string filename)
        {
            Author = author;
            Title = title;
            Filename = filename;
        }
        public string GetInfo()
        {
            return $"{Author} - {Title}";
        }

        public override string ToString()
        {
            return GetInfo();
        }
    }
}
