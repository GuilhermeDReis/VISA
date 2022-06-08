using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FEESC.Model.CDL.Visa
{
   public class ArmazenaBoletoVisaCDL:  FEESC.Framework.CDL.GenericCDL
    {
        public int IdLancamento { get; set; }
        public string Boleto { get; set; } 
    }
}
