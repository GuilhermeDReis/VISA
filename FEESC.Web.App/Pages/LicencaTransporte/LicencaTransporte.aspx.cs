using DevExpress.Web;
using FEESC.Componentes.Log.Token;
using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Visa;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Visa.Pages.LicencaTransporte
{
    public partial class LicencaTransporte : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void odsLicenca_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            string textParam = "";

            switch ((int)rblFiltro.SelectedItem.Value)
            {
                case 0: textParam = tbxProcesso.Text;
                    break;
                case 1: textParam = tbxCpfCnpj.Text;
                    break;
                case 2: textParam = tbPlaca.Text;
                    break;
                case 3: textParam = tbRenavam.Text;
                    break;
            }

            if (!String.IsNullOrEmpty(textParam))
            {
                e.InputParameters["tpConsulta"] = rblFiltro.SelectedItem.Value;
                e.InputParameters["paramConsulta"] = textParam;
                e.InputParameters["vigente"] = cbLicVigentes.Checked;
            }
        }

        protected void gvLicencas_CustomCallback(object sender, DevExpress.Web.ASPxGridViewCustomCallbackEventArgs e)
        {
            gvLicencas.DataBind();
        }

        protected void gvLicencas_CustomUnboundColumnData(object sender, DevExpress.Web.ASPxGridViewColumnDataEventArgs e)
        {
            if (e.Column.FieldName.Equals("NroLicencaExercicio"))
            {
                LicencaTransporteCDL licenca = (LicencaTransporteCDL)gvLicencas.GetRow(e.ListSourceRowIndex);
                string licencaExercicio = licenca.NumeroLicenca.ToString() + "/" + licenca.Exercicio.ToString();
                e.Value = licencaExercicio;
            }

            if (e.Column.FieldName.Equals("ProcessoExe"))
            {
                LicencaTransporteCDL licenca = (LicencaTransporteCDL)gvLicencas.GetRow(e.ListSourceRowIndex);
                string licencaExercicio;
                if (licenca.Processo == null)
                {
                    licencaExercicio = "/" + licenca.Exercicio.ToString();
                }
                else
                {
                    licencaExercicio = licenca.Processo.Numero.ToString() + "/" + licenca.Exercicio.ToString();
                }
                e.Value = licencaExercicio;
            }
        }

        protected void odsAtos_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (hfId.Contains("visibleIndex") && hfId.Get("visibleIndex") != null)
                e.InputParameters["idLicencaTransporte"] = IdLinhaExpandida();
        }

        private int IdLinhaExpandida()
        {
            if (!hfId.Contains("visibleIndex"))
                return -1;

            int visibleIndex = int.Parse(hfId["visibleIndex"].ToString());
            var id = (int)gvLicencas.GetRowValues(visibleIndex, "Id");
            return id;
        }

        protected void callbackImprimir_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            Session["idLicenca"] = gvLicencas.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "Id").ToString();
            ASPxWebControl.RedirectOnCallback("../../../Pages/Alvara/EmissaoAlvara/EmissaoLicencaPdf.aspx");
        }

        protected void hlImprimeLicenca_Init(object sender, EventArgs e)
        {
            ASPxHyperLink link = (sender as ASPxHyperLink);
            GridViewDetailRowTemplateContainer container = link.NamingContainer as GridViewDetailRowTemplateContainer;

            var licenca = Singleton<LicencaTransporteBLL>.Instance.SelectByKey(int.Parse(gvLicencas.GetRowValues(container.VisibleIndex, "Id").ToString()));
            if (licenca == null)
                return;

            link.ClientEnabled = !(licenca.DataEmissao == null);
            link.ForeColor = licenca.DataEmissao == null ? Color.Gray : System.Drawing.ColorTranslator.FromHtml("#3390E1");
        }

        protected void odsLicencaLancam_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (hfId.Contains("visibleIndex") && hfId.Get("visibleIndex") != null)
                e.InputParameters["idLicenca"] = IdLinhaExpandida();
        }

        protected void gridLancamentoTaxas_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gridLancamentoTaxas.DataBind();
        }

        protected void lbNomeProp_Init(object sender, EventArgs e)
        {
            ASPxLabel link = (sender as ASPxLabel);
            GridViewDetailRowTemplateContainer container = link.NamingContainer as GridViewDetailRowTemplateContainer;

            var licenca = Singleton<LicencaTransporteBLL>.Instance.SelectByKey(int.Parse(gvLicencas.GetRowValues(container.VisibleIndex, "Id").ToString()));
            if (licenca == null)
                return;

            var lbProprietario = link;

            lbProprietario.Text = "Proprietário: " + licenca.NomeProprietario;
        }

        protected void lbMarca_Init(object sender, EventArgs e)
        {
            ASPxLabel link = (sender as ASPxLabel);
            GridViewDetailRowTemplateContainer container = link.NamingContainer as GridViewDetailRowTemplateContainer;

            var licenca = Singleton<LicencaTransporteBLL>.Instance.SelectByKey(int.Parse(gvLicencas.GetRowValues(container.VisibleIndex, "Id").ToString())); 
            if (licenca == null) 
                return;

            var lbMarca = link;

            lbMarca.Text = "Modelo/Marca: " + licenca.Modelo;
        }

        protected void lbRenavam_Init(object sender, EventArgs e)
        {
            ASPxLabel link = (sender as ASPxLabel);
            GridViewDetailRowTemplateContainer container = link.NamingContainer as GridViewDetailRowTemplateContainer;

            var licenca = Singleton<LicencaTransporteBLL>.Instance.SelectByKey(int.Parse(gvLicencas.GetRowValues(container.VisibleIndex, "Id").ToString())); 
            if (licenca == null)
                return;

            var lbRenavam = link;
            lbRenavam.Text = "Renavam: " + licenca.Renavam;
        }

        protected void cbCancelarProc_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {

            if (IdLinhaExpandida() == null || IdLinhaExpandida() == 0)
                return;

            var trans = Singleton<ProcessoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                var licenca = Singleton<LicencaTransporteBLL>.Instance.SelectByKey(IdLinhaExpandida());
                var processo = licenca.Processo;
                var analise = Singleton<VsAnaliseDocumentacaoBLL>.Instance.RetornaAnalisePorProcesso(processo.Id);
                var fiscalizacao = Singleton<VsFiscalizacaoBLL>.Instance.RetornaFiscalizacoesPorProcesso(processo.Id);
                var lancamentos = Singleton<LancamentoSiatuBLL>.Instance.RetornaLancamentosPorProcesso(processo.Id);
                if (analise != null)
                {
                    analise.Aprovado = false;
                    analise.DataConclusao = DateTime.Now;
                    Singleton<VsAnaliseDocumentacaoBLL>.Instance.Update(analise);
                }

                if (fiscalizacao != null)
                {
                    fiscalizacao.DataConclusao = DateTime.Now;
                    fiscalizacao.StatusFiscalizacao = 3;
                    Singleton<VsFiscalizacaoBLL>.Instance.Update(fiscalizacao);
                }

                if (lancamentos != null)
                {
                    foreach (var item in lancamentos)
                    {
                        item.LancamentoSituacao = Singleton<LancamentoSituacaoBLL>.Instance.SelectByKey(2);
                        item.LancamentoSituacaoMotivo = Singleton<LancamentoSituacaoMotivoBLL>.Instance.SelectByKey(4);
                        Singleton<LancamentoSiatuBLL>.Instance.Update(item);
                    }
                }

                if (licenca != null)
                {
                    licenca.Ativo = "N";
                    licenca.LicencaAtual = false;
                    Singleton<LicencaTransporteBLL>.Instance.Update(licenca);
                }
                else
                {
                    trans.Rollback();
                    return;
                }

                trans.Commit();
                Master.MostrarAvisoCallback("Processo cancelado com sucesso.", cbCancelarProc);

            }
            catch (Exception ex)
            {
                LogToken tk = Global.Log(ex);
                Master.MostrarAvisoCallback("Ocorreu um erro ao cancelar o processo. Token: " + tk, cbCancelarProc);
                trans.Rollback();
            }

        }
    }
}