using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Framework;
using FEESC.Framework.BLL;
using DevExpress.Web;
using FEESC.Model.BLL.Visa;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Visa;
using NHibernate;
using FEESC.Model.CDL.Fluxo;
using FEESC.Model.BLL.Fluxo;
using DevExpress.XtraPrinting;
using DevExpress.Export;

namespace Visa.Pages.Administrativo
{
    public partial class CadSetorFiscalizacao : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        private int IndexLinhaExpandida()
        {
            if (hfLinhaExpandida.Contains("index"))
                return Convert.ToInt32(hfLinhaExpandida.Get("index"));

            return 0;
        }

        protected void gridSetores_RowInserting(object sender, DevExpress.Web.Data.ASPxDataInsertingEventArgs e)
        {
            var idUsuario = Convert.ToInt32(e.NewValues["Responsavel.Id"]);
            e.NewValues.Add("Responsavel", Singleton<SisUsuarioBLL>.Instance.SelectByKey(idUsuario));

            e.NewValues.Add("Aplicacao", 3);
            e.NewValues.Add("DataCriacao", DateTime.Now);

            e.NewValues.Remove("Responsavel.Id");

        }

        protected void gridSetores_RowUpdating(object sender, DevExpress.Web.Data.ASPxDataUpdatingEventArgs e)
        {
            var idUsuario = Convert.ToInt32(e.NewValues["Responsavel.Id"]);
            e.NewValues.Add("Responsavel", Singleton<SisUsuarioBLL>.Instance.SelectByKey(idUsuario));

            e.NewValues.Add("Aplicacao", 3);
            e.NewValues.Add("DataCriacao", gridSetores.GetRowValuesByKeyValue(e.Keys["Id"], "DataCriacao"));

            e.NewValues.Remove("Responsavel.Id");
            e.OldValues.Remove("Responsavel.Id");
        }

        protected void odsAtoSetor_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            var numLinhaExpandida = IndexLinhaExpandida();

            if (numLinhaExpandida == 0)
            {
                e.Cancel = true;
                return;
            }

            var id = Convert.ToInt32(gridSetores.GetRowValues(Convert.ToInt32(numLinhaExpandida), "Id"));
            e.InputParameters["idSetor"] = id;
        }

        protected void odsAtoSetor1_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            var numLinhaExpandida = IndexLinhaExpandida();

            if (numLinhaExpandida == 0)
            {
                e.Cancel = true;
                return;
            }

            var id = Convert.ToInt32(gridSetores.GetRowValues(Convert.ToInt32(numLinhaExpandida), "Id"));
            e.InputParameters["idSetor"] = id;

            e.InputParameters["ativo"] = cbxRelatorioSomenteAtosAtivos.Checked;
        }

        protected void gridAtos_CustomUnboundColumnData(object sender, ASPxGridViewColumnDataEventArgs e)
        {
            var grid = sender as ASPxGridView;
            var idAto = Convert.ToInt32(grid.GetRowValues(e.ListSourceRowIndex, "Id_Ato"));

            if (e.Column.FieldName.Equals("codigo"))
            {
                e.Value = Singleton<AtoBLL>.Instance.RetornaCodigoPorIdAto(idAto);
            }

            if (e.Column.FieldName.Equals("descricao"))
            {
                e.Value = Singleton<AtoBLL>.Instance.RetornaDescricaoPorIdAto(idAto);
            }

            if (e.Column.FieldName.Equals("ativo"))
            {
                e.Value = Singleton<AtoBLL>.Instance.RetornaCampoAtivoPorIdAto(idAto) ? "Ativo" : "Inativo";
            }
        }

        protected void gridAtosParaVincular_CustomUnboundColumnData(object sender, ASPxGridViewColumnDataEventArgs e)
        {
            var grid = sender as ASPxGridView;
            var idAto = Convert.ToInt32(grid.GetRowValues(e.ListSourceRowIndex, "Id_Ato"));

            if (e.Column.FieldName.Equals("codigo"))
            {
                e.Value = Singleton<AtoBLL>.Instance.RetornaCodigoPorIdAto(idAto);
            }

            if (e.Column.FieldName.Equals("descricao"))
            {
                e.Value = Singleton<AtoBLL>.Instance.RetornaDescricaoPorIdAto(idAto);
            }

            if (e.Column.FieldName.Equals("ativo"))
            {
                e.Value = Singleton<AtoBLL>.Instance.RetornaCampoAtivoPorIdAto(idAto);
            }
        }

        protected void ASPxCallbackAtos_Callback(object source, CallbackEventArgs e)
        {

            var numLinhaExpandida = IndexLinhaExpandida();

            if (numLinhaExpandida == 0)
                return;

            var idSetor = Convert.ToInt32(gridSetores.GetRowValues(Convert.ToInt32(numLinhaExpandida), "Id"));
            int idAto = Convert.ToInt32(e.Parameter);

            var atoSetor = new VsAtoSetorFiscalizacaoCDL();
            atoSetor.Id_Ato = idAto;
            atoSetor.Id_Setor = idSetor;

            ITransaction trans = Singleton<VsAtoSetorFiscalizacaoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                Singleton<VsAtoSetorFiscalizacaoBLL>.Instance.Insert(atoSetor);
                trans.Commit();
                (Master as Page).FPopupMensagem.ApresentarMensagemCallback("Ato vinculado com sucesso.", "Sucesso", 300, FEESC.Componentes.Generico.FPopupMensagem.TipoMensagemFPopup.Ok, source as ASPxWebControl);
            }
            catch (Exception ex)
            {
                trans.Rollback();
                var tk = Global.Log(ex);
                //AVISO CUSTOMIZADO DO ERRO     
                (Master as Page).FPopupMensagem.ApresentarMensagemCallback("Ocorreu algum erro inserir o ato, Token: " + tk, "Erro", 300, FEESC.Componentes.Generico.FPopupMensagem.TipoMensagemFPopup.Erro, source as ASPxWebControl);
            }

        }

        protected void CallbackFiscais_Callback(object source, CallbackEventArgs e)
        {
            var numLinhaExpandida = IndexLinhaExpandida();

            if (numLinhaExpandida == 0)
                return;

            var idSetor = Convert.ToInt32(gridSetores.GetRowValues(Convert.ToInt32(numLinhaExpandida), "Id"));
            int idUsuario = Convert.ToInt32(e.Parameter);

            var fiscalSetor = new SwFiscFiscalSetorCDL();

            fiscalSetor.Fiscal = Singleton<FiscalBLL>.Instance.RetornaFiscalPorIdUsuario(Convert.ToInt32(idUsuario));
            fiscalSetor.Setor = Singleton<SwFiscSetorBLL>.Instance.SelectByKey(Convert.ToInt32(idSetor));
            fiscalSetor.Ativo = true;

            ITransaction trans = Singleton<VsAtoSetorFiscalizacaoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                Singleton<SwFiscFiscalSetorBLL>.Instance.Insert(fiscalSetor);
                trans.Commit();
                (Master as Page).FPopupMensagem.ApresentarMensagemCallback("Fiscal adicionado com sucesso.", "Sucesso", 300, FEESC.Componentes.Generico.FPopupMensagem.TipoMensagemFPopup.Ok, source as ASPxWebControl);

            }
            catch (Exception ex)
            {
                trans.Rollback();
                var tk = Global.Log(ex);
                //AVISO CUSTOMIZADO DO ERRO
                (Master as Page).FPopupMensagem.ApresentarMensagemCallback("Ocorreu algum erro inserir o fiscal, Token: " + tk, "Erro", 300, FEESC.Componentes.Generico.FPopupMensagem.TipoMensagemFPopup.Erro, source as ASPxWebControl);
            }
        }

        protected void CallbackResponsavel_Callback(object source, CallbackEventArgs e)
        {
            var numLinhaExpandida = IndexLinhaExpandida();

            if (numLinhaExpandida == 0)
                return;

            var idSetor = Convert.ToInt32(gridSetores.GetRowValues(Convert.ToInt32(numLinhaExpandida), "Id"));
            int idResponsavel = Convert.ToInt32(e.Parameter);

            var responsavelSetor = new VsResponsavelSetorCDL();

            var teste = Singleton<SisUsuarioBLL>.Instance.GetSisUsuario(Convert.ToInt32(idResponsavel));

            responsavelSetor.Responsavel = Singleton<SisUsuarioBLL>.Instance.GetSisUsuario(Convert.ToInt32(idResponsavel));
            responsavelSetor.Setor = Singleton<SwFiscSetorBLL>.Instance.SelectByKey(Convert.ToInt32(idSetor));

            ITransaction trans = Singleton<VsResponsavelSetorBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                Singleton<VsResponsavelSetorBLL>.Instance.Insert(responsavelSetor);
                trans.Commit();
                (Master as Page).FPopupMensagem.ApresentarMensagemCallback("Responsável adicionado com sucesso.", "Sucesso", 300, FEESC.Componentes.Generico.FPopupMensagem.TipoMensagemFPopup.Ok, source as ASPxWebControl);

            }
            catch (Exception ex)
            {
                trans.Rollback();
                var tk = Global.Log(ex);
                // AVISO CUSTOMIZADO DO ERRO
                (Master as Page).FPopupMensagem.ApresentarMensagemCallback("Ocorreu algum erro inserir o responsável, Token: " + tk, "Erro", 300, FEESC.Componentes.Generico.FPopupMensagem.TipoMensagemFPopup.Erro, source as ASPxWebControl);
            }
        }

        protected void btAtivaInativar_Load(object sender, EventArgs e)
        {
            var button = (sender as ASPxButton);
            var container = button.NamingContainer as GridViewDataItemTemplateContainer;

            var numLinhaExpandida = IndexLinhaExpandida();

            if (numLinhaExpandida == 0)
                return;

            var ativo = Convert.ToBoolean(gridFiscais.GetRowValues(container.VisibleIndex, "Ativo"));
            var id = Convert.ToInt32(gridFiscais.GetRowValues(container.VisibleIndex, "Id"));

            button.Text = ativo ? "Inativar" : "Ativar";

            button.ClientSideEvents.Click = @"
            function(s, e) {
                MostrarFLoadingPanel();
                callbackAtivarInativarFiscal.PerformCallback('" + id + @"');
            }";
        }

        protected void callbackAtivarInativarFiscal_Callback(object source, CallbackEventArgs e)
        {
            var idSwFiscFiscalSetorCDL = Convert.ToInt32(e.Parameter);

            var fiscFiscalSetor = Singleton<SwFiscFiscalSetorBLL>.Instance.SelectByKey(idSwFiscFiscalSetorCDL);

            Singleton<SwFiscFiscalSetorBLL>.Instance.AlteraStatusFiscFiscalSetor(fiscFiscalSetor);

            e.Result = VoltarProcesso(fiscFiscalSetor);
        }

        private string VoltarProcesso(SwFiscFiscalSetorCDL fiscFiscalSetor)
        {
            var trans = Singleton<ProcessoBLL>.Instance.CurrentSession.BeginTransaction();

            var msg = string.Empty;

            try
            {
                if (!fiscFiscalSetor.Ativo)
                {
                    Singleton<FiscalizacaoFiscalBLL>.Instance.VoltarProcessoSeFiscalForInativo(fiscFiscalSetor.Fiscal, trans);

                    trans.Commit();
                }

                msg = "Fiscal " + (fiscFiscalSetor.Ativo ? "ativado" : "inativado") + " com sucesso.";

                return msg;
            }
            catch (Exception ex)
            {
                trans.Rollback();
                var tk = Global.Log(ex);

                return "Ocorreu um erro ao tentar atualizar o fiscal. Token: " + tk.Token;
            }
        }

        protected void btImprimirRelatorioAtos_Click(object sender, EventArgs e)
        {
            gridViewExporter.WriteXlsxToResponse(new XlsxExportOptionsEx { ExportType = ExportType.WYSIWYG });

            cbxRelatorioSomenteAtosAtivos.Checked = false;
        }
    }
}