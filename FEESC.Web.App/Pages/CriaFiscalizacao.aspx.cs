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
using FEESC.Framework;
using FEESC.Model.CDL.Siatu;
using FEESC.Framework.List;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Visa;
using System.Collections.Generic;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework.CooliteTool.MessageFactory;
using System.Text;
using Coolite.Ext.Web;
using FEESC.Framework.BLL;
using FEESC.Model.CDL.Fluxo;
using FEESC.Model.BLL.Fluxo;
using NHibernate;

namespace Visa.Pages
{
    public partial class CriaFiscalizacao : System.Web.UI.Page
    {

        private List<UsuarioCDL> listaFiscais
        {
            get { return (List<UsuarioCDL>)Session["listaFiscais"]; }
            set { Session["listaFiscais"] = value; }
        }

        private IList<ProcessoVigSanitariaCDL> listaProcessos
        {
            get { return (List<ProcessoVigSanitariaCDL>)Session["listaProcessos"]; }
            set { Session["listaProcessos"] = value; }
        }

        private List<SwFiscSetorCDL> listaSetor
        {
            get { return (List<SwFiscSetorCDL>)Session["listaSetor"]; }
            set { Session["listaSetor"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            BuscaDados();
        }

        private void BuscaDados()
        {
            if (Session["listaSetor"] == null)
                Session["listaSetor"] = Singleton<SwFiscSetorBLL>.Instance.SelectSetorVisa();
            StoreSetor.DataSource = (IList<SwFiscSetorCDL>)Session["listaSetor"];
            StoreSetor.DataBind();

            if (Session["listaFiscais"] == null)
                Session["listaFiscais"] = Singleton<FiscalBLL>.Instance.SelectFiscaisSetorVisa(Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().Id.ToString());
            StoreFiscais.DataSource = (IList<UsuarioCDL>)Session["listaFiscais"];
            StoreFiscais.DataBind();

            if (Session["listaProcessos"] == null)
                Session["listaProcessos"] = Singleton<ProcessoVigSanitariaBLL>.Instance.GetProcessosEmFiscalizacao(Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().Id.ToString(), "", "", 0);
            StoreProcessos.DataSource = (IList<ProcessoVigSanitariaCDL>)Session["listaProcessos"];
            StoreProcessos.DataBind();
        }

        protected void btTeste_Click(object sender, EventArgs e)
        {
            this.Master.ScriptManagerMaster.RegisterClientScriptBlock("MsgSucesso", "javascript:window.parent.CreateWindow('win_detalhes','Detalhes da Fiscalização','Pages/DetalhesFiscalizacao.aspx');");
        }

        protected void btGerar_Click(object sender, EventArgs e)
        {
            RowSelectionModel smProcessos = this.GridPanelProcessos.SelectionModel.Primary as RowSelectionModel;
            RowSelectionModel smFiscais = this.GridPanelFiscais.SelectionModel.Primary as RowSelectionModel;

            if (smProcessos.SelectedRows.Count == 0)
            {
                CooliteMsg mensagem = new CooliteMsg("Selecione pelo menos um Processo.", "Aviso", Coolite.Ext.Web.MessageBox.Button.OK, Coolite.Ext.Web.MessageBox.Icon.INFO, Coolite.Ext.Web.Icon.Information);
                mensagem.AdicionaBotao("OK", TipoBotao.Ok);
                mensagem.ShowMessage();
            }
            else if (smFiscais.SelectedRows.Count == 0)
            {
                CooliteMsg mensagem = new CooliteMsg("Selecione pelo menos um Fiscal.", "Aviso", Coolite.Ext.Web.MessageBox.Button.OK, Coolite.Ext.Web.MessageBox.Icon.INFO, Coolite.Ext.Web.Icon.Information);
                mensagem.AdicionaBotao("OK", TipoBotao.Ok);
                mensagem.ShowMessage();
            }
            else
            {
                IList<FEESC.Model.CDL.Visa.VsFiscalizacaoCDL> listaFisc = new List<FEESC.Model.CDL.Visa.VsFiscalizacaoCDL>();
                foreach (SelectedRow row in smProcessos.SelectedRows)
                {
                    foreach (ProcessoVigSanitariaCDL pvs in listaProcessos)
                    {
                        // Busca Processo selecionado em listaProcessos
                        if (row.RecordID == pvs.IdProcesso.ToString())
                        {
                            if (pvs.IdFiscalizacao > 0)
                            {
                                FEESC.Model.CDL.Visa.VsFiscalizacaoCDL fisc = Singleton<FEESC.Model.BLL.Visa.VsFiscalizacaoBLL>.Instance.SelectByKey(pvs.IdFiscalizacao);
                                AlvaraSanitarioCDL alvara = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(fisc.Processo.Id);
                                LicencaTransporteCDL licenca = Singleton<LicencaTransporteBLL>.Instance.SelectByKey(fisc.Processo.Id);
                                if (alvara != null)
                                {
                                    fisc.AlvaraSanitario = alvara;
                                    Singleton<FEESC.Model.BLL.Visa.VsFiscalizacaoBLL>.Instance.Update(fisc);
                                }
                                else
                                    if (licenca != null)
                                    {
                                        fisc.LicencaTransporte = licenca;
                                        Singleton<FEESC.Model.BLL.Visa.VsFiscalizacaoBLL>.Instance.Update(fisc);
                                    }
                                listaFisc.Add(fisc);
                            }
                            else
                            {
                                FEESC.Model.CDL.Visa.VsFiscalizacaoCDL fisc = new FEESC.Model.CDL.Visa.VsFiscalizacaoCDL();
                                fisc.Processo = Singleton<ProcessoBLL>.Instance.SelectByKey(pvs.IdProcesso);
                                fisc.Pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(fisc.Processo.IdPessoa);
                                if (pvs.IdAlvaraSanitario > 0)
                                    fisc.AlvaraSanitario = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(pvs.IdAlvaraSanitario);
                                if (pvs.IdLicencaTransporte > 0)
                                    fisc.LicencaTransporte = Singleton<LicencaTransporteBLL>.Instance.SelectByKey(pvs.IdLicencaTransporte);
                                if (pvs.IdImovelUnidade > 0)
                                    fisc.ImovelUnidade = Singleton<ViImovelUnidadeBLL>.Instance.SelectByKey(pvs.IdImovelUnidade);

                                AlvaraSanitarioCDL alvara = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(fisc.Processo.Id);
                                LicencaTransporteCDL licenca = Singleton<LicencaTransporteBLL>.Instance.SelectByKey(fisc.Processo.Id);
                                if (alvara != null)
                                {
                                    fisc.AlvaraSanitario = alvara;
                                }
                                else
                                    if (licenca != null)
                                        fisc.LicencaTransporte = licenca;

                                listaFisc.Add(fisc);
                            }
                        }
                    }
                }

                IList<UsuarioCDL> listaFiscaisSel = new List<UsuarioCDL>();
                foreach (SelectedRow row in smFiscais.SelectedRows)
                {
                    foreach (UsuarioCDL usr in listaFiscais)
                    {
                        if (usr.Id.ToString() == row.RecordID)
                            listaFiscaisSel.Add(usr);
                    }
                }

                bool retorno = Singleton<FEESC.Model.BLL.Visa.VsFiscalizacaoBLL>.Instance.InsertFiscalizacoes(listaFisc, listaFiscaisSel);
                if (retorno)
                {
                    CooliteMsg mensagem = new CooliteMsg("Fiscalizações encaminhadas com sucesso.", "Aviso", Coolite.Ext.Web.MessageBox.Button.OK, Coolite.Ext.Web.MessageBox.Icon.INFO, Coolite.Ext.Web.Icon.Information);
                    mensagem.AdicionaBotao("OK", TipoBotao.Ok);
                    mensagem.ShowMessage();

                    smProcessos.SelectedRows.Clear();
                    smFiscais.SelectedRows.Clear();
                    listaFiscaisSel.Clear();
                    Session.Remove("listaProcessos");
                    BuscaDados();
                }
            }
        }

        protected void btPesquisa_Click(object sender, EventArgs e)
        {
            if ((txtProcesso.Text.Trim() == "") && (txtExercicio.Text.Trim() == ""))
            {
                Session["listaProcessos"] = Singleton<ProcessoVigSanitariaBLL>.Instance.GetProcessosEmFiscalizacao(Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().Id.ToString(), "", "", 0);

            }
            else
            {
                Session["listaProcessos"] = Singleton<ProcessoVigSanitariaBLL>.Instance.GetProcessosEmFiscalizacao(Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().Id.ToString(), txtProcesso.Text, txtExercicio.Text, 0);

            }
            StoreProcessos.DataSource = (IList<ProcessoVigSanitariaCDL>)Session["listaProcessos"];
            StoreProcessos.DataBind();
            txtProcesso.Text = "";
            txtExercicio.Text = "";
        }

        protected void btEncaminhaSetor_Click(object sender, EventArgs e)
        {
            RowSelectionModel smProcessos = this.GridPanelProcessos.SelectionModel.Primary as RowSelectionModel;
            RowSelectionModel smSetor = this.GridPanelSetor.SelectionModel.Primary as RowSelectionModel;

            if (smProcessos.SelectedRows.Count == 0)
            {
                CooliteMsg mensagem = new CooliteMsg("Selecione pelo menos um Processo.", "Aviso", Coolite.Ext.Web.MessageBox.Button.OK, Coolite.Ext.Web.MessageBox.Icon.INFO, Coolite.Ext.Web.Icon.Information);
                mensagem.AdicionaBotao("OK", TipoBotao.Ok);
                mensagem.ShowMessage();
            }
            else if (smSetor.SelectedRows.Count == 0)
            {
                CooliteMsg mensagem = new CooliteMsg("Selecione um Setor.", "Aviso", Coolite.Ext.Web.MessageBox.Button.OK, Coolite.Ext.Web.MessageBox.Icon.INFO, Coolite.Ext.Web.Icon.Information);
                mensagem.AdicionaBotao("OK", TipoBotao.Ok);
                mensagem.ShowMessage();
            }
            else if (smSetor.SelectedRows.Count > 1)
            {
                CooliteMsg mensagem = new CooliteMsg("Selecione apenas um Setor.", "Aviso", Coolite.Ext.Web.MessageBox.Button.OK, Coolite.Ext.Web.MessageBox.Icon.INFO, Coolite.Ext.Web.Icon.Information);
                mensagem.AdicionaBotao("OK", TipoBotao.Ok);
                mensagem.ShowMessage();
            }
            else
            {
                bool retorno = false;
                int departamento = 0;
                string nomedepartamento = "";
                foreach (SelectedRow row in smSetor.SelectedRows)
                {
                    foreach (SwFiscSetorCDL s in listaSetor)
                    {
                        if (row.RecordID == s.Id.ToString())
                        {
                            departamento = s.CodigoERP;
                            nomedepartamento = s.Descricao;
                            break;
                        }
                    }
                }
                foreach (SelectedRow row in smProcessos.SelectedRows)
                {
                    foreach (ProcessoVigSanitariaCDL pvs in listaProcessos)
                    {
                        // Busca Processo selecionado em listaProcessos
                        if (row.RecordID == pvs.IdProcesso.ToString())
                        {
                            if (pvs.CodigoDepartamento != departamento)
                            {
                                string obs = "Vigilância Sanitária";
                                if (txtObs.Text.Trim() != "")
                                    obs = txtObs.Text.Trim();

                                if (!Singleton<SwFiscFiscalizacaoBLL>.Instance.CriaAndamentoDepartamento(pvs.IdProcesso, pvs.CodigoDepartamento, departamento, obs.ToString()))
                                {
                                    CooliteMsg mensagem = new CooliteMsg("Erro ao encaminhar o processo nº " + pvs.NumProcesso.ToString() + " para o setor de " + nomedepartamento.ToString(), "Aviso", Coolite.Ext.Web.MessageBox.Button.OK, Coolite.Ext.Web.MessageBox.Icon.INFO, Coolite.Ext.Web.Icon.Information);
                                    mensagem.AdicionaBotao("OK", TipoBotao.Ok);
                                    mensagem.ShowMessage();
                                    break;
                                }
                                else retorno = true;
                            }
                            else
                            {
                                CooliteMsg mensagem = new CooliteMsg("O processo nº " + pvs.NumProcesso.ToString() + " já encontra-se no setor de " + nomedepartamento.ToString(), "Aviso", Coolite.Ext.Web.MessageBox.Button.OK, Coolite.Ext.Web.MessageBox.Icon.INFO, Coolite.Ext.Web.Icon.Information);
                                mensagem.AdicionaBotao("OK", TipoBotao.Ok);
                                mensagem.ShowMessage();
                            }
                        }
                    }
                }

                if (retorno)
                {
                    CooliteMsg mensagem = new CooliteMsg("Processos encaminhados com sucesso.", "Aviso", Coolite.Ext.Web.MessageBox.Button.OK, Coolite.Ext.Web.MessageBox.Icon.INFO, Coolite.Ext.Web.Icon.Information);
                    mensagem.AdicionaBotao("OK", TipoBotao.Ok);
                    mensagem.ShowMessage();

                    smProcessos.SelectedRows.Clear();
                    Session.Remove("listaProcessos");
                    BuscaDados();
                }
            }
        }
    }
}
