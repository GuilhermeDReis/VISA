using FEESC.Framework.CDL;
using NHibernate.Type;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace FEESC.Model.CDL.Visa
{
    [Serializable]
    public class TelefonesUteisCDL : FEESC.Framework.CDL.GenericCDL
    {

        public string Nome { get; set; }

        public string Setor { get; set; }

        public string Fixo { get; set; }

        public string Celular { get; set; }

        public string Email { get; set; }

       
    }
}
