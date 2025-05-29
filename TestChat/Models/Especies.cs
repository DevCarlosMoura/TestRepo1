using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;

namespace TestChat.Models
{
    public class Especie
    {

        [PrimaryKey, AutoIncrement]
        public int EspecieId { get; set; }

        public string EspecieNome { get; set; }

    }
}