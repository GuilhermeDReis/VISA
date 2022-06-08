using DevExpress.Web;
using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Visa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using UCrypt.vb.ClassUCrypt;

namespace Visa.Pages.Administrativo
{
    public partial class ImposicaoDePenalidade : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void cbpImposicao_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            if (String.IsNullOrEmpty(tbProcesso.Text) || !tbProcesso.Text.Contains('/'))
            {
                LimparCampos();
                Master.ApresentarAvisoCallback("Processo inválido. Digite um processo válido no formato número/exercício.", cbpImposicao);
                return;
            }
            var proc = tbProcesso.Text.Split('/');
            int teste;
            if(String.IsNullOrEmpty(proc[0]) || String.IsNullOrEmpty(proc[1]) || !Int32.TryParse(proc[0], out teste) || !Int32.TryParse(proc[1],out teste))
            {
                LimparCampos();
                Master.ApresentarAvisoCallback("Processo inválido. Digite um processo válido no formato número/exercício.", cbpImposicao);
                return;
            }

            var procExist = Singleton<ProcessoBLL>.Instance.RetornaProcessoDeAutoImpVisaPorExercENum(Convert.ToInt32(proc[0]), Convert.ToInt32(proc[1]));
            if(procExist != null)
            {
                Master.ApresentarAvisoCallback("Já existe um auto para este processo.", cbpImposicao);
                return;
            }
            var processoErp = Singleton<ProcessoBLL>.Instance.RetornaPASPorNumeroEExercicio(Convert.ToInt32(proc[0]), Convert.ToInt32(proc[1]));
            if (processoErp == null)
            {
                Master.ApresentarAvisoCallback("Processo não encontrado.", cbpImposicao);
                return;
            }
            //var processo = Singleton<ProcessoBLL>.Instance.SelectByKey(Convert.ToInt32(processoErp["ID_PROCESSO"]));
            var processo = Singleton<ProcessoBLL>.Instance.RetornaProcessoPorChaveUnica(Convert.ToInt32(processoErp["CHAVE_UNICA"]));
            var pessoa = Singleton<PessoaBLL>.Instance.SelectByKey(processo.IdPessoa);//Convert.ToInt32(processoErp["ID_PESSOA"]));
            glTipoPenalidade.Value = 15;
            cbFiscal.Value = 116;
            dtData.Value = DateTime.Now;
            lbNome.Text = pessoa.Nome;
            lbCmc.Text = pessoa.Cmc != null ? pessoa.Cmc.ToString() : "";
            lbCpfCnpj.Text = pessoa.CpfCnpj.Length == 11 ? string.Format(@"{0:000\.000\.000\-00}", long.Parse(pessoa.CpfCnpj.ToString())) : string.Format(@"{0:00\.000\.000\/0000\-00}", long.Parse(pessoa.CpfCnpj.ToString()));
            lbEndereco.Text = Singleton<PessoaBLL>.Instance.MontaEndereco(pessoa);
        }

        void LimparCampos()
        {
            lbNome.Text = string.Empty;
            lbCmc.Text = string.Empty;
            lbCpfCnpj.Text = string.Empty;
            lbEndereco.Text = string.Empty;
            tbNumAuto.Text = string.Empty;
            glDispLegal.Value = null;
            glTipoPenalidade.Value = null;
            memoDesc.Text = string.Empty;
            cbFiscal.SelectedIndex = -1;
            dtData.Value = null;
        }

        protected void glDispLegal_Load(object sender, EventArgs e)
        {
            (sender as ASPxGridLookup).GridView.Width = 500;
        }

        protected void glTipoPenalidade_Load(object sender, EventArgs e)
        {
            (sender as ASPxGridLookup).GridView.Width = 500;
        }

        protected void cbGravaImp_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            var trans = Singleton<ProcessoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                var proc = tbProcesso.Text.Split('/');
                var processoErp = Singleton<ProcessoBLL>.Instance.RetornaPASPorNumeroEExercicio(Convert.ToInt32(proc[0]), Convert.ToInt32(proc[1]));
                var processo = Singleton<ProcessoBLL>.Instance.RetornaProcessoPorChaveUnica(Convert.ToInt32(processoErp["CHAVE_UNICA"]));
                var pessoa = Singleton<PessoaBLL>.Instance.SelectByKey(processo.IdPessoa);
                if(Singleton<VsAutoImposicaoPenalidadeBLL>.Instance.RetornaAutoPorIdProcessoAdm(processo.Id) != null)
                {
                    cbGravaImp.JSProperties["cpNewWindowUrl"] = null;
                    Master.ApresentarAvisoCallback("Já existe um auto para este processo.", cbGravaImp);
                    trans.Rollback();
                    return;
                }
                var imposicao = new VsAutoImposicaoPenalidadeCDL();
                imposicao.Data = Convert.ToDateTime(dtData.Value);
                imposicao.Descricao = memoDesc.Text;
                imposicao.Ativo = true;
                imposicao.DispositivoLegal = Singleton<FiscalizDispositivoLegalBLL>.Instance.SelectByKey(Convert.ToInt32(glDispLegal.Value));
                imposicao.NumeroAutoInfracao = tbNumAuto.Text;
                imposicao.PenalidadeTipo = Singleton<PenalidadeTipoBLL>.Instance.SelectByKey(Convert.ToInt32(glTipoPenalidade.Value));
                imposicao.Pessoa = pessoa;
                imposicao.ProcessoAdministrativo = processo;
                imposicao.Multa = null;
                imposicao.FiscalCiencia = Singleton<FiscalBLL>.Instance.SelectByKey(Convert.ToInt32(cbFiscal.Value));
                Singleton<VsAutoImposicaoPenalidadeBLL>.Instance.Insert(imposicao);
                trans.Commit();

                Master.ApresentarAvisoCallback("Auto de imposição criado com sucesso.", cbGravaImp);

                if (imposicao.PenalidadeTipo.Id == 15 && imposicao.Multa == null)
                    cbGravaImp.JSProperties["cpNewWindowUrl"] = Singleton<ClassUCrypt>.Instance.Encrypt(processo.Id.ToString());
                else
                    cbGravaImp.JSProperties["cpNewWindowUrl"] = null;
            }
            catch (Exception ex)
            {
                var token = Global.Log(ex);
                Master.ApresentarAvisoCallback("Ocorreu um erro na gravação do auto. Erro: " + token, cbGravaImp);
                trans.Rollback();
            }
        }
    }
}