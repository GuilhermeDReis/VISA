using FEESC.Framework;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Visa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Visa.Pages.FiscalizacaoProcesso.UserControls
{
    public partial class UcFiscalizacoesSetores : System.Web.UI.UserControl
    {
        public VsFiscalizacaoCDL fiscalizacao { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        public void AtualizarComponentes()
        {
            gvFiscSetores.DataBind();
        }

        protected void gvFiscSetores_CustomCallback(object sender, DevExpress.Web.ASPxGridViewCustomCallbackEventArgs e)
        {
            gvFiscSetores.DataBind();
        }

        protected void gvFiscSetores_CustomUnboundColumnData(object sender, DevExpress.Web.ASPxGridViewColumnDataEventArgs e)
        {
            if(e.Column.FieldName.Equals("Fiscais"))
            {
                var fiscSetor = Singleton<VsFiscalizacaoSetorBLL>.Instance.SelectByKey(e.GetListSourceFieldValue(e.ListSourceRowIndex, "Id"));
                if (fiscSetor == null)
                    return;

                string fiscais = "";
                IList<FiscalizacaoFiscalCDL> fiscaisFiscalizacao = Singleton<FiscalizacaoFiscalBLL>.Instance.SelectFiscaisPorFiscSetor(fiscSetor.Id);
                foreach (var fiscal in fiscaisFiscalizacao)
                {
                    if (String.IsNullOrEmpty(fiscais))
                        fiscais = fiscal.Fiscal.Usuario.Nome + " (" + fiscal.DataEnvioFiscal + ")";
                    else
                        fiscais += ", " + fiscal.Fiscal.Usuario.Nome + " (" + fiscal.DataEnvioFiscal + ")";
                }
                if (String.IsNullOrEmpty(fiscais))
                    fiscais = "Não foi enviado a nenhum fiscal";

                e.Value = fiscais;
            }
        }

        protected void odsFiscSetores_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            e.InputParameters["idFisc"] = fiscalizacao.Id;
        }
    }
}