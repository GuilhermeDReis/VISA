using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.BLL.Visa;
using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Model.CDL.Visa;
using FEESC.Framework.CooliteTool.MessageFactory;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Fluxo;
using FEESC.Model.BLL.Fluxo;
using FEESC.Model.BLL.Visa;

namespace Visa.Pages
{
    public partial class CriaFiscalizacao2 : System.Web.UI.Page
    {
        private IList<ProcessoVigSanitariaCDL> listaProcessos
        {
            get { return (List<ProcessoVigSanitariaCDL>)Session["listaProcessos"]; }
            set { Session["listaProcessos"] = value; }
        }

        private IList<SwFiscSetorCDL> listaSetor
        {
            get { return (List<SwFiscSetorCDL>)Session["listaSetor"]; }
            set { Session["listaSetor"] = value; }
        }

        private IList<UsuarioCDL> listaFiscais
        {
            get { return (List<UsuarioCDL>)Session["listaFiscais"]; }
            set { Session["listaFiscais"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session.Remove("listaProcessos");
                Session.Remove("listaSetor");
                Session.Remove("listaFiscais");
                Session.Remove("IdProcesso");
            }
            if (this.Page.Request.Params["ID_PROCESSO"] != null)
                Session["IdProcesso"] = Convert.ToInt32(this.Page.Request.Params["ID_PROCESSO"]);
            BuscaDados();
        }

        private void BuscaDados()
        {
            int idProcesso = 0;
            if (Session["IdProcesso"] != null)
                idProcesso = int.Parse(Session["IdProcesso"].ToString());

            if (listaProcessos == null)
                listaProcessos = Singleton<ProcessoVigSanitariaBLL>.Instance.GetProcessosEmFiscalizacao(Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().Id.ToString(), "", "", idProcesso);
            grid.DataSource = listaProcessos;
            grid.DataBind();
            grid.Settings.ShowVerticalScrollBar = true;

            if (listaSetor == null)
                listaSetor = Singleton<SwFiscSetorBLL>.Instance.SelectSetorVisa();
            ASPxGridView2.DataSource = listaSetor;
            ASPxGridView2.DataBind();
            ASPxGridView2.Settings.ShowVerticalScrollBar = true;

            if (listaFiscais == null)
                listaFiscais = Singleton<FiscalBLL>.Instance.SelectFiscaisSetorVisa(Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado().Id.ToString());
            ASPxGridView1.DataSource = listaFiscais;
            ASPxGridView1.DataBind();
            ASPxGridView1.Settings.ShowVerticalScrollBar = true;
        }

        protected void ASPxButton1_Click(object sender, EventArgs e)
        {
            if (grid.GetSelectedFieldValues("IdProcesso").Count == 0)
            {
                CooliteMsg mensagem = new CooliteMsg("Selecione pelo menos um Processo.", "Aviso", Coolite.Ext.Web.MessageBox.Button.OK, Coolite.Ext.Web.MessageBox.Icon.INFO, Coolite.Ext.Web.Icon.Information);
                mensagem.AdicionaBotao("OK", TipoBotao.Ok);
                mensagem.ShowMessage();
            }
            else if (ASPxGridView1.GetSelectedFieldValues("Id").Count == 0)
            {
                CooliteMsg mensagem = new CooliteMsg("Selecione pelo menos um Fiscal.", "Aviso", Coolite.Ext.Web.MessageBox.Button.OK, Coolite.Ext.Web.MessageBox.Icon.INFO, Coolite.Ext.Web.Icon.Information);
                mensagem.AdicionaBotao("OK", TipoBotao.Ok);
                mensagem.ShowMessage();
            }
            else
            {
                IList<FEESC.Model.CDL.Visa.VsFiscalizacaoCDL> listaFisc = new List<FEESC.Model.CDL.Visa.VsFiscalizacaoCDL>();
                foreach (int x in grid.GetSelectedFieldValues("IdProcesso"))
                {
                    ProcessoVigSanitariaCDL pvs = Singleton<ProcessoVigSanitariaBLL>.Instance.SelectByKey(x);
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

                IList<UsuarioCDL> listaFiscaisSel = new List<UsuarioCDL>();
                foreach (int x in ASPxGridView1.GetSelectedFieldValues("Id"))
                {
                    UsuarioCDL usr = Singleton<UsuarioBLL>.Instance.SelectByKey(x);
                    listaFiscaisSel.Add(usr);
                }

                bool retorno = Singleton<FEESC.Model.BLL.Visa.VsFiscalizacaoBLL>.Instance.InsertFiscalizacoes(listaFisc, listaFiscaisSel);
                if (retorno)
                {
                    CooliteMsg mensagem = new CooliteMsg("Fiscalizações encaminhadas com sucesso.", "Aviso", Coolite.Ext.Web.MessageBox.Button.OK, Coolite.Ext.Web.MessageBox.Icon.INFO, Coolite.Ext.Web.Icon.Information);
                    mensagem.AdicionaBotao("OK", TipoBotao.Ok);
                    mensagem.ShowMessage();
                    LimpaInformacoes();
                    BuscaDados();
                }
            }
        }

        protected void ASPxButton2_Click(object sender, EventArgs e)
        {
            if (grid.GetSelectedFieldValues("IdProcesso").Count == 0)
            {
                CooliteMsg mensagem = new CooliteMsg("Selecione pelo menos um Processo.", "Aviso", Coolite.Ext.Web.MessageBox.Button.OK, Coolite.Ext.Web.MessageBox.Icon.INFO, Coolite.Ext.Web.Icon.Information);
                mensagem.AdicionaBotao("OK", TipoBotao.Ok);
                mensagem.ShowMessage();
            }
            else if (ASPxGridView2.GetSelectedFieldValues("Id").Count == 0)
            {
                CooliteMsg mensagem = new CooliteMsg("Selecione um Setor.", "Aviso", Coolite.Ext.Web.MessageBox.Button.OK, Coolite.Ext.Web.MessageBox.Icon.INFO, Coolite.Ext.Web.Icon.Information);
                mensagem.AdicionaBotao("OK", TipoBotao.Ok);
                mensagem.ShowMessage();
            }
            else if (ASPxGridView2.GetSelectedFieldValues("Id").Count > 1)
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
                foreach (int x in ASPxGridView2.GetSelectedFieldValues("Id"))
                {
                    SwFiscSetorCDL s = Singleton<SwFiscSetorBLL>.Instance.SelectByKey(x);
                    departamento = s.CodigoERP;
                    nomedepartamento = s.Descricao;
                }
                foreach (int x in grid.GetSelectedFieldValues("IdProcesso"))
                {
                    ProcessoVigSanitariaCDL pvs = Singleton<ProcessoVigSanitariaBLL>.Instance.SelectByKey(x);
                    // Busca Processo selecionado em listaProcessos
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

                if (retorno)
                {
                    CooliteMsg mensagem = new CooliteMsg("Processos encaminhados com sucesso.", "Aviso", Coolite.Ext.Web.MessageBox.Button.OK, Coolite.Ext.Web.MessageBox.Icon.INFO, Coolite.Ext.Web.Icon.Information);
                    mensagem.AdicionaBotao("OK", TipoBotao.Ok);
                    mensagem.ShowMessage();
                    LimpaInformacoes();
                    BuscaDados();
                }
            }
        }

        private void LimpaInformacoes()
        {
            Session.Remove("listaProcessos");
            Session.Remove("listaSetor");
            Session.Remove("listaFiscais");
            grid.Selection.UnselectAll();
            ASPxGridView1.Selection.UnselectAll();
            ASPxGridView2.Selection.UnselectAll();
        }
    }
}
