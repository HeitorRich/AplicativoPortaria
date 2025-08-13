using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Teste
{
    public class conectarBd
    {
        public string conectar()
        {
            string data_source = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Dados\portaria.mdf;Integrated Security=True";

            return data_source;
        }
    }
}
