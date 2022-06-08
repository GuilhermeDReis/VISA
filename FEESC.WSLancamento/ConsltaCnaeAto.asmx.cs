using FEESC.Framework;
using FEESC.Model.BLL.Cartografia.Consultas.Estabelecer;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Visa;
using NHibernate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;

namespace FEESC.WSLancamento
{
    /// <summary>
    /// Summary description for ConsltaCnaeAto
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class ConsltaCnaeAto : System.Web.Services.WebService
    {

        [WebMethod]
        public Ato[] RetornaCnaeAto(int codigo)
        {
            int resposta;
            var ehmei = Singleton<CaCnaeMeiBLL>.Instance.retornaCnaeMeiCodigo(codigo);
            if (ehmei != null)
            {
                resposta = 1;
            }
            else
            {
                resposta = 0;   
            }
            var atos = Singleton<AtoBLL>.Instance.RetornaCnaeAto(codigo);
            var ato = new List<Ato>();
            foreach(var atoC in atos)
            {
                Ato atoClasse = new Ato();
                atoClasse.Codigo = atoC.Codigo;
                atoClasse.Descricao = atoC.Descricao;
                atoClasse.Valor_ato = atoC.ValorReal;
                atoClasse.Documento = atoC.Documentos.ToString();
                ato.Add(atoClasse);
            }
            Ato atoMei = new Ato();
            atoMei.Permite_Mei = resposta;
            ato.Add(atoMei);
            return ato.ToArray();
        }
        [Serializable]
        public class Ato
        {
            public string Descricao { get; set; }
            public string Codigo { get; set; }
            public int Permite_Mei { get; set; }
            public double Valor_ato { get; set; }
            public string Documento { get; set; }
            public int CnaeRisco { get; set; }
        }
    }
}
