using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Serialization
{
    internal class Magazine
    {
        public string Title { get; set; }
        public string Publisher { get; set; }
        public DateTime ReleaseDate { get; set; }
        public int Pages { get; set; }

        public void Show()
        {
            Console.WriteLine("Title: " + Title);
            Console.WriteLine("Publisher: " + Publisher);
            Console.WriteLine("Release Date: " + ReleaseDate.ToShortDateString());
            Console.WriteLine("Pages: " + Pages);
        }

        public void Serialize(string file)
        {
            using FileStream fs = new FileStream(file, FileMode.Create);
            using BinaryWriter writer = new BinaryWriter(fs);
            writer.Write(Title);
            writer.Write(Publisher);
            writer.Write(ReleaseDate.ToBinary());
            writer.Write(Pages);
        }

        public static Magazine Deserialize(string file)
        {
            using FileStream fs = new FileStream(file, FileMode.Open);
            using BinaryReader reader = new BinaryReader(fs);
            Magazine m = new Magazine
            {
                Title = reader.ReadString(),
                Publisher = reader.ReadString(),
                ReleaseDate = DateTime.FromBinary(reader.ReadInt64()),
                Pages = reader.ReadInt32()
            };
            return m;
        }
    }
}
