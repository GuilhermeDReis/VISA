using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Web.UI.HtmlControls;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Visa;
using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Siatu;
using FEESC.Framework.CooliteTool.MessageFactory;
using FEESC.Model.BLL.Erp;
using Coolite.Ext.Web;

namespace Visa.Pages
{
    public partial class AlteraEmpresaAlvara : System.Web.UI.Page
    {
        private ViPessoaTodasCDL PessoaAlvara
        {
            get
            {
                if (Session["PessoaAlvara"] != null)
                    return Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(int.Parse(Session["PessoaAlvara"].ToString()));
                else
                    return null;
            }
            set { Session["PessoaAlvara"] = value.Id; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtCPF.Text = RetornaCPFCNPJAlvara(0);
                PessoaAlvara = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(Convert.ToInt32(RetornaCPFCNPJAlvara(2)));
                lbPessoaAtual.Text = "Pessoa atual no alvará: " + PessoaAlvara.Nome + "  CMC: " + PessoaAlvara.Cmc;
                GVPessoas.DataBind();
            }
        }

        private string RetornaCPFCNPJAlvara(int nroParametro)
        {
            string[] parametros = this.Request.Params["ID"].ToString().Split('_');
            if (parametros[nroParametro].ToUpper() != "NULL")
                return parametros[nroParametro].ToString();
            else return null;
        }

        protected void btnSalva_Click(object sender, EventArgs e)
        {
            try
            {
                if (GVPessoas.SelectedDataKey != null)
                {
                    if (GVPessoas.SelectedDataKey.Value != PessoaAlvara.Id.ToString())
                    {
                        ViPessoaTodasCDL pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(GVPessoas.SelectedDataKey.Value);
                        int chaveerp = Singleton<PessoaErpBLL>.Instance.GetChaveERPByIdPessoa(pessoa.Id);
                        if (chaveerp == -1)
                        {//caso a chaveerp retorne -1 significa que a pessoa do alvará possui mais de uma chave de acesso ao erp
                            CooliteMsg mensagem = new CooliteMsg(string.Concat(pessoa.Nome, " possui duplicidade ERP"), "Aviso", Coolite.Ext.Web.MessageBox.Button.OK, Coolite.Ext.Web.MessageBox.Icon.INFO, Coolite.Ext.Web.Icon.Information);
                            mensagem.AdicionaBotao("OK", TipoBotao.Ok);
                            mensagem.ShowMessage();
                        }
                        else if (chaveerp == 0)
                        {//caso a chaveerp retorne -1 significa que a pessoa do alvará possui mais de uma chave de acesso ao erp
                            CooliteMsg mensagem = new CooliteMsg(string.Concat(pessoa.Nome, " não possui inscrição no ERP"), "Aviso", Coolite.Ext.Web.MessageBox.Button.OK, Coolite.Ext.Web.MessageBox.Icon.INFO, Coolite.Ext.Web.Icon.Information);
                            mensagem.AdicionaBotao("OK", TipoBotao.Ok);
                            mensagem.ShowMessage();
                        }
                        else
                        {
                            AlvaraSanitarioCDL alvara = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(Convert.ToInt32(RetornaCPFCNPJAlvara(1)));
                            alvara.Pessoa = pessoa;
                            alvara.RazaoSocial = pessoa.Nome;
                            if (pessoa.EnderecoFisico != null)
                            {
                                alvara.IdBairro = pessoa.EnderecoFisico.ObjBairro.Id;
                                alvara.IdLogradouro = pessoa.EnderecoFisico.ObjLogradouro.Id;
                                alvara.NumeroParede = pessoa.EnderecoFisico.Numero;
                            }
                            else if (pessoa.EnderecoCorrespondencia != null)
                            {
                                alvara.IdBairro = pessoa.EnderecoCorrespondencia.ObjBairro.Id;
                                alvara.IdLogradouro = pessoa.EnderecoCorrespondencia.ObjLogradouro.Id;
                                alvara.NumeroParede = pessoa.EnderecoCorrespondencia.Numero;
                            }
                            Singleton<AlvaraSanitarioBLL>.Instance.Update(alvara);

                            ProcessoCDL proc = Singleton<ProcessoBLL>.Instance.SelectByKey(alvara.Processo.Id);
                            if (proc != null)
                            {
                                proc.IdPessoa = pessoa.Id;
                                Singleton<ProcessoBLL>.Instance.Update(proc);
                            }

                            CooliteMsg mensagem = new CooliteMsg("Processo Alterado com Sucesso!", "Informação", Coolite.Ext.Web.MessageBox.Button.OK, Coolite.Ext.Web.MessageBox.Icon.INFO, Coolite.Ext.Web.Icon.Information);
                            mensagem.AdicionaBotao("OK", TipoBotao.Ok);
                            mensagem.ShowMessage();
                        }
                    }
                    else
                    {
                        CooliteMsg mensagem = new CooliteMsg("Selecione um Cadastro diferente.", "Aviso", Coolite.Ext.Web.MessageBox.Button.OK, Coolite.Ext.Web.MessageBox.Icon.INFO, Coolite.Ext.Web.Icon.Information);
                        mensagem.AdicionaBotao("OK", TipoBotao.Ok);
                        mensagem.ShowMessage();
                    }
                }
                else
                {
                    CooliteMsg mensagem = new CooliteMsg("Selecione um Cadastro.", "Aviso", Coolite.Ext.Web.MessageBox.Button.OK, Coolite.Ext.Web.MessageBox.Icon.INFO, Coolite.Ext.Web.Icon.Information);
                    mensagem.AdicionaBotao("OK", TipoBotao.Ok);
                    mensagem.ShowMessage();
                }
            }
            catch (Exception ex)
            {
                CooliteMsg mensagem = new CooliteMsg("Ocorreu um erro: " + ex.Message, "Aviso", Coolite.Ext.Web.MessageBox.Button.OK, Coolite.Ext.Web.MessageBox.Icon.INFO, Coolite.Ext.Web.Icon.Information);
                mensagem.AdicionaBotao("OK", TipoBotao.Ok);
                mensagem.ShowMessage();
            }
        }

        protected void btnVoltar_Click(object sender, EventArgs e)
        {
            Session.Remove("PessoaAlvara");
            this.Response.Redirect("../View.aspx?est=861");
        }
    }
}
