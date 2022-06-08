using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.BLL.Visa;
using FEESC.Framework;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework.BLL;
using DevExpress.Web;
using System.Drawing;
using DevExpress.Utils;
using FEESC.Framework.DynamicFactory.Mensagens;
using FEESC.Framework.CDL;
using NHibernate;
using Visa.Pages.Coordenacao;
using FEESC.Componentes;
using FEESC.Model.BLL.Fluxo;
using System.Text;
using FEESC.Componentes.Log.Token;

namespace Visa.Pages.Coordenacao
{
    public partial class FiscalizacaoCoordenacao : System.Web.UI.Page
    {
        /*
         * 1) Alterar as constantes de acordo com a tela a ser desenvolvida;
         * 2) Preencher o DataSource odsPrincipal com a classe e métodos desejados;
         * 3) Alterar o filtro conforme desejado;
         * 4) Implementar o método "odsPrincipal_Selecting" com para preencher os parâmetros;
         * 5) Implementar o método "gridPrincipal_DetailRowExpandedChanged" para exibir os dados desejados;
         * 6) Não esquecer de chamar os métodos de preenchimento de grids secundários na área destinada a isso no método "Page_Load"
         */

        #region Constantes

        private const string ID_HIDDEN_FIELD_JS = "hfId";
        private const string TITULO_GRID_PRINCIPAL = "Fiscalizações";

        #endregion

        #region Página

        protected void Page_Load(object sender, EventArgs e)
        {
            hfId.ClientInstanceName = ID_HIDDEN_FIELD_JS;

            if (IsCallback)
            {
                //Colocar aqui os métodos para atualizar os grids que estão em popups ou em detalhes do grid principal
            }
            cbxSetores.DataBind();

            StatusFisc status = new StatusFisc();
            OrigemFisc origem = new OrigemFisc();

            switch ((int)rbpFiltros.Value)
            {
                case 0:
                    status = StatusFisc.AguardandoEnvioParaFiscal;
                    origem = OrigemFisc.Novo;
                    break;

                case 1:
                    status = StatusFisc.AguardandoAprovacaoDoCoordenador;
                    break;
                case 2:
                    status = StatusFisc.EnviadoParaOFiscal;
                    break;
                case 3:
                    status = StatusFisc.AguardandoEnvioParaFiscal;
                    origem = OrigemFisc.IndeferidoPeloSetorAdm;
                    break;
            }
            tkAtos.DataBind();
            List<AtoCDL> atos = new List<AtoCDL>();
            string[] a = tkAtos.Value.ToString().Split(';');
            foreach (var ato in a)
            {
                if (!String.IsNullOrEmpty(ato))
                    atos.Add(Singleton<AtoBLL>.Instance.SelectByKey(int.Parse(ato.ToString())));
            }

            FSqlDataSource1.SelectCommand = Singleton<VsFiscalizacaoBLL>.Instance.SqlRetornaListaPorSetorEFiscal(
                cbxSetores.Value != null ? (int)cbxSetores.Value : 0,
                cbxFiscal.Value != null ? (int)cbxFiscal.Value : 0,
                cbxBairros.Value != null ? (int)cbxBairros.Value : 0,
                status,
                origem,
                dtInicioEnc.Date,
                dtFimEnc.Date,
                atos);

            gridPrincipal.DataBind();

            if (hfGridList.Contains("list") && hfGridList.Get("list") != null)
                gvAtosAlvara.DataSource = RetornaListAtosPorListaString((string)hfGridList.Get("list"));

            if (gridPrincipal.DetailRows.VisibleCount > 0)
                PreencheGridContatos();

            gvAtosAlvara.DataBind();
        }

        protected void lbTitulo_Init(object sender, EventArgs e)
        {
            (sender as ASPxLabel).Text = TITULO_GRID_PRINCIPAL;
        }

        #endregion

        #region Data Source

        protected void odsPrincipal_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            //Preencher os parâmetros necessários do DataSource conforme mostrado abaixo
            //e.InputParameters["nome do parâmetro"] = valor;
        }

        #endregion

        #region Detalhe do grid principal

        protected void gridPrincipal_DetailRowExpandedChanged(object sender, DevExpress.Web.ASPxGridViewDetailRowEventArgs e)
        {
            if (!e.Expanded)
                return;

            var fiscSetor = Singleton<VsFiscalizacaoSetorBLL>.Instance.SelectByKey(int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID").ToString()));
            var objeto = fiscSetor.Fiscalizacao;

            if (objeto == null)
                return;

            var label = gridPrincipal.FindDetailRowTemplateControl(e.VisibleIndex, "lbSetores") as ASPxLabel;

            var setores = Singleton<VsFiscalizacaoSetorBLL>.Instance.RetornaFiscSetoresAtuaisDaFiscalizacao(objeto.Id);
            if (setores.Count <= 1)
            {
                label.Visible = false;
            }
            else
            {
                StringBuilder builder = new StringBuilder();
                foreach (var setor in setores)
                {
                    if (builder.Length > 0)
                        builder.Append(", ");
                    else
                        builder.Append(label.Text);
                    builder.Append(setor.Setor.Descricao);
                }
                label.Text = builder.ToString();
            }

            var hlDevFisc = gridPrincipal.FindDetailRowTemplateControl(e.VisibleIndex, "hlDevFisc") as ASPxHyperLink;
            var hlAnalisar = gridPrincipal.FindDetailRowTemplateControl(e.VisibleIndex, "hlAnalisar") as ASPxHyperLink;
            var hlEncFisc = gridPrincipal.FindDetailRowTemplateControl(e.VisibleIndex, "hlEncFisc") as ASPxHyperLink;
            var hlVisFisc = gridPrincipal.FindDetailRowTemplateControl(e.VisibleIndex, "hlVisFisc") as ASPxHyperLink;
            hlDevFisc.ClientVisible = (int)rbpFiltros.Value == 3 ? true : false;
            hlAnalisar.ClientVisible = (int)rbpFiltros.Value == 1 ? true : false;
            hlEncFisc.ClientVisible = (int)rbpFiltros.Value == 0 || (int)rbpFiltros.Value == 2 ? true : false;
            hlVisFisc.ClientVisible = (int)rbpFiltros.Value == 1 ? true : false;

            if (fiscSetor.AnaliseAnterior != null && (int)rbpFiltros.Value == 3)
            {
                var lbUser = gridPrincipal.FindDetailRowTemplateControl(e.VisibleIndex, "lbUserObs") as ASPxLabel;
                var lbDataDef = gridPrincipal.FindDetailRowTemplateControl(e.VisibleIndex, "lbDataDef") as ASPxLabel;
                var memoObsDef = gridPrincipal.FindDetailRowTemplateControl(e.VisibleIndex, "memoObsDef") as ASPxMemo;
                var lbObsDef = gridPrincipal.FindDetailRowTemplateControl(e.VisibleIndex, "lbObsDef") as ASPxLabel;
                lbUser.ClientVisible = true;
                lbDataDef.ClientVisible = true;
                lbObsDef.ClientVisible = true;
                memoObsDef.ClientVisible = true;
                if (fiscSetor.AnaliseAnterior.UsuarioDeferimento != null)
                    lbUser.Text += fiscSetor.AnaliseAnterior.UsuarioDeferimento.Nome;
                lbDataDef.Text += fiscSetor.AnaliseAnterior.DataDeferimento;
                memoObsDef.Text = fiscSetor.Observacao;
            }

            var idBaixa = gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_BAIXA");
            var idInclusao = gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_INCLUSAO");

            if (idBaixa != null || idInclusao != null)
            {
                hlAddAtos.ClientEnabled = false;
                btnGravarAtos.ClientEnabled = false;
                gvAtosAlvara.Columns["#"].SetColVisible(false);
            }
        }

        #endregion

        #region Filtro

        //protected void btPesquisar_Click(object sender, EventArgs e)
        //{
        //    gridPrincipal.DataBind();
        //}

        #endregion

        #region Utils

        private int IdLinhaExpandida()
        {
            if (!hfId.Contains("visibleIndex"))
                return -1;

            int visibleIndex = int.Parse(hfId["visibleIndex"].ToString());
            var id = (int)gridPrincipal.GetRowValues(visibleIndex, "Id");
            return id;
        }



        private void MostrarMensagemPopup(string mensagem)
        {
            var popup = gridPrincipal.FindTitleTemplateControl("ASPxPopupControl1") as ASPxPopupControl;
            if (popup != null)
            {
                var labelAviso = popup.FindControl("ASPxLabelAviso") as ASPxLabel;
                labelAviso.Text = mensagem;
                popup.ShowOnPageLoad = true;
            }
        }

        #endregion

        protected void odsSubPrincipal_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (hfId.Contains("visibleIndex") && hfId.Get("visibleIndex") != null)
            {
                var fiscSetor = Singleton<VsFiscalizacaoSetorBLL>.Instance.SelectByKey(int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID").ToString()));
                e.InputParameters["idFisc"] = fiscSetor.Fiscalizacao.Id;
            }
        }

        protected void odsExigencia_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (hfAutoIntima.Contains("idIntimacao") && hfAutoIntima.Get("idIntimacao") != null)
                e.InputParameters["idIntimacao"] = int.Parse(hfAutoIntima.Get("idIntimacao").ToString());
        }

        protected void gvExigencia_RowInserting(object sender, DevExpress.Web.Data.ASPxDataInsertingEventArgs e)
        {
            e.NewValues.Add("Ordem", 0);
            e.NewValues.Add("AutoIntimacao", Singleton<AutoIntimacaoBLL>.Instance.SelectByKey(int.Parse(hfAutoIntima.Get("idIntimacao").ToString())));
        }

        protected void odsIrregularidade_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (hfAutoIntima.Contains("idIntimacao") && hfAutoIntima.Get("idIntimacao") != null)
                e.InputParameters["idIntimacao"] = int.Parse(hfAutoIntima.Get("idIntimacao").ToString());
        }

        protected void gvIrregularidades_RowInserting(object sender, DevExpress.Web.Data.ASPxDataInsertingEventArgs e)
        {
            e.NewValues.Add("AutoIntimacao", Singleton<AutoIntimacaoBLL>.Instance.SelectByKey(int.Parse(hfAutoIntima.Get("idIntimacao").ToString())));
        }

        protected void gvExigencia_RowUpdating(object sender, DevExpress.Web.Data.ASPxDataUpdatingEventArgs e)
        {
            e.NewValues.Add("Ordem", 0);
            e.NewValues.Add("AutoIntimacao", Singleton<AutoIntimacaoBLL>.Instance.SelectByKey(int.Parse(hfAutoIntima.Get("idIntimacao").ToString())));
        }

        protected void gvIrregularidades_RowUpdating(object sender, DevExpress.Web.Data.ASPxDataUpdatingEventArgs e)
        {
            e.NewValues.Add("AutoIntimacao", Singleton<AutoIntimacaoBLL>.Instance.SelectByKey(int.Parse(hfAutoIntima.Get("idIntimacao").ToString())));
        }

        protected void gvExigencia_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gvExigencia.DataBind();
        }

        protected void gvIrregularidades_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gvIrregularidades.DataBind();
        }

        protected void cbpOcorrencia_Callback(object sender, CallbackEventArgsBase e)
        {
            var gvSubPrincipal = gridPrincipal.FindDetailRowTemplateControl(int.Parse(hfId.Get("visibleIndex").ToString()), "gvSubPrincipal") as ASPxGridView;

            var ocorrencia = Singleton<FiscalizacaoOcorrenciaBLL>.Instance.SelectByKey(gvSubPrincipal.GetRowValues(int.Parse(hfId.Get("vbIndex").ToString()), "Id"));

            if (gvSubPrincipal == null || ocorrencia == null)
                return;

            hfOcorren.Set("IdOcorrencia", ocorrencia.Id);
            memoObs.Value = ocorrencia.Observacao;


        }

        protected void cbpAvisoVerbal_Callback(object sender, CallbackEventArgsBase e)
        {
            var avisoVerb = Singleton<AvisoVerbalBLL>.Instance.RetornaPorIdOcorren(int.Parse(hfOcorren.Get("IdOcorrencia").ToString()));

            if (avisoVerb != null)
            {
                hfAvisoVerb.Set("idAvisoVerb", avisoVerb.Id);
                dtRetorno.Value = avisoVerb.DataRetorno;
                memoAvisoVerbal.Value = avisoVerb.Observacao;
            }
        }

        protected void cbpAutoInfra_Callback(object sender, CallbackEventArgsBase e)
        {
            var autoInfra = Singleton<AutoInfracaoBLL>.Instance.RetornaAuntoInfraPorOcorren(int.Parse(hfOcorren.Get("IdOcorrencia").ToString()));

            if (autoInfra != null)
            {
                hfAutoInfra.Set("idInfracao", autoInfra.Id);
                tbNumInfra.Text = (autoInfra.Exercicio == null) ? autoInfra.NumeroInfracao.ToString()
                                                               : autoInfra.Numero + "/" + autoInfra.Exercicio;

                tbNumInfra.Enabled = (autoInfra.Exercicio == null);
                dtInfra.Value = autoInfra.DataInfracao;
                memoObsInfra.Value = autoInfra.Observacao;
                memoEnquadramento.Value = autoInfra.Enquadramento;
            }
        }

        protected void cbpAutoInti_Callback(object sender, CallbackEventArgsBase e)
        {
            var autoIntima = Singleton<AutoIntimacaoBLL>.Instance.RetornaAutoIntimaPorIdOcorren(int.Parse(hfOcorren.Get("IdOcorrencia").ToString()));

            if (autoIntima != null)
            {
                hfAutoIntima.Set("idIntimacao", autoIntima.Id);
                tbNumInt.Text = (autoIntima.Exercicio == null) ? autoIntima.NumeroIntimacao.ToString()
                                                               : autoIntima.Numero + "/" + autoIntima.Exercicio;

                tbNumInt.Enabled = (autoIntima.Exercicio == null);
                dtIntimacao.Value = autoIntima.DataIntimacao;
                dtIntRetorno.Value = autoIntima.DataRetorno;
                memoIntEnquadra.Value = autoIntima.Observacao;
                gvExigencia.ClientVisible = true;
                gvIrregularidades.ClientVisible = true;
                hlAddIrregularidade.ClientVisible = true;
                hlAddExigencia.ClientVisible = true;
                gvExigencia.DataBind();
                gvIrregularidades.DataBind();
            }

        }

        protected void cbGravar_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            if (memoObs.Text.Length > 1000)
            {
                e.Result = "error";
                return;
            }

            ITransaction trans = Singleton<FiscalizacaoOcorrenciaBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                FiscalizacaoOcorrenciaCDL fiscOcorrencia;
                if (hfOcorren.Contains("IdOcorrencia") && hfOcorren.Get("IdOcorrencia") != null)
                {
                    fiscOcorrencia = Singleton<FiscalizacaoOcorrenciaBLL>.Instance.SelectByKey(int.Parse(hfOcorren.Get("IdOcorrencia").ToString()));
                }
                else
                {
                    fiscOcorrencia = new FiscalizacaoOcorrenciaCDL();
                    fiscOcorrencia.DataCriacao = DateTime.Now;
                }

                SisUsuarioCDL user = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
                FiscalCDL fiscal = Singleton<FiscalBLL>.Instance.RetornaFiscalPorIdUsuario(int.Parse(user.IdUsuarioSiatu));
                var fiscSetor = Singleton<VsFiscalizacaoSetorBLL>.Instance.SelectByKey(int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID").ToString()));
                VsFiscalizacaoCDL fiscalizacao = fiscSetor.Fiscalizacao;


                fiscOcorrencia.Fiscal = fiscal;
                fiscOcorrencia.Fiscalizacao = fiscalizacao;
                fiscOcorrencia.DataFiscalizacao = fiscalizacao.DataFiscalizacao;
                fiscOcorrencia.Observacao = memoObs.Text;

                Singleton<FiscalizacaoOcorrenciaBLL>.Instance.InsertOrUpdate(fiscOcorrencia);

                trans.Commit();
                //hfOcorren.Set("IdOcorrencia", fiscOcorrencia.Id);
                e.Result = fiscOcorrencia.Id.ToString();
            }
            catch (Exception ex)
            {
                LogToken tk = Global.Log(ex);
                trans.Rollback();
                Master.MostrarAvisoCallback("Ocorreu um problema ao gravar a ocorrência. Erro: " + tk.Token + ".", cbGravar);
                e.Result = "fail";
            }
        }

        protected void cbAvisoVerb_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            if (memoAvisoVerbal.Text.Length > 1000)
            {
                e.Result = "error";
                return;
            }

            ITransaction trans = Singleton<AvisoVerbalBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                AvisoVerbalCDL aviso;

                if (hfAvisoVerb.Contains("idAvisoVerb") && hfAvisoVerb.Get("idAvisoVerb") != null)
                {
                    aviso = Singleton<AvisoVerbalBLL>.Instance.SelectByKey(int.Parse(hfAvisoVerb.Get("idAvisoVerb").ToString()));
                }
                else
                    aviso = new AvisoVerbalCDL();

                SisUsuarioCDL user = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
                FiscalCDL fiscal = Singleton<FiscalBLL>.Instance.RetornaFiscalPorIdUsuario(int.Parse(user.IdUsuarioSiatu));
                int idAlv = int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO").ToString());
                AlvaraSanitarioCDL alv = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(idAlv);

                aviso.DataRetorno = dtRetorno.Date;
                aviso.FiscalizacaoOcorrencia = Singleton<FiscalizacaoOcorrenciaBLL>.Instance.SelectByKey(int.Parse(hfOcorren.Get("IdOcorrencia").ToString()));
                aviso.Observacao = memoAvisoVerbal.Text;
                aviso.Fiscal = fiscal;
                aviso.Pessoa = alv.Pessoa;

                Singleton<AvisoVerbalBLL>.Instance.InsertOrUpdate(aviso);

                trans.Commit();

                //hfAvisoVerb.Set("idAvisoVerb", aviso.Id);
                e.Result = aviso.Id.ToString();
                popupAvisoVerbal.ShowOnPageLoad = false;
            }
            catch (Exception ex)
            {
                LogToken tk = Global.Log(ex);
                trans.Rollback();
                Master.MostrarAvisoCallback("Ocorreu um problema ao gravar o aviso verbal. Erro: " + tk.Token + ".", cbAvisoVerb);
                e.Result = "fail";
            }
        }

        protected void cbAutoInfra_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            if (memoEnquadramento.Text.Length > 1000)
            {
                e.Result = "error 01";
                return;
            }
            if (memoObsInfra.Text.Length > 1000)
            {
                e.Result = "error 02";
                return;
            }

            ITransaction trans = Singleton<AutoInfracaoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                AutoInfracaoCDL infra;
                if (hfAutoInfra.Contains("idInfracao") && hfAutoInfra.Get("idInfracao") != null)
                    infra = Singleton<AutoInfracaoBLL>.Instance.SelectByKey(int.Parse(hfAutoInfra.Get("idInfracao").ToString()));
                else
                    infra = new AutoInfracaoCDL();

                SisUsuarioCDL user = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
                FiscalCDL fiscal = Singleton<FiscalBLL>.Instance.RetornaFiscalPorIdUsuario(int.Parse(user.IdUsuarioSiatu));
                int idAlv = int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO").ToString());
                AlvaraSanitarioCDL alv = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(idAlv);

                infra.DataInfracao = dtInfra.Date;
                infra.Enquadramento = memoEnquadramento.Text;
                infra.Pessoa = alv.Pessoa;
                infra.FiscalizacaoOcorrencia = Singleton<FiscalizacaoOcorrenciaBLL>.Instance.SelectByKey(int.Parse(hfOcorren.Get("IdOcorrencia").ToString()));
                if (tbNumInfra.Text == null || tbNumInfra.Text == String.Empty)
                {
                    int numero = Singleton<AutoInfracaoBLL>.Instance.RetornaProximoNumero();
                    infra.Numero = numero;
                    infra.NumeroInfracao = numero;
                    infra.Exercicio = DateTime.Now.Year;
                }
                else
                {
                    int numeroInfracao;
                    if (int.TryParse(tbNumInfra.Text, out numeroInfracao))
                    {
                        infra.NumeroInfracao = numeroInfracao;
                    }
                }
                infra.Observacao = memoObsInfra.Text;
                infra.Origem = 0;
                infra.Fiscal = fiscal;

                Singleton<AutoInfracaoBLL>.Instance.InsertOrUpdate(infra);

                trans.Commit();

                // hfAutoInfra.Set("idInfracao", infra.Id);
                e.Result = infra.Id.ToString();
                popupAddAutoInfra.ShowOnPageLoad = false;
            }
            catch (Exception ex)
            {
                LogToken tk = Global.Log(ex);
                trans.Rollback();
                Master.MostrarAvisoCallback("Ocorreu um problema ao gravar o auto de infração. Erro: " + tk.Token + ".", cbAutoInfra);
                e.Result = "fail";
            }
        }

        protected void cbAutoIntima_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            if (memoIntEnquadra.Text.Length > 1000)
            {
                e.Result = "error";
                return;
            }

            ITransaction trans = Singleton<AutoIntimacaoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                AutoIntimacaoCDL intimacao;

                if (hfAutoIntima.Contains("idIntimacao") && hfAutoIntima.Get("idIntimacao") != null)
                    intimacao = Singleton<AutoIntimacaoBLL>.Instance.SelectByKey(int.Parse(hfAutoIntima.Get("idIntimacao").ToString()));
                else
                    intimacao = new AutoIntimacaoCDL();

                SisUsuarioCDL user = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
                FiscalCDL fiscal = Singleton<FiscalBLL>.Instance.RetornaFiscalPorIdUsuario(int.Parse(user.IdUsuarioSiatu));
                int idAlv = int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO").ToString());
                AlvaraSanitarioCDL alv = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(idAlv);

                intimacao.DataIntimacao = dtIntimacao.Date;
                intimacao.DataRetorno = dtIntRetorno.Date;
                intimacao.Observacao = memoIntEnquadra.Text;
                intimacao.Origem = 0;
                intimacao.Pessoa = alv.Pessoa;

                int numero = 0;
                if (tbNumInt.Text == null || tbNumInt.Text == String.Empty)
                {
                    numero = Singleton<AutoIntimacaoBLL>.Instance.RetornaProximoNumero();
                    intimacao.NumeroIntimacao = numero;
                    intimacao.Numero = numero;
                    intimacao.Exercicio = DateTime.Now.Year;
                }
                else
                {
                    int numeroIntimacao;
                    if (int.TryParse(tbNumInt.Text, out numeroIntimacao))
                    {
                        intimacao.NumeroIntimacao = numeroIntimacao;
                    }
                }
                intimacao.FiscalizacaoOcorrencia = Singleton<FiscalizacaoOcorrenciaBLL>.Instance.SelectByKey(int.Parse(hfOcorren.Get("IdOcorrencia").ToString()));
                intimacao.Fiscal = fiscal;

                Singleton<AutoIntimacaoBLL>.Instance.InsertOrUpdate(intimacao);

                //hfAutoIntima.Set("idIntimacao", intimacao.Id);
                String numeroIntimacaoStr = intimacao.NumeroIntimacao.ToString();
                if (intimacao.Exercicio != null)
                    numeroIntimacaoStr = intimacao.Numero + "/" + intimacao.Exercicio;

                e.Result = intimacao.Id.ToString() + "," + numeroIntimacaoStr;

                tbNumInfra.Enabled = (intimacao.Exercicio == null);
                gvIrregularidades.ClientVisible = true;
                gvExigencia.ClientVisible = true;
                hlAddExigencia.ClientVisible = true;
                hlAddIrregularidade.ClientVisible = true;

                trans.Commit();
            }
            catch (Exception ex)
            {
                LogToken tk = Global.Log(ex);
                trans.Rollback();
                Master.MostrarAvisoCallback("Ocorreu um problema ao gravar o auto de intimação. Erro: " + tk.Token + ".", cbAutoIntim);
                e.Result = "fail";
            }
        }

        protected void gvAtosAlvara_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gvAtosAlvara.CancelEdit();

            if (hfGridList.Contains("list") && hfGridList.Get("list") != null)
                gvAtosAlvara.DataSource = RetornaListAtosPorListaString((string)hfGridList.Get("list"));

            gvAtosAlvara.DataBind();
        }

        protected void odsAtosAlvara_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (hfId.Contains("visibleIndex") && hfId.Get("visibleIndex") != null)
            {
                int idAlv = int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO").ToString());
                e.InputParameters["idAlvara"] = idAlv;
            }
        }

        protected void gvDadosContato_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            PreencheGridContatos();
        }

        public void PreencheGridContatos()
        {
            var lista = new List<PessoaContato>();

            if (!hfId.Contains("visibleIndex"))
                return;

            int visibleIndex = int.Parse(hfId["visibleIndex"].ToString());

            if (gridPrincipal.GetRowValues(visibleIndex, "ID_ALVARA_SANITARIO") == null)
                return;

            var idAlv = int.Parse(gridPrincipal.GetRowValues(visibleIndex, "ID_ALVARA_SANITARIO").ToString());
            var alvaraSanitario = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(idAlv);

            lista.Add(new PessoaContato { TipoContato = "Requerente", Nome = alvaraSanitario.Pessoa.Nome, Telefones = alvaraSanitario.Pessoa.Telefone, Email = alvaraSanitario.Pessoa.Email });

            var idContador = Singleton<ViPessoaTodasBLL>.Instance.GetIdPessoaContador(alvaraSanitario.Pessoa.Id);

            if (idContador > 0)
            {
                var contador = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(idContador);
                lista.Add(new PessoaContato { TipoContato = "Contador", Nome = contador.Nome, Telefones = contador.Telefone, Email = contador.Email });
            }

            gvDadosContato.DataSource = lista;
            gvDadosContato.DataBind();
        }

        protected void gridPrincipal_CustomUnboundColumnData(object sender, ASPxGridViewColumnDataEventArgs e)
        {
            if (e.Column.Name == "CpfCnpj")
            {
                var cpfCnpj = gridPrincipal.GetRowValues(e.ListSourceRowIndex, "CPF_CNPJ");

                if (cpfCnpj == null || string.IsNullOrEmpty(cpfCnpj.ToString()))
                {
                    e.Value = "";
                    return;
                }

                if (cpfCnpj.ToString().Length == 11)
                    e.Value = string.Format(@"{0:000\.000\.000\-00}", long.Parse(cpfCnpj.ToString()));
                else
                    e.Value = string.Format(@"{0:00\.000\.000\/0000\-00}", long.Parse(cpfCnpj.ToString()));
            }

            if (e.Column.Name == "Fiscais")
            {
                Table listaFiscalData = gridPrincipal.FindRowCellTemplateControl(e.ListSourceRowIndex, gridPrincipal.Columns["Fiscais"] as GridViewDataColumn, "tbFiscalData") as Table;
                if (listaFiscalData != null)
                {
                    var fiscSetor = Singleton<VsFiscalizacaoSetorBLL>.Instance.SelectByKey(int.Parse(gridPrincipal.GetRowValues(e.ListSourceRowIndex, "ID").ToString()));
                    var lista = Singleton<FiscalizacaoFiscalBLL>.Instance.SelectFiscaisPorFiscSetor(fiscSetor.Id);

                    foreach (var item in lista)
                    {
                        TableRow rowFiscal = new TableRow();
                        TableCell cellFiscal = new TableCell();
                        TableCell cellData = new TableCell();
                        cellFiscal.Text = item.Fiscal.Usuario.Nome + ":";
                        var data = item.DataEnvioFiscal;
                        cellData.Text = String.Format("{0:dd/MM/yyyy}", data);
                        cellData.Font.Bold = true;
                        rowFiscal.Cells.Add(cellFiscal);
                        rowFiscal.Cells.Add(cellData);
                        listaFiscalData.Rows.Add(rowFiscal);
                    }
                }
            }
        }

        protected void cbxFiscal_Callback(object sender, CallbackEventArgsBase e)
        {
            cbxFiscal.DataBind();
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

        protected void odsFiscaisFiscalizacao_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (hfId.Contains("visibleIndex") && hfId.Get("visibleIndex") != null)
            {
                var fiscSetor = Singleton<VsFiscalizacaoSetorBLL>.Instance.SelectByKey(int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID").ToString()));
                e.InputParameters["idFisc"] = fiscSetor.Fiscalizacao.Id;
            }
            else
                e.Cancel = true;
        }

        protected void cbxFiscalEnc_Callback(object sender, CallbackEventArgsBase e)
        {
            cbxFiscalEnc.DataBind();
        }

        protected void gvListaFiscal_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gvListaFiscal.DataBind();
        }


        protected void odsListaFiscais_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (hfId.Contains("visibleIndex") && hfId.Get("visibleIndex") != null)
            {
                //var fiscSetor = Singleton<VsFiscalizacaoSetorBLL>.Instance.SelectByKey(int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID").ToString()));
                e.InputParameters["idFiscSetor"] = int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID").ToString());
            }
            else
                e.Cancel = true;
        }

        protected void cbFiscFiscal_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            int userAdd = int.Parse(cbxFiscalEnc.Value.ToString());
            bool exist = false;

            for (int i = 0; i < gvListaFiscal.VisibleRowCount; i++)
            {
                if (userAdd == int.Parse(gvListaFiscal.GetRowValues(i, "Fiscal.Id").ToString()))
                {
                    exist = true;
                }
            }

            if (exist)
            {
                e.Result = "error";
                return;
            }

            ITransaction trans = Singleton<FiscalizacaoFiscalBLL>.Instance.CurrentSession.BeginTransaction();

            try
            {
                FiscalizacaoFiscalCDL fisc = new FiscalizacaoFiscalCDL();
                fisc.Fiscal = Singleton<FiscalBLL>.Instance.SelectByKey(int.Parse(cbxFiscalEnc.Value.ToString()));
                var fiscSetor = Singleton<VsFiscalizacaoSetorBLL>.Instance.SelectByKey(int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID").ToString()));
                fisc.Fiscalizacao = fiscSetor.Fiscalizacao;
                fisc.FiscalizacaoOcorrencia = null;
                fisc.Usuario = null;
                fisc.FiscalizacaoSetor = fiscSetor;
                fisc.DataEnvioFiscal = DateTime.Now;
                //fiscSetor.Status = StatusFisc.EnviadoParaOFiscal;

                //Singleton<VsFiscalizacaoSetorBLL>.Instance.Update(fiscSetor);
                Singleton<FiscalizacaoFiscalBLL>.Instance.Insert(fisc);

                trans.Commit();
            }
            catch (Exception ex)
            {
                LogToken tk = Global.Log(ex);
                trans.Rollback();
                Master.MostrarAvisoCallback("Ocorreu um problema ao gravar o fiscal. Erro: " + tk.Token + ".", cbFiscFiscal);
                e.Result = "fail";
            }
        }

        protected void cbAtos_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            ITransaction trans = Singleton<AlvaraSanitarioAtoBLL>.Instance.CurrentSession.BeginTransaction();

            var list = RetornaListAtosPorListaString(hfGridList.Get("list").ToString());

            try
            {
                for (int i = 0; i < list.Count; i++)
                {
                    Singleton<AlvaraSanitarioAtoBLL>.Instance.InsertOrUpdate(list[i]);
                }

                trans.Commit();
            }
            catch (Exception ex)
            {
                LogToken tk = Global.Log(ex);
                trans.Rollback();
                Master.MostrarAvisoCallback("Ocorreu um problema ao gravar os atos. Erro: " + tk.Token + ".", cbAtos);
                e.Result = "fail";
            }
        }

        protected void cbSetVis_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            var glAtos = gvAtosAlvara.FindEditFormTemplateControl("glAtos") as ASPxGridLookup;

            var objAto = Singleton<AtoBLL>.Instance.SelectByKey(int.Parse(glAtos.Value.ToString()));

            e.Result = objAto.RequerQtdade ? "true" : "false";
        }

        protected void hfGridList_CustomCallback(object sender, CallbackEventArgsBase e)
        {
            GetListAtos();
        }

        public void GetListAtos()
        {
            if (hfId.Contains("visibleIndex") && hfId.Get("visibleIndex") != null && gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO") != null)
            {
                int idAlv = int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO").ToString());
                var list = Singleton<AlvaraSanitarioAtoBLL>.Instance.RetornaAtosDoAlvara(idAlv);
                hfGridList.Set("list", TransformaListAto(list));
            }
        }

        public string TransformaListAto(IList<AlvaraSanitarioAtoCDL> listaAtos)
        {
            string list = "";

            for (int i = 0; i < listaAtos.Count; i++)
            {
                String strAto = listaAtos[i].AlvaraSanitario.Id + "," +
                                listaAtos[i].Ato.Id + "," +
                                listaAtos[i].Status + "," +
                                listaAtos[i].Qtde;

                if (!String.IsNullOrEmpty(listaAtos[i].Id.ToString()))
                {
                    strAto += "," + listaAtos[i].Id;
                }

                if (i == 0)
                    list = strAto;
                else
                    list += ";" + strAto;
            }

            return list;
        }

        public IList<AlvaraSanitarioAtoCDL> RetornaListAtosPorListaString(string listValores)
        {
            var list = new List<AlvaraSanitarioAtoCDL>();

            string[] obj = listValores.Split(';');

            for (int i = 0; i < obj.Length; i++)
            {
                string[] val = obj[i].Split(',');

                var objAto = new AlvaraSanitarioAtoCDL();
                objAto.AlvaraSanitario = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(int.Parse(val[0]));
                objAto.Ato = Singleton<AtoBLL>.Instance.SelectByKey(int.Parse(val[1]));
                objAto.Status = int.Parse(val[2]);
                objAto.Qtde = int.Parse(val[3]);
                if (val.Length > 4 && !String.IsNullOrEmpty(val[4]) && val[4] != null)
                    objAto.Id = int.Parse(val[4]);

                list.Add(objAto);
            }

            return list;

        }

        protected void btnGravarAto_Click(object sender, EventArgs e)
        {
            var list = RetornaListAtosPorListaString((string)hfGridList.Get("list"));
            var glAtos = gvAtosAlvara.FindEditFormTemplateControl("glAtos") as ASPxGridLookup;
            var txQtd = gvAtosAlvara.FindEditFormTemplateControl("txQtde") as ASPxTextBox;
            var objAto = new AlvaraSanitarioAtoCDL();

            objAto.AlvaraSanitario = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO").ToString()));
            objAto.Ato = Singleton<AtoBLL>.Instance.SelectByKey(glAtos.Value);
            objAto.Status = 2;
            objAto.Qtde = txQtd.Text != null && txQtd.Text != "" ? int.Parse(txQtd.Text) : 0;

            list.Add(objAto);

            hfGridList.Set("list", TransformaListAto(list));
            gvAtosAlvara.DataBind();
        }

        protected void cbGravarAto_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            bool edit = gvAtosAlvara.EditingRowVisibleIndex >= 0;
            var list = (string)hfGridList.Get("list");
            var glAtos = gvAtosAlvara.FindEditFormTemplateControl("glAtos") as ASPxGridLookup;
            var txQtd = gvAtosAlvara.FindEditFormTemplateControl("txQtde") as ASPxTextBox;
            var alv = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO").ToString()));
            var ato = Singleton<AtoBLL>.Instance.SelectByKey(glAtos.Value);
            var pessoaPj = Singleton<AtoBLL>.Instance.retornaAtosPessoaJuridica(alv.Pessoa.Id);
            var pessoaPf = Singleton<AtoBLL>.Instance.SelectAtoByPF();
            var lista = RetornaListAtosPorListaString(hfGridList.Get("list").ToString());
            var pessoa = pessoaPj != null ? pessoaPj : pessoaPf;
            bool possuiAto = pessoa.Contains(ato);

            if (!possuiAto)
            {
                e.Result = "error 1";
                return;
            }

            if (!edit)
            {
                for (int j = 0; j < lista.Count; j++)
                {
                    if (ato.Codigo == lista[j].Ato.Codigo && lista[j].Status <= 2)
                    {
                        e.Result = "error 2";
                        return;
                    }
                    else if (ato.Codigo == lista[j].Ato.Codigo && lista[j].Status == 3)
                    {
                        lista[j].Status = 2;
                        e.Result = TransformaListAto(lista);
                        return;
                    }
                }

                String objAto = "";

                objAto += Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO").ToString())).Id;
                objAto += "," + Singleton<AtoBLL>.Instance.SelectByKey(glAtos.Value).Id;
                objAto += "," + 2;
                objAto += txQtd.Text != null && txQtd.Text != "" ? "," + int.Parse(txQtd.Text) : "," + 0;

                list += ";" + objAto;

                e.Result = list;
                return;
            }
            else
            {
                int index = -1;
                for (int i = 0; i < lista.Count; i++)
                {
                    if (ato.Codigo == lista[i].Ato.Codigo)
                        index = i;
                }
                lista[index].Qtde = int.Parse(txQtd.Text);
                e.Result = TransformaListAto(lista);
            }
        }

        protected void cbAcao_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            string[] dados = e.Parameter.Split(',');
            int indexList = -1;

            var ato = Singleton<AtoBLL>.Instance.SelectByKey(int.Parse(gvAtosAlvara.GetRowValues(int.Parse(dados[0]), "Ato.Id").ToString()));
            var list = RetornaListAtosPorListaString(hfGridList.Get("list").ToString());

            for (int i = 0; i < list.Count; i++)
            {
                if (ato.Codigo == list[i].Ato.Codigo)
                    indexList = i;
            }

            if (indexList > -1)
            {
                if (dados[1] == "btnInativar" && list[indexList].Status != 3)
                {
                    list[indexList].Status = 3;
                }
                else if (dados[1] == "btnAtivar" && list[indexList].Status > 2)
                {
                    list[indexList].Status = 2;
                }
                else if (dados[1] == "btnEdit" && list[indexList].Qtde > 0)
                {
                    e.Result = "2/" + dados[0];
                    return;
                }
            }

            e.Result = "1/" + TransformaListAto(list);
            return;
        }

        protected void cbEdit_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            if (gvAtosAlvara.EditingRowVisibleIndex >= 0)
            {
                var glAtos = gvAtosAlvara.FindEditFormTemplateControl("glAtos") as ASPxGridLookup;
                var txQtd = gvAtosAlvara.FindEditFormTemplateControl("txQtde") as ASPxTextBox;
                var ato = Singleton<AtoBLL>.Instance.SelectByKey(int.Parse(gvAtosAlvara.GetRowValues(gvAtosAlvara.EditingRowVisibleIndex, "Ato.Id").ToString()));
                var list = RetornaListAtosPorListaString(hfGridList.Get("list").ToString());
                int ind = -1;

                for (int i = 0; i < list.Count; i++)
                {
                    if (ato.Codigo == list[i].Ato.Codigo)
                        ind = i;
                }
                e.Result = ato.Id + ";" + list[ind].Qtde;
                return;
            }

            e.Result = "false";
        }

        protected void cbGravarDeferido_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            ITransaction trans = Singleton<VsFiscalizacaoSetorBLL>.Instance.CurrentSession.BeginTransaction();

            try
            {
                var fiscSetor = Singleton<VsFiscalizacaoSetorBLL>.Instance.SelectByKey(int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID").ToString()));
                fiscSetor.UsuarioDeferimento = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
                fiscSetor.DataDeferimento = DateTime.Now;
                fiscSetor.Status = StatusFisc.DeferidoPeloCoordenador;
                var listFisc = Singleton<VsFiscalizacaoSetorBLL>.Instance.RetornaFiscSetoresAtuaisDaFiscalizacao(fiscSetor.Fiscalizacao.Id);

                bool podeDeferir = true;

                foreach (var fisc in listFisc)
                {
                    if (!fisc.DataDeferimento.HasValue && fisc.AnaliseAtual)
                        podeDeferir = false;
                }

                if (podeDeferir)
                {
                    if (fiscSetor.Status == StatusFisc.DeferidoPeloCoordenador && fiscSetor.Deferido == DeferidoFisc.Indeferido)
                    {
                        int idAlv = int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO").ToString());
                        var alvaraSanitario = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(idAlv);
                        var fiscalizacao = fiscSetor.Fiscalizacao;
                        fiscalizacao.StatusFiscalizacao = 3;
                        fiscalizacao.DataConclusao = DateTime.Now;
                        alvaraSanitario.Status = EnumStatusAlvara.Indeferido;
                        Singleton<VsFiscalizacaoBLL>.Instance.Update(fiscalizacao);
                        Singleton<AlvaraSanitarioBLL>.Instance.Update(alvaraSanitario);
                        ViProcessoERPCDL processoERP = Singleton<ViProcessoERPBLL>.Instance.SelectByKey(fiscSetor.Fiscalizacao.Processo.ChaveErpProtocolo);
                        Singleton<SwFiscFiscalizacaoBLL>.Instance.CriaAndamentoDepartamento(fiscSetor.Fiscalizacao.Processo.Id, int.Parse(processoERP.DepartamentoOrigem), 16587, "Processo indeferido pelo setor " + fiscSetor.Setor.Descricao + ", motivo: " + fiscSetor.Parecer, Convert.ToInt32(processoERP.TipoProtocolo), DateTime.Now, "Indeferido");
                    }
                    else
                    {
                        var fisc = fiscSetor.Fiscalizacao;
                        fisc.DataConclusao = DateTime.Now;
                        Singleton<VsFiscalizacaoBLL>.Instance.Update(fisc);
                        ViProcessoERPCDL processoERP = Singleton<ViProcessoERPBLL>.Instance.SelectByKey(fiscSetor.Fiscalizacao.Processo.ChaveErpProtocolo);
                        Singleton<SwFiscFiscalizacaoBLL>.Instance.CriaAndamentoDepartamento(fiscSetor.Fiscalizacao.Processo.Id, int.Parse(processoERP.DepartamentoOrigem), 16587, "Encaminhado para o setor administrativo.");
                    }
                }

                Singleton<VsFiscalizacaoSetorBLL>.Instance.Update(fiscSetor);
                trans.Commit();
            }
            catch (Exception ex)
            {
                LogToken tk = Global.Log(ex);
                trans.Rollback();
                Master.MostrarAvisoCallback("Ocorreu um problema ao gravar a análise. Erro: " + tk.Token + ".", cbAtos);
            }
        }

        protected void cbGravarIndeferido_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            ITransaction trans = Singleton<VsFiscalizacaoSetorBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                var fiscAnt = Singleton<VsFiscalizacaoSetorBLL>.Instance.SelectByKey(int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID").ToString()));
                Singleton<VsFiscalizacaoSetorBLL>.Instance.IndeferirFiscSetor(
                    fiscAnt,
                    StatusFisc.IndeferidoPeloCoordenador,
                    StatusFisc.EnviadoParaOFiscal,
                    OrigemFisc.IndeferidoPeloCoordenador,
                    memoObservacao.Text);

                ViProcessoERPCDL processoERP = Singleton<ViProcessoERPBLL>.Instance.SelectByKey(fiscAnt.Fiscalizacao.Processo.ChaveErpProtocolo);
                Singleton<SwFiscFiscalizacaoBLL>.Instance.CriaAndamentoDepartamento(fiscAnt.Fiscalizacao.Processo.Id, int.Parse(processoERP.DepartamentoOrigem), int.Parse(processoERP.DepartamentoDestino), "Revisão do parecer do processo.");
                trans.Commit();
            }
            catch (Exception ex)
            {
                LogToken tk = Global.Log(ex);
                trans.Rollback();
                Master.MostrarAvisoCallback("Ocorreu um problema ao gravar a análise. Erro: " + tk.Token + ".", cbAtos);
            }
        }

        protected void cbpParecer_Callback(object sender, CallbackEventArgsBase e)
        {
            if (hfId.Contains("visibleIndex") && hfId.Get("visibleIndex") != null)
            {
                var fiscSetor = Singleton<VsFiscalizacaoSetorBLL>.Instance.SelectByKey(int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID").ToString()));
                lbEstParecer.Text += fiscSetor.Deferido;
                memoParecerFisc.Text = fiscSetor.Parecer;
            }
        }

        protected void gvFiscaisSetor_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gvFiscaisSetor.DataBind();
            var fiscSetor = Singleton<VsFiscalizacaoSetorBLL>.Instance.SelectByKey(int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID").ToString()));
            var listFisc = Singleton<VsFiscalizacaoParecerFiscalBLL>.Instance.RetornaListaPorFiscalizacaoSetor(fiscSetor.Setor.Id);

            for (int i = 0; i < gvFiscaisSetor.VisibleRowCount; i++)
                for (int j = 0; j < listFisc.Count; j++)
                {
                    int idFisc = int.Parse(gvFiscaisSetor.GetRowValues(i, "Id").ToString());
                    if (idFisc == listFisc[j].Fiscal.Id)
                        gvFiscaisSetor.Selection.SelectRow(i);
                }
        }

        protected void odsFiscais_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (hfId.Contains("visibleIndex") && hfId.Get("visibleIndex") != null)
            {
                var fiscSetor = Singleton<VsFiscalizacaoSetorBLL>.Instance.SelectByKey(int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID").ToString()));
                e.InputParameters["idSetor"] = fiscSetor.Setor.Id;
            }
        }

        protected void cbDevolverFisc_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            ITransaction trans = Singleton<VsFiscalizacaoSetorBLL>.Instance.CurrentSession.BeginTransaction();

            try
            {
                if (hfId.Contains("visibleIndex") && hfId.Get("visibleIndex") != null)
                {
                    var fiscSetor = Singleton<VsFiscalizacaoSetorBLL>.Instance.SelectByKey(int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID").ToString()));
                    fiscSetor.Status = StatusFisc.EnviadoParaOFiscal;
                    Singleton<VsFiscalizacaoSetorBLL>.Instance.Update(fiscSetor);

                    var listFisc = gvFiscaisSetor.GetSelectedFieldValues("Fiscal.Id");
                    for (int i = 0; i < listFisc.Count; i++)
                    {
                        var fisc = new FiscalizacaoFiscalCDL();
                        fisc.FiscalizacaoSetor = fiscSetor;
                        fisc.Fiscalizacao = fiscSetor.Fiscalizacao;
                        fisc.Fiscal = Singleton<FiscalBLL>.Instance.SelectByKey(int.Parse(listFisc[i].ToString()));
                        Singleton<FiscalizacaoFiscalBLL>.Instance.Insert(fisc);
                    }

                    ViProcessoERPCDL processoERP = Singleton<ViProcessoERPBLL>.Instance.SelectByKey(fiscSetor.Fiscalizacao.Processo.ChaveErpProtocolo);
                    Singleton<SwFiscFiscalizacaoBLL>.Instance.CriaAndamentoDepartamento(fiscSetor.Fiscalizacao.Processo.Id, int.Parse(processoERP.DepartamentoOrigem), int.Parse(processoERP.DepartamentoDestino), "Revisão do parecer do processo.");
                }

                trans.Commit();
            }
            catch (Exception ex)
            {
                LogToken tk = Global.Log(ex);
                trans.Rollback();
                Master.MostrarAvisoCallback("Ocorreu um problema ao devolver a fiscalização. Erro: " + tk.Token + ".", cbAtos);
            }
        }

        protected void odsFiscaisParecer_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (hfId.Contains("visibleIndex") && hfId.Get("visibleIndex") != null)
            {
                var fiscSetor = Singleton<VsFiscalizacaoSetorBLL>.Instance.SelectByKey(int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID").ToString()));
                e.InputParameters["idFiscSetor"] = fiscSetor.Id;
            }
        }

        protected void gvFiscaisSetorParecer_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gvFiscaisSetorParecer.DataBind();
        }

        protected void gridPrincipal_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gridPrincipal.Selection.UnselectAll();
            //for (int i = 0; i < gridPrincipal.VisibleRowCount; i++)
            //{
            //    if (gridPrincipal.IsRowExpanded(i))
            //        gridPrincipal.CollapseRow(i);
            //}

            gridPrincipal.DataBind();
        }

        protected void gvListaFiscalFisc_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gvListaFiscalFisc.DataBind();
        }

        protected void odsListaFiscaisFisc_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (hfId.Contains("visibleIndex") && hfId.Get("visibleIndex") != null)
            {
                e.InputParameters["idFiscSetor"] = int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID").ToString());
            }
            else
                e.Cancel = true;
        }

        protected void cbDefSelctItens_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            ITransaction trans = Singleton<VsFiscalizacaoSetorBLL>.Instance.CurrentSession.BeginTransaction();

            try
            {
                foreach (var fiscSetId in gridPrincipal.GetSelectedFieldValues("ID"))
                {
                    var fiscSetor = Singleton<VsFiscalizacaoSetorBLL>.Instance.SelectByKey(int.Parse(fiscSetId.ToString()));
                    fiscSetor.UsuarioDeferimento = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
                    fiscSetor.DataDeferimento = DateTime.Now;
                    fiscSetor.Status = StatusFisc.DeferidoPeloCoordenador;
                    var listFisc = Singleton<VsFiscalizacaoSetorBLL>.Instance.RetornaFiscSetoresAtuaisDaFiscalizacao(fiscSetor.Fiscalizacao.Id);

                    bool podeDeferir = true;

                    foreach (var fisc in listFisc)
                    {
                        if (!fisc.DataDeferimento.HasValue && fisc.AnaliseAtual)
                            podeDeferir = false;
                    }

                    if (podeDeferir)
                    {
                        if (fiscSetor.Status == StatusFisc.DeferidoPeloCoordenador && fiscSetor.Deferido == DeferidoFisc.Indeferido)
                        {
                            int idAlv = int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID_ALVARA_SANITARIO").ToString());
                            var alvaraSanitario = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(idAlv);
                            var fiscalizacao = fiscSetor.Fiscalizacao;
                            fiscalizacao.StatusFiscalizacao = 3;
                            fiscalizacao.DataConclusao = DateTime.Now;
                            alvaraSanitario.Status = EnumStatusAlvara.Indeferido;
                            Singleton<VsFiscalizacaoBLL>.Instance.Update(fiscalizacao);
                            Singleton<AlvaraSanitarioBLL>.Instance.Update(alvaraSanitario);
                        }
                        else
                        {
                            var fisc = Singleton<VsFiscalizacaoBLL>.Instance.SelectByKey(fiscSetor.Fiscalizacao.Id);
                            fisc.DataConclusao = DateTime.Now;
                            Singleton<VsFiscalizacaoBLL>.Instance.Update(fisc);
                        }
                    }

                    Singleton<VsFiscalizacaoSetorBLL>.Instance.Update(fiscSetor);
                }
                trans.Commit();
            }
            catch (Exception ex)
            {
                LogToken tk = Global.Log(ex);
                trans.Rollback();
                Master.MostrarAvisoCallback("Ocorreu um problema ao gravar a análise. Erro: " + tk.Token + ".", cbAtos);
            }
        }

        protected void cbFecharPopupIncluirFiscais_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            int visibleIndex = int.Parse(hfId.Get("visibleIndex").ToString());
            int idFiscSetor = Convert.ToInt32(hfId.Get("idFisc"));//Convert.ToInt32(gridPrincipal.GetRowValues(visibleIndex, "ID").ToString());

            //if (idFiscSetor )
                //return;

            IList<FiscalizacaoFiscalCDL> fiscais = Singleton<FiscalizacaoFiscalBLL>.Instance.SelectFiscaisPorFiscSetor(idFiscSetor);
            if (fiscais.Count > 0)
            {
                ITransaction trans = Singleton<VsFiscalizacaoSetorBLL>.Instance.CurrentSession.BeginTransaction();
                try
                {
                    VsFiscalizacaoSetorCDL fiscSetor = Singleton<VsFiscalizacaoSetorBLL>.Instance.SelectByKey(idFiscSetor);
                    if (fiscSetor == null)
                        throw new Exception("VsFiscalizacaoSetorCDL#" + idFiscSetor + " não encontrado.");

                    fiscSetor.Status = StatusFisc.EnviadoParaOFiscal;
                    Singleton<VsFiscalizacaoSetorBLL>.Instance.Update(fiscSetor);
                    trans.Commit();
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    LogToken token = Global.Log(ex);
                    Master.MostrarAvisoCallback("Ocorreu um erro ao atualizar o status da fiscalização.\n Código do erro: " + token.Token, btFecharPopupIncluirFiscais);
                }
            }
            else if (fiscais == null || fiscais.Count == 0)
            {
                VsFiscalizacaoSetorCDL fiscSetor = Singleton<VsFiscalizacaoSetorBLL>.Instance.SelectByKey(idFiscSetor);
                fiscSetor.Status = StatusFisc.AguardandoEnvioParaFiscal;
                Singleton<VsFiscalizacaoSetorBLL>.Instance.Update(fiscSetor);
                Master.MostrarAvisoCallback("Este processo será movido para a lista de processos aguardando envio para fiscais pois todos os fiscais foram removidos deste processo. Utilize o filtro 'Processos aguardando envio para fiscais' para visualizá-lo e posteriormente encaminhar para um fiscal.", btFecharPopupIncluirFiscais);
            }
        }

        public bool RetornaSePodeEditarOcorrencia(int index)
        {
            var fiscal = Singleton<FiscalBLL>.Instance.RetornaFiscalPorIdUsuario(int.Parse(Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().IdUsuarioSiatu));
            var gvSubPrincipal = gridPrincipal.FindDetailRowTemplateControl(int.Parse(hfId.Get("visibleIndex").ToString()), "gvSubPrincipal") as ASPxGridView;

            if (gvSubPrincipal == null)
                return false;

            var ocorrencia = Singleton<FiscalizacaoOcorrenciaBLL>.Instance.SelectByKey(gvSubPrincipal.GetRowValues(index, "Id"));

            if (ocorrencia == null)
                return false;

            var listOCorrencias = Singleton<FiscalizacaoOcorrenciaBLL>.Instance.RetornaListaOcorrenPorFiscalizacao(ocorrencia.Fiscalizacao.Id);

            var maxId = listOCorrencias.Max(obj => obj.Id);

            if (ocorrencia.Id == maxId && ocorrencia.Fiscal == fiscal)
            {
                return true;
            }
            else
                return false;
        }

        protected void memoObs_Init(object sender, EventArgs e)
        {
            if (hfId.Contains("vbIndex") && hfId.Get("vbIndex") != null)
                memoObs.ClientEnabled = RetornaSePodeEditarOcorrencia(int.Parse(hfId.Get("vbIndex").ToString()));
        }

        protected void btnGravarOcorrencia_Init(object sender, EventArgs e)
        {
            if (hfId.Contains("vbIndex") && hfId.Get("vbIndex") != null)
                btnGravarOcorrencia.ClientEnabled = RetornaSePodeEditarOcorrencia(int.Parse(hfId.Get("vbIndex").ToString()));
        }

        protected void dtRetorno_Init(object sender, EventArgs e)
        {
            if (hfId.Contains("vbIndex") && hfId.Get("vbIndex") != null)
                dtRetorno.ClientEnabled = RetornaSePodeEditarOcorrencia(int.Parse(hfId.Get("vbIndex").ToString()));
        }

        protected void memoAvisoVerbal_Init(object sender, EventArgs e)
        {
            if (hfId.Contains("vbIndex") && hfId.Get("vbIndex") != null)
                memoAvisoVerbal.ClientEnabled = RetornaSePodeEditarOcorrencia(int.Parse(hfId.Get("vbIndex").ToString()));
        }

        protected void gravarAvisoVerbal_Init(object sender, EventArgs e)
        {
            if (hfId.Contains("vbIndex") && hfId.Get("vbIndex") != null)
                gravarAvisoVerbal.ClientEnabled = RetornaSePodeEditarOcorrencia(int.Parse(hfId.Get("vbIndex").ToString()));
        }

        protected void tbNumInfra_Init(object sender, EventArgs e)
        {
            if (hfId.Contains("vbIndex") && hfId.Get("vbIndex") != null)
                tbNumInfra.ClientEnabled = RetornaSePodeEditarOcorrencia(int.Parse(hfId.Get("vbIndex").ToString()));
        }

        protected void dtInfra_Init(object sender, EventArgs e)
        {
            if (hfId.Contains("vbIndex") && hfId.Get("vbIndex") != null)
                dtInfra.ClientEnabled = RetornaSePodeEditarOcorrencia(int.Parse(hfId.Get("vbIndex").ToString()));
        }

        protected void memoObsInfra_Init(object sender, EventArgs e)
        {
            if (hfId.Contains("vbIndex") && hfId.Get("vbIndex") != null)
                memoObsInfra.ClientEnabled = RetornaSePodeEditarOcorrencia(int.Parse(hfId.Get("vbIndex").ToString()));
        }

        protected void memoEnquadramento_Init(object sender, EventArgs e)
        {
            if (hfId.Contains("vbIndex") && hfId.Get("vbIndex") != null)
                memoEnquadramento.ClientEnabled = RetornaSePodeEditarOcorrencia(int.Parse(hfId.Get("vbIndex").ToString()));
        }

        protected void btnGravarInfra_Init(object sender, EventArgs e)
        {
            if (hfId.Contains("vbIndex") && hfId.Get("vbIndex") != null)
                btnGravarInfra.ClientEnabled = RetornaSePodeEditarOcorrencia(int.Parse(hfId.Get("vbIndex").ToString()));
        }

        protected void btnGravarInt_Init(object sender, EventArgs e)
        {
            if (hfId.Contains("vbIndex") && hfId.Get("vbIndex") != null)
                btnGravarInt.ClientEnabled = RetornaSePodeEditarOcorrencia(int.Parse(hfId.Get("vbIndex").ToString()));
        }

        protected void memoIntEnquadra_Init(object sender, EventArgs e)
        {
            if (hfId.Contains("vbIndex") && hfId.Get("vbIndex") != null)
                memoIntEnquadra.ClientEnabled = RetornaSePodeEditarOcorrencia(int.Parse(hfId.Get("vbIndex").ToString()));
        }

        protected void tbNumInt_Init(object sender, EventArgs e)
        {
            if (hfId.Contains("vbIndex") && hfId.Get("vbIndex") != null)
                tbNumInt.ClientEnabled = RetornaSePodeEditarOcorrencia(int.Parse(hfId.Get("vbIndex").ToString()));
        }

        protected void dtIntimacao_Init(object sender, EventArgs e)
        {
            if (hfId.Contains("vbIndex") && hfId.Get("vbIndex") != null)
                dtIntimacao.ClientEnabled = RetornaSePodeEditarOcorrencia(int.Parse(hfId.Get("vbIndex").ToString()));
        }

        protected void dtIntRetorno_Init(object sender, EventArgs e)
        {
            if (hfId.Contains("vbIndex") && hfId.Get("vbIndex") != null)
                dtIntRetorno.ClientEnabled = RetornaSePodeEditarOcorrencia(int.Parse(hfId.Get("vbIndex").ToString()));
        }

        protected void odsAtos_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (cbxSetores.Value != null)
                e.InputParameters["idSetor"] = cbxSetores.Value;
        }

        protected void tkAtos_Callback(object sender, CallbackEventArgsBase e)
        {
            tkAtos.DataBind();
        }

        protected void cbDownloadArq_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            var doc = Singleton<VsDocProcessoUploadBLL>.Instance.GetUltimoUploadDocumentoProcesso(Convert.ToInt32(gvDocumentos.GetRowValues(Convert.ToInt32(e.Parameter), "Id")));
            if (doc != null)
            {
                byte[] arquivo = null;

                var procFile = Singleton<VsDocProcessoUploadBLL>.Instance.SelectByKey(doc.Id);
                if (procFile.Arquivo != null)
                    arquivo = procFile.Arquivo.Arquivo;

                if (arquivo == null)
                    Master.MostrarAvisoCallback("O arquivo parece estar corrompido. É necessário indeferir a análise de documentos e solicitar o reenvio do arquivo.", cbDownloadArq);
                else
                    ASPxWebControl.RedirectOnCallback("~/Pages/Alvara/Alvara/DocumentosPendentes/BaixarArquivo.aspx?id=" + doc.Id);
            }
        }

        protected void gvDocumentos_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gvDocumentos.DataBind();
        }

        protected void gvDocumentos_CustomUnboundColumnData(object sender, ASPxGridViewColumnDataEventArgs e)
        {
            if (e.Column.FieldName == "DescDoc")
            {
                var docProc = Singleton<VsDocProcessoBLL>.Instance.SelectByKey(Convert.ToInt32(gvDocumentos.GetRowValues(e.ListSourceRowIndex, "Id")));
                var doc = Singleton<DocumentoBLL>.Instance.SelectByKey(docProc.IdDocumento);
                e.Value = doc.Descricao;
            }
            else if (e.Column.FieldName == "StatusDoc")
            {
                var doc = Singleton<VsDocProcessoUploadBLL>.Instance.GetUltimoUploadDocumentoProcesso(Convert.ToInt32(gvDocumentos.GetRowValues(e.ListSourceRowIndex, "Id")));
                if (doc == null)
                    e.Value = "Arquivo não Enviado";
                else if (!doc.Deferido && String.IsNullOrEmpty(doc.Descricao_deferido))
                    e.Value = "Em Análise";
                else if (!doc.Deferido && !String.IsNullOrEmpty(doc.Descricao_deferido))
                    e.Value = "Indeferido";
                else if (doc.Deferido)
                    e.Value = "Deferido";
            }
            else if (e.Column.FieldName == "DataEnv")
            {
                var doc = Singleton<VsDocProcessoUploadBLL>.Instance.GetUltimoUploadDocumentoProcesso(Convert.ToInt32(gvDocumentos.GetRowValues(e.ListSourceRowIndex, "Id")));
                if (doc != null)
                    e.Value = doc.Data_recebimento;
            }
        }

        protected void gvDocumentos_Load(object sender, EventArgs e)
        {
            if (hfId.Contains("visibleIndex") && hfId.Get("visibleIndex") != null && gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID") != null)
            {
                var fiscSetor = Singleton<VsFiscalizacaoSetorBLL>.Instance.SelectByKey(int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId.Get("visibleIndex").ToString()), "ID").ToString()));
                gvDocumentos.DataSource = Singleton<VsDocProcessoBLL>.Instance.RetornaListaDocumentosProcesso(fiscSetor.Fiscalizacao.Processo.Id);
            }
        }
        protected void gvAtosInclusao_CustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            gvAtosInclusao.DataBind();
        }

        protected void odsAtosInclusao_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (!hfId.Contains("visibleIndex"))
                return;

            int visibleIndex = int.Parse(hfId["visibleIndex"].ToString());

            if (gridPrincipal.GetRowValues(visibleIndex, "ID_INCLUSAO_ATIV") == null)
                return;

            var idInc = int.Parse(gridPrincipal.GetRowValues(visibleIndex, "ID_INCLUSAO_ATIV").ToString());

            e.InputParameters["idInclusao"] = idInc;
        }

        protected void FHyperLink9_Init(object sender, EventArgs e)
        {
            var link = sender as ASPxHyperLink;
            if (!hfId.Contains("visibleIndex"))
                return;

            int visibleIndex = int.Parse(hfId["visibleIndex"].ToString());
            link.ClientVisible = !(gridPrincipal.GetRowValues(visibleIndex, "ID_INCLUSAO_ATIV") == null);
        }

        protected void gvAtosInclusao_CustomUnboundColumnData(object sender, ASPxGridViewColumnDataEventArgs e)
        {
            if (e.Column.FieldName.Equals("EstadoAto"))
            {
                var status = Singleton<VsAlvaraInclusaoAtoBLL>.Instance.SelectByKey(Convert.ToInt32(e.GetListSourceFieldValue(e.ListSourceRowIndex, "Id"))).Status;

                switch ((int)status)
                {
                    case 1: e.Value = "Ativo";
                        break;
                    case 2: e.Value = "Ativo adicionado pelo fiscal";
                        break;
                    case 3: e.Value = "Inativo";
                        break;
                }
            }
        }

        protected void cbpAtosEdit_Callback(object sender, CallbackEventArgsBase e)
        {
            if (hfIdAto.Contains("idAto") && !String.IsNullOrEmpty(hfIdAto.Get("idAto").ToString()))
            {
                var ato = Singleton<VsAlvaraInclusaoAtoBLL>.Instance.SelectByKey(Convert.ToInt32(hfIdAto.Get("idAto").ToString()));
                glAtosEdit.Value = ato.Ato.Id;
                seQtdAto.Value = ato.Quantidade;
            }
            else
            {
                glAtosEdit.Value = null;
                seQtdAto.Value = 0;
            }
        }

        protected void glAtosEdit_Load(object sender, EventArgs e)
        {
            (sender as ASPxGridLookup).GridView.Width = 500;
        }

        protected void cbStatusAto_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            string[] parametros = e.Parameter.Split('/');
            if (parametros[0].Equals("Inativar"))
            {
                var index = Convert.ToInt32(parametros[1]);
                var ato = Singleton<VsAlvaraInclusaoAtoBLL>.Instance.SelectByKey(Convert.ToInt32(gvAtosInclusao.GetRowValues(index, "Id")));
                ato.Status = StatusInclusao.Inativo;
                Singleton<VsAlvaraInclusaoAtoBLL>.Instance.Update(ato);
            }
            else if (parametros[0].Equals("Ativar"))
            {
                var index = Convert.ToInt32(parametros[1]);
                var ato = Singleton<VsAlvaraInclusaoAtoBLL>.Instance.SelectByKey(Convert.ToInt32(gvAtosInclusao.GetRowValues(index, "Id")));
                ato.Status = StatusInclusao.AtivoAdicionadoPeloFiscal;
                Singleton<VsAlvaraInclusaoAtoBLL>.Instance.Update(ato);
            }
        }

        protected void cbGravarAtoEdit_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            var callback = cbpAtosEdit.FindControl("cbGravarAtoEdit") as ASPxCallback;
            var ato = Singleton<AtoBLL>.Instance.SelectByKey(Convert.ToInt32(glAtosEdit.Value));
            var qtd = seQtdAto.Value;
            var listAtos = Singleton<VsAlvaraInclusaoAtoBLL>.Instance.RetornaItensPorInclusaoAtividade(int.Parse(gridPrincipal.GetRowValues(int.Parse(hfId["visibleIndex"].ToString()), "ID_INCLUSAO_ATIV").ToString()));

            if (!hfIdAto.Contains("idAto"))
            {
                foreach(var atoInc in listAtos)
                    if(atoInc.Ato.Id == ato.Id)
                    {
                        Master.MostrarAvisoCallback("Este ato já existe.",callback);
                        return;
                    }
            }

            if(ato.RequerQtdade && Convert.ToInt32(seQtdAto.Value) < 1)
            {
                Master.MostrarAvisoCallback("Este ato requer ao menos uma quantidade.",callback);
                return;
            }

            if (!hfId.Contains("visibleIndex"))
                return;

            int visibleIndex = int.Parse(hfId["visibleIndex"].ToString());

            var trans = Singleton<VsAlvaraInclusaoAtoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                var idInc = int.Parse(gridPrincipal.GetRowValues(visibleIndex, "ID_INCLUSAO_ATIV").ToString());
                var atoInc = new VsAlvaraInclusaoAtoCDL();
                atoInc.Ato = ato;
                atoInc.Status = StatusInclusao.AtivoAdicionadoPeloFiscal;
                atoInc.AlvaraInclusaoAtividade = Singleton<VsAlvaraInclusaoAtividadeBLL>.Instance.SelectByKey(idInc);
                atoInc.Quantidade = ato.RequerQtdade ? Convert.ToInt32(seQtdAto.Value) : 1;
                Singleton<VsAlvaraInclusaoAtoBLL>.Instance.Insert(atoInc);

                trans.Commit();
            }
            catch(Exception ex)
            {
                trans.Rollback();
                var token = Global.Log(ex);
                Master.MostrarAvisoCallback("Ocorreu um erro ao adicionar o ato. Erro: " + token, callback);
            }
        }
    }
}