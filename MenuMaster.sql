create database DBMenuMaster

use DBMenuMaster

create table InventarioProductos(
	IDI int identity primary key,
	NombreP varchar(20) not null,
	Descripcion varchar(100) not null,
	cantidad bigint not null
);


create table Menus (
	IdM int identity primary key,
	IDI int,
	NombreM varchar(25) not null,
	Descripcion varchar(100) not null,
	Precio smallmoney not null,
	Categoria varchar(20) not null,
	ImgM varchar(90) not null,
	foreign key (IDI) references InventarioProductos(IDI)
);

create table Pedidos(
	CodigoP varchar(20) primary key,
	IDM int,
	Cantidad int not null,
	PrecioTotal money,
	Estado varchar(50),
	foreign key (IDM) references Menus(IdM)
);

create table Usuarios(
	IdU int identity primary key,
	NombreU varchar(100) not null,
	UserU varchar(23) not null,
	Pass varchar(18) not null,
	Email varchar(100) unique  not null,
	TipoU varchar(20) not null,

);  
create table Facturas(
	IDF int identity primary key,
	IDU int,
	CodigoP varchar(20) not null,
	Fecha date not null,
	Total Money not null,
	Estado varchar(20),
	foreign key (IDU) references Usuarios(Idu), 
	foreign key (CodigoP) references Pedidos(CodigoP)
);

create table FacturasDetalladas(
	CodigoF varchar(15) primary key,
	IdF int,
	foreign key (IdF) references Facturas(IDF)
);


create table HistorialCompras(
	IdH int primary key,
	CodigoF varchar(15),
	Fecha datetime
	foreign key (CodigoF) references FacturasDetalladas(CodigoF)
);




insert into Usuarios(NombreU,UserU,Pass,Email,TipoU) values('ADMIN', 'admin', '1234', 'a@gmail.com', 'admin');
insert into Usuarios(NombreU,UserU,Pass,Email,TipoU) values('Pepé', 'C-01', 'pepe1234', 'pepe@gmail.com', 'chef');
insert into Usuarios(NombreU,UserU,Pass,Email,TipoU) values('juen pablo', 'M-01', 'juan1234', 'juan@gmail.com', 'mesero');

select * from Usuarios


-- usuarios
go
create procedure SP_IndexUsuario
as
begin
	select * from Usuarios
	where TipoU != 'admin'
end


go 
create procedure SP_CrearUsuario
(
	@Nombre varchar(100),
	@UserU varchar(23),
	@pass varchar(18),
	@Email varchar(100),
	@TipoU varchar(20)
)as
begin
	insert into Usuarios(NombreU,UserU,Pass,Email,TipoU) Values(@Nombre, @UserU, @pass, @Email, @TipoU);
	select SCOPE_IDENTITY()
end 

go 
create procedure SP_ValidarUsuario
(
@UserU varchar(23),
@Pass varchar(18)
)
as
begin
	select * from Usuarios where @UserU = UserU and @Pass = Pass
end

go
create procedure SP_BorrarUsuario
@Nombre varchar(100),
@UserU varchar(23)
as
begin
	delete from Usuarios 
	where  NombreU = @Nombre and UserU = @UserU
	select SCOPE_IDENTITY()
end

go 
create procedure SP_ReadUsuario
@Nombre varchar(100)
as
begin
	select * from Usuarios
	where NombreU = @Nombre
end
go
create procedure SP_FindUser
@User varchar(23)
as
begin	
	select * from Usuarios where UserU = @User
end



go 
create procedure SP_UpdateUsuario
	@id int,
	@Nombre varchar(100),
	@UserU varchar(23),
	@pass varchar(18),
	@Email varchar(100),
	@TipoU varchar(20)
as
begin
	update Usuarios set NombreU=@Nombre, UserU=@UserU, Pass=@pass, Email=@Email, TipoU=@TipoU
	where IdU =@id
	select SCOPE_IDENTITY()
end

-- Menus
go
create procedure SP_IndexMenu
as
begin 
 select * from Menus
end

insert into Menus(NombreM, Descripcion ,Precio ,Categoria ,ImgM ) Values
('Hamburgesa', 'Hamburgesa sencilla con papas', 22000, 'comida', 'HamburgesaSPapas.png')
delete from Menus where ImgM = 'HamburgesaSPapas'
-- Pedidos
go
create procedure SP_IndexPedidos
as
begin
	select * from Pedidos
end

go 
create procedure SP_EnviarPedido
(@idMenu int,
@cantidad int,
@Precio Money
)
as
begin
	insert into Pedidos(IDM, Cantidad, PrecioTotal, Estado) values(@idMenu, @cantidad, @Precio, 'Pendiente')
	select SCOPE_IDENTITY()
end

go
create procedure SP_RealizarPedidos
@CodigoP varchar(20)
as
begin
	update Pedidos set Estado='Pendiente'
	where CodigoP = @CodigoP
	select SCOPE_IDENTITY()
end

go
create procedure SP_EntregarPedidos
@CodigoP varchar(20)
as
begin
	update Pedidos set Estado='Entregado'
	where CodigoP = @CodigoP
	select SCOPE_IDENTITY()
end

-- inventario

go
create procedure SP_indexInventario
as
begin 
select * from InventarioProductos
end

go 
create procedure SP_editarInventario
(
@Nombre varchar(20),
@descripcion varchar(100),
@cantidad int
)
as
begin
	update InventarioProductos set NombreP= @Nombre, Descripcion = @descripcion, cantidad = @cantidad 
	where NombreP = @Nombre
	select SCOPE_IDENTITY()
end

go 
create procedure SP_buscarInventario
(
@Nombre varchar(20)
)
as
begin 
	select * from InventarioProductos where NombreP = @Nombre
end

go 
create procedure SP_deleteInventario
@Nombre varchar(20)
as
begin
	delete from InventarioProductos 
	where NombreP = @Nombre
	select SCOPE_IDENTITY()
end


insert into InventarioProductos(NombreP,Descripcion, cantidad) values('Carne rex','carne de rex con cortes de mariposa por libra','5')

-- Comparas

go
create procedure SP_IndexCompras
as
begin
	select CodigoF, Estado,Total ,Fecha from FacturasDetalladas 
	inner join Facturas on FacturasDetalladas.IdF = Facturas.IDF
end
go
create procedure SP_ReadCompras
@Codigo varchar(15)
as
begin
	select CodigoF, Estado,Total ,Fecha from FacturasDetalladas 
	inner join Facturas on FacturasDetalladas.IdF = Facturas.IDF
	where CodigoF =@Codigo
end

go
create procedure SP_PagarCompras
@Codigo varchar(15)
as
begin
	update Facturas set Estado='pagado'
	select CodigoF, Estado,Total ,Fecha from FacturasDetalladas 
	inner join Facturas on FacturasDetalladas.IdF = Facturas.IDF
	where CodigoF=@Codigo
end