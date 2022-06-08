using FEESC.Framework.BLL;
using FEESC.Model.CDL.Visa;
using NHibernate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FEESC.Model.BLL.Visa
{
    public class ArmazenaBoletoVisaBLL : GenericBLL<ArmazenaBoletoVisaCDL>
    {
        public ArmazenaBoletoVisaCDL Retornaboleto(int idBoleto)
        {
            string sql = @"select boleto from armazena_boleto_visa where id =" + idBoleto;
            IQuery query = this.CurrentSession.CreateSQLQuery(sql).AddEntity(typeof(ArmazenaBoletoVisaCDL));
            IList<ArmazenaBoletoVisaCDL> lista = query.List<ArmazenaBoletoVisaCDL>();
            if (lista.Count > 0)
                return lista[0];
            else
                return null;
        }
    }
}
