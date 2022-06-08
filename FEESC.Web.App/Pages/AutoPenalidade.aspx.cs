using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using FEESC.Framework;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.ERP;
using FEESC.Model.BLL.Erp;
using FEESC.Model.CDL.Fluxo;
using FEESC.Model.BLL.Fluxo;
using FEESC.Model.BLL;
using FEESC.Framework.CooliteTool.MessageFactory;
using System.Text;

namespace Visa.Pages
{
    public partial class AutoPenalidade : System.Web.UI.Page
    {

        #region Propriedades da página

        //Pessoa que sofre o auto de penalidade
        private ViPessoaTodasCDL Pessoa
        {
            get { return (ViPessoaTodasCDL)ViewState["Pessoa"]; }
            set { ViewState["Pessoa"] = value; }
        }
        private ProcessoCDL ProcessoFiscalizacao;

        private IList<PenalidadeItemCDL> ItensPenalidade
        {
            get { return (IList<PenalidadeItemCDL>)Session["itens"]; }
            set { Session["itens"] = value; }
        }

        private AutoPenalidadeCDL Penalidade
        {
            get
            {
                if (Session["pena"] != null)
                    return Singleton<AutoPenalidadeBLL>.Instance.SelectByKey(int.Parse(Session["pena"].ToString()));
                else
                    return null;
            }
            set { Session["pena"] = value.Id; }
        }

        #endregion

        #region Métodos para carregar a página

        private void InicializaPagina()
        {
            dtPenalidade.Value = DateTime.Now.Date;
            Session.Remove("PessoaSelecionada");
            ItensPenalidade = new List<PenalidadeItemCDL>();

            CarregaProcesso();
            CarregaPessoa();
            CarregaAutoInfracao();
            CarregaAlvaraSanitario();
            Fiscais1.InicializaControle(3);//COnfigura o controle para recuperar os fiscais do Visa
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="nroParametro">0 = ID_PROCESSO, 1 = ID_AUTO_INFRACAO, 2 = id_fisc_oco, 3 = ID_ALVARA_SANITARIO</param>
        /// <returns></returns>
        private Int32 RetornaParametro(Int32 nroParametro)
        {
            string[] parametros = this.Request.Params["AI"].ToString().Split('_');
            if (parametros[nroParametro].ToUpper() != "NULL")
                return Convert.ToInt32(parametros[nroParametro]);
            else return 0;
        }

        private void CarregaProcesso()
        {
            ProcessoFiscalizacao = Singleton<ProcessoBLL>.Instance.SelectByKey(RetornaParametro(0));
            txtNroProcessoFisc.Text = ProcessoFiscalizacao.Numero.ToString();
        }

        private void CarregaPessoa()
        {
            AutoInfracaoCDL infracao = Singleton<AutoInfracaoBLL>.Instance.SelectByKey(RetornaParametro(1));

            //AlvaraSanitarioCDL alvara = Singleton<AlvaraSanitarioBLL>.Instance.SelectByKey(id);
            Pessoa = infracao.FiscalizacaoOcorrencia.Fiscalizacao.Pessoa; //alvara.Pessoa;

            if (Pessoa != null)
            {
                txtEndereco.Text = Pessoa.Logradouro;
                txtEstado.Text = Pessoa.Estado;
                txtNumero.Text = Pessoa.Numero;
                txtBairro.Text = Pessoa.Bairro;
                txtCEP.Text = Pessoa.Cep;
                txtCNPJ1.Text = Pessoa.CpfCnpj;
                txtEstado.Text = Pessoa.Estado;
                txtFone.Text = Pessoa.Telefone;
                txtIe.Text = Pessoa.InscricaoEstadual;
                txtMunicipio.Text = Pessoa.Municipio;
                txtRazao.Text = Pessoa.Nome;
            }
        }

        private String MontaTextoIntimacao()
        {
            AutoInfracaoCDL autoInfracao = Singleton<AutoInfracaoBLL>.Instance.SelectByKey(RetornaParametro(1));
            StringBuilder sb = new StringBuilder();
            if (autoInfracao.FiscalizacaoOcorrencia.Intimacoes != null)
            {
                foreach (AutoIntimacaoCDL obj in autoInfracao.FiscalizacaoOcorrencia.Intimacoes)
                {
                    sb.AppendLine("(" + obj.DataIntimacao.ToString() + ") " + obj.Observacao);
                }
            }
            return sb.ToString();
        }

        private AutoInfracaoCDL CarregaAutoInfracao()
        {
            AutoInfracaoCDL autoInfracao = Singleton<AutoInfracaoBLL>.Instance.SelectByKey(RetornaParametro(1));
            if (autoInfracao.FiscalizacaoOcorrencia.Intimacoes != null)
                if (autoInfracao.FiscalizacaoOcorrencia.Intimacoes.Count > 0)
                {
                    foreach (AutoIntimacaoCDL obj in autoInfracao.FiscalizacaoOcorrencia.Intimacoes)
                    {
                        txtAutoIntimacao.Text += obj.NumeroIntimacao + ", ";
                    }
                    txtAutoIntimacao.Text = txtAutoIntimacao.Text.Remove(txtAutoIntimacao.Text.Length - 2);
                }

            txtAutoInfraDesc.Text = autoInfracao.Observacao;
            txtAutoInfracao.Text = autoInfracao.NumeroInfracao.ToString();

            return autoInfracao;
        }

        private void CarregaAlvaraSanitario()
        {
            AutoInfracaoCDL autoInfracao = Singleton<AutoInfracaoBLL>.Instance.SelectByKey(RetornaParametro(1));
            if (autoInfracao.FiscalizacaoOcorrencia != null)
            {
                if (autoInfracao.FiscalizacaoOcorrencia.Fiscalizacao.AlvaraSanitario != null)
                {
                    txtNroAlvara.Text = autoInfracao.FiscalizacaoOcorrencia.Fiscalizacao.AlvaraSanitario.NroAlvaraAno;
                    txtPropResp.Text = autoInfracao.FiscalizacaoOcorrencia.Fiscalizacao.AlvaraSanitario.Pessoa.Nome;
                }
            }

        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                InicializaPagina();
                DispositivoLegal1.InicializaControle();
            }
        }

        #endregion

        #region Adição/Remoção de itens da penalidade
        protected void btAddItem_Click(object sender, EventArgs e)
        {
            PenalidadeItemCDL item = new PenalidadeItemCDL();
            item.PenalidadeTipo = Singleton<PenalidadeTipoBLL>.Instance.SelectByKey(Convert.ToInt32(ddlTipoPenalidade.SelectedValue));
            ItensPenalidade.Add(item);
            GvItemPenalidade.DataSource = ItensPenalidade;
            GvItemPenalidade.DataBind();
        }

        protected void GvItemPenalidade_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            ItensPenalidade.RemoveAt(e.RowIndex);
            GvItemPenalidade.DataSource = ItensPenalidade;
            GvItemPenalidade.DataBind();
        }

        #endregion

        #region Métodos para gravar a penalidade

        /// <summary>
        /// Cria um processo no erp referente ao Auto de Penalidade
        /// </summary>
        private ProcessoCDL CriaProcesso()
        {
            int chaveErp = Singleton<PessoaErpBLL>.Instance.GetChaveERPByIdPessoa(Pessoa.Id);

            SwFiscTipoProtocoloERPCDL prazo = Singleton<SwFiscTipoProtocoloERPBLL>.Instance.SelectByKey(18);
            string observacao = "Abertura de processo realizado pelo sistema de Vigilância Sanitária (VISA), referente à multa gerada por um auto de penalidade";
            ProcessoCDL processo = Singleton<ProcessoBLL>.Instance.CriaProcessoERP("18", 32, 32003, chaveErp, observacao, txtAutoInfraDesc.Text, "1103", "1103", false, prazo.Prazo);

            return processo;
        }

        public string VerificaPessoa()
        {
            string msg = "";
            int chaveErp = Singleton<PessoaErpBLL>.Instance.GetChaveERPByIdPessoa(Pessoa.Id);
            if (chaveErp == -1)
            {//caso a chaveerp retorne -1 significa que a pessoa do alvará possui mais de uma chave de acesso ao erp
                msg = string.Concat(Pessoa.Nome, " possui duplicidade ERP");
                //throw new Exception(string.Concat(Pessoa.Nome, " possui duplicidade ERP"));
            }
            else if (chaveErp == 0)
            {
                msg = string.Concat("CPF/CNPJ não encontrado no ERP", Pessoa.CpfCnpjFormatado);
            }
            return msg;
        }

        protected void btGravar_Click(object sender, EventArgs e)
        {
            string verifica = VerificaDadosPenalidade();
            string verificapessoa = VerificaPessoa();
            if (string.IsNullOrEmpty(verifica))
            {
                if (string.IsNullOrEmpty(verificapessoa))
                {
                    ProcessoCDL processo = CriaProcesso();//Criação de processo no ERP
                    int idpenalidade = Singleton<AutoPenalidadeBLL>.Instance.GravaPenalidade(txtEspecificacao.Text, ItensPenalidade, DispositivoLegal1.DispositivosLegais, processo, CarregaAutoInfracao(), Fiscais1.UsuariosFiscais);

                    if (VerificaMulta())
                    {
                        ConfiguraMultaPenalidade(processo, idpenalidade);
                        mvPenalidade.ActiveViewIndex = 1;
                        btRetornar.Visible = true;
                    }
                    else
                        CooliteMsg.ShowMessageAviso("Penalidade gerada com sucesso");
                    btGravarPenalidade.Enabled = false;
                }
                else
                    CooliteMsg.ShowMessageErro(verificapessoa);
            }
            else
                CooliteMsg.ShowMessageErro(verifica);
        }

        private string VerificaDadosPenalidade()
        {
            StringBuilder sb = new StringBuilder();
            if (string.IsNullOrEmpty(txtEspecificacao.Text))
                sb.AppendLine("Inserir texto de especificação da Penalidade.");
            if (ItensPenalidade.Count <= 0)
                sb.AppendLine("É necessário inserir pelo menos um ítem para esta penalidade.");
            if (DispositivoLegal1.DispositivosLegais.Count <= 0)
                sb.AppendLine("É necessário inserir pelo menos um dispositivo legal para esta penalidade.");
            if (Fiscais1.UsuariosFiscais.Count <= 0)
                sb.AppendLine("É necessário inserir pelo menos uma ciência para esta penalidade.");
            return sb.ToString();
        }

        #endregion

        #region Métodos para geração da multa

        private bool VerificaMulta()
        {
            foreach (PenalidadeItemCDL item in ItensPenalidade)
            {
                if (item.PenalidadeTipo.Descricao == "MULTA")
                    return true;
            }
            return false;
        }

        private void ConfiguraMultaPenalidade(ProcessoCDL processo, int idpenalidade)
        {
            Multas1.MultaFiscalizacao = Singleton<FiscaisBLL>.Instance.SelectByKey(4);//Vigilância Sanitária
            Multas1.MultaPessoa = Pessoa;
            Multas1.Processo = processo;
            Multas1.MultaTributo = Singleton<TributoBLL>.Instance.TributoPorCodigo(91);//Tributo Multa Vigilância Sanitária   
            foreach (FiscalizDispositivoLegalCDL disp in DispositivoLegal1.DispositivosLegais)
            {
                Multas1.MultaDispositivosLegais.Add(disp);  //orablu 1170 ** oradev 1010                                      
            }
            TributoClassContabilCDL tcc = Singleton<TributoClassContabilBLL>.Instance.GetClassContabilTributo(DateTime.Now.Year, Multas1.MultaTributo);
            Multas1.IdReceitaConta = tcc.ContaReceitaPrincipal.Id;
            Multas1.IdPenalidade = idpenalidade;
            Multas1.InicializaPropriedades();
        }

        #endregion

        #region Métodos para navegação na página
        protected void btRetornar_Click(object sender, EventArgs e)
        {
            if (mvPenalidade.ActiveViewIndex == 0)
                mvPenalidade.ActiveViewIndex = 1;
            if (mvPenalidade.ActiveViewIndex == 1)
                mvPenalidade.ActiveViewIndex = 0;
        }

        #endregion

    }
}
