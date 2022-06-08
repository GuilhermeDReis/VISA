using CodigoDeBarras;
using DevExpress.Web;
using FEESC.Framework;
using FEESC.Framework.BLL;
using FEESC.Framework.CDL;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.CDL.Visa;
using FEESC.Report.Visa.GuiaRecolhimento;
using System;
using System.Collections.Generic;
using System.IO;
using System.Web.UI.WebControls;

namespace Visa.Pages.EmitirProcesso.UserControl
{
    public partial class UcLancamentosProcesso : System.Web.UI.UserControl
    {
        public ProcessoCDL processo { get; set; }
        public TipoProcessoCDL tipoProcesso { get; set; }
        public AlvaraSanitarioCDL AlvaraSanitario { get; set; }
        public SisUsuarioCDL UsuarioLogado { get; set; }


        public UcGerarLancamentos UserControlGerarLancamentos
        {
            get
            {
                return UcGerarLancamentos;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (processo != null)
            {
                hdfHiddenField.Set("idProcesso", processo.Id);
               // var tpProc = tipoProcesso;//Singleton<TipoProcessoBLL>.Instance.RetornaTipoProcessoPorNumeroEExercicioDoProcesso(processo.Numero, processo.Exercicio);
                UcAlteraDataValidade1.processo = processo;
                UcAlteraDataValidade1.tipoProcesso = tipoProcesso;
                UcGerarLancamentos.processo = processo;
                UcGerarLancamentos.tipoProcesso = tipoProcesso;
            }
        }

        public void AtualizarComponentes()
        {
            gvLancamentos.DataBind();
        }

        protected void odsLancamentos_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            e.InputParameters["idProcesso"] = processo.Id;
        }

        protected void cbpObsAlvSan_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            var alvara = AlvaraSanitario == null ? Singleton<AlvaraSanitarioBLL>.Instance.RetornaAlvaraSanitarioPorProcesso(processo.Id) : AlvaraSanitario;
            memoObsAlvSan.Text = alvara.Obs;
        }

        protected void btnObsAlvSan_Load(object sender, EventArgs e)
        {
            if (processo != null)
                btnObsAlvSan.ClientSideEvents.Click = "function(s,e){ AlterarObsAlvaraSanitario(" + processo.Id + ", memoObsAlvSan.GetValue(), 'popupObsAlvSan.Hide();'); }";
        }

        protected void hlEditarObsAlv_Load(object sender, EventArgs e)
        {
            //TipoProcessoCDL tipoProc = Singleton<TipoProcessoBLL>.Instance.RetornaTipoProcessoPorNumeroEExercicioDoProcesso(processo.Numero, processo.Exercicio);
            hlEditarObsAlv.ClientVisible = tipoProcesso != null && (tipoProcesso.Id == 2 || tipoProcesso.Id == 3 || tipoProcesso.Id == 7);
        }

        private void CriaDocArrecadacao(LancamentoCDL lancamento)
        {
            var usuario = UsuarioLogado == null? Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado(): UsuarioLogado; 
            var docArrecadacao = Singleton<BoletoBLL>.Instance.CriaDocArrecadacao(
            lancamento,
            lancamento.Pessoa.Id,
            "EMISSAO DE ALVARÁ SANITÁRIO", int.Parse(usuario.IdUsuarioSiatu), DocArrecadacaoOrigemCDL.ORIGEM_VISA);

            IList<DaParcelamentoCDL.Lancamento> ListaLancamentos = new List<DaParcelamentoCDL.Lancamento>();
            DaParcelamentoCDL.Lancamento lanc = new DaParcelamentoCDL.Lancamento();
            lanc.IdLancamento = lancamento.Id;
            lanc.Exercicio = lancamento.Exercicio;
            lanc.PrincAtualizado = (decimal)(docArrecadacao.VlrPrincipal + docArrecadacao.CorrecaoPre);
            lanc.Juros = (decimal)docArrecadacao.JurosPre;
            lanc.Multa = (decimal)docArrecadacao.MultaPre;
            lanc.Desconto = (decimal)docArrecadacao.Desconto;
            lanc.Data = docArrecadacao.DataVencimento;
            lanc.Total = lanc.PrincAtualizado + lanc.Juros + lanc.Multa - lanc.Desconto;
            ListaLancamentos.Add(lanc);


            if (docArrecadacao != null)
            {
                ParansBancoFichaCompCDL paransBanco = Singleton<ParansBancoFichaCompBLL>.Instance.GetBancoTributoExercicio(lancamento.Tributo, DateTime.Now.Year);

                string lg = paransBanco.Banco.Sigla.Trim() + ".JPG";
                string s = Server.MapPath("~\\Images\\" + lg);

                System.IO.FileStream fs = new System.IO.FileStream(s, FileMode.Open, FileAccess.Read);
                BinaryReader sr = new BinaryReader(fs);
                byte[] logo = sr.ReadBytes(int.Parse(fs.Length.ToString()));

                Session["ImagemBoleto"] = logo;
                Session["LancamentoBoleto"] = lancamento;
                Session["LancamentosGuia"] = ListaLancamentos;
                Session["TributoBoleto"] = lancamento.Tributo;
                Session["DocBoleto"] = docArrecadacao;
                Session["ParcelamentoBoleto"] = null;
                Session["ParcelaSelecionada"] = "1";
                Session["tipoDocumento"] = "guia_recolhimento_faema";
            }
        }

        private void GerarBoletoFAEMA()
        {
            var grf = new GuiaRecolhimentoVISA();
            DocArrecadacaoCDL da = (DocArrecadacaoCDL)Session["DocBoleto"];
            LancamentoCDL lancamento = Session["LancamentoBoleto"] as LancamentoCDL;
            grf.IdTributo = (Session["TributoBoleto"] as TributoCDL).Id;

            grf.Boleto_CadastrosParcelamento = (Session["Cadastros"] as string);
            grf.Boleto_DocArrecadacao = (DocArrecadacaoCDL)Session["DocBoleto"];
            grf.Boleto_Imagem = (Session["ImagemBoleto"] as byte[]);
            grf.Boleto_Lancamento = (Session["LancamentoBoleto"] as LancamentoCDL);
            grf.Boleto_Parcelas = (Session["ParcelaSelecionada"] as string);
            grf.Titulo = (Session["TituloGuia"] as string);
            grf.ListaLancamentos = Session["LancamentosGuia"] as List<DaParcelamentoCDL.Lancamento>;

            grf.GerarRelatorio();

            MemoryStream mem = new MemoryStream();
            grf.ExportToPdf(mem);
            byte[] rel = mem.ToArray();
            mem.Flush();
            mem.Close();
            Response.Clear();
            Response.AddHeader("Content-Disposition", "attachment; filename=Boleto.pdf");
            Response.ContentType = "application/pdf";
            Response.BinaryWrite(rel);
            Response.Flush();
        }

        protected void btnImprimirLancamento_Click(object sender, EventArgs e)
        {
            try
            {
                var id = Convert.ToInt32(((sender as ASPxButton).NamingContainer as GridViewDataItemTemplateContainer).KeyValue);
                var lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(id);

                CriaDocArrecadacao(lancamento);
                GerarBoletoFAEMA();
            }
            catch (Exception ex)
            {
                var token = Global.Log(ex).Token;
                throw new InvalidOperationException(string.Format("Ocorreu um erro inesperado, por favor entre em contato com o suporte informado o código de erro {0}.", token));
            }
        }

        protected void btnImprimirLancamento_Init(object sender, EventArgs e)
        {
            try
            {
                var id = Convert.ToInt32(((sender as ASPxButton).NamingContainer as GridViewDataItemTemplateContainer).KeyValue);
                var lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(id);

                (sender as ASPxButton).Visible = (lancamento.LancamentoSituacao.Id == 1 && lancamento.LancamentoSituacaoMotivo.Id == 1);
            }
            catch (Exception ex)
            {
                var token = Global.Log(ex).Token;
                throw new InvalidOperationException(string.Format("Ocorreu um erro inesperado, por favor entre em contato com o suporte informado o código de erro {0}.", token));
            }
        }

        protected void btnIsentarLancamento_Init(object sender, EventArgs e)
        {
            try
            {
                var btn = (sender as ASPxButton);
                var id = Convert.ToInt32((btn.NamingContainer as GridViewDataItemTemplateContainer).KeyValue);
                var lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(id);
                btn.Visible = (lancamento.LancamentoSituacao.Id == 1 && lancamento.LancamentoSituacaoMotivo.Id == 1);
                btn.ClientSideEvents.Click = "function(s,e){hdfHiddenField.Set('id_lancamento'," + lancamento.Id + ");popupAlteracaoLancamento.Show();}";
            }
            catch (Exception ex)
            {
                var token = Global.Log(ex).Token;
                throw new InvalidOperationException(string.Format("Ocorreu um erro inesperado, por favor entre em contato com o suporte informado o código de erro {0}.", token));
            }
        }

        protected void cbkAlterarLancamento_Callback(object source, CallbackEventArgs e)
        {
            using (var trans = Singleton<LancamentoBLL>.Instance.CurrentSession.BeginTransaction())
            {
                try
                {
                    if (!hdfHiddenField.Contains("id_lancamento")) throw new ArgumentNullException("Não possui id do lançamento inserido no hidden field");

                    var id = Convert.ToInt32(hdfHiddenField.Get("id_lancamento"));

                    var lancamento = Singleton<LancamentoBLL>.Instance.SelectByKey(id);
                    var usuario = UsuarioLogado == null ? Singleton<SisUsuarioBLL>.Instance.GetUsuarioLogado() : UsuarioLogado; 

                    //1 - Cancelamento / 2 - Isenção
                    if (Convert.ToInt32(cbxOperacao.SelectedItem.Value) == 1)
                    {
                        Singleton<LancamentoBLL>.Instance.CancelaLancamentoSIATU(DateTime.Now, null, null,
                            string.Format(@"Lançamento cancelado pelo usuário {0}", usuario.Nome),
                            lancamento.Id, 2, 4, lancamento.Processo.Id, Convert.ToInt32(usuario.IdUsuarioSiatu), trans);
                        Singleton<VsVisaLogBLL>.Instance.Insert(new VsVisaLogCDL
                        {
                            DataLog = DateTime.Now,
                            Observacao = string.Format(@"Lançamento cancelado pelo usuário {0}", usuario.Nome),
                            Operacao = "Cancelamento de lançamento",
                            Processo = lancamento.Processo,
                            Usuario = usuario,
                            CodigoTipoLog = EnumCodigoTipoLog.CancelamentoDeTaxa
                        });
                    }
                    else if (Convert.ToInt32(cbxOperacao.SelectedItem.Value) == 2)
                    {
                        Singleton<LancamentoBLL>.Instance.CancelaLancamentoSIATU(DateTime.Now, null, null,
                            string.Format(@"Lançamento cancelado pelo usuário {0}", usuario.Nome),
                            lancamento.Id, 2, 161, lancamento.Processo.Id, Convert.ToInt32(usuario.IdUsuarioSiatu), trans);
                        Singleton<VsVisaLogBLL>.Instance.Insert(new VsVisaLogCDL
                        {
                            DataLog = DateTime.Now,
                            Observacao = string.Format(@"Lançamento cancelado pelo usuário {0}", usuario.Nome),
                            Operacao = "Isenção de lançamento",
                            Processo = lancamento.Processo,
                            Usuario = usuario
                        });
                    }
                    trans.Commit();
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    var token = Global.Log(ex).Token;
                    throw new InvalidOperationException(string.Format("Ocorreu um erro inesperado, por favor entre em contato com o suporte informado o código de erro {0}.", token));
                }
            }
        }
    }
}