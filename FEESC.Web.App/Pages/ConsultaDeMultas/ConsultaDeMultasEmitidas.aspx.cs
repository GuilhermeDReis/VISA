using DevExpress.Web;
using FEESC.Framework;
using FEESC.Model.BLL.Visa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Visa.Pages.ConsultaDeMultas
{
    public partial class ConsultaDeMultasEmitidas : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void callbackPanelGrid_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            AtualizarGrid();
        }

        protected void gridMultas_PageIndexChanged(object sender, EventArgs e)
        {
            AtualizarGrid();
        }

        protected void btExportarParaExcel_Click(object sender, EventArgs e)
        {
            AtualizarGrid();
            gridExporter.WriteXlsxToResponse("Consulta_de_multas");
        }

        public void AtualizarGrid()
        {
            var formLayout = ASPxNavBar1.Groups[0].FindControl("ASPxFormLayout1") as ASPxFormLayout;

            var rbListProcessos = formLayout.FindControl("rbListProcessos") as ASPxRadioButtonList;
            var tbxProcesso = formLayout.FindControl("tbxProcesso") as ASPxTextBox;
            var rbListSituacoesPagamento = formLayout.FindControl("rbListSituacoesPagamento") as ASPxRadioButtonList;
            var rbListDescontos = formLayout.FindControl("rbListDescontos") as ASPxRadioButtonList;
            var dtEditPeriodoDe = formLayout.FindControl("dtEditPeriodoDe") as ASPxDateEdit;
            var dtEditPeriodoAte = formLayout.FindControl("dtEditPeriodoAte") as ASPxDateEdit;

            VsAutoImposicaoPenalidadeBLL.ImposicaoConsultaMulta.EnumImpConsSituacaoPagamento situacaoPagamento;
            VsAutoImposicaoPenalidadeBLL.ImposicaoConsultaMulta.EnumImpConsSituacaoDesconto situacaoDesconto;

            switch (Convert.ToInt32(rbListSituacoesPagamento.Value))
            {
                case 0:
                    {
                        situacaoPagamento = VsAutoImposicaoPenalidadeBLL.ImposicaoConsultaMulta.EnumImpConsSituacaoPagamento.TodasAsSituacoes;
                        break;
                    }
                case 1:
                    {
                        situacaoPagamento = VsAutoImposicaoPenalidadeBLL.ImposicaoConsultaMulta.EnumImpConsSituacaoPagamento.SomentePagos;
                        break;
                    }
                case 2:
                    {
                        situacaoPagamento = VsAutoImposicaoPenalidadeBLL.ImposicaoConsultaMulta.EnumImpConsSituacaoPagamento.SomenteNaoPagos;
                        break;
                    }
                default:
                    {
                        situacaoPagamento = VsAutoImposicaoPenalidadeBLL.ImposicaoConsultaMulta.EnumImpConsSituacaoPagamento.TodasAsSituacoes;
                        break;
                    }
            }

            switch (Convert.ToInt32(rbListDescontos.Value))
            {
                case 0:
                    {
                        situacaoDesconto = VsAutoImposicaoPenalidadeBLL.ImposicaoConsultaMulta.EnumImpConsSituacaoDesconto.TodasAsSituacoes;
                        break;
                    }
                case 1:
                    {
                        situacaoDesconto = VsAutoImposicaoPenalidadeBLL.ImposicaoConsultaMulta.EnumImpConsSituacaoDesconto.SomenteComDesconto;
                        break;
                    }
                case 2:
                    {
                        situacaoDesconto = VsAutoImposicaoPenalidadeBLL.ImposicaoConsultaMulta.EnumImpConsSituacaoDesconto.SomenteSemDesconto;
                        break;
                    }
                default:
                    {
                        situacaoDesconto = VsAutoImposicaoPenalidadeBLL.ImposicaoConsultaMulta.EnumImpConsSituacaoDesconto.TodasAsSituacoes;
                        break;
                    }
            }

            gridMultas.DataSource =
                Singleton<VsAutoImposicaoPenalidadeBLL>.Instance.RetornaListaParaConsultaDeMultasDosProcessos(
                tbxProcesso.Text,
                situacaoPagamento,
                situacaoDesconto,
                dtEditPeriodoDe.Date,
                dtEditPeriodoAte.Date);

            gridMultas.DataBind();
        }
    }
}