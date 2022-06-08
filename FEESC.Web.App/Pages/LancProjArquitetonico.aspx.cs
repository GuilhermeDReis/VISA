using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.BLL.Visa;
using FEESC.Framework;
using FEESC.Model.CDL.Visa;
using Coolite.Ext.Web;
using FEESC.Framework.CooliteTool.MessageFactory;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL;

namespace Visa.Pages
{
    public partial class LancProjArquitetonico : System.Web.UI.Page
    {

        private ViProcessoArquitetonicoCDL ProcessoSelecionado
        {
            get
            {
                if (Session["ProcessoSelecionado"] != null)
                    return Singleton<ViProcessoArquitetonicoBLL>.Instance.SelectByKey(int.Parse(Session["ProcessoSelecionado"].ToString()));
                else
                    return null;
            }
            set { Session["ProcessoSelecionado"] = value.Id; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ConfigAlvaraCDL config = Singleton<ConfigAlvaraBLL>.Instance.GetConfigAlvara();

                double valor1 = Singleton<UfirBLL>.Instance.ConverteUfirParaReal(Convert.ToDouble(config.ValorEstAte100.ToString()), DateTime.Now.Year);
                double valor2 = Singleton<UfirBLL>.Instance.ConverteUfirParaReal(Convert.ToDouble(config.ValorEstAcima100.ToString()), DateTime.Now.Year);

                txt_ate_100.Text = valor1.ToString("N2");
                txt_acima_100.Text = valor2.ToString("N2");
                txtTotal.Text = "0,00";
            }
        }

        public void limpa()
        {
            txtTotal.Text = "";
            txtMetrosImovel.Text = "";
            btnGera.Enabled = false;
            ObjectDataSource1.DataBind();
        }

        protected void btnCalcula_Click(object sender, EventArgs e)
        {
            decimal valortotal = 0;
            if (txtMetrosImovel.Text.Trim() != "")
            {
                if (Convert.ToDecimal(txtMetrosImovel.Text) <= 100)
                {
                    valortotal = Convert.ToDecimal(txt_ate_100.Text);
                }
                else
                    if (Convert.ToDecimal(txtMetrosImovel.Text) > 100)
                    {
                        valortotal = ((Convert.ToDecimal(txtMetrosImovel.Text) - 100)
                                     * Convert.ToDecimal(txt_acima_100.Text)
                                     ) + Convert.ToDecimal(txt_ate_100.Text);
                    }
            }
            txtTotal.Text = valortotal.ToString("N2");
            btnGera.Enabled = valortotal > 0;
        }

        protected void btnGera_Click(object sender, EventArgs e)
        {
            if (GridView1.SelectedDataKey == null)
            {
                CooliteMsg mensagem = new CooliteMsg("Selecione um Processo.", "Aviso", Coolite.Ext.Web.MessageBox.Button.OK, Coolite.Ext.Web.MessageBox.Icon.INFO, Coolite.Ext.Web.Icon.Information);
                mensagem.AdicionaBotao("OK", TipoBotao.Ok);
                mensagem.ShowMessage();
            }
            else
            {
                AlvaraSanitarioCDL alvara = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(int.Parse(GridView1.SelectedDataKey.Value.ToString()));
                if (Singleton<AlvaraSanitarioBLL>.Instance.LancamentosAlvaraAberto(alvara))
                {
                    limpa();
                    CooliteMsg mensagem = new CooliteMsg("Processo com lançamento em aberto", "Aviso", Coolite.Ext.Web.MessageBox.Button.OK, Coolite.Ext.Web.MessageBox.Icon.INFO, Coolite.Ext.Web.Icon.Information);
                    mensagem.AdicionaBotao("OK", TipoBotao.Ok);
                    mensagem.ShowMessage();
                }
                else
                {
                    double valor = Singleton<UfirBLL>.Instance.ConverteRealParaUfir(Convert.ToDouble(txtTotal.Text), DateTime.Now.Year);
                    int idlancamento = Singleton<AlvaraSanitarioBLL>.Instance.GeraLancProjArquitetonico(alvara, valor);
                    if (idlancamento > 0)
                    {
                        limpa();
                        CooliteMsg mensagem = new CooliteMsg("Lançamento gerado com sucesso!", "Aviso", Coolite.Ext.Web.MessageBox.Button.OK, Coolite.Ext.Web.MessageBox.Icon.INFO, Coolite.Ext.Web.Icon.Information);
                        mensagem.AdicionaBotao("OK", TipoBotao.Ok);
                        mensagem.ShowMessage();
                    }
                    else
                    {
                        CooliteMsg mensagem = new CooliteMsg("Erro ao gerar lançamento", "Aviso", Coolite.Ext.Web.MessageBox.Button.OK, Coolite.Ext.Web.MessageBox.Icon.INFO, Coolite.Ext.Web.Icon.Information);
                        mensagem.AdicionaBotao("OK", TipoBotao.Ok);
                        mensagem.ShowMessage();
                    }
                }
            }
        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            //ProcessoSelecionado = Singleton<ViProcessoArquitetonicoBLL>.Instance.SelectByKey(GridView1.SelectedValue);
        }
    }
}
