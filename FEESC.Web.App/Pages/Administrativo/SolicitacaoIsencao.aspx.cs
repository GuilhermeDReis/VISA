using DevExpress.Export;
using DevExpress.Web;
using DevExpress.XtraPrinting;
using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Visa;
using System;
using System.Drawing;
using UCrypt.vb.ClassUCrypt;

namespace Visa.Pages.Administrativo
{
    public partial class SolicitacaoIsencao : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var callbackId = Page.Request.Params["__CALLBACKID"];
            bool isCallbackImportante = IsCallback && !string.IsNullOrEmpty(callbackId) && (callbackId.Contains("$cbConceder") || callbackId.Contains("$cbIndeferir") || callbackId.Contains("$fPopupMensagem"));

            if (!isCallbackImportante)
            {
                FSqlDataSource.SelectCommand = MontaSql();
                gvSolicitacoes.DataBind();
            }
        }

        string MontaSql()
        {
            var flFiltro = nvOpcoes.Groups[0].FindControl("flFiltro") as ASPxFormLayout;
            var rbAguardando = flFiltro.FindControl("rbAguardando") as ASPxRadioButton;
            var rbDeferido = flFiltro.FindControl("rbDeferido") as ASPxRadioButton;
            var rbIndeferido = flFiltro.FindControl("rbIndeferido") as ASPxRadioButton;
            var tbProcesso = flFiltro.FindControl("tbProcesso") as ASPxTextBox;

            int situacao = 0;

            if (rbAguardando.Checked)
                situacao = 0;
            else if (rbDeferido.Checked)
                situacao = 1;
            else if (rbIndeferido.Checked)
                situacao = 2;

            string sql = @" select slis.id,
                                   proc.numero || '/' || proc.exercicio processo,
                                   slis.data_parecer,
                                   slis.obs,
                                   case slis.situacao
                                     when 0 then
                                      'aguardando parecer'
                                     when 1 then
                                      'deferido'
                                     when 2 then
                                      'indeferido'
                                   end situacao,
                                   su.nome,
                                   proc.id_processo,
                                   decode((case pessoa.tipo
                                            when 'pjc' then
                                             (select pj.eh_mei
                                                from siatublu.pessoa_pj_contribuinte pj
                                               where pj.id_pessoa_pj_contribuinte = asn.id_pessoa
                                                  or pj.id_pessoa_pj_contribuinte = lt.id_pessoa)
                                            when 'pfc' then
                                             (select pf.eh_mei
                                                from siatublu.pessoa_pf_contribuinte pf
                                               where pf.id_pessoa_pf_contribuinte = asn.id_pessoa
                                                  or pf.id_pessoa_pf_contribuinte = lt.id_pessoa)
                                            else
                                             'N'
                                          end),
                                          'S',
                                          1,
                                          0) eh_mei
                              from vs_alvara_licenca_isencao slis
                              left join vs_alvara_sanitario asn
                                on asn.id = slis.id_alvara_sanitario
                              left join vs_licenca_transporte lt
                                on lt.id = slis.id_licenca_transporte
                              left join vs_alvara_sanit_baixa_rt abx
                                on abx.id_alvara_sanitario = slis.id_alvara_sanitario
                              left join vs_alvara_sanit_inc_rt incrt
                                on incrt.id_alvara_sanitario = slis.id_alvara_sanitario
                              left join vs_solicitacao_segunda_via segvia
                                on segvia.id_alvara_sanitario = slis.id_alvara_sanitario
                              left join vs_alvara_inclusao_atividade incativ
                                on incativ.id_alvara_sanitario = slis.id_alvara_sanitario
                              left join sis_usuario su
                                on su.id = slis.id_usuario
                              left join vs_autorizacao_vacinacao av
                                on av.id = slis.id_vacinacao_extramuro
                              left join siatublu.vi_pessoa_todas pessoa
                                on asn.id_pessoa = pessoa.id_pessoa
                              inner join siatublu.processo proc
                                on (proc.id_processo = asn.id_processo or
                                   proc.id_processo = lt.id_processo or
                                   proc.id_processo = abx.id_processo or
                                   proc.id_processo = incrt.id_processo or
                                   proc.id_processo = segvia.id_processo or
                                   proc.id_processo = incativ.id_processo)";

            string where = !String.IsNullOrEmpty(tbProcesso.Text) ?
                " select * from (" + sql + ") where processo = '" + tbProcesso.Text + "'"
                : sql + " where SLIS.situacao = " + situacao;
            return where;
        }

        protected void gvSolicitacoes_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gvSolicitacoes.DataBind();
        }

        protected void cbConceder_Callback(object source, CallbackEventArgs e)
        {
            var trans = Singleton<VsAlvaraLicencaIsencaoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                //var lista = gvSolicitacoes.GetSelectedFieldValues(new string[] { "ID", "PROCESSO", "ID_PROCESSO" });
                var lista = e.Parameter.Split('|');
                foreach (string listaSeparada in lista)
                {
                    if (String.IsNullOrEmpty(listaSeparada))
                        continue;

                    var item = listaSeparada.Split(';');
                    var isencao = Singleton<VsAlvaraLicencaIsencaoBLL>.Instance.SelectByKey(Convert.ToInt32(item[0]));
                    if (isencao.Situacao != 0)
                    {
                        trans.Rollback();
                        Master.ApresentarAvisoCallback("A solicitação do processo " + item[2] + " já recebeu um parecer.", cbConceder);
                        return;
                    }
                    isencao.Situacao = 1;
                    isencao.Usuario = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
                    isencao.Obs = memoConceder.Text;
                    isencao.DataParecer = DateTime.Now;
                    Singleton<VsAlvaraLicencaIsencaoBLL>.Instance.Update(isencao);
                    Singleton<LancamentoBLL>.Instance.CancelaLancamentoSIATU(Convert.ToInt32(item[1]), isencao.DataParecer, isencao.Obs, Convert.ToInt32(rblLancMotiv.Value), trans);
                    Singleton<VsVisaLogBLL>.Instance.Insert(new VsVisaLogCDL
                    {
                        DataLog = DateTime.Now,
                        Observacao = string.Format(@"Isenção do(s) lançamento(s) do processo {0}. \n{1}", isencao.Alvara != null ? isencao.Alvara.Processo.ToString() : isencao.Licenca.Processo.ToString(), isencao.Obs),
                        Operacao = "Isenção do(s) lançamento(s).",
                        Processo = isencao.Alvara != null ? isencao.Alvara.Processo : isencao.Licenca.Processo,
                        Usuario = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado()
                    });
                }

                trans.Commit();
                Master.ApresentarAvisoCallback((lista.Length > 1 ? "Solicitações deferidas com sucesso." : "Solicitação deferida com sucesso."), cbConceder);
            }
            catch (Exception ex)
            {
                trans.Rollback();
                var token = Global.Log(ex);
                Master.ApresentarAvisoCallback("Ocorreu um erro durante o processo. Erro: " + token, cbConceder);
            }
        }

        protected void cbIndeferir_Callback(object source, CallbackEventArgs e)
        {
            var trans = Singleton<VsAlvaraLicencaIsencaoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                var lista = gvSolicitacoes.GetSelectedFieldValues(new string[] { "ID", "PROCESSO" });
                foreach (object[] item in lista)
                {
                    var isencao = Singleton<VsAlvaraLicencaIsencaoBLL>.Instance.SelectByKey(Convert.ToInt32(item[0]));
                    if (isencao.Situacao != 0)
                    {
                        trans.Rollback();
                        Master.ApresentarAvisoCallback("A solicitação do processo " + item[1] + " já recebeu um parecer.", cbIndeferir);
                        return;
                    }
                    isencao.Situacao = 2;
                    isencao.Usuario = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
                    isencao.Obs = memoIndef.Text;
                    isencao.DataParecer = DateTime.Now;
                    Singleton<VsAlvaraLicencaIsencaoBLL>.Instance.Update(isencao);
                }

                trans.Commit();
                Master.ApresentarAvisoCallback((lista.Count > 1 ? "Solicitações indeferidas com sucesso." : "Solicitação indeferida com sucesso."), cbIndeferir);
            }
            catch (Exception ex)
            {
                trans.Rollback();
                var token = Global.Log(ex);
                Master.ApresentarAvisoCallback("Ocorreu um erro durante o processo. Erro: " + token, cbIndeferir);
            }
        }

        protected void btnExportPdf_Click(object sender, EventArgs e)
        {
            gdExporter.WritePdfToResponse("Isensoes", true);

        }

        protected void btnExportExcel_Click(object sender, EventArgs e)
        {
            gdExporter.WriteXlsToResponse("Isensoes", true, new XlsExportOptionsEx { ExportType = ExportType.WYSIWYG });
        }

        protected void gvSolicitacoes_HtmlRowPrepared(object sender, ASPxGridViewTableRowEventArgs e)
        {
            var ehMEI = Convert.ToBoolean(gvSolicitacoes.GetRowValues(e.VisibleIndex, "EH_MEI"));
            if (ehMEI)
                e.Row.BackColor = ColorTranslator.FromHtml("#DEFAE7");
        }

        protected void bntVisualizar_Init(object sender, EventArgs e)
        {
            var btnVisualizar = sender as ASPxButton;
            var container = btnVisualizar.NamingContainer as GridViewDataItemTemplateContainer;

            if (container.VisibleIndex == -1)
                return;

            string processoId = gvSolicitacoes.GetRowValues(container.VisibleIndex, "ID_PROCESSO").ToString();
            if (String.IsNullOrEmpty(processoId))
                return;

            processoId = Singleton<ClassUCrypt>.Instance.Encrypt(gvSolicitacoes.GetRowValues(container.VisibleIndex, "ID_PROCESSO").ToString());
            btnVisualizar.ClientSideEvents.Click = @"function(s, e) {window.parent.CreateWindow('win_detalhes','Consulta de Processos',
                                                                    'Pages/Administrativo/ControleProcesso.aspx?idProcesso=" + processoId + "');}";
        }

        protected void checkBoxSelecionar_Init(object sender, EventArgs e)
        {
            var checkBox = sender as ASPxCheckBox;
            var container = checkBox.NamingContainer as GridViewDataItemTemplateContainer;
            var id = gvSolicitacoes.GetRowValues(container.VisibleIndex, "ID");
            var idProcesso = gvSolicitacoes.GetRowValues(container.VisibleIndex, "ID_PROCESSO");
            var processo = gvSolicitacoes.GetRowValues(container.VisibleIndex, "PROCESSO");

            checkBox.ClientSideEvents.CheckedChanged = @"
            function(s, e) {
                if (s.GetChecked()) {
                    var valorJaContidoNoHf = '';
                    if (hfConcederIsencao.Contains('valor'))
                        valorJaContidoNoHf = hfConcederIsencao.Get('valor');

                    hfConcederIsencao.Set('valor', valorJaContidoNoHf + '" + id + ";" + idProcesso + ";" + processo + @"|');
                } else {
                    var valoresHf = hfConcederIsencao.Get('valor');
                    var valoresSeparados = valoresHf.split('|');
                    var novosValores = '';
                    
                    for (i = 0; i < valoresSeparados.length; i++) {
                        if (!valoresSeparados[i].includes('" + id + ";" + idProcesso + ";" + processo + @"') && valoresSeparados[i])
                            novosValores += valoresSeparados[i] + '|';
                    }

                    hfConcederIsencao.Set('valor', novosValores);                    
                }
            }";
        }
    }
}