using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DevExpress.Web;
using FEESC.Model.CDL.Visa;
using FEESC.Framework;
using FEESC.Model.BLL.Visa;
using FEESC.Framework.BLL;
using NHibernate;
using FEESC.Framework.DynamicFactory.Mensagens;
using UCrypt.vb.ClassUCrypt;

namespace Visa.Pages.Coordenacao
{
    public partial class AutoInfracaoCoodenador : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            gridAutoInfracao.DataBind();
        }

        protected void gridAutoInfracao_DetailRowExpandedChanged(object sender, DevExpress.Web.ASPxGridViewDetailRowEventArgs e)
        {
            // memoObs
            if (!e.Expanded)
            {
                return;
            }

            setMemoText(e.VisibleIndex, "Observacao", "memoObs");
            setMemoText(e.VisibleIndex, "Enquadramento", "memoEnqLegal");

            var idAutoInfracao = gridAutoInfracao.GetRowValues(e.VisibleIndex, "Id");
            ASPxLabel lbFiscal = gridAutoInfracao.FindDetailRowTemplateControl(e.VisibleIndex, "lbFiscal") as ASPxLabel;

            AutoInfracaoCDL autoInfracao = Singleton<AutoInfracaoBLL>.Instance.SelectByKey(idAutoInfracao);
            if (autoInfracao.Fiscal == null)
            {
                lbFiscal.Text = "não informado";
            }
            else
            {
                lbFiscal.Text = autoInfracao.Fiscal.Usuario.Nome;
            }
        }

        private void setMemoText(int visibleIndex, String fieldName, String memoName)
        {
            object obs = gridAutoInfracao.GetRowValues(visibleIndex, fieldName);
            if (obs == null)
                return;

            ASPxMemo memo = (ASPxMemo)gridAutoInfracao.FindDetailRowTemplateControl(visibleIndex, memoName);
            memo.Text = obs.ToString();
        }

        protected void odsAutoInfracao_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            FiscalCDL fiscal = Singleton<FiscalBLL>.Instance.RetornaFiscalPorIdUsuario(
                Int32.Parse(Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().IdUsuarioSiatu));

            DateTime ini = txtEmissaoInicio.Value == null ? new DateTime() : (DateTime)txtEmissaoInicio.Value;
            DateTime fim = txtEmissaoAte.Value == null ? new DateTime() : (DateTime)txtEmissaoAte.Value;

            e.InputParameters["semPenalidade"] = cbSemPenalidade.Checked;
            e.InputParameters["idFiscal"] = fiscal.Id;
            e.InputParameters["cpfCnpj"] = txtCpfCnpj.Text;
            e.InputParameters["inicio"] = ini;
            e.InputParameters["fim"] = fim;
            e.InputParameters["numero"] = !String.IsNullOrEmpty(txtNumeroInfracao.Text) ? int.Parse(txtNumeroInfracao.Text) : (int?)null;
            var itens = chkStatus.Items;
            foreach (DevExpress.Web.ListEditItem item in itens)
            {
                if (item.Value == "Em aberto")
                {
                    e.InputParameters["aberto"] = item.Selected;
                }
                else if (item.Value == "Concluído")
                {
                    e.InputParameters["concluido"] = item.Selected;
                }
            }
        }

        protected void gridAutoInfracao_CustomButtonCallback(object sender, DevExpress.Web.ASPxGridViewCustomButtonCallbackEventArgs e)
        {
            gridAutoInfracao.DataBind();
            if (e.ButtonID.Equals("Concluir"))
            {
                ITransaction trans = Singleton<AutoInfracaoBLL>.Instance.CurrentSession.BeginTransaction();
                try
                {
                    int idInfracao = Convert.ToInt32(gridAutoInfracao.GetRowValues(e.VisibleIndex, "Id"));
                    AutoInfracaoCDL infracao = Singleton<AutoInfracaoBLL>.Instance.SelectByKey(idInfracao);
                    infracao.Concluido = true;
                    Singleton<AutoInfracaoBLL>.Instance.Update(infracao);
                    trans.Commit();
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    DevExpressMessage.ShowMessage("Ocorreu um erro ao concluir");
                }
                gridAutoInfracao.DataBind();
            }
        }

        protected void cbAutoPenalidade_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            ASPxCallback link = (source as ASPxCallback);
            GridViewDetailRowTemplateContainer container = link.NamingContainer as GridViewDetailRowTemplateContainer;

            var autoInfra = Singleton<AutoInfracaoBLL>.Instance.SelectByKey(int.Parse(gridAutoInfracao.GetRowValues(container.VisibleIndex, "Id").ToString()));
            if (autoInfra == null)
                return;

            e.Result = "idProcesso=" + Singleton<ClassUCrypt>.Instance.Encrypt(autoInfra.FiscalizacaoOcorrencia.Fiscalizacao.Processo.Id.ToString()) + "&idAtIn=" + Singleton<ClassUCrypt>.Instance.Encrypt(autoInfra.Id.ToString());

        }
    }
}