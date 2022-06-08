using DevExpress.Web;
using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Framework.CDL;
using FEESC.Model.BLL.Fluxo;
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

namespace Visa.Pages.Analise
{
    public partial class Analises : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            FsqlAnalises.SelectCommand = MontaSql();
        }

        string MontaSql()
        {
            if (rblAnalisesFisc.Value == null)
                return "";

            List<AtoCDL> atos = new List<AtoCDL>();
            string[] a = tkAtos.Value.ToString().Split(';');
            foreach (var ato in a)
            {
                if (!String.IsNullOrEmpty(ato))
                    atos.Add(Singleton<AtoBLL>.Instance.SelectByKey(int.Parse(ato.ToString())));
            }

            string atoLicenca = "";
            string atoAlvara = "";

            if (atos != null && atos.Any())
            {
                string atosSql = @" and exists(select * from vs_alvara_sanitario_ato ats 
                               where ats.id_alvara_sanitario = vas.id
                               and (";
                foreach (var ato in atos)
                {
                    if (atosSql.ToCharArray()[atosSql.Length - 1] == '(')
                        atosSql += "ats.id_ato = " + ato.Id;
                    else
                        atosSql += "or ats.id_ato = " + ato.Id;
                }

                atosSql += "))";
                atoAlvara = atosSql;
            }

            if (atos != null && atos.Any())
            {
                string atosSql = @" and exists(select * from vs_licenca_transporte_ato ats 
                               where ats.id_licenca_transporte  = vas.id
                               and (";
                foreach (var ato in atos)
                {
                    if (atosSql.ToCharArray()[atosSql.Length - 1] == '(')
                        atosSql += "ats.id_ato = " + ato.Id;
                    else
                        atosSql += "or ats.id_ato = " + ato.Id;
                }

                atosSql += "))";
                atoLicenca = atosSql;
            }

            string where = @" where vad.data_conclusao is null
                              and vads.id_setor = " + cbxSetores.Value;

            where += (int)rblAnalisesFisc.Value == 1 ? 
                @"  and not exists (select vadf.*
                      from vs_analise_doc_fiscal vadf
                     where vadf.id_analise_doc_setor = vads.id)" :
                @"  and exists (select vadf.*
                      from vs_analise_doc_fiscal vadf
                     where vadf.id_analise_doc_setor = vads.id)";

            if (cbxBairros.SelectedIndex != -1)
                where += " and endereco.id_bairro = " + Convert.ToInt32(cbxBairros.Value);

            string sql = @"select *
          from (select vads.*, vas.id_processo, p.id_pessoa
                  from vs_analise_documentacao vad
                 inner join vs_analise_doc_setor vads
                    on vads.id_analise_documentacao = vad.id
                 inner join vs_alvara_sanitario vas
                    on vas.id_processo = vad.id_processo
                 inner join siatublu.pessoa p
                    on p.id_pessoa = vas.id_pessoa
                 inner join vs_tipo_processo tp
                    on tp.id = vas.id_tipo_processo
                 inner join siatublu.processo pro
                    on pro.id_processo = vad.id_processo
                 inner join siatublu.endereco endereco 
                 on endereco.id_endereco = p.id_endereco_fisico
                 " + where + atoAlvara +@"
            
                union
                --inclusão de RT
                select vads.*, vas.id_processo, p.id_pessoa
                  from vs_analise_documentacao vad
                 inner join vs_analise_doc_setor vads
                    on vads.id_analise_documentacao = vad.id
                 inner join vs_alvara_sanit_inc_rt vai
                    on vai.id_processo = vad.id_processo
                 inner join vs_alvara_sanitario vas
                    on vas.id = vai.id_alvara_sanitario
                 inner join siatublu.pessoa p
                    on p.id_pessoa = vas.id_pessoa
                 inner join siatublu.processo pro
                    on pro.id_processo = vad.id_processo
                    inner join siatublu.endereco endereco 
                 on endereco.id_endereco = p.id_endereco_fisico
                 " + where + atoAlvara + @"
        
                union
                --Inclusao atividade
                select vads.*, vas.id_processo, p.id_pessoa
                  from vs_analise_documentacao vad
                 inner join vs_analise_doc_setor vads
                    on vads.id_analise_documentacao = vad.id
                 inner join vs_alvara_inclusao_atividade inc
                    on inc.id_processo = vad.id_processo
                 inner join vs_alvara_sanitario vas
                    on vas.id_processo = inc.id_processo_original
                 inner join siatublu.pessoa p
                    on p.id_pessoa = vas.id_pessoa
                 inner join siatublu.processo pro
                    on pro.id_processo = vad.id_processo
                    inner join siatublu.endereco endereco 
                 on endereco.id_endereco = p.id_endereco_fisico
                 " + where + atoAlvara + @"
        
                union
                --baixa de RT
                select vads.*, vas.id_processo, p.id_pessoa
                  from vs_analise_documentacao vad
                 inner join vs_analise_doc_setor vads
                    on vads.id_analise_documentacao = vad.id
                 inner join vs_alvara_sanit_baixa_rt vab
                    on vab.id_processo = vad.id_processo
                 inner join vs_alvara_sanitario vas
                    on vas.id = vab.id_alvara_sanitario
                 inner join siatublu.pessoa p
                    on p.id_pessoa = vas.id_pessoa
                 inner join siatublu.processo pro
                    on pro.id_processo = vad.id_processo
                    inner join siatublu.endereco endereco 
                 on endereco.id_endereco = p.id_endereco_fisico
                 " + where + atoAlvara + @"
        
                union
                --Licenças
                select vads.*, vas.id_processo, p.id_pessoa
                  from vs_analise_documentacao vad
                 inner join vs_analise_doc_setor vads
                    on vads.id_analise_documentacao = vad.id
                 inner join vs_licenca_transporte vas
                    on vas.id_processo = vad.id_processo
                 inner join siatublu.pessoa p
                    on p.id_pessoa = vas.id_pessoa
                 inner join vs_tipo_processo tp
                    on tp.id = vas.id_tipo_processo
                 inner join siatublu.processo pro
                    on pro.id_processo = vad.id_processo
                    inner join siatublu.endereco endereco 
                 on endereco.id_endereco = p.id_endereco_fisico
                 " + where + atoLicenca + @")";

            return sql;
        }

        protected void gvAnalises_CustomCallback(object sender, DevExpress.Web.ASPxGridViewCustomCallbackEventArgs e)
        {
            gvAnalises.DataBind();
        }

        bool EhCoordenador()
        {
            SisUsuarioCDL user = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
            if (cbxSetores.SelectedItem == null)
            {
                return false;
            }
            var setor = Singleton<SwFiscSetorBLL>.Instance.SelectByKey((int)cbxSetores.SelectedItem.Value);
            return setor.Responsavel == user;
        }

        protected void gvAnalises_CustomUnboundColumnData(object sender, DevExpress.Web.ASPxGridViewColumnDataEventArgs e)
        {
            var processo = Singleton<ProcessoBLL>.Instance.SelectByKey(Convert.ToInt32(e.GetListSourceFieldValue(e.ListSourceRowIndex,"ID_PROCESSO")));
            if (processo == null)
                return;
            var pessoa = Singleton<PessoaBLL>.Instance.SelectByKey(processo.IdPessoa);

            switch(e.Column.FieldName)
            {
                case "ProcNum": e.Value = processo.Numero + "/" + processo.Exercicio;
                    break;
                case "TipoProc": e.Value = Singleton<TipoProcessoBLL>.Instance.RetornaTipoProcessoPorNumeroEExercicioDoProcesso(processo.Numero, processo.Exercicio).Nome;
                    break;
                case "RazaoSoc": e.Value = pessoa.Nome;
                    break;
                case "CpfCnpj": e.Value = pessoa.CpfCnpj; 
                    break;
                case "Cmc": e.Value = pessoa.Cmc;
                    break;
                case "Concluido": e.Value = !String.IsNullOrEmpty(e.GetListSourceFieldValue(e.ListSourceRowIndex, "DATA_CONCLUSAO").ToString());
                    break;
            }
        }

        protected void cbEncaminha_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            if(!String.IsNullOrEmpty(e.Parameter))
            {
                string[] parametros = e.Parameter.Split(';');
                cbEncaminha.JSProperties["cpProcesso"] = Singleton<ClassUCrypt>.Instance.Encrypt(parametros[0]);
                cbEncaminha.JSProperties["cpAnalise"] = Singleton<ClassUCrypt>.Instance.Encrypt(parametros[1]);
            }
        }

        protected void odsSetoresUsuario_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            e.InputParameters["idUsuario"] = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().Id;
        }

        protected void odsFiscal_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (cbxSetores.SelectedItem != null)
                e.InputParameters["idSetor"] = (int)cbxSetores.SelectedItem.Value;
            else
                e.Cancel = true;
        }

        protected void odsAtos_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (cbxSetores.Value != null)
                e.InputParameters["idSetor"] = cbxSetores.Value;
            else
                e.Cancel = true;
        }

        protected void lbFiscal_Init(object sender, EventArgs e)
        {
            lbFiscal.ClientVisible = EhCoordenador();
        }

        protected void cbxFiscal_Init(object sender, EventArgs e)
        {
            cbxFiscal.ClientVisible = EhCoordenador();
        }

        protected void rblAnalisesFisc_Init(object sender, EventArgs e)
        {
            if (!EhCoordenador())
                rblAnalisesFisc.Value = 2;

            rblAnalisesFisc.ClientEnabled = EhCoordenador();
        }

        protected void cbxFiscal_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            cbxFiscal.DataBind();
        }

        protected void tkAtos_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            tkAtos.DataBind();
        }

        protected void cbpFiltro_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            cbxFiscal.DataBind();
            tkAtos.DataBind();
            bool coordenador = EhCoordenador();
            if (!coordenador)
                rblAnalisesFisc.Value = 2;
            else
                rblAnalisesFisc.Value = 1;

            rblAnalisesFisc.ClientEnabled = coordenador;
            cbxFiscal.ClientVisible = coordenador;
            lbFiscal.ClientVisible = coordenador;
        }

        protected void gvAnalises_HtmlRowPrepared(object sender, DevExpress.Web.ASPxGridViewTableRowEventArgs e)
        {
            var analise = Singleton<VsAnaliseDocSetorBLL>.Instance.SelectByKey(Convert.ToInt32(gvAnalises.GetRowValues(e.VisibleIndex,"ID")));
            if (analise == null)
                return;
                
               string processoId = Singleton<ClassUCrypt>.Instance.Encrypt(analise.AnaliseDocumentacao.Processo.Id.ToString());
               string analiseId = Singleton<ClassUCrypt>.Instance.Encrypt(analise.Id.ToString());
            
            var btnVisualizar =   gvAnalises.FindRowCellTemplateControl(e.VisibleIndex, gvAnalises.Columns["Ação"] as GridViewDataColumn, "bntVisualizar") as ASPxButton;
            btnVisualizar.ClientSideEvents.Click = @"function(s, e) {javascript:window.parent.CreateWindow('win_detalhes','Detalhes da Análise','Pages/Analise/AnaliseDetalhes.aspx?idProcesso=" + processoId + "&idAnaliseSetor=" + analiseId + "');}";

        }

    }
}