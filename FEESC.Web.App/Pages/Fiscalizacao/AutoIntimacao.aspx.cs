using DevExpress.Web;
using FEESC.Componentes.Log.Token;
using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Framework.CDL;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Visa;
using NHibernate;
using System;
using System.Collections.Generic;
using UCrypt.vb.ClassUCrypt;

namespace Visa.Pages.Fiscalizacao
{
    public partial class AutoIntimacao : System.Web.UI.Page
    {
        PessoaCDL pessoa;
        AutoIntimacaoCDL autoIntimacao;

        protected void Page_Load(object sender, EventArgs e)
        {
            string idPessoa = Request.Params["idPessoa"];
            string idOcorrencia = Request.Params["idOcorrencia"];
            string idAutoIntimacao = Request.Params["idAuto"];
            string acao = Request.Params["acao"];

            if (!string.IsNullOrEmpty(idPessoa))
            {
                idPessoa = Singleton<ClassUCrypt>.Instance.Decrypt(idPessoa.ToString());
            }
            if (!string.IsNullOrEmpty(idOcorrencia))
            {
                idOcorrencia = Singleton<ClassUCrypt>.Instance.Decrypt(idOcorrencia.ToString());
            }
            if (!string.IsNullOrEmpty(idAutoIntimacao))
            {
                idAutoIntimacao = Singleton<ClassUCrypt>.Instance.Decrypt(idAutoIntimacao.ToString());
            }
            if (!string.IsNullOrEmpty(acao))
            {
                acao = Singleton<ClassUCrypt>.Instance.Decrypt(acao.ToString());
            }

            if (!string.IsNullOrEmpty(idPessoa) && !string.IsNullOrEmpty(idOcorrencia))
            {
                pessoa = Singleton<PessoaBLL>.Instance.SelectByKey(Convert.ToInt32(idPessoa));
                txtNomePessoaPesquisada.Text = pessoa.Nome;
                txtCpfCnpj.Text = pessoa.CpfCnpj;
                txtCpfCnpj.Enabled = false;
                btnPesquisarCpfCnpj.Enabled = false;
                autoIntimacao = Singleton<AutoIntimacaoBLL>.Instance.RetornaAutoIntimaPorIdOcorren(Convert.ToInt32(idOcorrencia));
                if (autoIntimacao != null && !IsPostBack)
                {
                    tbNumInt.Text = autoIntimacao.NumeroIntimacao.ToString();
                    dtIntimacao.Date = autoIntimacao.DataIntimacao;
                    dtIntRetorno.Date = autoIntimacao.DataRetorno.Value;
                    memoIntEnquadra.Text = autoIntimacao.Observacao;
                }
                memoIntEnquadra.Focus();
            }

            if (!string.IsNullOrEmpty(idAutoIntimacao))
            {
                autoIntimacao = Singleton<AutoIntimacaoBLL>.Instance.SelectByKey(Convert.ToInt32(idAutoIntimacao));
                pessoa = Singleton<PessoaBLL>.Instance.SelectByKey(autoIntimacao.Pessoa.Id);
                txtCpfCnpj.Text = pessoa.CpfCnpj;
                txtNomePessoaPesquisada.Text = pessoa.Nome;
                if (autoIntimacao != null && !IsPostBack)
                {
                    tbNumInt.Text = autoIntimacao.NumeroIntimacao.ToString();
                    dtIntimacao.Date = autoIntimacao.DataIntimacao;
                    dtIntRetorno.Date = autoIntimacao.DataRetorno.Value;
                    memoIntEnquadra.Text = autoIntimacao.Observacao;
                }
                gvIrregularidades.DataSource = Singleton<AutoIntimacaoIrregularidadeBLL>.Instance.SelectIrregularidadeByIdIntimacao(Convert.ToInt32(idAutoIntimacao));
                gvExigencia.DataSource = Singleton<AutoIntimacaoExigenciaBLL>.Instance.SelectByIdIntimacao(Convert.ToInt32(idAutoIntimacao));
                gvIrregularidades.DataBind();
                gvExigencia.DataBind();
            }
            if (!string.IsNullOrEmpty(acao))
            {
                if (string.Equals(acao, "visualizar", StringComparison.OrdinalIgnoreCase))
                {
                    txtCpfCnpj.Enabled = false;
                    btnPesquisarCpfCnpj.Enabled = false;
                    dtIntimacao.Enabled = false;
                    dtIntRetorno.Enabled = false;
                    memoIntEnquadra.Enabled = false;
                    tbNumInt.Enabled = false;
                    btnGravarInt.Enabled = false;
                }
                else if (string.Equals(acao, "editar", StringComparison.OrdinalIgnoreCase))
                {
                    txtCpfCnpj.Enabled = false;
                    btnPesquisarCpfCnpj.Enabled = false;
                    dtIntimacao.Enabled = true;
                    dtIntRetorno.Enabled = true;
                    memoIntEnquadra.Enabled = true;
                    tbNumInt.Enabled = true;
                    btnGravarInt.Enabled = true;
                }
            }

            else
            {
                gvIrregularidades.DataSource = ObterListaCacheIrregularidade();
                gvExigencia.DataSource = ObterListaCacheExigencia();
                gvIrregularidades.DataBind();
                gvExigencia.DataBind();
            }
            if (!IsPostBack)
            {
                if (autoIntimacao == null)
                {
                    dtIntimacao.Date = DateTime.Today;
                }
                SisUsuarioCDL usuario;
                string idFiscal = Request.Params["idFiscal"];
                if (!string.IsNullOrEmpty(idFiscal))
                {
                    idFiscal = Singleton<ClassUCrypt>.Instance.Decrypt(idFiscal.ToString());
                    FiscalCDL fiscal = Singleton<FiscalBLL>.Instance.SelectByKey(Convert.ToInt32(idFiscal));
                    usuario = Singleton<SisUsuarioBLL>.Instance.GetSisUsuario(fiscal.Usuario.Id);
                    txtNomeFiscal.Text = usuario.Nome;
                }
                else
                {
                    usuario = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
                    bool usuarioEhFiscal = Singleton<FiscalBLL>.Instance.RetornarExisteFiscalPorIdUsuario(int.Parse(usuario.IdUsuarioSiatu));
                    if ((formLayoutIntimacao.Enabled = usuarioEhFiscal))
                    {
                        txtNomeFiscal.Text = usuario.Nome;
                        string cpfCnpj = Request.Params.Get("cpfcnpj");
                        if (!string.IsNullOrWhiteSpace(cpfCnpj))
                        {
                            txtCpfCnpj.Text = cpfCnpj;
                            txtNomePessoaPesquisada.Text = BuscarPessoaPorCpfCnpjPesquisado().Nome;
                        }
                    }
                    else
                    {
                        Master.ApresentarAvisoPostback("É necessário ser um Fiscal para acessar essa tela");
                    }
                }

            }

        }
        private List<AutoIntimacaoExigenciaCDL> ObterListaCacheExigencia()
        {
            string nomeKeyHiddinField = "listaExigencias";
            List<AutoIntimacaoExigenciaCDL> listaDeItensHf;

            if (!hfListaExigencias.Contains(nomeKeyHiddinField))
            {
                listaDeItensHf = new List<AutoIntimacaoExigenciaCDL>();
                hfListaExigencias.Add(nomeKeyHiddinField, new object[0]);
            }
            else
            {
                listaDeItensHf = ConvertDictionaryToExigencia(
                    ConvertObjectArrayToListDictionary(
                    (object[])hfListaExigencias.Get(nomeKeyHiddinField)));
            }
            return listaDeItensHf;
        }

        private List<AutoIntimacaoIrregularidadeCDL> ObterListaCacheIrregularidade()
        {
            string nomeKeyHiddinField = "listaIrregularidades";
            List<AutoIntimacaoIrregularidadeCDL> listaDeItensHf;

            if (!hfListaIrregularidades.Contains(nomeKeyHiddinField))
            {
                listaDeItensHf = new List<AutoIntimacaoIrregularidadeCDL>();
                hfListaIrregularidades.Add(nomeKeyHiddinField, new object[0]);
            }
            else
            {
                listaDeItensHf = ConvertDictionaryToIrregularidade(
                    ConvertObjectArrayToListDictionary(
                    (object[])hfListaIrregularidades.Get(nomeKeyHiddinField)));
            }
            return listaDeItensHf;
        }

        IList<IDictionary<string, object>> ConvertObjectArrayToListDictionary(object[] objects)
        {
            if (objects == null)
            {
                return null;
            }

            IList<IDictionary<string, object>> lista = new List<IDictionary<string, object>>();
            foreach (var item in objects)
            {
                lista.Add((IDictionary<string, object>)item);
            }
            return lista;
        }

        List<AutoIntimacaoIrregularidadeCDL> ConvertDictionaryToIrregularidade(IList<IDictionary<string, object>> irregularidades)
        {
            if (irregularidades == null)
            {
                return null;
            }

            List<AutoIntimacaoIrregularidadeCDL> listaIrreg = new List<AutoIntimacaoIrregularidadeCDL>();
            foreach (IDictionary<string, object> dictIrregularidades in irregularidades)
            {
                listaIrreg.Add(new AutoIntimacaoIrregularidadeCDL()
                {
                    Id = Convert.ToInt32(dictIrregularidades["id"]),
                    Descricao = dictIrregularidades["descricao"].ToString(),
                });

            }
            return listaIrreg;
        }

        List<AutoIntimacaoExigenciaCDL> ConvertDictionaryToExigencia(IList<IDictionary<string, object>> exigencias)
        {
            if (exigencias == null)
            {
                return null;
            }

            List<AutoIntimacaoExigenciaCDL> listaExig = new List<AutoIntimacaoExigenciaCDL>();
            foreach (IDictionary<string, object> dictExigencias in exigencias)
            {
                listaExig.Add(new AutoIntimacaoExigenciaCDL()
                {
                    Id = Convert.ToInt32(dictExigencias["id"]),
                    Descricao = dictExigencias["descricao"].ToString(),
                    PrazoImediato = Convert.ToBoolean(dictExigencias["prazoImediato"]),
                    PrazoDias = Convert.ToInt32(dictExigencias["prazoDias"])
                });
            }
            return listaExig;
        }

        protected void cbAutoIntim_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            if (memoIntEnquadra.Text.Length > 1000)
            {
                e.Result = "error";
                AddPropertyMsgError(cbAutoIntim, "O campo enquadramento contem mais de 1000 caracteres.");
                return;
            }
            //AutoIntimacaoCDL intimacao;
            //a tela não possibilita mais a edição do auto de intimação - Eduardo(09/11/2015)
            //if (hfAutoIntima.Contains("idIntimacao") && hfAutoIntima.Get("idIntimacao") != null)
            //    intimacao = Singleton<AutoIntimacaoBLL>.Instance.SelectByKey(int.Parse(hfAutoIntima.Get("idIntimacao").ToString()));
            //else
            //    intimacao = new AutoIntimacaoCDL();
            //PopularAutoIntimacao(intimacao);
            AutoIntimacaoCDL intimacao = PopularAutoIntimacao();
            ITransaction trans = Singleton<AutoIntimacaoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                Singleton<AutoIntimacaoBLL>.Instance.InsertOrUpdate(intimacao);

                InserirAutoIntimacaoIrregularidades(intimacao);
                InserirAutoIntimacaoExigencias(intimacao);

                String numeroIntimacaoStr = intimacao.NumeroIntimacao.ToString();
                if (intimacao.Exercicio.HasValue)
                    numeroIntimacaoStr = intimacao.Numero + "/" + intimacao.Exercicio;

                e.Result = intimacao.Id.ToString() + "," + numeroIntimacaoStr;

                trans.Commit();
            }
            catch (Exception ex)
            {
                LogToken tk = Global.Log(ex);
                trans.Rollback();
                e.Result = "error";
                AddPropertyMsgError(cbAutoIntim, "Ocorreu um problema ao gravar o auto de intimação. Erro: " + tk.Token + ".");
            }
        }

        private void InserirAutoIntimacaoIrregularidades(AutoIntimacaoCDL intimacao)
        {
            List<AutoIntimacaoIrregularidadeCDL> irregularidades = ObterListaCacheIrregularidade();

            foreach (var item in irregularidades)
            {
                item.AutoIntimacao = intimacao;
                Singleton<AutoIntimacaoIrregularidadeBLL>.Instance.Insert(item);
            }
        }

        private void InserirAutoIntimacaoExigencias(AutoIntimacaoCDL intimacao)
        {
            List<AutoIntimacaoExigenciaCDL> exigencias = ObterListaCacheExigencia();

            foreach (var item in exigencias)
            {
                item.AutoIntimacao = intimacao;
                Singleton<AutoIntimacaoExigenciaBLL>.Instance.Insert(item);
            }
        }

        private AutoIntimacaoCDL PopularAutoIntimacao()
        {
            AutoIntimacaoCDL intimacao = new AutoIntimacaoCDL();
            SisUsuarioCDL user = Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado();
            FiscalCDL fiscal = Singleton<FiscalBLL>.Instance.RetornaFiscalPorIdUsuario(int.Parse(user.IdUsuarioSiatu));

            intimacao.DataIntimacao = dtIntimacao.Date;
            intimacao.DataRetorno = dtIntRetorno.Date;
            intimacao.Observacao = memoIntEnquadra.Text;
            intimacao.Origem = 0;
            intimacao.Pessoa = BuscarPessoaPorCpfCnpjPesquisado();
            intimacao.Pessoa.ToString();
            int numero = 0;
            if (tbNumInt.Text == null || tbNumInt.Text == String.Empty)
            {
                numero = Singleton<AutoIntimacaoBLL>.Instance.RetornaProximoNumero();
                intimacao.NumeroIntimacao = numero;
                intimacao.Numero = numero;
                intimacao.Exercicio = DateTime.Now.Year;
            }
            else
            {
                int numeroIntimacao;
                if (int.TryParse(tbNumInt.Text, out numeroIntimacao))
                {
                    intimacao.NumeroIntimacao = numeroIntimacao;
                }
            }
            intimacao.Fiscal = fiscal;
            return intimacao;
        }

        private ViPessoaTodasCDL BuscarPessoaPorCpfCnpjPesquisado()
        {
            string cpfCnpj = txtCpfCnpj.Text.Replace(".", "").Replace("-", "").Replace("/", "").Replace(" ", "");
            int qtde = 0;
            return Singleton<ViPessoaTodasBLL>.Instance.SelectByCPF(cpfCnpj, out qtde);
        }

        private void AddPropertyMsgError(ASPxCallback control, string msg)
        {
            string nomeProp = "cpMensagemErro";
            if (control.JSProperties.ContainsKey(nomeProp))
            {
                control.JSProperties[nomeProp] = msg;
            }
            else
            {
                control.JSProperties.Add(nomeProp, msg);
            }
        }

        protected void cbPesquisarPessoa_Callback(object source, CallbackEventArgs e)
        {
            ViPessoaTodasCDL pessoa = BuscarPessoaPorCpfCnpjPesquisado();
            if (pessoa == null)
            {
                AddPropertyMsgError(cbPesquisarPessoa, "Não existe uma pessoa cadastrada com esse CPF/CNPJ.");
                e.Result = "error";
            }
            else
            {
                e.Result = pessoa.Nome;
            }
        }

        protected void gvIrregularidades_StartRowEditing(object sender, DevExpress.Web.Data.ASPxStartRowEditingEventArgs e)
        {
            string namejsproperty = "cpIdIrregUpdate";
            if (gvIrregularidades.JSProperties.ContainsKey(namejsproperty))
            {
                gvIrregularidades.JSProperties[namejsproperty] = e.EditingKeyValue;
            }
            else
            {
                gvIrregularidades.JSProperties.Add(namejsproperty, e.EditingKeyValue);
            }
        }

        protected void gvIrregularidades_RowDeleting(object sender, DevExpress.Web.Data.ASPxDataDeletingEventArgs e)
        {
            string namejsproperty = "cpIdIrregDelete";
            if (gvIrregularidades.JSProperties.ContainsKey(namejsproperty))
            {
                gvIrregularidades.JSProperties[namejsproperty] = e.Keys["Id"];
            }
            else
            {
                gvIrregularidades.JSProperties.Add(namejsproperty, e.Keys["Id"]);
            }
            e.Cancel = true;
        }

        protected void gvExigencia_StartRowEditing(object sender, DevExpress.Web.Data.ASPxStartRowEditingEventArgs e)
        {
            string namejsproperty = "cpIdExigUpdate";
            if (gvExigencia.JSProperties.ContainsKey(namejsproperty))
            {
                gvExigencia.JSProperties[namejsproperty] = e.EditingKeyValue;
            }
            else
            {
                gvExigencia.JSProperties.Add(namejsproperty, e.EditingKeyValue);
            }
        }

        protected void gvExigencia_RowDeleting(object sender, DevExpress.Web.Data.ASPxDataDeletingEventArgs e)
        {
            string namejsproperty = "cpIdExigDelete";
            if (gvExigencia.JSProperties.ContainsKey(namejsproperty))
            {
                gvExigencia.JSProperties[namejsproperty] = e.Keys["Id"];
            }
            else
            {
                gvExigencia.JSProperties.Add(namejsproperty, e.Keys["Id"]);
            }
            e.Cancel = true;
        }

        protected void gvIrregularidades_CommandButtonInitialize(object sender, ASPxGridViewCommandButtonEventArgs e)
        {
            verificaAcao(e);
        }

        protected void gvExigencia_CommandButtonInitialize(object sender, ASPxGridViewCommandButtonEventArgs e)
        {
            verificaAcao(e);
        }

        private void verificaAcao(ASPxGridViewCommandButtonEventArgs e)
        {
            string acao = Request.Params["acao"];
            if (!string.IsNullOrEmpty(acao))
            {
                acao = Singleton<ClassUCrypt>.Instance.Decrypt(acao.ToString());
                if (string.Equals(acao, "visualizar", StringComparison.OrdinalIgnoreCase))
                {
                    e.Visible = false;
                }
                else if (string.Equals(acao, "editar", StringComparison.OrdinalIgnoreCase))
                {
                    e.Visible = true;
                }
            }
        }
    }
}