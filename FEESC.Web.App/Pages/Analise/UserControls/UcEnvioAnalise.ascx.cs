using DevExpress.Web;
using FEESC.Componentes.Log.Token;
using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Framework.CDL;
using FEESC.Model.BLL.Fluxo;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Visa;
using NHibernate;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Visa.Pages.Analise.UserControls
{
    public partial class UcEnvioAnalise : System.Web.UI.UserControl
    {
        public VsAnaliseDocSetorCDL analiseSetor { get; set; }
        public ProcessoCDL processo { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void odsFiscalSetor_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            e.InputParameters["idSetor"] = analiseSetor.Setor.Id;
        }

        protected void cbEncFiscSet_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            int userAdd = Singleton<SwFiscFiscalSetorBLL>.Instance.SelectByKey(int.Parse(cbxListaFisc.Value.ToString())).Fiscal.Id;
            bool exist = false;

            for (int i = 0; i < gvListaFiscalSet.VisibleRowCount; i++)
            {
                if (userAdd == int.Parse(gvListaFiscalSet.GetRowValues(i, "Fiscal.Id").ToString()))
                {
                    exist = true;
                }
            }

            if (exist)
            {
                e.Result = "error";
                return;
            }

            var trans = Singleton<VsAlvaraSanitarioAnaliseBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                var idFiscalSetor = Singleton<SwFiscFiscalSetorBLL>.Instance.SelectByKey(int.Parse(cbxListaFisc.Value.ToString()));
                Singleton<VsAnaliseDocFiscalBLL>.Instance.GravarAnaliseDocFiscal(processo.Id, analiseSetor.Setor.Id, idFiscalSetor.Id);

                trans.Commit();
                cbEncFiscSet.JSProperties["cpMensagem"] = "Encaminhado para os fiscais com sucesso.";
            }
            catch (Exception ex)
            {
                LogToken tk = Global.Log(ex);
                trans.Rollback();
                cbEncFiscSet.JSProperties["cpMensagemErro"] = "Ocorreu um problema ao gravar os fiscais. Erro: " + tk;
                e.Result = "fail";
            }
        }

        protected void odsFiscProc_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            e.InputParameters["idAnaliseSetor"] = analiseSetor.Id;
        }

        protected void cbAlteraSetor_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            var trans = Singleton<VsAnaliseDocumentacaoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                var analiseSetorLista = Singleton<VsAnaliseDocSetorBLL>.Instance.RetornaListaPorAnaliseDoc(analiseSetor.AnaliseDocumentacao.Id);
                foreach (var item in analiseSetorLista)
                {
                    var fiscais = Singleton<VsAnaliseDocFiscalBLL>.Instance.RetornaListaPorAnaliseSetor(item.Id);
                    foreach (var fisc in fiscais)
                        Singleton<VsAnaliseDocFiscalBLL>.Instance.Delete(fisc);

                    Singleton<VsVisaLogBLL>.Instance.CriaOperacaoLog(processo, "Alterado o setor da análise de documentação de " + item.Setor.Descricao + " para " + Singleton<SwFiscSetorBLL>.Instance.SelectByKey(Convert.ToInt32(cbxSetoresAnalise.Value)).Descricao, null);
                    item.Setor = Singleton<SwFiscSetorBLL>.Instance.SelectByKey(Convert.ToInt32(cbxSetoresAnalise.Value));
                    Singleton<VsAnaliseDocSetorBLL>.Instance.Update(item);
                }
                trans.Commit();
                cbAlteraSetor.JSProperties["cpMensagem"] = "Setor alterado com sucesso.";
            }
            catch (Exception ex)
            {
                LogToken token = Global.Log(ex);
                trans.Rollback();
                cbAlteraSetor.JSProperties["cpMensagemErro"] = "Ocorreu um erro ao alterar o setor da análise. Erro: " + token;
            }
        }

        protected void cbxListaFisc_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            cbxListaFisc.DataBind();
        }

        protected void cbxSetoresAnalise_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            cbxSetoresAnalise.DataBind();
        }

        protected void gvListaFiscalSet_CustomCallback(object sender, DevExpress.Web.ASPxGridViewCustomCallbackEventArgs e)
        {
            gvListaFiscalSet.DataBind();
        }

        bool EhCoordenador()
        {
            var setor = Singleton<SwFiscSetorBLL>.Instance.RetornaSetoresVisa();
            SisUsuarioCDL user = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
            foreach (var item in setor)
            {
                var resps = Singleton<VsResponsavelSetorBLL>.Instance.RetornaResponsaveisPorSetor(item.Id);
                if (item.Responsavel == user)
                {
                    return true;
                }
                foreach (var resp in resps)
                    if (resp.Responsavel.IdUsuarioSiatu == user.IdUsuarioSiatu)
                    {
                        return true;
                    }
            }
            return false;
        }

        bool EhFiscalDaAnalise()
        {
            SisUsuarioCDL user = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
            FiscalCDL fiscal = Singleton<FiscalBLL>.Instance.RetornaFiscalPorIdUsuario(int.Parse(user.IdUsuarioSiatu));
            var analiseFiscais = Singleton<VsAnaliseDocFiscalBLL>.Instance.RetornaListaPorAnaliseSetor(analiseSetor.Id);
            foreach (var item in analiseFiscais)
            {
                if (item.Fiscal == fiscal)
                    return true;
            }

            return false;
        }

        protected void hlAssumirAnalise_Load(object sender, EventArgs e)
        {
            var link = sender as ASPxHyperLink;
            link.ClientVisible = !EhFiscalDaAnalise() && analiseSetor.DataConclusao == null;
            if (processo != null && analiseSetor != null)
                link.ClientSideEvents.Click = "function(s,e){ AssumirAnaliseAnaliseDetalhes(" + processo.Id + "," + analiseSetor.Id + "); }";
        }

        protected void odsEnvioFiscal_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            e.InputParameters["idSetor"] = analiseSetor.Setor.Id;
        }

        protected void btnEnviaParaOutroFisc_Load(object sender, EventArgs e)
        {
            var button = sender as ASPxButton;
            if (processo != null && analiseSetor != null)
                button.ClientSideEvents.Click = "function(s,e){ EnviarParaOutroFiscalAnaliseDetalhes(" + processo.Id + "," + analiseSetor.Id + ", cbEnvioFiscal.GetValue()); }";

        }

        protected void hlFiscais_Load(object sender, EventArgs e)
        {
            hlFiscais.ClientVisible = EhCoordenador() && analiseSetor.DataConclusao == null;
        }

        protected void hlEnviarParaFiscal_Load(object sender, EventArgs e)
        {
            hlEnviarParaFiscal.ClientVisible = EhFiscalDaAnalise() && analiseSetor.DataConclusao == null;
            hlEnviarParaFiscal.ClientSideEvents.Click = "function (s, e){ VoltarAnaliseParaCoordenador(" + processo.Id + "," + analiseSetor.Id + ");}";
        }

        protected void hlAlterarSetor_Load(object sender, EventArgs e)
        {
            hlAlterarSetor.ClientVisible = EhCoordenador() && analiseSetor.DataConclusao == null;
        }

        protected void hlRetomarAnalise_Load(object sender, EventArgs e)
        {
            hlRetomarAnalise.ClientVisible = (EhCoordenador() || EhFiscalDaAnalise()) && analiseSetor.DataConclusao != null;
            hlRetomarAnalise.ClientSideEvents.Click = "function(s, e){ RetomarAnaliseDocAnaliseDetalhes(" + processo.Id + "," + analiseSetor.Id + ");}";
        }

        protected void cbSalvarFiscais_Callback(object source, CallbackEventArgs e)
        {
            ITransaction trans = Singleton<VsAnaliseDocFiscalBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                var listaIdsFiscais = cblListaFiscais.SelectedValues;
                IList<VsAnaliseDocFiscalCDL> fiscaisAnalise = Singleton<VsAnaliseDocFiscalBLL>.Instance.RetornaListaPorAnaliseSetor(analiseSetor.Id);
                List<int> idsFiscais = new List<int>();

                foreach (var fiscal in fiscaisAnalise)
                    idsFiscais.Add(fiscal.Fiscal.Id);


                if (idsFiscais.Count > 0)
                {
                    for (int j = 0; j < listaIdsFiscais.Count; j++)
                        if (!idsFiscais.Contains(Convert.ToInt32(listaIdsFiscais[j])))
                        {
                            var fiscalAnaliseSetor = new VsAnaliseDocFiscalCDL();
                            fiscalAnaliseSetor.AnaliseDocSetor = analiseSetor;
                            fiscalAnaliseSetor.DataEnvio = DateTime.Now;
                            fiscalAnaliseSetor.Fiscal = Singleton<FiscalBLL>.Instance.SelectByKey(Convert.ToInt32(listaIdsFiscais[j]));
                            Singleton<VsAnaliseDocFiscalBLL>.Instance.Insert(fiscalAnaliseSetor);
                            Singleton<VsVisaLogBLL>.Instance.CriaOperacaoLog(processo, "Enviada a análise de documentação do processo " + processo.ToString() + " para o(a) fiscal " + fiscalAnaliseSetor.Fiscal.Usuario.Nome, null);
                        }

                    foreach (var fisc in fiscaisAnalise)
                        if (!listaIdsFiscais.Contains(fisc.Fiscal.Id))
                        {
                            Singleton<VsAnaliseDocFiscalBLL>.Instance.Delete(fisc);
                            Singleton<VsVisaLogBLL>.Instance.CriaOperacaoLog(processo, "Retirado da análise de documentação do processo " + processo.ToString() + " o(a) fiscal " + fisc.Fiscal.Usuario.Nome, null);
                        }
                }
                else
                {
                    for (int i = 0; i < listaIdsFiscais.Count; i++)
                    {
                        var fiscalAnaliseSetor = new VsAnaliseDocFiscalCDL();
                        fiscalAnaliseSetor.AnaliseDocSetor = analiseSetor;
                        fiscalAnaliseSetor.DataEnvio = DateTime.Now;
                        fiscalAnaliseSetor.Fiscal = Singleton<FiscalBLL>.Instance.SelectByKey(Convert.ToInt32(listaIdsFiscais[i]));
                        Singleton<VsAnaliseDocFiscalBLL>.Instance.Insert(fiscalAnaliseSetor);
                        Singleton<VsVisaLogBLL>.Instance.CriaOperacaoLog(processo, "Enviada a análise de documentação do processo " + processo.ToString() + " para o(a) fiscal " + fiscalAnaliseSetor.Fiscal.Usuario.Nome, null);
                    }
                }

                trans.Commit();
                cbSalvarFiscais.JSProperties["cpMensagem"] = "Fiscais alterados com sucesso.";
            }
            catch (Exception ex)
            {
                LogToken token = Global.Log(ex);
                trans.Rollback();
                cbSalvarFiscais.JSProperties["cpMensagemErro"] = "Ocorreu um erro ao alterar os fiscais da análise. Erro: " + token;
            }
        }

        protected void cbpAtulizaFiscais_Callback(object sender, CallbackEventArgsBase e)
        {
            var callbackId = Page.Request.Params["__CALLBACKID"];
            var eventTarget = Page.Request.Params["__EVENTTARGET"];

            var EhCallbackNoGrid = !string.IsNullOrEmpty(callbackId) && callbackId.Contains("$cbSalvarFiscais");
            if (EhCallbackNoGrid)
                return;

            IList<VsAnaliseDocFiscalCDL> fiscaisAnalise = Singleton<VsAnaliseDocFiscalBLL>.Instance.RetornaListaPorAnaliseSetor(analiseSetor.Id);
            cblListaFiscais.UnselectAll();

            foreach (var fisc in fiscaisAnalise)
                for (int i = 0; i < cblListaFiscais.Items.Count; i++)
                    if (fisc.Fiscal.Id.Equals(Convert.ToInt32(cblListaFiscais.Items[i].Value)))
                        cblListaFiscais.Items[i].Selected = true;
        }
    }
}