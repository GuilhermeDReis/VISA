using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework;
using FEESC.Framework.CooliteTool.MessageFactory;
using FEESC.Framework.BLL;
using FEESC.Framework.CDL;
using System.Text;
using FEESC.Model.BLL;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;

namespace Visa.WebUserControls
{
    /// <summary>
    /// Controle padrão para geração de multas no Siatu
    /// Autor: Diego Paulin    
    /// </summary>
    public partial class Multas : System.Web.UI.UserControl
    {
        #region Propriedades privadas do controle

        private MultaCDL Multa
        {
            get { return (MultaCDL)ViewState["multa"]; }
            set { ViewState["multa"] = value; }
        }

        private MultaMotivoCDL MultaMotivo
        {
            get { return (MultaMotivoCDL)ViewState["motivo"]; }
            set { ViewState["motivo"] = value; }
        }

        private MultaNivelCDL MultaNivel
        {
            get { return (MultaNivelCDL)ViewState["nivel"]; }
            set { ViewState["nivel"] = value; }
        }

        private LancamentoSituacaoMotivoCDL MultaSituacaoMotivo
        {
            get { return (LancamentoSituacaoMotivoCDL)ViewState["siatuacao"]; }
            set { ViewState["siatuacao"] = value; }
        }

        #endregion

        #region propriedades públicas do controle

        public ViPessoaTodasCDL MultaPessoa
        {
            get { return (ViPessoaTodasCDL)ViewState["pessoa"]; }
            set { ViewState["pessoa"] = value; }
        }

        public FiscaisCDL MultaFiscalizacao
        {
            get { return (FiscaisCDL)ViewState["fiscal"]; }
            set { ViewState["fiscal"] = value; }
        }

        /// <summary>
        /// Processo da multa (No caso do Visa, mesmo processo da Penalidade)
        /// </summary>
        public ProcessoCDL Processo
        {
            get { return (ProcessoCDL)ViewState["processo"]; }
            set { ViewState["processo"] = value; }
        }

        /// <summary>
        /// Instancia os dispositivos legais que regem a lei da multa
        /// </summary>
        public IList<FiscalizDispositivoLegalCDL> MultaDispositivosLegais
        {
            get
            {
                if (ViewState["mDisLeg"] == null)
                {
                    ViewState["mDisLeg"] = new List<FiscalizDispositivoLegalCDL>();
                    return (List<FiscalizDispositivoLegalCDL>)ViewState["mDisLeg"];
                }
                else
                    return (List<FiscalizDispositivoLegalCDL>)ViewState["mDisLeg"];
            }
            set { ViewState["mDisLeg"] = value; }
        }

        public TributoCDL MultaTributo
        {
            get { return (TributoCDL)ViewState["tributo"]; }
            set { ViewState["tributo"] = value; }
        }

        public Int32 IdPenalidade
        {
            get { return (Int32)ViewState["IdPenalidade"]; }
            set { ViewState["IdPenalidade"] = value; }
        }
        /// <summary>
        /// Receita conta para geração do lançamento componente da multa
        /// </summary>
        public Int32 IdReceitaConta
        {
            get { return (Int32)ViewState["receitaConta"]; }
            set { ViewState["receitaConta"] = value; }
        }

        public ViEnderecoCDL MultaEndereco
        {
            get { return (ViEnderecoCDL)ViewState["endereco"]; }
            set { ViewState["endereco"] = value; }
        }

        public ViImovelCDL MultaImovel
        {
            get { return (ViImovelCDL)ViewState["imovel"]; }
            set { ViewState["imovel"] = value; }
        }

        public Int32? NroNotificacao
        {
            get
            {
                if (ViewState["nroNotificacao"] != null)
                    return (Int32)ViewState["nroNotificacao"];
                else
                    return 0;
            }
            set { ViewState["nroNotificacao"] = value; }
        }

        #endregion

        #region Propriedades de comportamento do controle

        public bool FiscalSomenteLeitura
        {
            get { return (ViewState["fleitura"] == null) ? false : (bool)ViewState["fleitura"]; }
            set { ViewState["fleitura"] = value; }
        }

        /// <summary>
        /// Datasource do grid de ocorrencias da multa.
        /// </summary>
        private IList<MultaOcorrenciaCDL> ocorrenciasMulta
        {
            get { return (IList<MultaOcorrenciaCDL>)Session["ocomulta"]; }
            set { Session["ocomulta"] = value; }
        }

        #endregion

        #region Métodos para inicialização dos controles

        /// <summary>
        /// Carga inicial de dados para página.
        /// </summary>
        public void InicializaPropriedades()
        {
            ConsultaImovel1.ArmazenarConsultaCache = true;
            Multa = new MultaCDL();
            if (MultaEndereco == null)
                MultaEndereco = new ViEnderecoCDL();
            if (MultaFiscalizacao == null)
                MultaFiscalizacao = new FiscaisCDL();
            else
                ddlFiscal.SelectedValue = MultaFiscalizacao.Id.ToString();
            if (MultaImovel == null)
                MultaImovel = new ViImovelCDL();
            if (MultaMotivo == null)
                MultaMotivo = new MultaMotivoCDL();
            else
                ddlMotivo.SelectedValue = MultaMotivo.Id.ToString();
            if (MultaNivel == null)
                MultaNivel = new MultaNivelCDL();
            else
                ddlNivelMulta.SelectedValue = MultaNivel.Id.ToString();
            if (MultaPessoa == null)
                MultaPessoa = new ViPessoaTodasCDL();
            else
            {
                lbTitulo.Text = "Geração de multa para: " + MultaPessoa.Nome + " - " + MultaPessoa.CpfCnpjFormatado;
            }
            if (MultaSituacaoMotivo == null)
                MultaSituacaoMotivo = new LancamentoSituacaoMotivoCDL();
            else
                ddlSituacaoMotivo.SelectedValue = MultaSituacaoMotivo.Id.ToString();
            if (NroNotificacao.HasValue)
                txtNotificacao.Text = NroNotificacao.ToString();


            this.DisLegal1.DispositivosLegais = MultaDispositivosLegais;

            DtEmissao.Value = DateTime.Now.ToString();
            DtVencimentoMulta.Value = DateTime.Now.AddDays(30);
            txtExercicio.Text = DateTime.Now.Year.ToString();
            ddlFiscal.Enabled = FiscalSomenteLeitura;
            ConfiguraValorMulta();
        }



        protected void ddlNivelMulta_SelectedIndexChanged(object sender, EventArgs e)
        {
            ConfiguraValorMulta();
        }

        private void ConfiguraValorMulta()
        {
            if (!string.IsNullOrEmpty(ddlNivelMulta.SelectedValue))
            {
                MultaNivelCDL nivel = Singleton<MultaNivelBLL>.Instance.SelectByKey(Convert.ToInt32(ddlNivelMulta.SelectedValue));
                double valor1 = Singleton<UfirBLL>.Instance.ConverteUfirParaReal(Convert.ToDouble(nivel.ValorInicial.ToString()),
     Convert.ToDateTime(DtEmissao.Value).Year);
                double valor2 = Singleton<UfirBLL>.Instance.ConverteUfirParaReal(Convert.ToDouble(nivel.ValorFinal.ToString()),
     Convert.ToDateTime(DtEmissao.Value).Year);
                if (txtValor.Text == "")
                    txtValor.Text = valor1.ToString("N2");
                lbSugereValor.Text = "Valor de  " + valor1.ToString("N2") + " à " + valor2.ToString("N2");
            }
        }

        protected void ddlFiscal_SelectedIndexChanged(object sender, EventArgs e)
        {
            ConfiguraValorMulta();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            ConfiguraValorMulta();
        }

        #endregion

        #region Métodos para criação da multa

        /// <summary>
        /// Método padrão para lançamento de multas
        /// Em caso de alterações neste método, criar overrides
        /// </summary>
        private void CriaMulta()
        {
            try
            {
                string retorno = PreenhceCamposMulta();
                if (String.IsNullOrEmpty(retorno))
                {
                    UsuarioCDL usuarioSiatu = RetornaUsuarioSiatu();

                    //Configura o valor
                    double valor = Singleton<UfirBLL>.Instance.ConverteRealParaUfir(Convert.ToDouble(txtValor.Text),
                        Convert.ToDateTime(DtEmissao.Value).Year);

                    if (txtNroMulta.Text == "")
                    {
                        CooliteMsg.ShowMessageAviso("Informe o campo Nro. Multa!");
                        txtNroMulta.Focus();
                    }
                    else if (txtNotificacao.Text == "")
                    {
                        txtNotificacao.Text = "0";
                    }
                    else
                    {
                        //Criação da multa
                        Multa = Singleton<MultaBLL>.Instance.GeraMulta(MultaPessoa, MultaEndereco, MultaMotivo, MultaNivel, MultaFiscalizacao,
                            MultaImovel, MultaSituacaoMotivo, txtObs.Text, Convert.ToDateTime(DtEmissao.Value), txtNroMulta.Text,
                            txtNotificacao.Text, Convert.ToDateTime(DtAceite.Value), valor,
                            Convert.ToInt32(txtExercicio.Text), Convert.ToDateTime(DtNotificacao.Value), Processo, MultaTributo, IdReceitaConta,
                            usuarioSiatu, this.DisLegal1.DispositivosLegais, Convert.ToDateTime(DtVencimentoMulta.Value));
                        btGerarMulta.Enabled = false;
                        CooliteMsg.ShowMessageAviso("Multa gerada com sucesso!");

                        AutoPenalidadeCDL auto = Singleton<AutoPenalidadeBLL>.Instance.SelectByKey(IdPenalidade);
                        auto.IdMulta = Multa.Id;
                        Singleton<AutoPenalidadeBLL>.Instance.Update(auto);
                    }
                }
                else
                    CooliteMsg.ShowMessageErro(retorno);
            }
            catch (Exception ex)
            {
                CooliteMsg.ShowMessageErro(ex.Message);
            }
        }

        protected void btGerarMulta_Click(object sender, EventArgs e)
        {
            CriaMulta();
        }

        /// <summary>
        /// Obrigatório o preenchimento do Id_pessoa_Siatu na tabela Sis_Usuario
        /// </summary>
        /// <returns></returns>
        public UsuarioCDL RetornaUsuarioSiatu()
        {
            UsuarioCDL usuario = new UsuarioCDL();
            try
            {
                SisUsuarioCDL sisUsuario = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
                usuario = Singleton<UsuarioBLL>.Instance.SelectByKey(Convert.ToInt32(sisUsuario.IdUsuarioSiatu));
                return usuario;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex.InnerException);
            }
        }
        #endregion

        #region Métodos para preencher e validar as propriedades da multa

        /// <summary>
        /// Método responsável por controlar as informações inseridas na multa
        /// </summary>
        private string PreenhceCamposMulta()
        {
            StringBuilder msg = new StringBuilder();
            try
            {
                if (ddlMotivo.SelectedValue != null)
                    MultaMotivo = Singleton<MultaMotivoBLL>.Instance.SelectByKey(Convert.ToInt32(ddlMotivo.SelectedValue));
                else
                    msg.AppendLine("Motivo da multa não informado.");
                if (ddlNivelMulta.SelectedValue != null)
                    MultaNivel = Singleton<MultaNivelBLL>.Instance.SelectByKey(Convert.ToInt32(ddlNivelMulta.SelectedValue));
                else
                    msg.AppendLine("Nível da multa não informado.");
                if (ddlSituacaoMotivo.SelectedValue != null)
                    MultaSituacaoMotivo = Singleton<LancamentoSituacaoMotivoBLL>.Instance.SelectByKey(Convert.ToInt32(ddlSituacaoMotivo.SelectedValue));
                else
                    msg.AppendLine("Situação da multa não informada");
                ViImovelCDL imovel = ConsultaImovel1.RetornaImovelConsulta();
                if (imovel != null)
                    MultaImovel = imovel;
                else
                    msg.AppendLine("Imovel não Informado");

                if (MultaPessoa != null)
                    MultaEndereco = MultaPessoa.EnderecoCorrespondencia;
                else
                    msg.AppendLine("Pessoa relacionada à multa não informada.");

                if (IdReceitaConta <= 0)
                    msg.AppendLine("Receita conta não foi informada.");

                if (MultaTributo == null)
                    msg.AppendLine("Tributo da multa não informado.");

                if (this.DisLegal1.DispositivosLegais == null)
                    msg.AppendLine("Dispositivo legal da multa não informado.");

                if (Processo == null)
                    msg.AppendLine("Processo para inscrição da multa não informado");

                if (MultaFiscalizacao == null)
                    msg.AppendLine("Fiscalização não informada");

                if (RetornaUsuarioSiatu() == null)
                {
                    msg.AppendLine("Usuário logado não possui vínculo com Siatu");
                }

                return msg.ToString();
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        #endregion

        #region Métodos das ocorrencias da multa
        protected void TabPanelMulta_TabChanged(object sender, EventArgs e)
        {
            if (TabPanelMulta.ActiveTabIndex == 1)
            { //tab Ocorrências
                if (ocorrenciasMulta != null)
                    if (ocorrenciasMulta.Count > 0)
                    {
                        gvOcorrencias.DataSource = ocorrenciasMulta;
                        gvOcorrencias.DataBind();
                    }
            }
        }
        #endregion
    }
}