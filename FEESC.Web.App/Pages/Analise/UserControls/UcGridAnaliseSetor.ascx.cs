using FEESC.Framework;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Siatu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Visa.Pages.Analise.UserControls
{
    public partial class UcGridAnaliseSetor : System.Web.UI.UserControl
    {
        public ProcessoCDL processo { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        public void AtualizaComponentes()
        {
            gvAnaliseSetor.DataBind();
        }

        protected void gvAnaliseSetor_CustomCallback(object sender, DevExpress.Web.ASPxGridViewCustomCallbackEventArgs e)
        {
            gvAnaliseSetor.DataBind();
        }

        protected void gvAnaliseSetor_CustomUnboundColumnData(object sender, DevExpress.Web.ASPxGridViewColumnDataEventArgs e)
        {
            var analiseSetor = Singleton<VsAnaliseDocSetorBLL>.Instance.SelectByKey(e.GetListSourceFieldValue(e.ListSourceRowIndex, "Id"));
            if (analiseSetor == null)
                return;

            string fiscais = "";
            var fiscaisSetor = Singleton<VsAnaliseDocFiscalBLL>.Instance.RetornaListaPorAnaliseSetor(analiseSetor.Id);
            foreach (var fiscal in fiscaisSetor)
            {
                if (String.IsNullOrEmpty(fiscais))
                    fiscais = fiscal.Fiscal.Usuario.Nome + " (" + fiscal.DataEnvio + ")";
                else
                    fiscais += ", " + fiscal.Fiscal.Usuario.Nome + " (" + fiscal.DataEnvio + ")";
            }
            if (String.IsNullOrEmpty(fiscais))
                fiscais = "Não foi enviado a nenhum fiscal";

            switch (e.Column.FieldName)
            {
                //case "Setor": e.Value = analiseSetor.Setor.Descricao;
                //    break;
                case "Fiscais": e.Value = fiscais;
                    break;
                case "DataConclusaoAnalise": e.Value = analiseSetor.DataConclusao == null ? "Não concluída" : String.Format("{0:dd/MM/yyyy}", analiseSetor.DataConclusao);
                    break;
                case "Situacao": if (analiseSetor.DataConclusao != null)
                        e.Value = "Análise concluída";
                    else if (fiscaisSetor.Any())
                        e.Value = "Enviado para o fiscal";
                    else
                        e.Value = "Aguardando envio para o fiscal";

                    break;
            }
        }

        protected void odsAnaliseSetor_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            e.InputParameters["idProcesso"] = processo.Id;
        }
    }
}