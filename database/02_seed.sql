/* =========================================
   DEMO DATA - PROYECTO HOTEL
   Run after 01_schema.sql.
   Demo application login:  admin / Admin123!
========================================= */

USE DB_HotelProyecto;
GO

INSERT INTO Hotel (Nombre, Direccion, Ciudad, Telefono) VALUES
('Hotel Central', '6a Avenida 10-20, Zona 1', 'Guatemala', '2222-1111'),
('Hotel Antigua Colonial', '5a Calle Poniente 12', 'Antigua Guatemala', '7832-2222');
GO

INSERT INTO TipoHabitacion (Nombre, Descripcion, Capacidad, PrecioBase) VALUES
('Sencilla', 'Una cama individual', 1, 350.00),
('Doble', 'Dos camas matrimoniales', 4, 600.00),
('Suite', 'Suite con sala y vista', 2, 1200.00);
GO

INSERT INTO Habitacion (IdHotel, IdTipoHabitacion, NumeroHabitacion, Piso, Estado) VALUES
(1, 1, 101, 1, 'Disponible'),
(1, 2, 102, 1, 'Disponible'),
(1, 3, 201, 2, 'Disponible'),
(2, 1, 101, 1, 'Disponible'),
(2, 2, 102, 1, 'Mantenimiento');
GO

INSERT INTO Cliente (Nombre, Apellido, Documento, Telefono, Correo) VALUES
('Ana', 'Lopez', '1234567890101', '5555-0001', 'ana.lopez@example.com'),
('Carlos', 'Mendez', '2345678900101', '5555-0002', 'carlos.mendez@example.com');
GO

INSERT INTO Empleado (Nombre, Apellido, Cargo, Telefono, Correo) VALUES
('Maria', 'Perez', 'Recepcionista', '5555-1001', 'maria.perez@example.com');
GO

-- Password hash for "Admin123!" (ASP.NET Core PasswordHasher, PBKDF2)
INSERT INTO Usuarios (Usuario, Contrasena) VALUES
('admin', 'AQAAAAIAAYagAAAAEDQWGVTzOTCNEVNV3CR6Wq0oyNVtep+FWO9Za5vmvsQqwTtSp7Yw30I+H4/G2Uu16A==');
GO
