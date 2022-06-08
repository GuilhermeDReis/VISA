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
using System.Collections.Generic;
using FEESC.Model.CDL.Visa;
using FEESC.Framework;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using FEESC.Framework.CooliteTool.MessageFactory;

namespace Visa.Pages
{
    public partial class DetalhesFiscalizacao : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string sIdProcesso = Page.Request.Params["id"];
            if (sIdProcesso == null)
            {
                CooliteMsg msg = new CooliteMsg("Parâmetro não informado", "Erro", Coolite.Ext.Web.MessageBox.Button.OK, Coolite.Ext.Web.MessageBox.Icon.WARNING, Coolite.Ext.Web.Icon.Information);
                msg.AdicionaBotao("OK", TipoBotao.Ok);
                msg.ShowMessage();
            }
            else
            {
                int id = int.Parse(sIdProcesso);
                ProcessoCDL proc = Singleton<ProcessoBLL>.Instance.SelectByKey(id);
                if (proc != null)
                {
                    lbProcesso.Text = proc.Numero.ToString() + "/" + proc.Exercicio.ToString();
                    IList<AlvaraSanitarioCDL> listaAlvara = Singleton<AlvaraSanitarioBLL>.Instance.SelectByProcesso(proc);
                    IList<LicencaTransporteCDL> listaLicTransp = Singleton<LicencaTransporteBLL>.Instance.SelectByProcesso(proc);

                    // Processo Alvara Sanitario
                    if (listaAlvara.Count > 0)
                    {
                        PanelAlvara.Visible = true;

                        ViPessoaTodasCDL pes = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(listaAlvara[0].Pessoa.Id);
                        lbCpfCnpj.Text = pes.CpfCnpjFormatado;
                        lbNome.Text = pes.Nome;
                        lbNomeFantasia.Text = pes.NomeFantasia;
                        lbTelefone.Text = pes.Telefone;

                        lbTipoProcesso.Text = listaAlvara[0].TipoProcesso.Nome;
                        lbNumAlvara.Text = listaAlvara[0].Id.ToString();
                        lbExercicioAlvara.Text = listaAlvara[0].Exercicio.ToString();
                        lbDataPeticaoAlvara.Text = listaAlvara[0].DataPeticao.ToString();

                        IList<AtoCDL> listaAtos = Singleton<AlvaraSanitarioAtoBLL>.Instance.SelectAtos(listaAlvara[0].Id);
                        GridViewAtos.DataSource = listaAtos;
                        GridViewAtos.DataBind();

                        if (listaAlvara[0].ImovelUnidade != null)
                        {
                            lbNumeroCadastro.Text = listaAlvara[0].ImovelUnidade.Imovel.NumeroCadastro.ToString();
                            lbInscricaoMunicipal.Text = listaAlvara[0].ImovelUnidade.Imovel.InscricaoCadastral;
                            lbUnidadeAvaliacao.Text = listaAlvara[0].ImovelUnidade.UnidadeAvaliacao.ToString();

                            if (listaAlvara[0].ImovelUnidade.EnderecoFisico != null)
                            {
                                lbEndereco.Text = listaAlvara[0].ImovelUnidade.EnderecoFisico.Endereco + " " +
                                    listaAlvara[0].ImovelUnidade.EnderecoFisico.Numero + " " +
                                    listaAlvara[0].ImovelUnidade.EnderecoFisico.Complemento;
                                if (!String.IsNullOrEmpty(listaAlvara[0].ImovelUnidade.EnderecoFisico.Bairro))
                                    lbEndereco.Text += ", " + listaAlvara[0].ImovelUnidade.EnderecoFisico.Bairro;
                            }
                            else
                            {
                                lbEndereco.Text = listaAlvara[0].ImovelUnidade.Imovel.LogradouroImovel + " " +
                                    listaAlvara[0].ImovelUnidade.Imovel.NumeroImovel + " " +
                                    listaAlvara[0].ImovelUnidade.Imovel.ComplementoImovel;
                                if (!String.IsNullOrEmpty(listaAlvara[0].ImovelUnidade.Imovel.BairroImovel))
                                    lbEndereco.Text += ", " + listaAlvara[0].ImovelUnidade.Imovel.BairroImovel;
                            }
                        }
                    }
                    // Processo Licenca Transporte
                    else if (listaLicTransp.Count > 0)
                    {
                        PanelLicencaTransporte.Visible = true;

                        ViPessoaTodasCDL pes = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(listaLicTransp[0].Pessoa.Id);
                        lbCpfCnpjProp.Text = pes.CpfCnpjFormatado;
                        lbNomeProp.Text = pes.Nome;
                        lbNomeFantasiaProp.Text = pes.NomeFantasia;
                        lbTelefoneProp.Text = pes.Telefone;

                        lbTipoProcesso.Text = listaLicTransp[0].TipoProcesso.Nome;
                        lbNumLicencaTransp.Text = listaLicTransp[0].Id.ToString();
                        lbExercicioLicencaTransp.Text = listaLicTransp[0].Exercicio.ToString();
                        lbDataPeticaoLicencaTransp.Text = listaLicTransp[0].DataPeticao.ToString();

                        lbPlaca.Text = listaLicTransp[0].Placa;
                        lbModelo.Text = listaLicTransp[0].Modelo;

                        lbEnderecoProp.Text = listaLicTransp[0].Pessoa.Logradouro + " " +
                            listaLicTransp[0].Pessoa.Numero + " " + listaLicTransp[0].Pessoa.Complemento;
                        if (!String.IsNullOrEmpty(listaLicTransp[0].Pessoa.Bairro))
                            lbEnderecoProp.Text += ", " + listaLicTransp[0].Pessoa.Bairro;

                        IList<AtoCDL> listaAtos = Singleton<LicencaTransporteAtoBLL>.Instance.SelectAtos(listaLicTransp[0].Id);
                        GridViewAtos.DataSource = listaAtos;
                        GridViewAtos.DataBind();
                    }
                    else // Processo Denuncia/Reclamação
                    {
                        PanelDenunciaReclamacao.Visible = true;
                        lbAtos.Visible = false;
                        GridViewAtos.Visible = false;

                        ViProcessoERPCDL procERP = Singleton<ViProcessoERPBLL>.Instance.SelectByKey(proc.ChaveErpProtocolo);
                        lbTipoProcesso.Text = procERP.NomeAssunto;
                        txtSinteseConf.Text = procERP.Sintese;

                        if (procERP.Anonimo == "S")
                        {
                            lbNomeReqConf.Text = "ANÔNIMO";
                            lbEnderecoReqConf.Text = "";
                            lbTelefoneReqConf.Text = "";
                        }
                        else
                        {
                            lbNomeReqConf.Text = procERP.NomeReq;

                            lbEnderecoReqConf.Text = procERP.EnderecoReq;
                            if (!String.IsNullOrEmpty(procERP.NumeroReq))
                                lbEnderecoReqConf.Text += ", " + procERP.NumeroReq;
                            if (!String.IsNullOrEmpty(procERP.ComplementoReq))
                                lbEnderecoReqConf.Text += ", " + procERP.ComplementoReq;
                            lbEnderecoReqConf.Text += ", " + procERP.BairroReq;

                            lbTelefoneReqConf.Text = procERP.TelefoneReq;
                        }

                        lbEnderecoDemandaConf.Text = procERP.Logradouro;
                        if (!String.IsNullOrEmpty(procERP.Numeroimovel))
                            lbEnderecoDemandaConf.Text += ", " + procERP.Numeroimovel;
                        if (!String.IsNullOrEmpty(procERP.Complementoimovel))
                            lbEnderecoDemandaConf.Text += ", " + procERP.Complementoimovel;
                        lbEnderecoDemandaConf.Text += ", " + procERP.Bairro;

                        lbReferenciaDemanaConf.Text = procERP.Referencia;
                    }

                }
            }
        }      
        
    }
}
