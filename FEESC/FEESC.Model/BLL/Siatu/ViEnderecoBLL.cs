namespace FEESC.Model.BLL.Siatu
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using FEESC.Framework.CDL;
    using FEESC.Framework.BLL;
    using NHibernate;
    using System.Web;
    using NHibernate.Criterion;
    using FEESC.Framework;
    using FEESC.Model.CDL.Siatu;

    public class ViEnderecoBLL : GenericBLL<ViEnderecoCDL>
    {
        public ViEnderecoCDL RetornaEnderecoPorIdProcesso(int idProcesso)
        {
            var sql = @"select distinct pro.id_processo, x.* from siatublu.vi_endereco x
                            inner join siatublu.pessoa p on p.id_endereco_fisico = x.id_endereco
                            inner join siatublu.processo pro on pro.id_pessoa = p.id_pessoa 
                            where pro.id_processo = " + idProcesso;

            return CurrentSession.CreateSQLQuery(sql)
               .AddEntity(typeof(ViEnderecoCDL))
               .UniqueResult<ViEnderecoCDL>();
        }

    }
}
