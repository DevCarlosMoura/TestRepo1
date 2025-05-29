using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestChat.Models
{
    public class Cliente
    {

        public int ClienteId { get; set; }

        public string ClienteNome { get; set; }

        public string ClienteCPF { get; set; }

        public string ClienteEmail { get; set; }

        public string ClienteTelefone { get; set; }

    }
}