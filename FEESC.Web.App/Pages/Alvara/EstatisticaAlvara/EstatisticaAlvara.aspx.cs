using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Visa;
using FEESC.Framework;
using FEESC.Model.BLL.Visa;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Siatu;
using FEESC.Componentes;
using DevExpress.XtraPrinting;
using System.Data;
using System.Configuration;

namespace Visa.Pages.Alvara.EstatisticaAlvara
{
    public partial class EstatisticaAlvara : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Pesquisar();
        }

        protected void btPesquisar_Click(object sender, EventArgs e)
        {
            Pesquisar();
        }

        private void Pesquisar()
        {
            var item = ASPxNavBar1.Groups[0].Items[0];
            var dtPeticaoInicio = item.FindControl("dtPeticaoInicio") as FDateEdit;
            var dtPeticaoFim = item.FindControl("dtPeticaoFim") as FDateEdit;
            var dtEmissaoInicio = item.FindControl("dtEmissaoInicio") as FDateEdit;
            var dtEmissaoFim = item.FindControl("dtEmissaoFim") as FDateEdit;
            var dtValidadeInicio = item.FindControl("dtValidadeInicio") as FDateEdit;
            var dtValidadeFim = item.FindControl("dtValidadeFim") as FDateEdit;
            var cbxBairro = item.FindControl("cbxBairro") as FComboBox;
            var cbxTipoProcesso = item.FindControl("cbxTipoProcesso") as FComboBox;
            var cbDtEmissaoNull = item.FindControl("cbDtEmissaoNull") as FCheckBox;
            var cbVencidosSemRenov = item.FindControl("cbVencidosSemRenov") as FCheckBox;
            var hfAtos = item.FindControl("hfAtos") as FHiddenField;
            var hfPessoas = item.FindControl("hfPessoas") as FHiddenField;

            DateTime? dtPetInicio = null;
            if (dtPeticaoInicio.Value != null)
                dtPetInicio = dtPeticaoInicio.Date;

            DateTime? dtPetFim = null;
            if (dtPeticaoFim.Value != null)
                dtPetFim = dtPeticaoFim.Date;

            DateTime? dtEmiInicio = null;
            if (dtEmissaoInicio.Value != null)
                dtEmiInicio = dtEmissaoInicio.Date;

            DateTime? dtEmiFim = null;
            if (dtEmissaoFim.Value != null)
                dtEmiFim = dtEmissaoFim.Date;

            DateTime? dtValInicio = null;
            if (dtValidadeInicio.Value != null)
                dtValInicio = dtValidadeInicio.Date;

            DateTime? dtValFim = null;
            if (dtValidadeFim.Value != null)
                dtValFim = dtValidadeFim.Date;

            int idBairro = cbxBairro.Value != null ? (int)cbxBairro.Value : 0;
            int idTipoProc = cbxTipoProcesso.Value != null ? (int)cbxTipoProcesso.Value : 0;

            List<int> idsAtos = null;
            List<int> idPessoas = null;

            if (hfAtos.Contains("ids") && hfAtos["ids"] != null)
            {
                var idsAtosSplit = hfAtos["ids"].ToString().Split(';');
                idsAtos = idsAtosSplit.Select(value => int.Parse(value)).ToList<int>();
            }

            if (hfPessoas.Contains("ids") && hfPessoas["ids"] != null)
            {
                var idsPessoasSplit = hfPessoas["ids"].ToString().Split(';');
                idPessoas = idsPessoasSplit.Select(value => int.Parse(value)).ToList<int>();
            }

            var sql = Singleton<AlvaraSanitarioEstatisticaBLL>.Instance.SqlRetornaAlvarasPesquisaEstatistica(dtPetInicio, dtPetFim, dtValInicio, dtValFim, dtEmiInicio, dtEmiFim, cbDtEmissaoNull.Checked, cbVencidosSemRenov.Checked, idBairro, idTipoProc, idsAtos, idPessoas);

            sqlDataSource.SelectCommand = sql;
            var result = (DataView)sqlDataSource.Select(DataSourceSelectArguments.Empty);

            if (result != null)
            {
                lbResultado.Text = "Total de alvarás sanitários encontrados: " + result.Count;
            }
            else
            {
                lbResultado.Text = "Nenhum alvará sanitário encontrado!";
            }

            gvAlvaras.DataSource = result;
            gvAlvaras.DataBind();
        }

        protected void btSelecAtos_Click(object sender, EventArgs e)
        {
            var item = ASPxNavBar1.Groups[0].Items[0];
            var hfAtos = item.FindControl("hfAtos") as FHiddenField;
            var gvAtosSelecionados = item.FindControl("gvAtosSelecionados") as FGridView;

            var ids = gvAtosSelecionar.GetSelectedFieldValues("Id").Cast<int>().Select(value => value.ToString()).ToList<string>();

            if (hfAtos.Contains("ids") && hfAtos["ids"] != null)
            {
                string idsHidden = (string)hfAtos["ids"];
                ids.AddRange(idsHidden.Split(';'));
            }

            var idsString = string.Join(";", ids.ToArray());
            hfAtos.Set("ids", idsString);

            var atos = Singleton<AtoBLL>.Instance.InstanciaListaPorId(ids.Select(value => int.Parse(value)).ToList<int>());
            var idsArray = atos.Select(value => value.Id.ToString()).ToArray();

            gvAtosSelecionados.DataSource = atos;
            gvAtosSelecionados.DataBind();

            gvAtosSelecionar.Selection.UnselectAll();

            popupAtos.ShowOnPageLoad = false;
        }

        protected void gvAtosSelecionados_CustomCallback(object sender, DevExpress.Web.ASPxGridViewCustomCallbackEventArgs e)
        {
            var item = ASPxNavBar1.Groups[0].Items[0];
            var hfAtos = item.FindControl("hfAtos") as FHiddenField;
            var gvAtosSelecionados = item.FindControl("gvAtosSelecionados") as FGridView;

            if (e.Parameters == "limpar")
            {
                hfAtos.Set("ids", null);
                gvAtosSelecionados.DataSource = null;
                gvAtosSelecionados.DataBind();
            }
            else
            {
                if (hfAtos.Contains("ids") && hfAtos["ids"] != null)
                {
                    var idsHidden = (string)hfAtos["ids"];
                    var idsSplit = idsHidden.Split(';').Select(value => int.Parse(value)).ToList<int>();

                    var source = Singleton<AtoBLL>.Instance.InstanciaListaPorId(idsSplit);
                    gvAtosSelecionados.DataSource = source;
                }
                else
                {
                    gvAtosSelecionados.DataSource = null;
                }
                gvAtosSelecionados.DataBind();
            }
        }

        protected void btPesquisarPessoa_Click(object sender, EventArgs e)
        {
            int cmc;
            int.TryParse(tbxPesqCmc.Text, out cmc);
            var pessoas = Singleton<ViPessoaTodasBLL>.Instance.PesquisaPessoasEstatisticaAlvara(
                tbxPesqNome.Text, tbxPesqCpfCnpj.Text, cmc);

            gvPessoasPesquisar.DataSource = pessoas;
            gvPessoasPesquisar.DataBind();
        }

        protected void btSelecPessoas_Click(object sender, EventArgs e)
        {
            var item = ASPxNavBar1.Groups[0].Items[0];
            var hfPessoas = item.FindControl("hfPessoas") as FHiddenField;
            var gvPessoasPesquisadas = item.FindControl("gvPessoasPesquisadas") as FGridView;

            var ids = gvPessoasPesquisar.GetSelectedFieldValues("Id").Cast<int>().Select(value => value.ToString()).ToList<string>();

            if (hfPessoas.Contains("ids") && hfPessoas["ids"] != null)
            {
                string idsHidden = (string)hfPessoas["ids"];
                ids.AddRange(idsHidden.Split(';'));
            }

            var idsString = string.Join(";", ids.ToArray());
            hfPessoas.Set("ids", idsString);

            var pessoas = new List<ViPessoaTodasCDL>();

            foreach (var id in ids)
            {
                var pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(int.Parse(id));
                pessoas.Add(pessoa);
            }

            var idsArray = pessoas.Select(value => value.Id.ToString()).ToArray();

            gvPessoasPesquisadas.DataSource = pessoas;
            gvPessoasPesquisadas.DataBind();

            gvPessoasPesquisar.Selection.UnselectAll();

            popupPessoas.ShowOnPageLoad = false;
        }

        protected void gvPessoasPesquisadas_CustomCallback(object sender, DevExpress.Web.ASPxGridViewCustomCallbackEventArgs e)
        {
            var item = ASPxNavBar1.Groups[0].Items[0];
            var hfPessoas = item.FindControl("hfPessoas") as FHiddenField;
            var gvPessoasPesquisadas = item.FindControl("gvPessoasPesquisadas") as FGridView;

            if (e.Parameters == "limpar")
            {
                hfPessoas.Set("ids", null);
                gvPessoasPesquisadas.DataSource = null;
                gvPessoasPesquisadas.DataBind();
            }
            else
            {
                if (hfPessoas.Contains("ids") && hfPessoas["ids"] != null)
                {
                    var idsHidden = (string)hfPessoas["ids"];
                    var idsSplit = idsHidden.Split(';').Select(value => int.Parse(value)).ToList<int>();

                    var pessoas = new List<ViPessoaTodasCDL>();
                    foreach (var id in idsSplit)
                    {
                        var pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(id);
                        pessoas.Add(pessoa);
                    }

                    gvPessoasPesquisadas.DataSource = pessoas;
                }
                else
                {
                    gvPessoasPesquisadas.DataSource = null;
                }
                gvPessoasPesquisadas.DataBind();
            }
        }

        protected void gvAlvaras_CustomUnboundColumnData(object sender, DevExpress.Web.ASPxGridViewColumnDataEventArgs e)
        {
            if (e.Column.FieldName == "[CPF_CNPJ]")
            {
                var value = gvAlvaras.GetRowValues(e.ListSourceRowIndex, "CPF_CNPJ");
                if (value != null && !value.ToString().Contains('.') && !value.ToString().Contains('-'))
                {
                    try
                    {
                        if (value.ToString().Length == 11)
                            value = string.Format(@"{0:000\.000\.000\-00}", long.Parse(value.ToString()));
                        value = string.Format(@"{0:00\.000\.000\/0000\-00}", long.Parse(value.ToString()));
                    }
                    catch
                    { }
                }

                e.Value = value;
            }
        }

        protected void btExportExcel_Click(object sender, EventArgs e)
        {
            gridViewExporter.WriteXlsToResponse("alvaras", true);
        }
    }
}
