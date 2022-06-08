using FEESC.Componentes.Log.Token;
using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Framework.CDL;
using FEESC.Model.BLL.Fluxo;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Visa;
using NHibernate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Visa.Pages.FiscalizacaoProcesso.UserControls
{
    public partial class UcFiscaisFiscalizacao : System.Web.UI.UserControl
    {
        public VsFiscalizacaoSetorCDL fiscSetor { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {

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

        bool EhFiscalDaFiscalizacaoSetor()
        {
            SisUsuarioCDL user = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
            FiscalCDL fiscal = Singleton<FiscalBLL>.Instance.RetornaFiscalPorIdUsuario(int.Parse(user.IdUsuarioSiatu));
            var fiscFiscaisSetor = Singleton<FiscalizacaoFiscalBLL>.Instance.SelectFiscaisPorFiscSetor(fiscSetor.Id);
            foreach (var item in fiscFiscaisSetor)
            {
                if (item.Fiscal == fiscal)
                    return true;
            }

            return false;
        }

        protected void cbpFiscaisFiscalizacao_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            cblListaFiscais.DataBind();
            btnSalvarFiscais.ClientVisible = false;
            btnCancelarFiscais.ClientVisible = false;
        }

        protected void odsFiscaisPorSetor_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            e.InputParameters["idSetor"] = fiscSetor.Setor.Id;
        }

        protected void cblListaFiscais_DataBound(object sender, EventArgs e)
        {
            IList<FiscalizacaoFiscalCDL> fiscaisFiscalizacao = Singleton<FiscalizacaoFiscalBLL>.Instance.SelectFiscaisPorFiscSetor(fiscSetor.Id);
            cblListaFiscais.UnselectAll();

            foreach (var fisc in fiscaisFiscalizacao)
                for (int i = 0; i < cblListaFiscais.Items.Count; i++)
                    if (fisc.Fiscal.Id.Equals(Convert.ToInt32(cblListaFiscais.Items[i].Value)))
                        cblListaFiscais.Items[i].Selected = true;
        }

        //TODO:###Colocar este método num serviceProject ou webApi
        //TODO:###separar regra de negocio da tela
        protected void cbSalvarFiscais_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            ITransaction trans = Singleton<VsAnaliseDocFiscalBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                var listaIdsFiscais = cblListaFiscais.SelectedValues;
                IList<FiscalizacaoFiscalCDL> fiscaisAnalise = Singleton<FiscalizacaoFiscalBLL>.Instance.SelectFiscaisPorFiscSetor(fiscSetor.Id);
                List<int> idsFiscais = new List<int>();

                foreach (var fiscal in fiscaisAnalise)
                    idsFiscais.Add(fiscal.Fiscal.Id);

                if (idsFiscais.Count > 0)
                {
                    for (int j = 0; j < listaIdsFiscais.Count; j++)
                        if (!idsFiscais.Contains(Convert.ToInt32(listaIdsFiscais[j])))
                        {
                            var fiscalAnaliseSetor = new FiscalizacaoFiscalCDL();
                            fiscalAnaliseSetor.FiscalizacaoSetor = fiscSetor;
                            fiscalAnaliseSetor.DataEnvioFiscal = DateTime.Now;
                            fiscalAnaliseSetor.Fiscal = Singleton<FiscalBLL>.Instance.SelectByKey(Convert.ToInt32(listaIdsFiscais[j]));
                            Singleton<FiscalizacaoFiscalBLL>.Instance.Insert(fiscalAnaliseSetor);
                        }

                    foreach (var fisc in fiscaisAnalise)
                        if (!listaIdsFiscais.Contains(fisc.Fiscal.Id))
                        {
                            Singleton<FiscalizacaoFiscalBLL>.Instance.Delete(fisc);
                        }
                }
                else
                {
                    for (int i = 0; i < listaIdsFiscais.Count; i++)
                    {
                        var fiscalAnaliseSetor = new FiscalizacaoFiscalCDL();
                        fiscalAnaliseSetor.FiscalizacaoSetor = fiscSetor;
                        fiscalAnaliseSetor.DataEnvioFiscal = DateTime.Now;
                        fiscalAnaliseSetor.Fiscal = Singleton<FiscalBLL>.Instance.SelectByKey(Convert.ToInt32(listaIdsFiscais[i]));
                        Singleton<FiscalizacaoFiscalBLL>.Instance.Insert(fiscalAnaliseSetor);
                    }
                }

                if (listaIdsFiscais.Count > 0)
                {
                    if (fiscSetor.Status.Equals(StatusFisc.AguardandoEnvioParaFiscal))
                        fiscSetor.Status = StatusFisc.EnviadoParaOFiscal;

                    Singleton<VsVisaLogBLL>.Instance.CriaOperacaoLog(fiscSetor.Fiscalizacao.Processo, "Fiscalização do processo " + fiscSetor.Fiscalizacao.Processo.ToString() + " foi enviada para fiscais.", null);
                }
                else if (fiscSetor.Status.Equals(StatusFisc.EnviadoParaOFiscal))
                {
                    fiscSetor.Status = StatusFisc.AguardandoEnvioParaFiscal;
                    Singleton<VsVisaLogBLL>.Instance.CriaOperacaoLog(fiscSetor.Fiscalizacao.Processo, "Fiscalização do processo " + fiscSetor.Fiscalizacao.Processo.ToString() + " voltou para aguardando envio para fiscais.", null);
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

        protected void hlEnvioParaFiscais_Load(object sender, EventArgs e)
        {
            hlEnvioParaFiscais.ClientVisible = (fiscSetor.Status == StatusFisc.AguardandoEnvioParaFiscal || fiscSetor.Status == StatusFisc.EnviadoParaOFiscal) && (EhCoordenador() || EhFiscalDaFiscalizacaoSetor());
        }

    }
}