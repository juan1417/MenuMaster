# MenuMaster

## Descripcion general

MenuMaster es una aplicacion de escritorio desarrollada en C# con Windows Forms para gestionar la operacion basica de un restaurante o negocio de comida.

El sistema centraliza la administracion de:

- Usuarios del sistema.
- Inventario de productos.
- Menus disponibles.
- Pedidos de clientes.
- Compras/facturas y estado de pago.

El proyecto sigue una arquitectura por capas (Entidades, Logica de Negocio, Acceso a Datos y Vista), con persistencia basada en las entidades de dominio actuales.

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

`MenuMaster.sql` contiene el esquema PostgreSQL para las entidades actuales. Crea primero la base de datos y ejecuta el script conectado a ella. Incluye tablas, indices, procedimientos de escritura, funciones de lectura y vistas de consulta.

El esquema incluye `UserTypes`, `Contacts`, `Users`, `Tables`, `MenuTypes`, `Inventary`, `Menu`, `MenuIngredients`, `Orders`, `OrderDetails`, `Bills` y `BillDetails`, con sus claves foraneas. Los identificadores `Guid` se representan como `uuid`, los valores `TimeSpan` como `interval` y los valores `decimal` como `numeric`.

Los repositorios llaman los procedimientos de escritura con parametros de EF Core (`ExecuteSqlInterpolated`) y consultan funciones/vistas con parametros (`FromSqlInterpolated`); no concatenan valores del usuario dentro del SQL. Los procedimientos cubren usuarios, menus, inventario, mesas, pedidos y facturas/detalles. Las funciones `fn_get_*` realizan las consultas de lectura. Las vistas `vw_invoices` y `vw_payments` exponen facturas con sus lineas y pagos; `vw_invoices` se consulta desde el repositorio de facturas.

Los triggers generan UUID cuando el `Id` se omite, calculan el total de cada detalle de factura y recalculan subtotal/total de la factura al insertar, modificar o eliminar detalles. La infraestructura valida contrasenas con `PasswordHasher` de ASP.NET Core: el inicio de sesion recibe la contrasena en texto y compara el hash almacenado; al crear usuarios, `PasswordHash` debe contener un hash generado con el mismo `IPasswordHasher<Users>`.

La infraestructura obtiene la conexion de `ConnectionStrings:MenuMaster` en la configuracion o de la variable de entorno `MENUMASTER_POSTGRES`. Configura una de ellas antes de resolver un servicio que acceda a la base de datos.

## Tecnologias usadas

- C# y .NET 10 para Domain, Application e Infrastructure
- .NET MAUI sobre .NET 11 para la aplicacion
- PostgreSQL con Entity Framework Core y Npgsql

## Estructura general de carpetas

- `AccesoDatos/`: capa de persistencia y conexion SQL.
- `Entidades/`: modelos de datos.
- `LogicaNegocio/`: logica de negocio y llamadas a SP.
- `View/` y `view/`: formularios y componentes de interfaz.
- `MenuMaster.sql`: script de base de datos.
- `MenuMaster.sln`: solucion principal.

## Como ejecutar el proyecto

1. Abrir `MenuMaster.sln` en Visual Studio (Windows).
2. Crear una base de datos PostgreSQL y ejecutar `MenuMaster.sql` conectado a ella.
3. Configurar la cadena de conexion de PostgreSQL para la aplicacion.
4. Restaurar los paquetes NuGet del proyecto.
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