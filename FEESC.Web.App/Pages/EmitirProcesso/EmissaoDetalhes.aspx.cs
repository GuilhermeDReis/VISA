using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Visa;
using System;
using System.Linq;
using UCrypt.vb.ClassUCrypt;

namespace Visa.Pages.EmitirProcesso
{
    public partial class EmissaoDetalhes : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        { }

        ProcessoCDL retornaProcesso()
        {
            if (String.IsNullOrEmpty(Request.Params["idProcesso"].ToString()))
                return null;

            var idProcesso = Singleton<ClassUCrypt>.Instance.Decrypt(Request.Params["idProcesso"].ToString());
            return Singleton<ProcessoBLL>.Instance.SelectByKey(Convert.ToInt32(idProcesso));
        }

        protected void cbConteudoPag_Init(object sender, EventArgs e)
        {
            var proc = retornaProcesso();
            var tipoProc = Singleton<TipoProcessoBLL>.Instance.RetornaTipoProcessoPorNumeroEExercicioDoProcesso(proc.Numero, proc.Exercicio);
            var fiscalizacoes =  Singleton<VsFiscalizacaoBLL>.Instance.RetornaFiscPorProcStatusFisc(proc.Id, 1);
            var usuarioLogado = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();

            UcDadosProcesso.processo = proc;
            UcDadosProcesso.tipoProcesso = tipoProc;
            UcAtos.processo = proc;
            UcAtos.tipoProcesso = tipoProc;
            UcLancamentosProcesso.processo = proc; 
            UcLancamentosProcesso.tipoProcesso = tipoProc;
            UcLancamentosProcesso.UsuarioLogado = usuarioLogado;
            if (fiscalizacoes.Any())
            {
                UcAnaliseParecer.fiscalizacao = fiscalizacoes.OrderByDescending(x => x.Id).First();
                UcResumoProcesso.Fiscalizacao = fiscalizacoes.OrderByDescending(x => x.Id).First();
            }
            UcAnaliseParecer.tipoProcesso = tipoProc;
            UcResumoProcesso.processo = proc;
            UcResumoProcesso.tipoProcesso = tipoProc;
            UcArquivoProcesso.Processo = proc;
            UcArquivoProcesso.UsuarioLogado = usuarioLogado;
            UcLogProcesso.IdProcesso = proc.Id;
            UcLogProcesso.Processo = proc;
            UcRespTecAdm.Processo = proc;
            UcRespTecAdm.TipoProcesso = tipoProc;

            AlvaraSanitarioCDL alvara = null;

            if (tipoProc.Id.Equals(42))
            {
                var baixaRt = Singleton<VsAlvaraSanitBaixaRtBLL>.Instance.RetornaAlvaraBaixaRT(proc.Id);
                if (baixaRt != null)
                {
                    alvara = baixaRt.AlvaraSanitario;
                    UcRespTecAdm.AlvaraSanitario = baixaRt.AlvaraSanitario;
                }
                else
                {
                    var alvaraBaixaRt = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(proc.Id);
                    alvara = alvaraBaixaRt;
                    UcRespTecAdm.AlvaraSanitario = alvaraBaixaRt;
                }
            }
            else if (tipoProc.Id.Equals(10))
            {
                var incRt = Singleton<VsAlvaraSanitIncRtBLL>.Instance.RetornaAlvaraInclusaoRT(proc.Id);
                if (incRt != null)
                {
                    alvara = incRt.AlvaraSanitario;
                    UcRespTecAdm.AlvaraSanitario = incRt.AlvaraSanitario;
                }
                else
                {
                    var alvaraIncRt = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(proc.Id);
                    alvara = alvaraIncRt;
                    UcRespTecAdm.AlvaraSanitario = alvaraIncRt;
                }
            }
            else if (tipoProc.Id.Equals(123))
            {
                UcSegundaViaAlvara.SegundaVia = Singleton<VsSolicitacaoSegundaViaBLL>.Instance.RetornaItemPorIdProcesso(proc.Id);
            }
            else
            {
                alvara = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(proc.Id);
                UcRespTecAdm.AlvaraSanitario = alvara;
            }

            UcResumoProcesso.AlvaraSanitario = alvara;
            UcAnaliseParecer.AlvaraSanitario = alvara;
            UcDadosProcesso.AlvaraSanitario = alvara;
            UcAtos.AlvaraSanitario = alvara;
            UcLancamentosProcesso.AlvaraSanitario = alvara;

            UcLancamentosProcesso.UserControlGerarLancamentos.Alvara = alvara;

            if (tipoProc.Id.Equals(3))
            {
                var alv = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(proc.Id);
                UcDadosAlvaraAnterior.AlvaraSanitarioAnterior = alv.AlvaraSanitarioAnterior != null ? alv.AlvaraSanitarioAnterior : null;
                UcDadosAlvaraAnterior.AlvaraSanitarioAnterior = alvara.AlvaraSanitarioAnterior != null ? alvara.AlvaraSanitarioAnterior : null;
            }
            else if (tipoProc.Id.Equals(29))
            {
                var lic = Singleton<LicencaTransporteBLL>.Instance.RetornaLicencaTransportePorProcesso(proc.Id);
                UcLancamentosProcesso.UserControlGerarLancamentos.LicencaTransporte = lic;
                UcDadosAlvaraAnterior.LicencaAnterior = lic.LicencaAnterior;
                UcResumoProcesso.LicencaTransporte = lic;
                UcAnaliseParecer.LicencaTransporte = lic;
                UcDadosProcesso.LicencaTransporte = lic;
                UcAtos.LicencaTransporte = lic;
            }
            else
                UcDadosAlvaraAnterior.AlvaraSanitarioAnterior = null;
        }

        protected void cbConteudoPag_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            UcAnaliseParecer.AtualizarComponentes();
            UcLancamentosProcesso.AtualizarComponentes();
            UcAtos.AtualizaComponentes();
        }
    }
}