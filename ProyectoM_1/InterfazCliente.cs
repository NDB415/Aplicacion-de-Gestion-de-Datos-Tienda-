using ProyectoJonathanDiaz_1;
using ProyectoJonathanDiaz_1.Clases;
using ProyectoJonathanDiaz_1.Conexion;
using ProyectoM_1.Clases;


namespace ProyectoM_1
{
    public partial class InterfazCliente : Form
    {
        private ClienteTCP clientetcp = new ClienteTCP();
        private Cliente Acliente = null;
        private List<Vehiculo> ventavehiculos = new();

        private List<CategoriaVehiculo> categoriasV = new();
        private List<Vehiculo> vehiculos = new();
        private List<Vendedor> vendedores = new();
        private List<Sucursal> sucursales = new();
        private List<Cliente> clientes = new();
        private bool consulta = false;

        public InterfazCliente()
        {
            InitializeComponent();
            // ── Conectar eventos de ventas ──
            comboSucursalVenta.SelectedIndexChanged += comboSucursalVenta_SelectedIndexChanged;
            btnConfirmarVenta.Click += btnConfirmarVenta_Click;  // button1 si aún no lo renombraste
            tabControl1.SelectedIndexChanged += tabControl1_SelectedIndexChanged;
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            await ConectarAlServidorAsync();
            ctIdCategoria.Enabled = false;
            ctIdVehiculo.Enabled = false;
            ctIdVendedor.Enabled = false;
            ctIdSucursal.Enabled = false;
            ctIdCliente.Enabled = false;
        }

        private int GenerarId<T>(List<T> lista, Func<T, int> selector)
        {
            if (lista.Count == 0) return 1;

            int max = 0;
            foreach (var item in lista)
            {
                int valor = selector(item);
                if (valor > max)
                    max = valor;
            }

            return max + 1;
        }

        private async Task ConectarAlServidorAsync()
        {
            int intentos = 0;
            while (true)
            {
                try
                {
                    intentos++;
                    if (intentos > 1)
                        clientetcp = new ClienteTCP();

                    // Conectar en hilo de fondo — no congela la ventana
                    await Task.Run(() => clientetcp.Conectar());

                    // Cargar datos también en fondo
                    await Task.Run(() =>
                    {
                        // Pre-cargar listas desde el servidor
                        categoriasV = clientetcp.ConsultarCategorias();
                        vehiculos = new System.Collections.Generic.List<Vehiculo>();

                        var filasVeh = clientetcp.ConsultarVehiculos();
                        foreach (var f in filasVeh)
                        {
                            var cat = new CategoriaVehiculo(int.Parse(f[6]), f[7], f[8]);
                            vehiculos.Add(new Vehiculo(int.Parse(f[0]), f[1], f[2],
                                int.Parse(f[3]), decimal.Parse(f[4]), cat, f[5][0]));
                        }

                        vendedores = clientetcp.ConsultarVendedores();

                        var filasSuc = clientetcp.ConsultarSucursales();
                        sucursales = new System.Collections.Generic.List<Sucursal>();
                        foreach (var f in filasSuc)
                        {
                            var vend = new Vendedor(int.Parse(f[5]), f[6], f[7],
                                DateTime.MinValue, DateTime.MinValue, "");
                            sucursales.Add(new Sucursal(int.Parse(f[0]), f[1], f[2],
                                f[3], vend, bool.Parse(f[4])));
                        }

                        clientes = clientetcp.ConsultarClientes();
                    });

                    // De vuelta en UI thread — actualizar DataGridViews y combos
                    CargarTablasCategorias();
                    CargarTablasVehiculos();
                    CargarTablasVendedores();
                    CargarTablasSucursales();
                    CargarTablasClientes();
                    CargarVehiculoXSucursal();
                    LlenarComboCategorias();
                    LlenarComboVendedores();
                    LlenarComboSucursales();
                    LlenarComboVehiculos();
                    LlenarComboSucursalesVenta();
                    MostrarLogin();
                    return;
                }
                catch (Exception ex)
                {
                    var resultado = MessageBox.Show(
                        $"No se pudo conectar al servidor (intento {intentos}):\n{ex.Message}\n\n" +
                        "¿Desea reintentar?\nAsegúrese de que el servidor esté iniciado.",
                        "Error de conexión",
                        MessageBoxButtons.RetryCancel,
                        MessageBoxIcon.Warning);

                    if (resultado == DialogResult.Cancel)
                    {
                        this.Close();
                        return;
                    }
                }
            }
        }

        private void MostrarLogin()
        {
            using var login = new InicioSesion(clientetcp);
            var result = login.ShowDialog();

            if (result == DialogResult.OK && login.ClienteAutenticado != null)
            {
                Acliente = login.ClienteAutenticado;

                // Mostrar nombre del cliente en la interfaz (necesitas un Label llamado lblClienteSesion)
                lblClienteSesion.Text = $"Sesión: {Acliente.NombreCompleto}";
                lblClienteSesion.Visible = true;
                lblClienteSesion1.Text = $"Sesión: {Acliente.NombreCompleto}";
                lblClienteSesion1.Visible = true;
                lblClienteSesion2.Text = $"Sesión: {Acliente.NombreCompleto}";
                lblClienteSesion2.Visible = true;
                lblClienteSesion3.Text = $"Sesión: {Acliente.NombreCompleto}";
                lblClienteSesion3.Visible = true;
                lblClienteSesion4.Text = $"Sesión: {Acliente.NombreCompleto}";
                lblClienteSesion4.Visible = true;
                lblClienteSesion5.Text = $"Sesión: {Acliente.NombreCompleto}";
                lblClienteSesion5.Visible = true;
                lblClienteSesion6.Text = $"Sesión: {Acliente.NombreCompleto}";
                lblClienteSesion6.Visible = true;
                lblClienteSesion7.Text = $"Sesión: {Acliente.NombreCompleto}";
                lblClienteSesion7.Visible = true;
                lblClienteSesion8.Text = $"Sesión: {Acliente.NombreCompleto}";
                lblClienteSesion8.Visible = true;

            }
            else
            {
                // Si cancela el login, cerrar la app
                MessageBox.Show("Debe iniciar sesión para usar el sistema.",
                    "Acceso requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
            }
        }

        private void LlenarComboSucursalesVenta()
        {
            comboSucursalVenta.Items.Clear();  // ← debe coincidir con el Name del control
            foreach (var s in sucursales)
                if (s.Activo)
                    comboSucursalVenta.Items.Add(s);
        }

        private void LlenarComboCategorias()
        {
            comboCategoria.Items.Clear();
            foreach (var c in categoriasV)
                comboCategoria.Items.Add(c);
        }

        private void LlenarComboVendedores()
        {
            comboVendedor.Items.Clear();
            foreach (var v in vendedores)
                comboVendedor.Items.Add(v);
        }

        private void LlenarComboSucursales()
        {
            comboSucursal.Items.Clear();
            foreach (var s in sucursales)
                if (s.Activo)
                    comboSucursal.Items.Add(s);
        }

        private void LlenarComboVehiculos()
        {
            comboVehiculo.Items.Clear();
            foreach (var v in vehiculos)
                comboVehiculo.Items.Add(v);
        }

        // ── Métodos separados para llenar solo los DataGridViews (sin volver a consultar el servidor)
        private void CargarTablasCategorias()
        {
            tablaCategorias.Rows.Clear(); // o dgvCategorias según tu nombre
            foreach (var c in categoriasV)
                tablaCategorias.Rows.Add(c.IdCategoria, c.NombreCategoria, c.Descripcion);
        }

        private void CargarTablasVehiculos()
        {
            tablaVehiculos.Rows.Clear();
            foreach (var v in vehiculos)
                tablaVehiculos.Rows.Add(v.IdVehiculo, v.Marca, v.Modelo, v.Anio,
                    v.Precio, v.Estado, v.Categoria.NombreCategoria, v.Categoria.Descripcion);
        }

        private void CargarTablasVendedores()
        {
            tablaVendedores.Rows.Clear();
            foreach (var v in vendedores)
                tablaVendedores.Rows.Add(v.IdVendedor, v.Identificacion, v.NombreCompleto,
                    v.FechaNacimiento.ToShortDateString(), v.FechaIngreso.ToShortDateString(), v.Telefono);
        }

        private void CargarTablasSucursales()
        {
            tablaSucursales.Rows.Clear();
            foreach (var s in sucursales)
                tablaSucursales.Rows.Add(s.IdSucursal, s.Nombre, s.Direccion, s.Telefono,
                    s.VendedorEncargado.NombreCompleto, s.VendedorEncargado.Identificacion,
                    s.Activo ? "Sí" : "No");
        }

        private void CargarTablasClientes()
        {
            tablaClientes.Rows.Clear();
            foreach (var c in clientes)
                tablaClientes.Rows.Add(c.IdCliente, c.Identificacion, c.NombreCompleto,
                    c.FechaNacimiento.ToShortDateString(), c.FechaRegistro.ToShortDateString(),
                    c.Activo ? "Sí" : "No");
        }

        private void CargarVehiculoXSucursal()
        {
            try
            {
                // f = [idSuc, nomSuc, idVeh, marca, modelo, categoria, cantidad]
                var filas = clientetcp.ConsultarVehiculosXSucursal();
                tablaVehiculosSucursal.Rows.Clear(); // ajusta el nombre si es dgvVehiculosSucursal
                foreach (var f in filas)
                    tablaVehiculosSucursal.Rows.Add(f[1], f[3], f[4], f[6]);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar vehículos por sucursal:\n" + ex.Message);
            }
        }

        private void LimpiarCategoria()
        {
            ctIdCategoria.Clear();
            ctNombreCategoria.Clear();
            ctDescripcion.Clear();
            ctIdCategoria.Focus();
        }

        private void LimpiarVehiculo()
        {
            ctIdVehiculo.Clear();
            ctMarca.Clear();
            ctModelo.Clear();
            ctAnio.Clear();
            ctPrecio.Clear();
            comboCategoria.SelectedIndex = -1;
            cmbEstado.SelectedIndex = 0;
        }

        private void LimpiarVendedor()
        {
            ctIdVendedor.Clear();
            ctIdentificacion.Clear();
            ctNombreVendedor.Clear();
            ctTelefono.Clear();
        }

        private void LimpiarSucursal()
        {
            ctIdSucursal.Clear();
            ctNombreSucursal.Clear();
            ctDireccion.Clear();
            ctTelefonoSucursal.Clear();
            comboVendedor.SelectedIndex = -1;
            checkActivoSucursal.Checked = false;
        }

        private void LimpiarCliente()
        {
            ctIdCliente.Clear();
            ctIdentificacionCliente.Clear();
            ctNombreCliente.Clear();
            checkActivoCliente.Checked = false;
        }

        private void LimpiarVS()
        {
            comboSucursal.SelectedIndex = -1;
            comboVehiculo.SelectedIndex = -1;
            ctCantidad.Clear();
        }

        private void LimpiarVenta()
        {
            comboSucursalVenta.SelectedIndex = -1;
            dgvVehiculosVenta.Rows.Clear();
            ventavehiculos.Clear();
        }


        private bool ExisteCategoria(int id)
        {
            for (int i = 0; i < DatosSistema.categorias.Length; i++)
            {
                if (DatosSistema.categorias[i] != null &&
                    DatosSistema.categorias[i].IdCategoria == id)
                {
                    return true;
                }
            }
            return false;
        }

        private bool ExisteVehiculo(int id)
        {
            for (int i = 0; i < DatosSistema.vehiculos.Length; i++)
            {
                if (DatosSistema.vehiculos[i] != null &&
                    DatosSistema.vehiculos[i].IdVehiculo == id)
                {
                    return true;
                }
            }
            return false;
        }

        private bool ExisteVendedor(int id)
        {
            for (int i = 0; i < DatosSistema.vendedores.Length; i++)
            {
                if (DatosSistema.vendedores[i] != null &&
                    DatosSistema.vendedores[i].IdVendedor == id)
                {
                    return true;
                }
            }
            return false;
        }

        private bool ExisteSucursal(int id)
        {
            for (int i = 0; i < DatosSistema.sucursales.Length; i++)
            {
                if (DatosSistema.sucursales[i] != null &&
                    DatosSistema.sucursales[i].IdSucursal == id)
                {
                    return true;
                }
            }
            return false;
        }

        private bool ExisteCliente(int id)
        {
            for (int i = 0; i < DatosSistema.clientes.Length; i++)
            {
                if (DatosSistema.clientes[i] != null &&
                    DatosSistema.clientes[i].IdCliente == id)
                {
                    return true;
                }
            }
            return false;
        }

        private bool RespuestaExitosa(string resp, out string mensaje)
        {
            if (resp == null)
            {
                mensaje = "Sin respuesta del servidor.";
                return false;
            }
            var partes = resp.Split(';');
            mensaje = partes.Length > 1 ? partes[1] : partes[0];
            return partes[0] == Protocolo.OK;
        }

        private void btnRegistrarCategoria_Click(object sender, EventArgs e)
        {
            try
            {
                int id = GenerarId(categoriasV, c => c.IdCategoria);
                if (string.IsNullOrWhiteSpace(ctNombreCategoria.Text))
                    throw new ArgumentException("El nombre no puede estar vacío.");
                if (string.IsNullOrWhiteSpace(ctDescripcion.Text))
                    throw new ArgumentException("La descripción no puede estar vacía.");
                if (ExisteCategoria(id))
                    throw new InvalidOperationException("El ID ya está registrado.");


                var cat = new CategoriaVehiculo(id, ctNombreCategoria.Text.Trim(), ctDescripcion.Text.Trim());
                var resp = clientetcp.RegistrarCategoria(cat);

                if (RespuestaExitosa(resp, out string msg))
                {
                    MessageBox.Show(msg, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    // Actualizar caché y UI
                    categoriasV.Add(cat);
                    LlenarComboCategorias();
                    tablaCategorias.Rows.Add(cat.IdCategoria, cat.NombreCategoria, cat.Descripcion);
                    LimpiarCategoria();
                }
                else
                {
                    MessageBox.Show(msg, "Error del servidor", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRegistrarVehiculo_Click(object sender, EventArgs e)
        {
            try
            {
                int id = GenerarId(vehiculos, v => v.IdVehiculo);
                if (string.IsNullOrWhiteSpace(ctMarca.Text))
                    throw new ArgumentException("Marca vacía.");
                if (string.IsNullOrWhiteSpace(ctModelo.Text))
                    throw new ArgumentException("Modelo vacío.");
                if (!int.TryParse(ctAnio.Text, out int anio))
                    throw new FormatException("Año inválido.");
                if (anio < 1900 || anio > DateTime.Now.Year)
                    throw new ArgumentOutOfRangeException("Año fuera de rango.");
                if (!decimal.TryParse(ctPrecio.Text, out decimal precio))
                    throw new FormatException("Precio inválido.");
                if (precio <= 0)
                    throw new ArgumentException("El precio debe ser mayor a 0.");
                if (comboCategoria.SelectedItem == null)
                    throw new InvalidOperationException("Seleccione una categoría.");
                if (ExisteVehiculo(id))
                    throw new InvalidOperationException("El ID ya está registrado.");

                var categoria = (CategoriaVehiculo)comboCategoria.SelectedItem;
                if (cmbEstado.SelectedItem == null)
                    throw new InvalidOperationException("Seleccione el estado del vehículo.");
                char estado = cmbEstado.SelectedItem.ToString().StartsWith("N") ? 'N' : 'U';
                var veh = new Vehiculo(id, ctMarca.Text.Trim(), ctModelo.Text.Trim(),
                                             anio, precio, categoria, estado);
                var resp = clientetcp.RegistrarVehiculo(veh);

                if (RespuestaExitosa(resp, out string msg))
                {
                    MessageBox.Show(msg, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    vehiculos.Add(veh);
                    LlenarComboVehiculos();
                    tablaVehiculos.Rows.Add(
                        veh.IdVehiculo, veh.Marca, veh.Modelo, veh.Anio, veh.Precio,
                        veh.Estado, veh.Categoria.NombreCategoria, veh.Categoria.Descripcion);
                    LimpiarVehiculo();
                }
                else
                {
                    MessageBox.Show(msg, "Error del servidor", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRegistrarVS_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboSucursal.SelectedItem == null)
                    throw new InvalidOperationException("Seleccione una sucursal.");
                if (comboVehiculo.SelectedItem == null)
                    throw new InvalidOperationException("Seleccione un vehículo.");
                if (!int.TryParse(ctCantidad.Text, out int cantidad))
                    throw new FormatException("Cantidad inválida.");
                if (cantidad <= 0)
                    throw new ArgumentException("La cantidad debe ser mayor a 0.");

                var suc = (Sucursal)comboSucursal.SelectedItem;
                var veh = (Vehiculo)comboVehiculo.SelectedItem;

                // La validación de sucursal activa la hace el servidor, pero lo reforzamos aquí también
                if (!suc.Activo)
                    throw new InvalidOperationException("La sucursal seleccionada no está activa.");

                var resp = clientetcp.RegistrarVehiculoXSucursal(suc.IdSucursal, veh.IdVehiculo, cantidad);

                if (RespuestaExitosa(resp, out string msg))
                {
                    MessageBox.Show(msg, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    tablaVehiculosSucursal.Rows.Add(suc.Nombre, veh.Marca, veh.Modelo, cantidad);
                    LimpiarVS();
                }
                else
                {
                    MessageBox.Show(msg, "Error del servidor", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRegistrarVendedor_Click(object sender, EventArgs e)
        {
            try
            {
                int id = GenerarId(vendedores, v => v.IdVendedor);
                if (string.IsNullOrWhiteSpace(ctIdentificacion.Text))
                    throw new ArgumentException("Identificación vacía.");
                if (string.IsNullOrWhiteSpace(ctNombreVendedor.Text))
                    throw new ArgumentException("Nombre vacío.");
                if (string.IsNullOrWhiteSpace(ctTelefono.Text))
                    throw new ArgumentException("Teléfono vacío.");
                if (CldNacimiento.Value >= CldIngreso.Value)
                    throw new ArgumentException("La fecha de nacimiento debe ser anterior a la de ingreso.");
                if (ExisteVendedor(id))
                    throw new InvalidOperationException("El ID ya está registrado.");

                var ven = new Vendedor(id, ctIdentificacion.Text.Trim(), ctNombreVendedor.Text.Trim(),
                                        CldNacimiento.Value, CldIngreso.Value, ctTelefono.Text.Trim());
                var resp = clientetcp.RegistrarVendedor(ven);

                if (RespuestaExitosa(resp, out string msg))
                {
                    MessageBox.Show(msg, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    vendedores.Add(ven);
                    LlenarComboVendedores();
                    tablaVendedores.Rows.Add(
                        ven.IdVendedor, ven.Identificacion, ven.NombreCompleto,
                        ven.FechaNacimiento.ToShortDateString(),
                        ven.FechaIngreso.ToShortDateString(),
                        ven.Telefono);
                    LimpiarVendedor();
                }
                else
                {
                    MessageBox.Show(msg, "Error del servidor", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRegistrarSucursal_Click(object sender, EventArgs e)
        {
            try
            {
                int id = GenerarId(sucursales, s => s.IdSucursal);
                ctIdCliente.Text = id.ToString();
                if (string.IsNullOrWhiteSpace(ctNombreSucursal.Text))
                    throw new ArgumentException("Nombre vacío.");
                if (string.IsNullOrWhiteSpace(ctDireccion.Text))
                    throw new ArgumentException("Dirección vacía.");
                if (string.IsNullOrWhiteSpace(ctTelefonoSucursal.Text))
                    throw new ArgumentException("Teléfono vacío.");
                if (comboVendedor.SelectedItem == null)
                    throw new InvalidOperationException("Seleccione un vendedor.");
                if (ExisteSucursal(id))
                    throw new InvalidOperationException("El ID ya está registrado.");

                var vendedor = (Vendedor)comboVendedor.SelectedItem;
                var suc = new Sucursal(id, ctNombreSucursal.Text.Trim(), ctDireccion.Text.Trim(),
                                            ctTelefonoSucursal.Text.Trim(), vendedor, checkActivoSucursal.Checked);
                var resp = clientetcp.RegistrarSucursal(suc);

                if (RespuestaExitosa(resp, out string msg))
                {
                    MessageBox.Show(msg, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    sucursales.Add(suc);
                    LlenarComboSucursales();
                    tablaSucursales.Rows.Add(
                        suc.IdSucursal, suc.Nombre, suc.Direccion, suc.Telefono,
                        suc.VendedorEncargado.NombreCompleto,
                        suc.VendedorEncargado.Identificacion,
                        suc.Activo ? "Sí" : "No");
                    LimpiarSucursal();
                }
                else
                {
                    MessageBox.Show(msg, "Error del servidor", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRegistrarCliente_Click(object sender, EventArgs e)
        {
            try
            {
                int id = GenerarId(clientes, c => c.IdCliente);
                ctIdCliente.Text = id.ToString();
                if (string.IsNullOrWhiteSpace(ctIdentificacionCliente.Text))
                    throw new ArgumentException("Identificación vacía.");
                if (string.IsNullOrWhiteSpace(ctNombreCliente.Text))
                    throw new ArgumentException("Nombre vacío.");
                if (CldNacimientoCliente.Value > DateTime.Now.AddYears(-18))
                    throw new ArgumentException("El cliente debe ser mayor de edad.");
                if (ExisteCliente(id))
                    throw new InvalidOperationException("El ID ya está registrado.");

                var cli = new Cliente(id, ctIdentificacionCliente.Text.Trim(), ctNombreCliente.Text.Trim(),
                                       CldNacimientoCliente.Value, CldRegistroCliente.Value, checkActivoCliente.Checked);
                var resp = clientetcp.RegistrarCliente(cli);

                if (RespuestaExitosa(resp, out string msg))
                {
                    MessageBox.Show(msg, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    clientes.Add(cli);
                    tablaClientes.Rows.Add(
                        cli.IdCliente, cli.Identificacion, cli.NombreCompleto,
                        cli.FechaNacimiento.ToShortDateString(),
                        cli.FechaRegistro.ToShortDateString(),
                        cli.Activo ? "Sí" : "No");
                    LimpiarCliente();
                }
                else
                {
                    MessageBox.Show(msg, "Error del servidor", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnConfirmarVenta_Click(object sender, EventArgs e)
        {
            try
            {
                if (Acliente == null)
                    throw new InvalidOperationException("No hay un cliente en sesión.");

                if (comboSucursalVenta.SelectedItem is not Sucursal suc)
                    throw new InvalidOperationException("Seleccione una sucursal.");

                if (dgvVehiculosVenta.SelectedRows.Count == 0)
                    throw new InvalidOperationException("Seleccione un vehículo de la lista.");

                int rowIndex = dgvVehiculosVenta.SelectedRows[0].Index;
                if (rowIndex < 0 || rowIndex >= ventavehiculos.Count)
                    throw new InvalidOperationException("Selección inválida.");

                var veh = ventavehiculos[rowIndex];

                var confirm = MessageBox.Show(
                    $"¿Aceptar compra del vehículo?\n\n" +
                    $"Vehículo : {veh.Marca} {veh.Modelo} ({veh.Anio})\n" +
                    $"Sucursal : {suc.Nombre}\n" +
                    $"Monto    : ₡{veh.Precio:N2}",
                    "Aceptar venta",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm != DialogResult.Yes) return;

                // Enviar al servidor
                var resp = await Task.Run(() =>
                    clientetcp.RegistrarVenta(Acliente.IdCliente, suc.IdSucursal, veh.IdVehiculo));

                if (RespuestaExitosa(resp, out string msg))
                {
                    MessageBox.Show(msg, "Venta exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    comboSucursalVenta_SelectedIndexChanged(sender, e);
                }
                else
                {
                    MessageBox.Show(msg, "Error en la venta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error de validación", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void CargarMisCompras()
        {
            if (clientetcp == null || Acliente == null) return;
            if (consulta) return;  // ← evita llamadas simultáneas

            consulta = true;
            try
            {
                btnActualizarCompras.Enabled = false;
                dgvMisCompras.Rows.Clear();

                var filas = await Task.Run(() =>
                    clientetcp.ConsultarVentasPorCliente(Acliente.IdCliente));

                foreach (var f in filas)
                {
                    dgvMisCompras.Rows.Add(
                        f[0], f[1], $"{f[3]} {f[4]}", f[5], f[6], f[7],
                        $"₡{decimal.Parse(f[2]):N2}", f[8], f[9], f[10], f[11]);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error:\n" + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                consulta = false;
                btnActualizarCompras.Enabled = true;
            }
        }

        private async void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (clientetcp == null) return;
            if (Acliente == null) return;

            if (tabControl1.SelectedTab.Name == "tabPage8")
                CargarMisCompras();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            CargarMisCompras();
        }

        private void dgvVehiculosSucursal_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dtpIngreso_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label18_Click(object sender, EventArgs e)
        {

        }

        private void txtIdCliente_TextChanged(object sender, EventArgs e)
        {

        }

        private void label27_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            LimpiarCategoria();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            LimpiarVehiculo();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            LimpiarVendedor();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            LimpiarSucursal();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            LimpiarCliente();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            LimpiarVS();
        }

        private void Interfaz_FormClosing(object sender, FormClosingEventArgs e)
        {
            clientetcp?.Desconectar();
        }

        private void txtModelo_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboCategoria_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private async void comboSucursalVenta_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnConfirmarVenta_Click_1(object sender, EventArgs e)
        {

        }

        private async void comboSucursalVenta_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (comboSucursalVenta.SelectedItem is not Sucursal suc) return;

            dgvVehiculosVenta.Rows.Clear();
            ventavehiculos.Clear();  // ← tu lista se llama ventavehiculos

            try
            {
                var filas = await Task.Run(() =>
                    clientetcp.ConsultarVehiculosPorSucursal(suc.IdSucursal));

                foreach (var f in filas)
                {
                    var cat = new CategoriaVehiculo(int.Parse(f[6]), f[7], f[8]);
                    var veh = new Vehiculo(int.Parse(f[0]), f[1], f[2],
                        int.Parse(f[3]), decimal.Parse(f[4]), cat, f[5][0]);
                    ventavehiculos.Add(veh);

                    string estadoTexto = veh.Estado == 'N' ? "Nuevo" : "Usado";
                    dgvVehiculosVenta.Rows.Add(
                        veh.IdVehiculo, veh.Marca, veh.Modelo,
                        veh.Anio, $"₡{veh.Precio:N2}",
                        estadoTexto, veh.Categoria.NombreCategoria);
                }

                if (ventavehiculos.Count == 0)
                    MessageBox.Show("No hay vehículos disponibles en esta sucursal.",
                        "Sin stock", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al consultar vehículos:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label38_Click(object sender, EventArgs e)
        {

        }
    }
}
