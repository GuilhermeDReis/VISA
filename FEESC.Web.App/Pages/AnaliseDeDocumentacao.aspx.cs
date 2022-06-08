using FEESC.Framework;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Visa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Visa.Pages
{
    public partial class AnaliseDeDocumentacao : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void odsAnaliseDocumentacao_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            e.InputParameters["processo"] = tbxProcesso.Text;
            e.InputParameters["tipoProcesso"] = rbTipoProcesso.Value.ToString();
        }

        protected void odsFiscalizacao_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            e.InputParameters["processo"] = tbxProcesso.Text;
            e.InputParameters["tipoProcesso"] = rbTipoProcesso.Value.ToString();
        }

        protected void gridFiscalizacao_CustomUnboundColumnData(object sender, DevExpress.Web.ASPxGridViewColumnDataEventArgs e)
        {
            var fieldName = e.Column.FieldName;

            switch (fieldName)
            {
                case "PROCESSO":
                    {
                        var exercicio = gridFiscalizacao.GetRowValues(e.ListSourceRowIndex, "Fiscalizacao.Processo.Exercicio").ToString();
                        var numero = gridFiscalizacao.GetRowValues(e.ListSourceRowIndex, "Fiscalizacao.Processo.Numero").ToString();
                        e.Value = numero + "/" + exercicio;
                        break;
                    }
                case "DEFERIDO":
                    {
                        var deferido = gridFiscalizacao.GetRowValues(e.ListSourceRowIndex, "Deferido").ToString();
                        if (gridFiscalizacao.GetRowValues(e.ListSourceRowIndex, "DataConclusao") == null)
                        {
                            e.Value = "";
                        }
                        else
                        {
                            switch (deferido)
                            {
                                case "Deferido":
                                    {
                                        e.Value = "Sim";
                                        break;
                                    }
                                case "Indeferido":
                                    {
                                        e.Value = "Não";
                                        break;
                                    }
                            }
                        }
                        break;
                    }
                case "FISCAIS":
                    {
                        var idFiscalizacaoSetor = gridFiscalizacao.GetRowValues(e.ListSourceRowIndex, "Id").ToString();
                        e.Value = Singleton<FiscalizacaoFiscalBLL>.Instance.RetornaNomesFiscaisPorIdFiscalizacaoSetor(Convert.ToInt32(idFiscalizacaoSetor));
                        break;
                    }
            }
        }

        protected void cbPanelGrids_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            gridAnaliseDocumentacao.DataBind();
            gridFiscalizacao.DataBind();
        }
    }
}