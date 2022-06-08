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

namespace Visa.Pages
{
    public partial class ListaEmpresasAlvara : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtCPF.Text = RetornaCPFCNPJAlvara(0);
                ViPessoaTodasCDL pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(Convert.ToInt32(RetornaCPFCNPJAlvara(2)));
                lbPessoaAtual.Text = "Pessoa atual no alvará: " + pessoa.Nome + "  CMC: " + pessoa.Cmc;
                GVPessoas.DataBind();

                if (Convert.ToInt32(RetornaCPFCNPJAlvara(3)) == 0)
                    btnSalva.Text = "Emitir Alvará";
                else
                    btnSalva.Text = "Gera Lançamento";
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
            Singleton<AlvaraSanitarioBLL>.Instance.CurrentSession.Clear();
            if (GVPessoas.SelectedDataKey != null)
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
                    else
                    {
                        alvara.IdBairro = pessoa.EnderecoCorrespondencia.ObjBairro.Id;
                        alvara.IdLogradouro = pessoa.EnderecoCorrespondencia.ObjLogradouro.Id;
                        alvara.NumeroParede = pessoa.EnderecoCorrespondencia.Numero;
                    }
                    Singleton<AlvaraSanitarioBLL>.Instance.CurrentSession.Clear();
                    Singleton<AlvaraSanitarioBLL>.Instance.Update(alvara);
                    if (Convert.ToInt32(RetornaCPFCNPJAlvara(3)) == 0)
                        Response.Redirect("~/Pages/Relatorio/Alvara/Alvara.aspx?ID=" + alvara.Id.ToString());
                    else
                    {
                        if (Singleton<AlvaraSanitarioBLL>.Instance.LancamentosAlvaraAberto(alvara))
                        {
                            CooliteMsg mensagem = new CooliteMsg("Existem lançamentos em aberto para esse processo", "Aviso", Coolite.Ext.Web.MessageBox.Button.OK, Coolite.Ext.Web.MessageBox.Icon.INFO, Coolite.Ext.Web.Icon.Information);
                            mensagem.AdicionaBotao("OK", TipoBotao.Ok);
                            mensagem.ShowMessage();
                        }
                        else
                        {
                            Singleton<AlvaraSanitarioBLL>.Instance.CurrentSession.Clear();
                            int idlancamento = 0;
                            idlancamento = Singleton<AlvaraSanitarioBLL>.Instance.GeraLancVisa(alvara);
                            if (idlancamento > 0)
                            {
                                CooliteMsg mensagem = new CooliteMsg("Lançamento gerado com sucesso!", "Aviso", Coolite.Ext.Web.MessageBox.Button.OK, Coolite.Ext.Web.MessageBox.Icon.INFO, Coolite.Ext.Web.Icon.Information);
                                mensagem.AdicionaBotao("OK", TipoBotao.Ok);
                                mensagem.ShowMessage();
                            }
                            else
                            {
                                CooliteMsg mensagem = new CooliteMsg("Ocorreu um erro ao gerar o lançamento", "Aviso", Coolite.Ext.Web.MessageBox.Button.OK, Coolite.Ext.Web.MessageBox.Icon.INFO, Coolite.Ext.Web.Icon.Information);
                                mensagem.AdicionaBotao("OK", TipoBotao.Ok);
                                mensagem.ShowMessage();
                            }
                        }
                    }
                }
            }
            else
            {
                CooliteMsg mensagem = new CooliteMsg("Selecione um Cadastro.", "Aviso", Coolite.Ext.Web.MessageBox.Button.OK, Coolite.Ext.Web.MessageBox.Icon.INFO, Coolite.Ext.Web.Icon.Information);
                mensagem.AdicionaBotao("OK", TipoBotao.Ok);
                mensagem.ShowMessage();
            }
        }

        protected void btnVoltar_Click(object sender, EventArgs e)
        {
            this.Response.Redirect("../View.aspx?est=861");
        }
    }
}
