using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.BLL.Visa;
using FEESC.Framework;
using FEESC.Framework.DynamicFactory.Mensagens;
using FEESC.Report.Visa.Receituario;

namespace Visa
{
    public partial class Teste : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            LiberacaoReceituarioRedePublica Relatorio = new LiberacaoReceituarioRedePublica();
            //Relatorio.IdReceitaLiberacao = IdReceitaLiberacaoGerada;
            Relatorio.IdReceitaLiberacao = 1220;
            Relatorio.GerarRelatorio();
            ReportViewer1.Report = Relatorio;
        }


       
    }
}
