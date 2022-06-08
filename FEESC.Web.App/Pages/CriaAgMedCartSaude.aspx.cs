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
using FEESC.Model.BLL;
using FEESC.Model.CDL;
using FEESC.Framework;
using Aquarium.Data;
using FEESC.Model.BLL.Visa;

namespace Visa.Pages {
    public partial class CriaAgMedCartSaude : System.Web.UI.Page {
        protected void Page_Load(object sender, EventArgs e) {
            txtErroColor(false);
            lblErro.Text = "Para criar uma agenda selecione um(a) médico(a)e entre com os parâmetros necessários.";
            lblErro.Focus();
            }

        private void txtErroColor(bool Erro) {
            if (Erro)
                lblErro.ForeColor = System.Drawing.Color.Red;
            else
                lblErro.ForeColor = System.Drawing.Color.CornflowerBlue;
            }

        protected void btnComfirma_Click(object sender, EventArgs e) {
            if (VerificaParametros(lookupAgenda.SelectedValue, txtDataInicio.Text,
                                  txtDataFim.Text, TxtHora.Text, txtNumAtendimento.Text)) {
                try {
                    btnComfirma.Enabled = false;
                    int[] semana = SetaDiaSamena();
                    Singleton<AgendaMedicoCartSaudeBLL>.Instance.CriaAgendaMedico(int.Parse(lookupAgenda.SelectedValue),
                        Convert.ToDateTime(txtDataInicio.Text),
                        Convert.ToDateTime(txtDataFim.Text),
                        Convert.ToDateTime(TxtHora.Text),
                        Convert.ToInt32(txtNumAtendimento.Text),
                        semana);
                    txtErroColor(false);
                    lblErro.Text = "Agenda incluída com sucesso.";
                    lblErro.Focus();
                    LimparCampos();
                    btnComfirma.Enabled = true;
                    } catch {
                    txtErroColor(true);
                    btnComfirma.Enabled = true;
                    lblErro.Text = "Verifique a existencia de uma agenda com os mesmos parâmetros.";
                    }
                }
            }

        private void LimparCampos() {
            lookupAgenda.Clear();
            txtDataInicio.Text = "";
            txtDataFim.Text = "";
            TxtHora.Text = "";
            txtNumAtendimento.Text = "";
            cbDomingo.Checked = false;
            cbSegunda.Checked = false;
            cbTerca.Checked = false;
            cbQuarta.Checked = false;
            cbQuinta.Checked = false;
            cbSexta.Checked = false;
            cbSabado.Checked = false;
            }

        private bool VerificaParametros(string idMedico, string dataInicio, string dataFim,
                     string hora, string NumAtendimentos) {

            bool Retorno = true;
            if ((!cbDomingo.Checked) &
                 (!cbSegunda.Checked) &
                 (!cbTerca.Checked) &
                 (!cbQuarta.Checked) &
                 (!cbQuinta.Checked) &
                 (!cbSexta.Checked) &
                 (!cbSabado.Checked)) {
                lblErro.Text = "Selecione uma pelo menos um dia da semana.";
                Retorno = false;
                };
            try {
                Convert.ToInt32(idMedico);
                } catch {
                lblErro.Text = "Selecione uma médico.";
                Retorno = false;
                }

            try {
                Convert.ToDateTime(dataInicio);
                } catch {
                lblErro.Text = "Data inicial inválida.";
                LblDataInicio.Focus();
                Retorno = false;
                }
            try {
                Convert.ToDateTime(dataFim);
                } catch {
                lblErro.Text = "Data final inválida.";
                lblDataFim.Focus();
                Retorno = false;
                }
            try {
                Convert.ToDateTime(hora);
                } catch {
                lblErro.Text = "Hora da palestra inválida.";
                lblHora.Focus();
                Retorno = false;
                }
            try {
                Convert.ToInt32(NumAtendimentos);
                } catch {
                lblErro.Text = "Numeros de atendimentos inválido.";
                lblNumAtend.Focus();
                Retorno = false;
                }
            if (!Retorno)
                txtErroColor(true);
            return Retorno;
            }

        private int[] SetaDiaSamena() {
            int[] semana = new int[7];
            if (cbDomingo.Checked)
                semana[0] = 0;
            else
                semana[0] = 9;
            if (cbSegunda.Checked)
                semana[1] = 1;
            else
                semana[1] = 9;
            if (cbTerca.Checked)
                semana[2] = 2;
            else
                semana[2] = 9;
            if (cbQuarta.Checked)
                semana[3] = 3;
            else
                semana[3] = 9;
            if (cbQuinta.Checked)
                semana[4] = 4;
            else
                semana[4] = 9;
            if (cbSexta.Checked)
                semana[5] = 5;
            else
                semana[5] = 9;
            if (cbSabado.Checked)
                semana[6] = 6;
            else
                semana[6] = 9;
            return semana;
            }
        }
    }
