# MenuMaster

## Descripcion general

MenuMaster es una aplicacion de escritorio desarrollada en C# con Windows Forms para gestionar la operacion basica de un restaurante o negocio de comida.

El sistema centraliza la administracion de:

- Usuarios del sistema.
- Inventario de productos.
- Menus disponibles.
- Pedidos de clientes.
- Compras/facturas y estado de pago.

El proyecto sigue una arquitectura por capas (Entidades, Logica de Negocio, Acceso a Datos y Vista), utilizando SQL Server y procedimientos almacenados para toda la comunicacion con la base de datos.

## Que hace el proyecto

### 1. Gestion de usuarios

Permite listar, crear, buscar, editar y eliminar usuarios no administradores.

Operaciones principales:

- Listar usuarios (excepto tipo admin).
- Crear usuario con nombre, usuario, password, correo y tipo.
- Buscar usuario por nombre de usuario.
- Editar datos del usuario.
- Eliminar usuario.

### 2. Gestion de inventario

Permite consultar, actualizar, buscar y eliminar productos del inventario.

Operaciones principales:

- Listado de inventario.
- Actualizacion de producto por nombre.
- Busqueda por nombre.
- Eliminacion por nombre.

Nota: en el flujo actual, el boton de guardar en inventario usa el procedimiento de actualizacion.

### 3. Gestion de menus

Permite consultar menus registrados y mostrar su informacion en grilla.

Operaciones principales:

- Listado de menus.
- Seleccion de menu en tabla para cargar datos en formulario.

Estado actual:

- Guardar menu: pendiente en la capa logica.
- Buscar menu: pendiente en la capa logica.

### 4. Gestion de pedidos

Permite crear y actualizar el estado de pedidos.

Operaciones principales:

- Listado de pedidos.
- Enviar pedido (registrar nuevo pedido).
- Marcar pedido como pendiente (realizar).
- Marcar pedido como entregado.

### 5. Gestion de compras/facturas

Permite consultar compras y registrar pago de factura.

Operaciones principales:

- Listado de compras con codigo, estado, total y fecha.
- Buscar compra por codigo de factura.
- Marcar compra como pagada.

## Arquitectura del proyecto

### Capa de entidades (`Entidades`)

Contiene clases de transporte de datos (DTO) para cada modulo funcional:

- `ClsUsuario`
- `ClsInventario`
- `ClsMenus`
- `ClsPedidos`
- `ClsCompra`
- Clases adicionales de factura/historial

Cada entidad incluye:

- Propiedades de dominio.
- `MensajeError`, `ValorScalar` y `DtResultado` para manejo de respuestas de base de datos.

### Capa de logica de negocio (`LogicaNegocio`)

Contiene las reglas de aplicacion y orquesta llamadas a procedimientos almacenados:

- `ClsUsuariosLn`
- `ClsInventarioLn`
- `ClsMenuLn`
- `ClsPedidosLn`
- `ClsCompraLn`

### Capa de acceso a datos (`AccesoDatos`)

Centraliza la conexion SQL y ejecucion de procedimientos almacenados a traves de `ClsDataBase`:

- Manejo de conexion.
- Parametrizacion generica.
- Ejecucion con `SqlDataAdapter` (consultas) o `SqlCommand` (escritura/escalar).
- Retorno de errores y resultados en `DataSet`.

### Capa de presentacion (`View`)

Aplicacion WinForms con MaterialSkin:

- `FrmUsuarios`
- `FrmInventario`
- `FrmMenus`
- `FrmPedidos`
- `FrmCompras`
- Formularios principales (`Form1` y `MainView`, segun estado del proyecto)

## Base de datos

El script principal esta en `MenuMaster.sql` e incluye:

- Creacion de la base de datos `DBMenuMaster`.
- Tablas:
	- `InventarioProductos`
	- `Menus`
	- `Pedidos`
	- `Usuarios`
	- `Facturas`
	- `FacturasDetalladas`
	- `HistorialCompras`
- Procedimientos almacenados para los modulos de usuarios, menus, pedidos, inventario y compras.
- Registros iniciales de ejemplo.

La cadena de conexion por defecto usa LocalDB:

`Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=DBMenuMaster;Integrated Security=True;TrustServerCertificate=True`

## Tecnologias usadas

- C# (.NET Framework 4.7.2)
- Windows Forms
- SQL Server / SQL Server LocalDB
- ADO.NET (`SqlConnection`, `SqlCommand`, `SqlDataAdapter`)
- MaterialSkin 2.3.1

## Estructura general de carpetas

- `AccesoDatos/`: capa de persistencia y conexion SQL.
- `Entidades/`: modelos de datos.
- `LogicaNegocio/`: logica de negocio y llamadas a SP.
- `View/` y `view/`: formularios y componentes de interfaz.
- `MenuMaster.sql`: script de base de datos.
- `MenuMaster.sln`: solucion principal.

## Como ejecutar el proyecto

1. Abrir `MenuMaster.sln` en Visual Studio (Windows).
2. Ejecutar `MenuMaster.sql` en SQL Server para crear base de datos, tablas y procedimientos.
3. Verificar la cadena de conexion en `AccesoDatos/app.config`.
4. Restaurar paquetes NuGet (MaterialSkin).
5. Establecer el proyecto de presentacion (`View`) como proyecto de inicio.
6. Compilar y ejecutar en modo Debug o Release.

## Estado actual y pendientes

Implementado:

- CRUD principal de usuarios.
- Operaciones de inventario (listar, buscar, actualizar, eliminar).
- Flujo de pedidos (listar, enviar, realizar, entregar).
- Flujo de compras (listar, buscar, pagar).

Pendiente/mejorable:

- Crear y buscar menus desde la interfaz/capa logica.
- Unificar estructura de presentacion (`View` y `view`) para evitar ambiguedades.
- Completar formulario principal de navegacion como punto de entrada definitivo.
- Agregar validaciones adicionales y pruebas automatizadas.

## Autor

Proyecto academico/practico de gestion de restaurante: MenuMaster.