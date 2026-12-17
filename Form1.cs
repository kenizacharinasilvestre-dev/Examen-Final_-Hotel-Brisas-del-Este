
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Examen_Final_Hotel_Brisas_del_Este
{
    public partial class FrmReservas : Form
    {
        ErrorProvider error = new ErrorProvider();

        List<int> habitacionesReservadas = new List<int>();

        int cantidadReservas = 0;
        decimal ingresosTotales = 0;

        public FrmReservas()
        {
            InitializeComponent();

            cboTipo.Items.Add("Sencilla");
            cboTipo.Items.Add("Doble");
            cboTipo.Items.Add("Suite");

            cboTipo.DropDownStyle = ComboBoxStyle.DropDownList;

            btnRegistrar.Click += btnRegistrar_Click;
            btnNuevaReserva.Click += btnNuevaReserva_Click;
            btnSalir.Click += btnSalir_Click;
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            error.Clear();

            bool valido = true;

            string huesped = txtHuesped.Text.Trim();

            if (huesped == "")
            {
                error.SetError(txtHuesped, "Ingrese el nombre del huésped.");
                valido = false;
            }
            else
            {
                foreach (char letra in huesped)
                {
                    if (!char.IsLetter(letra) && letra != ' ')
                    {
                        error.SetError(txtHuesped, "El nombre no puede tener números ni símbolos.");
                        valido = false;
                        break;
                    }
                }
            }

            string telefono = txtTelefono.Text.Trim().Replace("-", "");

            long numero;

            if (telefono.Length != 10 || !long.TryParse(telefono, out numero))
            {
                error.SetError(txtTelefono, "El teléfono debe tener 10 dígitos.");
                valido = false;
            }

            int habitacion;

            if (!int.TryParse(txtHabitacion.Text, out habitacion) ||
                habitacion < 101 || habitacion > 120)
            {
                error.SetError(txtHabitacion, "La habitación debe estar entre 101 y 120.");
                valido = false;
            }
            else if (habitacionesReservadas.Contains(habitacion))
            {
                error.SetError(txtHabitacion, "Esta habitación ya está reservada.");
                valido = false;
            }

            if (cboTipo.SelectedIndex == -1)
            {
                error.SetError(cboTipo, "Seleccione un tipo de habitación.");
                valido = false;
            }

            int noches;

            if (!int.TryParse(txtNoches.Text, out noches) ||
                noches < 1 || noches > 30)
            {
                error.SetError(txtNoches, "Las noches deben estar entre 1 y 30.");
                valido = false;
            }

            if (valido == false)
            {
                MessageBox.Show("Hay campos inválidos. Revise los datos.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (noches > 15)
            {
                DialogResult respuesta = MessageBox.Show(
                    "La estadía supera las 15 noches. ¿Desea continuar?",
                    "Advertencia",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (respuesta == DialogResult.No)
                {
                    return;
                }
            }

            decimal tarifa = 0;

            switch (cboTipo.Text)
            {
                case "Sencilla":
                    tarifa = 2000;
                    break;

                case "Doble":
                    tarifa = 3200;
                    break;

                case "Suite":
                    tarifa = 5500;
                    break;
            }

            decimal importe = tarifa * noches;

            decimal descuento = 0;

            if (noches >= 5)
            {
                descuento = importe * 0.10m;
            }

            decimal subtotal = importe - descuento;

            decimal itbis = subtotal * 0.18m;

            decimal total = subtotal + itbis;

            habitacionesReservadas.Add(habitacion);

            cantidadReservas++;
            ingresosTotales = ingresosTotales + total;

            lblImporte.Text = "Importe: RD$ " + importe.ToString("N2") +
                " | Descuento: RD$ " + descuento.ToString("N2") +
                " | ITBIS: RD$ " + itbis.ToString("N2") +
                " | Total: RD$ " + total.ToString("N2");

            lblReservas.Text = "Reservas: " + cantidadReservas +
                " | Ingresos: RD$ " + ingresosTotales.ToString("N2");

            MessageBox.Show(
                "Reserva registrada correctamente.\n\n" +
                "Huésped: " + huesped +
                "\nHabitación: " + habitacion +
                "\nTipo: " + cboTipo.Text +
                "\nNoches: " + noches +
                "\nTotal: RD$ " + total.ToString("N2"),
                "Información",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void btnNuevaReserva_Click(object sender, EventArgs e)
        {
            txtHuesped.Clear();
            txtTelefono.Clear();
            txtHabitacion.Clear();
            txtNoches.Clear();

            cboTipo.SelectedIndex = -1;

            lblImporte.Text = "Importe:";

            error.Clear();

            txtHuesped.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro que desea salir?",
                "Salir",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                Close();
            }
        }
    }
}
