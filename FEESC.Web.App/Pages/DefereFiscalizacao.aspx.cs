using System;
using System.Data;
using System.Configuration;
using System.Collections;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using Coolite.Ext.Web;
using FEESC.Framework.CooliteTool.MessageFactory;
using FEESC.Framework;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using System.Collections.Generic;

namespace Visa.Pages
{
    public partial class DefereFiscalizacao : System.Web.UI.Page
    {
        private ProcessoCDL processo;
        private FEESC.Model.CDL.Visa.VsFiscalizacaoCDL fisc;

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        private void BuscaDadosProcessos()
        {
            StoreProcessos.DataBind();
        }

        protected void btProximo1_Click(object sender, EventArgs e)
        {
            RowSelectionModel smProcessos = this.GridPanelProcessos.SelectionModel.Primary as RowSelectionModel;
            if (smProcessos.SelectedRows.Count == 0)
                CooliteMsg.ShowMessageAviso("Selecione um Processo");
            else
            {
                HiddenFieldIdProcesso.Value = smProcessos.SelectedRows[0].RecordID;
                MultiView1.ActiveViewIndex = 1;
            }
        }

        private void BuscaDadosFiscalizacao()
        {
            processo = Singleton<ProcessoBLL>.Instance.SelectByKey(int.Parse(HiddenFieldIdProcesso.Value));
            fisc = Singleton<FEESC.Model.BLL.Visa.VsFiscalizacaoBLL>.Instance.SelectByProcesso(processo);
        }

        private void AtualizaControles()
        {
            TextFieldNumProcesso.Text = processo.Numero + "/" + processo.Exercicio.ToString();
            DateFieldDataEmissao.Value = DateTime.Today;
            txtObsAS.Text = "";
            txtDeferimento.Text = "";
            cbAtivDrogaria1.Checked = false;
            cbAtivDrogaria2.Checked = false;
            cbAtivDrogaria3.Checked = false;
            cbAtivDrogaria4.Checked = false;
            cbAtivDrogaria5.Checked = false;
            cbAtivDrogaria6.Checked = false;

            HiddenFieldIdFiscalizacao.Value = fisc.Id.ToString();
            FieldSetASLT.Visible = false;
            txtObsAS.Visible = false;
            FieldSetAtivDrogaria.Visible = false;
            if (fisc.AlvaraSanitario != null)
            {
                FieldSetASLT.Visible = true;
                FieldSetASLT.Title = "Informações do Alvará Sanitário";
                LabelASLT.Text = "Nro Alvará Sanitário";
                TextFieldASLT.Text = fisc.AlvaraSanitario.NroAlvaraAno;
                txtObsAS.Visible = true;
                if (fisc.AlvaraSanitario.DataValidade != null)
                    DateFieldDataValidade.Value = fisc.AlvaraSanitario.DataValidade;
                else
                    DateFieldDataValidade.Value = DateTime.Today.AddYears(1).AddDays(-1);

                foreach (AtoCDL a in fisc.AlvaraSanitario.Atos)
                    if (a.Codigo == "15123") // Drogaria
                        FieldSetAtivDrogaria.Visible = true;
            }
            else if (fisc.LicencaTransporte != null)
            {
                FieldSetASLT.Visible = true;
                FieldSetASLT.Title = "Informações da Licença Transporte";
                LabelASLT.Text = "Nro Licença Transporte";
                TextFieldASLT.Text = fisc.LicencaTransporte.NumeroLicencaAno;
                if (fisc.LicencaTransporte.DataValidade != null)
                    DateFieldDataValidade.Value = fisc.LicencaTransporte.DataValidade;
                else
                    DateFieldDataValidade.Value = DateTime.Today.AddYears(1).AddDays(-1);
            }
        }

        protected void View2_Activate(object sender, EventArgs e)
        {
            BuscaDadosFiscalizacao();
            AtualizaControles();
        }

        protected void btSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                if (String.IsNullOrEmpty(txtDeferimento.Text))
                    CooliteMsg.ShowMessageAviso("Informe o Deferimento");
                else
                {
                    // Monta lista de Atividades de Drogaria selecionadas
                    IList<String> listAtivDrogaria = new List<String>();
                    if (FieldSetAtivDrogaria.Visible) {
                        if (cbAtivDrogaria1.Checked)
                            listAtivDrogaria.Add(cbAtivDrogaria1.BoxLabel);
                        if (cbAtivDrogaria2.Checked)
                            listAtivDrogaria.Add(cbAtivDrogaria2.BoxLabel);
                        if (cbAtivDrogaria3.Checked)
                            listAtivDrogaria.Add(cbAtivDrogaria3.BoxLabel);
                        if (cbAtivDrogaria4.Checked)
                            listAtivDrogaria.Add(cbAtivDrogaria4.BoxLabel);
                        if (cbAtivDrogaria5.Checked)
                            listAtivDrogaria.Add(cbAtivDrogaria5.BoxLabel);
                        if (cbAtivDrogaria6.Checked)
                            listAtivDrogaria.Add(cbAtivDrogaria6.BoxLabel);
                    }
                    bool retorno = Singleton<FEESC.Model.BLL.Visa.VsFiscalizacaoBLL>.Instance.DefereFiscalizacao(int.Parse(HiddenFieldIdFiscalizacao.Value),
                        (DateTime)DateFieldDataEmissao.Value, (DateTime)DateFieldDataValidade.Value, txtDeferimento.Text, txtObsAS.Text, listAtivDrogaria);
                    if (retorno)
                    {
                        CooliteMsg.ShowMessageAviso("Deferimento efetuado com sucesso");
                        BuscaDadosProcessos();
                        MultiView1.ActiveViewIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                CooliteMsg.ShowMessageException(ex);
            }            
        }

        protected void btCancelar_Click(object sender, EventArgs e)
        {
            BuscaDadosProcessos();
            MultiView1.ActiveViewIndex = 0;
        }
    }
}
