using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Spotibai
{
    public class Song
    {
        public int Id {  get; set; }
        public string Title { get; set; }
        public string Artist { get; set; }
        public string Album { get; set; }
        public string FilePath { get; set; }

        public string FullPath =>
            System.IO.Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, FilePath);

        public override string ToString() => Title + " - " + Artist;
    }
}
