using FEESC.Framework;
using FEESC.Model.BLL.Visa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Visa.Pages.Generico
{
    public partial class PaginaTestePerformance : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            
        }

        protected void ASPxGridView1_Init(object sender, EventArgs e)
        {
           
        }

        public void AtribuirHash()
        { 
            var listaAlv = Singleton<AlvaraSanitarioBLL>.Instance.ExecutaSqlQueryAsHashtable("select * from vs_alvara_sanitario where data_emissao is not null and id_tipo_processo in (2,3,7) and exercicio > 2010 and hash is null");
            var listaLic = Singleton<LicencaTransporteBLL>.Instance.ExecutaSqlQueryAsHashtable("select * from vs_licenca_transporte where data_emissao is not null and id_tipo_processo in (12,21,29) and exercicio > 2010 and hash is null");
            var listaAlvBaixaRt = Singleton<VsAlvaraSanitBaixaRtBLL>.Instance.ExecutaSqlQueryAsHashtable("select * from vs_alvara_sanit_baixa_rt where data_emissao is not null and hash is null");
            
            foreach(var alv in listaAlv)
                try
                {
                    Singleton<AlvaraSanitarioBLL>.Instance.AtribuirHashParaAlvaraSanitario(Convert.ToInt32(alv["ID"]));
                }
                catch (Exception)
                {
                    continue;
                }

            foreach (var lic in listaLic)
                try
                {
                    Singleton<LicencaTransporteBLL>.Instance.AtribuirHashParaLicencaTransporte(Convert.ToInt32(lic["ID"]));
                }
                catch (Exception)
                {
                    continue;
                }

            foreach (var baixa in listaAlvBaixaRt)
                try
                {
                    Singleton<VsAlvaraSanitBaixaRtBLL>.Instance.AtribuirHashParaBaixaRt(Convert.ToInt32(baixa["ID"]));
                }
                catch (Exception)
                {
                    continue;
                }
        }

        protected void ASPxButton1_Click(object sender, EventArgs e)
        {
            //AtribuirHash();
        }
    }
}