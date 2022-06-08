using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Visa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using UCrypt.vb.ClassUCrypt;

namespace Visa.Pages.FiscalizacaoProcesso
{
    public partial class FiscalizacaoDetalhes : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        ProcessoCDL retornaProcesso()
        {
            if (String.IsNullOrEmpty(Request.Params["idProcesso"].ToString()))
                return null;

            var idProcesso = Singleton<ClassUCrypt>.Instance.Decrypt(Request.Params["idProcesso"].ToString());
            return Singleton<ProcessoBLL>.Instance.SelectByKey(Convert.ToInt32(idProcesso));
        }

        VsFiscalizacaoSetorCDL retornaFiscalizacaoSetor()
        {
            if (String.IsNullOrEmpty(Request.Params["idFiscalizacaoSetor"].ToString()))
                return null;

            var idFiscalizacaoSetor = Singleton<ClassUCrypt>.Instance.Decrypt(Request.Params["idFiscalizacaoSetor"].ToString());
            return Singleton<VsFiscalizacaoSetorBLL>.Instance.SelectByKey(Convert.ToInt32(idFiscalizacaoSetor));
        }

        protected void cbConteudoPag_Init(object sender, EventArgs e)
        {
            var proc = retornaProcesso();
            var tipoProc = Singleton<TipoProcessoBLL>.Instance.RetornaTipoProcessoPorNumeroEExercicioDoProcesso(proc.Numero, proc.Exercicio);
            var fiscSetor = retornaFiscalizacaoSetor();

            UcFiscalizacoesSetores.fiscalizacao = fiscSetor.Fiscalizacao;
            UcDadosProcesso.processo = proc;
            UcAtosFiscalizacao.processo = proc;
            UcAtosFiscalizacao.tipoProcesso = tipoProc;
            UcFiscalizacaoOcorrencias.fiscalizacao = fiscSetor.Fiscalizacao;
            UcFiscalizacaoOcorrencias.fiscSetor = fiscSetor;
            UcFiscalizacaoOcorrencias.tipoProc = tipoProc;
            UcFiscDocs.processo = proc;
            UcArquivoProcesso.Processo = proc;
            UcLogProcesso.IdProcesso = proc.Id;
            UcDadosContato.processo = proc;
            UcResponsaveisTec.processo = proc;
            UcResponsaveisTec.tipoProcesso = tipoProc;
            UcResponsaveisTec.alvara = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(proc.Id);
            UcLancamentos.processo = proc;

        }

        protected void cbConteudoPag_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            UcFiscalizacaoOcorrencias.AtualizarComponentes();
            UcFiscalizacoesSetores.AtualizarComponentes();
            UcResponsaveisTec.AtualizaComponentes();
            UcAtosFiscalizacao.AtualizaComponentes();
        }
    }
}