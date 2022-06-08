using FEESC.Componentes.Log.Token;
using FEESC.Framework;
using FEESC.Model.BLL.Fluxo;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Visa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Visa.Pages.FiscalizacaoProcesso.UserControls
{
    public partial class UcAlterarSetorFisc : System.Web.UI.UserControl
    {
        public VsFiscalizacaoSetorCDL fiscSetor { get; set; }
        public ProcessoCDL processo { get; set; }


        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void cbAlteraSetor_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            var trans = Singleton<VsFiscalizacaoSetorBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                Singleton<VsVisaLogBLL>.Instance.CriaOperacaoLog(processo, "Alterado o setor da fiscalização de " + fiscSetor.Setor.Descricao + " para " + Singleton<SwFiscSetorBLL>.Instance.SelectByKey(Convert.ToInt32(cbxSetoresAnalise.Value)).Descricao, null);
                fiscSetor.Setor = Singleton<SwFiscSetorBLL>.Instance.SelectByKey(Convert.ToInt32(cbxSetoresAnalise.Value));
                Singleton<VsFiscalizacaoSetorBLL>.Instance.Update(fiscSetor);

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

        protected void cbxSetoresAnalise_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            cbxSetoresAnalise.DataBind();
        }
    }
}