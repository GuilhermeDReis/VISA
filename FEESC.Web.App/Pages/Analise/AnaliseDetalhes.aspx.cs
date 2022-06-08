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

namespace Visa.Pages.Analise
{
    public partial class AnaliseDetalhes : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            //var proc = retornaProcesso();
            //var tipoProc = Singleton<TipoProcessoBLL>.Instance.RetornaTipoProcessoPorNumeroEExercicioDoProcesso(proc.Numero, proc.Exercicio);
            //var analise = retornaAnalise(); 

            //UcDadosProcesso.processo = proc;

            //UcAtos.processo = proc;
            //UcAtos.tipoProcesso = tipoProc;

            //UcDocumentosProcesso.processo = proc;
            //UcDocumentosProcesso.analiseSetor = analise;

            //UcEnvioAnalise.processo = proc;
            //UcEnvioAnalise.analiseSetor = analise;

            //UcGridAnaliseSetor.processo = proc;

            //UcImprimirCapaProcesso.processo = proc;

            //UcResponsaveisTec.processo = proc;
            //UcResponsaveisTec.tipoProcesso = tipoProc;
            //UcResponsaveisTec.alvara = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(proc.Id);

        }

        ProcessoCDL retornaProcesso()
        {
            if (String.IsNullOrEmpty(Request.Params["idProcesso"].ToString()))
                return null;

            var idProcesso = Singleton<ClassUCrypt>.Instance.Decrypt(Request.Params["idProcesso"].ToString());
            return Singleton<ProcessoBLL>.Instance.SelectByKey(Convert.ToInt32(idProcesso));
        }

        VsAnaliseDocSetorCDL retornaAnalise()
        {
            if (String.IsNullOrEmpty(Request.Params["idAnaliseSetor"].ToString()))
                return null;

            var idAnaliseSetor = Singleton<ClassUCrypt>.Instance.Decrypt(Request.Params["idAnaliseSetor"].ToString());
            return Singleton<VsAnaliseDocSetorBLL>.Instance.SelectByKey(Convert.ToInt32(idAnaliseSetor));
        }

        protected void cbConteudoPag_Init(object sender, EventArgs e)
        {
            var proc = retornaProcesso();
            var tipoProc = Singleton<TipoProcessoBLL>.Instance.RetornaTipoProcessoPorIdProcesso(proc.Id);
            var analise = retornaAnalise();

            UcDadosProcesso.processo = proc;

            UcAtos.processo = proc;
            UcAtos.tipoProcesso = tipoProc;

            UcDocumentosProcesso.processo = proc;
            UcDocumentosProcesso.analiseSetor = analise;

            UcLogProcesso.IdProcesso = proc.Id;
            UcLogProcesso.Processo = proc;

            UcGridAnaliseSetor.processo = proc;
            UcArquivoProcesso.Processo = proc;

            UcResponsaveisTec.processo = proc;
            UcResponsaveisTec.tipoProcesso = tipoProc;
            UcResponsaveisTec.alvara = Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(proc.Id);
        }

        protected void cbConteudoPag_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            UcAtos.AtualizaComponentes();
            UcDocumentosProcesso.AtualizaComponentes();
            UcGridAnaliseSetor.AtualizaComponentes();
            UcResponsaveisTec.AtualizaComponentes();
        }
    }
}