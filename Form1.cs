using System;
using System.Drawing;
using System.Windows.Forms;

namespace Practica_boletin_de_calificaciones
{
    public partial class Form1 : Form
    {
        // ---------------------------------------------------------
        // CONSTANTES (sin valores fijos repetidos en el código)
        // ---------------------------------------------------------
        private const double NOTA_APROBADO = 70;       // 70 o más: Aprobada
        private const double NOTA_RECUPERACION = 60;   // 60 a 69.99: En recuperación
        private const int PERIODOS = 4;                // cantidad de períodos
        private const double NOTA_MIN = 0;             // calificación mínima válida
        private const double NOTA_MAX = 100;           // calificación máxima válida
        private const string SEPARADOR = " · ";        // separador de la línea del ListBox

        // ---------------------------------------------------------
        // VARIABLES A NIVEL DE FORMULARIO (contadores y acumuladores)
        // ---------------------------------------------------------
        private int cantAprobadas = 0;
        private int cantRecuperacion = 0;
        private int cantReprobadas = 0;
        private int totalAsignaturas = 0;
        private double sumaPromedios = 0;

        // ---------------------------------------------------------
        // CONTROLES (prefijos txt, rdb, cmb, chk, lst, lbl, btn)
        // ---------------------------------------------------------
        private GroupBox grpEstudiante = new GroupBox();
        private GroupBox grpRegistro = new GroupBox();
        private GroupBox grpBoletin = new GroupBox();
        private GroupBox grpResumen = new GroupBox();

        private TextBox txtEstudiante = new TextBox();
        private RadioButton rdbMatutina = new RadioButton();
        private RadioButton rdbVespertina = new RadioButton();

        private ComboBox cmbAsignatura = new ComboBox();
        private TextBox txtP1 = new TextBox();
        private TextBox txtP2 = new TextBox();
        private TextBox txtP3 = new TextBox();
        private TextBox txtP4 = new TextBox();
        private CheckBox chkAsistencia = new CheckBox();
        private Button btnRegistrar = new Button();

        private ListBox lstBoletin = new ListBox();

        private Label lblPromedioGeneral = new Label();
        private Label lblAprobadas = new Label();
        private Label lblRecuperacion = new Label();
        private Label lblReprobadas = new Label();
        private Label lblSituacion = new Label();

        private Button btnResumen = new Button();
        private Button btnLimpiar = new Button();
        private Button btnSalir = new Button();

        // ---------------------------------------------------------
        // CONSTRUCTOR
        // ---------------------------------------------------------
        public Form1()
        {
            InitializeComponent();   // lo trae el Designer (vacío)
            ConstruirInterfaz();     // aquí se crea toda la interfaz por código
            EstadoInicial();         // deja el formulario como al iniciar
        }

        // ---------------------------------------------------------
        // MÉTODO AUXILIAR: crea un Label
        // ---------------------------------------------------------
        private Label CrearLabel(string texto, int x, int y, int ancho, int alto)
        {
            Label lbl = new Label();
            lbl.Text = texto;
            lbl.Location = new Point(x, y);
            lbl.Size = new Size(ancho, alto);
            return lbl;
        }

        // ---------------------------------------------------------
        // MÉTODO: construye y acomoda todos los controles
        // ---------------------------------------------------------
        private void ConstruirInterfaz()
        {
            // ----- Formulario -----
            this.Text = "Boletín de Calificaciones";
            this.Font = new Font("Segoe UI", 9F);
            this.ClientSize = new Size(800, 455);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            // ===== GroupBox: Datos del estudiante =====
            grpEstudiante.Name = "grpEstudiante";
            grpEstudiante.Text = "Datos del estudiante";
            grpEstudiante.Location = new Point(15, 15);
            grpEstudiante.Size = new Size(385, 115);

            txtEstudiante.Name = "txtEstudiante";
            txtEstudiante.Location = new Point(90, 28);
            txtEstudiante.Size = new Size(270, 23);

            rdbMatutina.Name = "rdbMatutina";
            rdbMatutina.Text = "Matutina";
            rdbMatutina.Location = new Point(90, 68);
            rdbMatutina.Size = new Size(100, 24);

            rdbVespertina.Name = "rdbVespertina";
            rdbVespertina.Text = "Vespertina";
            rdbVespertina.Location = new Point(200, 68);
            rdbVespertina.Size = new Size(110, 24);

            grpEstudiante.Controls.Add(CrearLabel("Nombre:", 15, 31, 70, 20));
            grpEstudiante.Controls.Add(txtEstudiante);
            grpEstudiante.Controls.Add(CrearLabel("Tanda:", 15, 71, 70, 20));
            grpEstudiante.Controls.Add(rdbMatutina);
            grpEstudiante.Controls.Add(rdbVespertina);

            // ===== GroupBox: Registro de asignatura =====
            grpRegistro.Name = "grpRegistro";
            grpRegistro.Text = "Registro de asignatura";
            grpRegistro.Location = new Point(15, 140);
            grpRegistro.Size = new Size(385, 245);

            cmbAsignatura.Name = "cmbAsignatura";
            cmbAsignatura.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAsignatura.Location = new Point(95, 29);
            cmbAsignatura.Size = new Size(270, 23);
            // El primer elemento funciona como "texto guía" (índice 0 = sin selección)
            cmbAsignatura.Items.Add("Seleccione una asignatura");
            cmbAsignatura.Items.Add("Matemática");
            cmbAsignatura.Items.Add("Lengua Española");
            cmbAsignatura.Items.Add("Ciencias Naturales");
            cmbAsignatura.Items.Add("Inglés");
            cmbAsignatura.Items.Add("Informática");

            Label lblCalificaciones = CrearLabel("Calificaciones por período (0 a 100):", 15, 65, 350, 20);

            Label lblP1 = CrearLabel("P1", 15, 90, 80, 18);
            Label lblP2 = CrearLabel("P2", 105, 90, 80, 18);
            Label lblP3 = CrearLabel("P3", 195, 90, 80, 18);
            Label lblP4 = CrearLabel("P4", 285, 90, 80, 18);
            lblP1.TextAlign = ContentAlignment.MiddleCenter;
            lblP2.TextAlign = ContentAlignment.MiddleCenter;
            lblP3.TextAlign = ContentAlignment.MiddleCenter;
            lblP4.TextAlign = ContentAlignment.MiddleCenter;

            txtP1.Name = "txtP1";
            txtP1.Location = new Point(15, 110);
            txtP1.Size = new Size(80, 23);
            txtP1.TextAlign = HorizontalAlignment.Center;

            txtP2.Name = "txtP2";
            txtP2.Location = new Point(105, 110);
            txtP2.Size = new Size(80, 23);
            txtP2.TextAlign = HorizontalAlignment.Center;

            txtP3.Name = "txtP3";
            txtP3.Location = new Point(195, 110);
            txtP3.Size = new Size(80, 23);
            txtP3.TextAlign = HorizontalAlignment.Center;

            txtP4.Name = "txtP4";
            txtP4.Location = new Point(285, 110);
            txtP4.Size = new Size(80, 23);
            txtP4.TextAlign = HorizontalAlignment.Center;

            chkAsistencia.Name = "chkAsistencia";
            chkAsistencia.Text = "Cumple la asistencia mínima (80 %)";
            chkAsistencia.Location = new Point(15, 150);
            chkAsistencia.Size = new Size(350, 24);

            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Text = "Registrar asignatura";
            btnRegistrar.Location = new Point(15, 190);
            btnRegistrar.Size = new Size(350, 38);

            grpRegistro.Controls.Add(CrearLabel("Asignatura:", 15, 32, 80, 20));
            grpRegistro.Controls.Add(cmbAsignatura);
            grpRegistro.Controls.Add(lblCalificaciones);
            grpRegistro.Controls.Add(lblP1);
            grpRegistro.Controls.Add(lblP2);
            grpRegistro.Controls.Add(lblP3);
            grpRegistro.Controls.Add(lblP4);
            grpRegistro.Controls.Add(txtP1);
            grpRegistro.Controls.Add(txtP2);
            grpRegistro.Controls.Add(txtP3);
            grpRegistro.Controls.Add(txtP4);
            grpRegistro.Controls.Add(chkAsistencia);
            grpRegistro.Controls.Add(btnRegistrar);

            // ===== GroupBox: Boletín del estudiante =====
            grpBoletin.Name = "grpBoletin";
            grpBoletin.Text = "Boletín del estudiante";
            grpBoletin.Location = new Point(415, 15);
            grpBoletin.Size = new Size(370, 200);

            lstBoletin.Name = "lstBoletin";
            lstBoletin.Location = new Point(15, 25);
            lstBoletin.Size = new Size(340, 160);

            grpBoletin.Controls.Add(lstBoletin);

            // ===== GroupBox: Resumen =====
            grpResumen.Name = "grpResumen";
            grpResumen.Text = "Resumen";
            grpResumen.Location = new Point(415, 225);
            grpResumen.Size = new Size(370, 160);

            lblPromedioGeneral.Name = "lblPromedioGeneral";
            lblPromedioGeneral.Location = new Point(250, 25);
            lblPromedioGeneral.Size = new Size(105, 20);
            lblPromedioGeneral.TextAlign = ContentAlignment.MiddleRight;
            lblPromedioGeneral.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            lblAprobadas.Name = "lblAprobadas";
            lblAprobadas.Location = new Point(250, 50);
            lblAprobadas.Size = new Size(105, 20);
            lblAprobadas.TextAlign = ContentAlignment.MiddleRight;
            lblAprobadas.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            lblRecuperacion.Name = "lblRecuperacion";
            lblRecuperacion.Location = new Point(250, 75);
            lblRecuperacion.Size = new Size(105, 20);
            lblRecuperacion.TextAlign = ContentAlignment.MiddleRight;
            lblRecuperacion.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            lblReprobadas.Name = "lblReprobadas";
            lblReprobadas.Location = new Point(250, 100);
            lblReprobadas.Size = new Size(105, 20);
            lblReprobadas.TextAlign = ContentAlignment.MiddleRight;
            lblReprobadas.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            lblSituacion.Name = "lblSituacion";
            lblSituacion.Location = new Point(15, 128);
            lblSituacion.Size = new Size(345, 22);
            lblSituacion.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

            grpResumen.Controls.Add(CrearLabel("Promedio general:", 15, 25, 150, 20));
            grpResumen.Controls.Add(lblPromedioGeneral);
            grpResumen.Controls.Add(CrearLabel("Aprobadas:", 15, 50, 150, 20));
            grpResumen.Controls.Add(lblAprobadas);
            grpResumen.Controls.Add(CrearLabel("En recuperación:", 15, 75, 150, 20));
            grpResumen.Controls.Add(lblRecuperacion);
            grpResumen.Controls.Add(CrearLabel("Reprobadas:", 15, 100, 150, 20));
            grpResumen.Controls.Add(lblReprobadas);
            grpResumen.Controls.Add(lblSituacion);

            // ===== Botones inferiores =====
            btnResumen.Name = "btnResumen";
            btnResumen.Text = "Mostrar resumen";
            btnResumen.Location = new Point(15, 400);
            btnResumen.Size = new Size(246, 38);

            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.Location = new Point(277, 400);
            btnLimpiar.Size = new Size(246, 38);

            btnSalir.Name = "btnSalir";
            btnSalir.Text = "Salir";
            btnSalir.Location = new Point(539, 400);
            btnSalir.Size = new Size(246, 38);

            // ===== Agregar todo al formulario =====
            this.Controls.Add(grpEstudiante);
            this.Controls.Add(grpRegistro);
            this.Controls.Add(grpBoletin);
            this.Controls.Add(grpResumen);
            this.Controls.Add(btnResumen);
            this.Controls.Add(btnLimpiar);
            this.Controls.Add(btnSalir);

            // ===== Conectar los eventos Click con sus métodos =====
            btnRegistrar.Click += btnRegistrar_Click;
            btnResumen.Click += btnResumen_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            btnSalir.Click += btnSalir_Click;
        }

        // ---------------------------------------------------------
        // MÉTODO: deja el formulario como al iniciar
        // ---------------------------------------------------------
        private void EstadoInicial()
        {
            // Reinicia contadores y acumuladores
            cantAprobadas = 0;
            cantRecuperacion = 0;
            cantReprobadas = 0;
            totalAsignaturas = 0;
            sumaPromedios = 0;

            // Reinicia controles de entrada
            txtEstudiante.Clear();
            rdbMatutina.Checked = true;
            cmbAsignatura.SelectedIndex = 0;
            txtP1.Clear();
            txtP2.Clear();
            txtP3.Clear();
            txtP4.Clear();
            chkAsistencia.Checked = true;

            // Reinicia lista y resumen
            lstBoletin.Items.Clear();
            lblPromedioGeneral.Text = "0.00";
            lblAprobadas.Text = "0";
            lblRecuperacion.Text = "0";
            lblReprobadas.Text = "0";
            lblSituacion.Text = "Situación: -";

            txtEstudiante.Focus();
        }

        // ---------------------------------------------------------
        // MÉTODO AUXILIAR: lee y valida una calificación (0 a 100)
        // ---------------------------------------------------------
        private bool LeerNota(TextBox caja, string periodo, out double nota)
        {
            if (!double.TryParse(caja.Text.Trim(), out nota) || nota < NOTA_MIN || nota > NOTA_MAX)
            {
                MessageBox.Show("La calificación del " + periodo + " debe ser un número entre "
                    + NOTA_MIN + " y " + NOTA_MAX + ".",
                    "Calificación inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                caja.Focus();
                caja.SelectAll();
                return false;
            }
            return true;
        }

        // ---------------------------------------------------------
        // EVENTO Click de btnRegistrar:
        // valida los datos, calcula el promedio y la situación de la
        // asignatura, la agrega al ListBox y actualiza los acumuladores
        // ---------------------------------------------------------
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            // --- Validación: nombre no vacío ---
            string nombre = txtEstudiante.Text.Trim();
            if (nombre == "")
            {
                MessageBox.Show("Debe escribir el nombre del estudiante.",
                    "Dato requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEstudiante.Focus();
                return;
            }

            // --- Validación: tanda seleccionada ---
            if (!rdbMatutina.Checked && !rdbVespertina.Checked)
            {
                MessageBox.Show("Debe seleccionar la tanda del estudiante.",
                    "Dato requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // --- Validación: asignatura seleccionada (índice 0 = texto guía) ---
            if (cmbAsignatura.SelectedIndex < 1)
            {
                MessageBox.Show("Debe seleccionar una asignatura.",
                    "Dato requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbAsignatura.Focus();
                return;
            }

            string asignatura = cmbAsignatura.SelectedItem.ToString();

            // --- Validación: asignatura no repetida en el boletín ---
            foreach (object item in lstBoletin.Items)
            {
                if (item.ToString().StartsWith(asignatura + SEPARADOR))
                {
                    MessageBox.Show("La asignatura " + asignatura + " ya fue registrada.",
                        "Asignatura repetida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            // --- Validación: calificaciones numéricas de 0 a 100 (double.TryParse) ---
            double p1, p2, p3, p4;
            if (!LeerNota(txtP1, "P1", out p1)) return;
            if (!LeerNota(txtP2, "P2", out p2)) return;
            if (!LeerNota(txtP3, "P3", out p3)) return;
            if (!LeerNota(txtP4, "P4", out p4)) return;

            // --- Cálculo del promedio de la asignatura ---
            double promedio = (p1 + p2 + p3 + p4) / PERIODOS;

            // --- Determinar la situación de la asignatura ---
            string situacion;
            if (!chkAsistencia.Checked)
            {
                // Sin asistencia mínima: reprobada sin importar el promedio
                situacion = "Reprobada por asistencia";
                cantReprobadas++;
            }
            else if (promedio >= NOTA_APROBADO)
            {
                situacion = "Aprobada";
                cantAprobadas++;
            }
            else if (promedio >= NOTA_RECUPERACION)
            {
                situacion = "En recuperación";
                cantRecuperacion++;
            }
            else
            {
                situacion = "Reprobada";
                cantReprobadas++;
            }

            // --- Actualizar acumuladores y agregar la línea al ListBox ---
            totalAsignaturas++;
            sumaPromedios += promedio;
            lstBoletin.Items.Add(asignatura + SEPARADOR + promedio.ToString("F2") + SEPARADOR + situacion);

            // --- Preparar el formulario para la siguiente asignatura ---
            cmbAsignatura.SelectedIndex = 0;
            txtP1.Clear();
            txtP2.Clear();
            txtP3.Clear();
            txtP4.Clear();
            chkAsistencia.Checked = true;
            cmbAsignatura.Focus();
        }

        // ---------------------------------------------------------
        // EVENTO Click de btnResumen:
        // muestra el promedio general, los conteos y la situación general
        // ---------------------------------------------------------
        private void btnResumen_Click(object sender, EventArgs e)
        {
            // --- Validación: no mostrar resumen sin asignaturas registradas ---
            if (totalAsignaturas == 0)
            {
                MessageBox.Show("Debe registrar al menos una asignatura antes de mostrar el resumen.",
                    "Sin asignaturas", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // --- Promedio general = promedio de los promedios registrados ---
            double promedioGeneral = sumaPromedios / totalAsignaturas;

            lblPromedioGeneral.Text = promedioGeneral.ToString("F2");
            lblAprobadas.Text = cantAprobadas.ToString();
            lblRecuperacion.Text = cantRecuperacion.ToString();
            lblReprobadas.Text = cantReprobadas.ToString();

            // --- Situación general del estudiante ---
            if (cantReprobadas > 0)
            {
                lblSituacion.Text = "Situación: Tiene asignaturas reprobadas";
            }
            else if (cantRecuperacion > 0)
            {
                lblSituacion.Text = "Situación: Tiene asignaturas en recuperación";
            }
            else
            {
                lblSituacion.Text = "Situación: Aprobó todas las asignaturas";
            }
        }

        // ---------------------------------------------------------
        // EVENTO Click de btnLimpiar:
        // deja el formulario como al iniciar
        // ---------------------------------------------------------
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            EstadoInicial();
        }

        // ---------------------------------------------------------
        // EVENTO Click de btnSalir:
        // cierra la aplicación
        // ---------------------------------------------------------
        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}