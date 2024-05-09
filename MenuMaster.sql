create database DBMenuMaster

use DBMenuMaster


create table InventarioProductos(
	IDI int primary key,
	NombreP varchar(20) not null,
	Descripcion varchar(100) not null,
	cantidad bigint not null
);


create table Menus (
	IdM int primary key,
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
	foreign key (IDM) references Menus(IdM)
);

create table Usuarios(
	IdU int primary key,
	NombreU varchar(100) not null,
	UserU varchar(23) not null,
	Pass varchar(18) not null,
	Email varchar(100) unique  not null,
	TipoU varchar(20) not null,

);  
create table Facturas(
	IDF int primary key,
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
);




insert into Usuarios values(0, 'ADMIN', 'admin', '1234', 'a@gmail.com', 'admin');
insert into Usuarios(NombreU,UserU,Pass,Email,TipoU) values('Pepé', 'C-01', 'pepe1234', 'pepe@gmail.com', 'chef');
insert into Usuarios(NombreU,UserU,Pass,Email,TipoU) values('juen pablo', 'M-01', 'juan1234', 'juan@gmail.com', 'mesero');

select * from Usuarios

go
create procedure SP_IndexUsuario
as
begin
	select * from Usuarios
end


go 
alter procedure SP_CrearUsuario
(
	@Nombre varchar(100),
	@UserU varchar(23),
	@pass varchar(18),
	@Email varchar(100),
	@TipoU varchar(20)
)as
begin
	insert into Usuarios(NombreU,UserU,Pass,Email,TipoU) Values(@Nombre, @UserU, @pass, @Email, @TipoU)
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
