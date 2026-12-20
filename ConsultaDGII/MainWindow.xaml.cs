using Octetus.ConsultasDgii.Services;
using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace ConsultaDGII
{
    public partial class MainWindow : Window
    {
        private static readonly HttpClient _httpClient = new();

        private bool isWindowLoaded = false;
        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
           SetRncONombre();
            rdbRnc.IsChecked = true;
            isWindowLoaded = true;
        }

        private void SetRncONombre()
        {
            if (rdbRnc.IsChecked == true)
            {
                lblDocumento.Text = "RNC / Cédula:";
            }
            else if (rdbNombre.IsChecked == true)
            {
                lblDocumento.Text = "Nombre:";
            }

            TxtDocumento.Focus();
        }

        private async void BtnConsultar_Click(object sender, RoutedEventArgs e)
        {
            string documento = TxtDocumento.Text.Trim();

            if (string.IsNullOrWhiteSpace(documento))
            {
                TxtError.Text = "Por favor ingrese un RNC o Cédula válido.";
                LimpiarCampos();
                return;
            }

            if (rdbRnc.IsChecked == true && !char.IsDigit(documento[0]))
            {
                TxtError.Text = "Por favor ingrese un RNC o Cédula válido.";
                LimpiarCampos();
                return;
            }

            if (rdbRnc.IsChecked == true && documento.Length != 9 && documento.Length != 11)
            {
                TxtError.Text = "El documento debe tener 9 dígitos (RNC) u 11 dígitos (Cédula).";
                LimpiarCampos();
                return;
            }

            TxtError.Text = string.Empty;
            TxtEstadoCarga.Visibility = Visibility.Visible;
            BtnConsultar.IsEnabled = false;
            LimpiarCampos();

            try
            {
                string url = string.Empty;

                if (rdbRnc.IsChecked == true)
                {
                    url = $"https://rnc.megaplus.com.do/api/consulta?rnc={documento}";
                }
                else
                {
                    url = $"https://rnc.megaplus.com.do/api/consulta/nombre?buscar={documento}";
                }

                var contribuyente = await _httpClient.GetFromJsonAsync<Contribuyente>(url);

                if (contribuyente != null)
                {
                    LblRnc.Text = contribuyente.CedulaRnc;
                    LblRazonSocial.Text = contribuyente.NombreRazonSocial;
                    LblNombreComercial.Text = contribuyente.NombreComercial;
                    LblEstadoContribuyente.Text = contribuyente.Estado;
                    LblRegimen.Text = contribuyente.RegimenDePagos;
                }
                else
                {
                    TxtError.Text = "No se encontraron registros para este documento.";
                }
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("404") || ex.Message.ToLower().Contains("not found"))
                {
                    TxtError.Text = "No se encontraron registros para ";
                    if (rdbRnc.IsChecked == true)
                    {
                        TxtError.Text += "este documento.";
                    }
                    else
                    {
                        TxtError.Text += "este nombre o razón social.";
                    }
                    
                }

                if (ex.Message.Contains("500") || ex.Message.ToLower().Contains("internal server error"))
                {
                    TxtError.Text = "Actualmente los servicios de la DGII no están disponibles.";
                }
            }
            finally
            {
                TxtEstadoCarga.Visibility = Visibility.Collapsed;
                BtnConsultar.IsEnabled = true;
            }
        }

        private void LimpiarCampos()
        {
            LblRnc.Text = string.Empty;
            LblRazonSocial.Text = string.Empty;
            LblNombreComercial.Text = string.Empty;
            LblEstadoContribuyente.Text = string.Empty;
            LblRegimen.Text = string.Empty;
        }

        private void rdbRnc_Checked(object sender, RoutedEventArgs e)
        {
            if (isWindowLoaded)
            {
                SetRncONombre();
            }

        }

        private void TxtDocumento_PreviewKeyDown(object sender,KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                BtnConsultar_Click(sender, e);
            }
        }

        private async void BtnCopiarCampo_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string texto && !string.IsNullOrWhiteSpace(texto))
            {
                Clipboard.SetText(texto);
                await MostrarAvisoCopiadoAsync();
            }
        }

        private async void BtnCopiarTodo_Click(object sender, RoutedEventArgs e)
        {
            var resumen =
                $"RNC / Cédula: {LblRnc.Text}\n" +
                $"Estado: {LblEstadoContribuyente.Text}\n" +
                $"Razón Social: {LblRazonSocial.Text}\n" +
                $"Nombre Comercial: {LblNombreComercial.Text}\n" +
                $"Régimen de Pagos: {LblRegimen.Text}\n" +
                $"Actividad Económica: {LblActividadEconomica.Text}\n" +
                $"Categoría: {LblCategoria.Text}\n" +
                $"Administración Local: {LblAdministracionLocal.Text}";

            Clipboard.SetText(resumen);
            await MostrarAvisoCopiadoAsync();
        }

        private async Task MostrarAvisoCopiadoAsync()
        {
            TxtCopiadoAviso.Visibility = Visibility.Visible;
            await Task.Delay(1500);
            TxtCopiadoAviso.Visibility = Visibility.Collapsed;
        }
    }
   
    public class Contribuyente
    {
        [JsonPropertyName("error")]
        public bool Error { get; set; }

        [JsonPropertyName("codigo_http")]
        public int CodigoHttp { get; set; }

        [JsonPropertyName("mensaje")]
        public string Mensaje { get; set; }

        [JsonPropertyName("cedula_rnc")]
        public string CedulaRnc { get; set; }

        [JsonPropertyName("nombre_razon_social")]
        public string NombreRazonSocial { get; set; }

        [JsonPropertyName("nombre_comercial")]
        public string NombreComercial { get; set; }

        [JsonPropertyName("categoria")]
        public string Categoria { get; set; }

        [JsonPropertyName("regimen_de_pagos")]
        public string RegimenDePagos { get; set; }

        [JsonPropertyName("estado")]
        public string Estado { get; set; }

        [JsonPropertyName("actividad_economica")]
        public string ActividadEconomica { get; set; }

        [JsonPropertyName("administracion_local")]
        public string AdministracionLocal { get; set; }

        [JsonPropertyName("facturador_electronico")]
        public string FacturadorElectronico { get; set; }

        [JsonPropertyName("licencias_de_comercializacion_de_vhm")]
        public string LicenciasDeComercializacionDeVhm { get; set; }

        [JsonPropertyName("rnc_consultado")]
        public string RncConsultado { get; set; }
    }
}