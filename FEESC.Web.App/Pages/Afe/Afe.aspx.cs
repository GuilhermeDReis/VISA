using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;
using FEESC.Framework.DynamicFactory.Mensagens;
using NHibernate;
using FEESC.Model.BLL.Visa;
using FEESC.Framework.BLL;
using FEESC.Model.CDL.Visa;
using FEESC.Framework.CDL;
using System.Text.RegularExpressions;
using FEESC.Model.CDL.Siatu;
using FEESC.Report.Visa.Afe;
using System.IO;

namespace Visa.Pages.Afe
{
    public partial class Afe : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (UcSelecaoPessoa.Selecionado > 0)
            {
                //ASPxPanelInfoEmpresa.Visible = true;
                var idPessoa = UcSelecaoPessoa.Selecionado;
                UcLookupProcesso.ListaEntrada = Singleton<ProcessoBLL>.Instance.retornaProcesso(idPessoa, 61707);

                //var pessoa = Singleton<ViPessoaPfPjSiatuBLL>.Instance.SelectByKey(idPessoa);
                //lbRazaoSocial.Text = pessoa.Nome;
            }
            else
            {
                //ASPxPanelInfoEmpresa.Visible = false;
            }
        }

        #region Eventos

        protected void btGravar_Click(object sender, EventArgs e)
        {
            if (UcSelecaoPessoa.Selecionado <= 0)
            {
                DevExpressMessage.ShowMessage("Informe o requerente.");
                return;
            }

            if (UcLookupProcesso.Selecionado == 0)
            {
                DevExpressMessage.ShowMessage("Informe o processo para o qual será gerada a taxa.");
                return;
            }

            if (!hfAtosSelecionados.Contains("ids") || !(hfAtosSelecionados["ids"] is List<int>) || (hfAtosSelecionados["ids"] as List<int>).Count == 0)
            {
                DevExpressMessage.ShowMessage("Selecione as atividades da empresa.");
                return;
            }

            if (!hfFiscaisSelecionados.Contains("ids") || !(hfFiscaisSelecionados["ids"] is List<int>) || (hfFiscaisSelecionados["ids"] as List<int>).Count == 0)
            {
                DevExpressMessage.ShowMessage("Selecione os fiscais de inspeção.");
                return;
            }

            if (!hfRespTecnico.Contains("ids") || !(hfRespTecnico["ids"] is List<string>) || (hfRespTecnico["ids"] as List<string>).Count == 0)
            {
                DevExpressMessage.ShowMessage("Selecione os responsáveis técnicos.");
                return;
            }

            ITransaction trans = Singleton<VsAutorizacaoFuncionamentoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                var autorizacao = Singleton<VsAutorizacaoFuncionamentoBLL>.Instance.InserirAutorizacao(
                        UcSelecaoPessoa.Selecionado,
                        UcLookupProcesso.Selecionado,
                        Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado(),
                        DateTime.Now,
                        int.Parse(tbxNroLicFunc.Text),
                        deDataLicFunc.Date,
                        int.Parse(tbxNroAutEspecial.Text),
                        deDataAutEspecial.Date,
                        int.Parse(tbxNroAutFunc.Text),
                        deDataAutFunc.Date,
                        tbxTipoEmpresa.Text,
                        tbxClasseProduto.Text,
                        (EnumTipoInspecao)int.Parse(rbTipoInspecao.Value.ToString()),
                        tbxNroRelatAno.Text,
                        tbxPeriodo.Text,
                        deDataRelatorio.Date,
                        tbxClasseProdutoInsp.Text,
                        memoObjetivo.Text,
                        memoPessoasContactadas.Text,
                        memoRelatoSit.Text,
                        memoProvidencias.Text,
                        memoConsidFinais.Text,
                        memoConclusao.Text);

                var atos = hfAtosSelecionados["ids"] as List<int>;
                foreach (int ato in atos)
                {
                    Singleton<VsAutFuncAtoBLL>.Instance.InserirAtividadeAutorizacaoFuncionamento(autorizacao, ato);
                }

                var fiscais = hfFiscaisSelecionados["ids"] as List<int>;
                foreach (int fiscal in fiscais)
                {
                    Singleton<VsAutFuncEquipeBLL>.Instance.InserirFiscalEquipeAutorizacaoFuncionamento(autorizacao, fiscal);
                }

                var respTecnicos = hfRespTecnico["ids"] as List<string>;
                foreach (string respTecnicoComposto in respTecnicos)
                {
                    var split = respTecnicoComposto.Split(';');
                    Singleton<VsAutFuncRespTecBLL>.Instance.InserirRespTecnicoAutorizacaoFuncionamento(autorizacao, int.Parse(split[0]), split[1]);
                }

                Singleton<VsAutorizacaoFuncionamentoBLL>.Instance.GerarLancamento(autorizacao.Id, trans);

                trans.Commit();
                btGravar.Enabled = false;
                btImprimir.Visible = true;
                hfIdAut.Set("id", autorizacao.Id);
                DevExpressMessage.ShowMessageOld(this, "Autorização gravada com sucesso!", 400, 70);
            }
            catch (Exception ex)
            {
                trans.Rollback();
                DevExpressMessage.ShowMessage("Ocorreu um erro ao gravar a autorização!\r\n" + ex.Message);
            }
        }

        protected void btAddAtividades_Click(object sender, EventArgs e)
        {
            List<int> idsHF = new List<int>();

            if (hfAtosSelecionados.Contains("ids"))
                idsHF = hfAtosSelecionados.Get("ids") as List<int>;

            if (idsHF == null)
            {
                idsHF = new List<int>();
            }

            List<AtoCDL> atos = new List<AtoCDL>();
            var ids = gvAtosSelecionar.GetSelectedFieldValues("Id");
            foreach (var id in ids.Cast<int>())
            {
                idsHF.Add(id);
            }

            foreach (var id in idsHF)
            {
                var ato = Singleton<AtoBLL>.Instance.SelectByKey(id);
                atos.Add(ato);
            }

            gvAtosSelecionadas.DataSource = atos;
            gvAtosSelecionadas.DataBind();
            gvAtosSelecionar.Selection.UnselectAll();

            hfAtosSelecionados.Set("ids", idsHF);
        }

        protected void gvAtosSelecionadas_CustomCallback(object sender, DevExpress.Web.ASPxGridViewCustomCallbackEventArgs e)
        {
            List<int> idsHF = new List<int>();
            List<AtoCDL> atos = new List<AtoCDL>();

            if (hfAtosSelecionados.Contains("ids"))
                idsHF = hfAtosSelecionados.Get("ids") as List<int>;

            if (idsHF == null)
            {
                idsHF = new List<int>();
            }

            foreach (var id in idsHF)
            {
                var ato = Singleton<AtoBLL>.Instance.SelectByKey(id);
                atos.Add(ato);
            }

            gvAtosSelecionadas.DataSource = atos;
            gvAtosSelecionadas.DataBind();
        }

        protected void btAddFiscal_Click(object sender, EventArgs e)
        {
            List<int> idsHF = new List<int>();

            if (hfFiscaisSelecionados.Contains("ids"))
                idsHF = hfFiscaisSelecionados.Get("ids") as List<int>;

            if (idsHF == null)
            {
                idsHF = new List<int>();
            }

            List<SisUsuarioCDL> fiscais = new List<SisUsuarioCDL>();
            var ids = gvFiscaisSelecionar.GetSelectedFieldValues("Id");
            foreach (var id in ids.Cast<int>())
            {
                idsHF.Add(id);
            }

            foreach (var id in idsHF)
            {
                var fiscal = Singleton<SisUsuarioBLL>.Instance.SelectByKey(id);
                fiscais.Add(fiscal);
            }

            gvFiscaisSelecionados.DataSource = fiscais;
            gvFiscaisSelecionados.DataBind();
            gvFiscaisSelecionar.Selection.UnselectAll();

            hfFiscaisSelecionados.Set("ids", idsHF);

            popupFiscais.ShowOnPageLoad = false;
        }

        protected void gvFiscaisSelecionados_CustomCallback(object sender, DevExpress.Web.ASPxGridViewCustomCallbackEventArgs e)
        {
            List<int> idsHF = new List<int>();

            if (hfFiscaisSelecionados.Contains("ids"))
                idsHF = hfFiscaisSelecionados.Get("ids") as List<int>;

            if (idsHF == null)
            {
                idsHF = new List<int>();
            }

            List<SisUsuarioCDL> fiscais = new List<SisUsuarioCDL>();
            foreach (var id in idsHF)
            {
                var fiscal = Singleton<SisUsuarioBLL>.Instance.SelectByKey(id);
                fiscais.Add(fiscal);
            }

            gvFiscaisSelecionados.DataSource = fiscais;
            gvFiscaisSelecionados.DataBind();
        }

        #endregion

        protected void btPesqRespTec_Click(object sender, EventArgs e)
        {
            tbxNrConselho.Text = "";
            tbxProfissao.Text = "";
            lbNomeRespTecnico.Text = "";
            tbxNrConselho.ReadOnly = true;
            cbxConselho.ReadOnly = true;
            cbxConselho.SelectedIndex = -1;
            btAddRespTec.Enabled = false;

            var cpf = tbxcpfresp.Text;

            if (string.IsNullOrEmpty(cpf))
            {
                DevExpressMessage.ShowMessageOld(this, "Informe um CPF!", 400, 60);
                return;
            }

            cpf = Regex.Replace(cpf, "(\\.|-)", "");

            ResponsavelTecnicoCDL tecnico = Singleton<ResponsavelTecnicoBLL>.Instance.GetTecnicoByCPF(cpf);
            ViPessoaTodasCDL pessoa = null;
            if (tecnico == null)
            {
                pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByCPF(cpf);
                if (pessoa != null && (pessoa.Tipo == "PF" || pessoa.Tipo == "PFC"))
                {
                    tecnico = new ResponsavelTecnicoCDL();
                    tecnico.Pessoa = Singleton<PessoaBLL>.Instance.SelectByKey(pessoa.Id);
                }
            }
            if (tecnico == null)
            {
                DevExpressMessage.ShowMessageOld(this, "Pessoa não encontrada! Favor realizar o cadastro da mesma.", 400, 60);
                return;
            }

            lbNomeRespTecnico.Text = tecnico.Pessoa.Nome;
            if (!string.IsNullOrEmpty(tecnico.NroConselho))
            {
                tbxNrConselho.Text = tecnico.NroConselho;
            }
            else
            {
                tbxNrConselho.ReadOnly = false;
            }
            if (tecnico.ConselhoTecnico != null)
            {
                var founded = cbxConselho.Items.FindByValue(tecnico.ConselhoTecnico.Id);
                if (founded != null)
                {
                    founded.Selected = true;
                }
            }
            else
            {
                cbxConselho.ReadOnly = false;
            }
            btAddRespTec.Enabled = true;
        }

        protected void btAddRespTec_Click(object sender, EventArgs e)
        {
            var cpf = tbxcpfresp.Text;

            if (string.IsNullOrEmpty(cpf))
            {
                DevExpressMessage.ShowMessageOld(this, "Informe um CPF!", 400, 60);
                return;
            }

            cpf = Regex.Replace(cpf, "(\\.|-)", "");

            bool novoTecnico = false;
            ResponsavelTecnicoCDL tecnico = Singleton<ResponsavelTecnicoBLL>.Instance.GetTecnicoByCPF(cpf);
            ViPessoaTodasCDL pessoa = null;
            if (tecnico == null)
            {
                pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByCPF(cpf);
                if (pessoa != null && (pessoa.Tipo == "PF" || pessoa.Tipo == "PFC"))
                {
                    tecnico = new ResponsavelTecnicoCDL();
                    tecnico.Pessoa = Singleton<PessoaBLL>.Instance.SelectByKey(pessoa.Id); ;
                    novoTecnico = true;
                }
            }
            if (tecnico == null)
            {
                DevExpressMessage.ShowMessageOld(this, "Pessoa não encontrada! Favor realizar o cadastro da mesma.", 400, 60);
                return;
            }

            if (novoTecnico)
            {
                tecnico.ConselhoTecnico = Singleton<ConselhoTecnicoBLL>.Instance.SelectByKey((int)cbxConselho.Value);
                tecnico.NroConselho = tbxNrConselho.Text;

                Singleton<ResponsavelTecnicoBLL>.Instance.Insert(tecnico);
            }

            List<string> listaIds = new List<string>();
            if (hfRespTecnico.Contains("ids"))
            {
                listaIds = hfRespTecnico["ids"] as List<string>;
            }

            listaIds.Add(tecnico.Id + ";" + tbxProfissao.Text);

            hfRespTecnico["ids"] = listaIds;

            List<AfeRespTecnico> tecnicos = new List<AfeRespTecnico>();
            foreach (string listaid in listaIds)
            {
                var split = listaid.Split(';');

                var respTecCDL = Singleton<ResponsavelTecnicoBLL>.Instance.SelectByKey(int.Parse(split[0]));
                var tec = new AfeRespTecnico();
                tec.Pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(respTecCDL.Pessoa.Id);
                tec.ConselhoTecnico = respTecCDL.ConselhoTecnico;
                tec.NroConselho = respTecCDL.NroConselho;
                tec.Profissao = split[1];

                tecnicos.Add(tec);
            }

            gvRespTecnicos.DataSource = tecnicos;
            gvRespTecnicos.DataBind();

            popupRespTec.ShowOnPageLoad = false;

            tbxNrConselho.Text = "";
            tbxProfissao.Text = "";
            lbNomeRespTecnico.Text = "";
            tbxNrConselho.ReadOnly = true;
            cbxConselho.ReadOnly = true;
            cbxConselho.SelectedIndex = -1;
            btAddRespTec.Enabled = false;
        }

        protected void btImprimir_Click(object sender, EventArgs e)
        {
            if (hfIdAut.Contains("id"))
            {
                VsAutorizacaoFuncionamentoCDL autorizacao =
                    Singleton<VsAutorizacaoFuncionamentoBLL>.Instance.SelectByKey(int.Parse(hfIdAut["id"].ToString()));

                var relatorio = new AutorizacaoFuncionamento();
                relatorio.AutFuncionamento = autorizacao;
                relatorio.GeraRelatorio();

                MemoryStream mem = new MemoryStream();
                relatorio.ExportToPdf(mem);
                byte[] rel = mem.ToArray();
                mem.Flush();
                mem.Close();
                HttpContext.Current.Response.Clear();
                HttpContext.Current.Response.AddHeader("Content-Disposition", "attachment; filename=AutorizacaoFuncionamento.pdf");
                HttpContext.Current.Response.AddHeader("Content-Length", rel.Length.ToString());
                HttpContext.Current.Response.ContentType = "application/octet-stream";
                HttpContext.Current.Response.BinaryWrite(rel);
                HttpContext.Current.Response.End();
            }
        }
    }

    public class AfeRespTecnico
    {
        public ViPessoaTodasCDL Pessoa { get; set; }
        public ConselhoTecnicoCDL ConselhoTecnico { get; set; }
        public string NroConselho { get; set; }
        public string Profissao { get; set; }
    }
}