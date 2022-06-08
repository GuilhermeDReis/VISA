using FEESC.Componentes.Log.Token;
using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Framework.BLL.WSEmail;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Visa;
using NHibernate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using UCrypt.vb.ClassUCrypt;

namespace Visa.Pages.EmitirProcesso.UserControl
{
    public partial class UcGerarLancamentos : System.Web.UI.UserControl
    {
        private string sessionProc = "_PROCESSO_GERAR_LANC";
        private string sessionTpProc = "_TIPO_PROCESSO_GERAR_LANC";
        public TipoProcessoCDL tipoProcesso
        {
            get
            {
                return Session[sessionTpProc] as TipoProcessoCDL;
            }
            set
            {
                Session[sessionTpProc] = value;
            }
        }
        public ProcessoCDL processo
        {
            get
            {
                return Session[sessionProc] as ProcessoCDL;
            }
            set
            {
                Session[sessionProc] = value;
            }
        }

        public AlvaraSanitarioCDL Alvara { get; set; }
        public LicencaTransporteCDL LicencaTransporte { get; set; }

        ProcessoCDL retornaProcesso()
        {
            if (String.IsNullOrEmpty(Request.Params["idProcesso"].ToString()))
                return null;

            var idProcesso = Singleton<ClassUCrypt>.Instance.Decrypt(Request.Params["idProcesso"].ToString());
            return Singleton<ProcessoBLL>.Instance.SelectByKey(Convert.ToInt32(idProcesso));
        }

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void gvGeraLancAto_CustomCallback(object sender, DevExpress.Web.ASPxGridViewCustomCallbackEventArgs e)
        {
            gvGeraLancAto.DataBind();
        }

        protected void odsAtosGeraLanc_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            var proc = retornaProcesso();
            var tipoProc = Singleton<TipoProcessoBLL>.Instance.RetornaTipoProcessoPorNumeroEExercicioDoProcesso(proc.Numero, proc.Exercicio);

            e.InputParameters["tipoProcesso"] = tipoProc;
            e.InputParameters["processo"] = proc;
        }

        protected void cbGerarLancamento_Callback1(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            ITransaction trans = Singleton<ProcessoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                var gerarLancListaAtos = gvGeraLancAto.GetSelectedFieldValues("Valor", "Quantidade");
                int gerarLancExercicioLanc = Convert.ToInt32(seExercicioLancamentoGerar.Value);
                //TipoProcessoCDL gerarLancTipoProcesso = Singleton<TipoProcessoBLL>.Instance.RetornaTipoProcessoPorNumeroEExercicioDoProcesso(processo.Numero, processo.Exercicio);
                //int idLancamento = 0;
                double valorTotal = 0;

                foreach (object[] item in gerarLancListaAtos)
                {
                    int qtd = Convert.ToInt32(item[1]);
                    if (qtd < 1)
                        qtd = 1;

                    valorTotal += Convert.ToDouble(item[0]) * qtd;
                }

                if (valorTotal > 0)
                {
                    DateTime dataVenc = new DateTime();
                    var dataPet = Convert.ToDateTime(processo.DataAbertura);
                    dataVenc = dataVenc.AddMonths(dataPet.Month);
                    dataVenc = dataVenc.AddDays(dataPet.Day);
                    dataVenc = dataVenc.AddYears(Convert.ToInt32(gerarLancExercicioLanc));
                    if (Convert.ToInt32(gerarLancExercicioLanc) == DateTime.Now.Year)
                        dataVenc = dataVenc.AddDays(30);

                    var nomeTipoProcesso = Singleton<TipoProcessoBLL>.Instance.RetornaNomeDoTipoProcessoPorNumeroEExercicioDoProcesso(processo.Numero, processo.Exercicio);

                    Singleton<LancamentoVisaBLL>.Instance.GeraLancamentoProcessoVisaNovo(
                            valorTotal,
                            nomeTipoProcesso,
                            processo,
                            dataVenc,
                            string.Format("Lançamento referente ao processo {0}/{1} - {2}", processo.Numero, DateTime.Now.Year, nomeTipoProcesso),
                            gerarLancExercicioLanc,
                            trans, false  ////ALTERADA REGRA DE COBRANÇA DE MULTAS E JUROS DE ACORDO COM CHAMADO 1050
                        );

                    Alvara = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(processo.Id);
                    LicencaTransporte = Singleton<LicencaTransporteBLL>.Instance.RetornaLicencaTransportePorProcesso(processo.Id);


                    var emailRequerente = Alvara != null ? Alvara.EmailRequerente : LicencaTransporte.EmailRequerente;
                    var emailSolicitante = Alvara != null ? Alvara.EmailSolicitante : LicencaTransporte.EmailSolicitante;

                    Singleton<VsVisaLogBLL>.Instance.CriaOperacaoLog(processo, "Gerado lancamento", "Lançamento referente ao processo " + processo.ToString());

                    var usuarioLogado = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();

                    cbGerarLancamento.JSProperties["cpMensagem"] = "Criado o lançamento com sucesso.";

                    var isento = Singleton<LancamentoBLL>.Instance.IsentarLancamentos(Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(processo.IdPessoa), processo, Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado(), trans);
                    if (!isento && (!string.IsNullOrEmpty(emailRequerente) || !string.IsNullOrEmpty(emailSolicitante)))
                        Singleton<RotinasEnvioEmailVISA>.Instance.EnviaEmailLancamentosPendentesProcesso(processo, emailRequerente, emailSolicitante, nomeTipoProcesso, usuarioLogado.Id, trans);

                    trans.Commit();
                }
            }
            catch (Exception ex)
            {
                LogToken token = Global.Log(ex);
                trans.Rollback();
                cbGerarLancamento.JSProperties["cpMensagem"] = "Ocorreu um erro ao realizar a ação. Erro: " + token;
            }
        }

        protected void hlGerarLancamento_Load(object sender, EventArgs e)
        {
            hlGerarLancamento.ClientVisible = tipoProcesso != null && (tipoProcesso.Id == 2 || tipoProcesso.Id == 3 || tipoProcesso.Id == 7 || tipoProcesso.Id == 21 || tipoProcesso.Id == 12 || tipoProcesso.Id == 29);
        }
    }
}