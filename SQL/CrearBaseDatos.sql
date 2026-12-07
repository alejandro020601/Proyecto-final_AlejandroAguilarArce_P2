CREATE DATABASE SistemaReparacionEquiposBD;
GO

USE SistemaReparacionEquiposBD;
GO

-- TABLA USUARIOS
CREATE TABLE Usuarios
(
    UsuarioID INT IDENTITY(1,1) PRIMARY KEY,
    Nombre VARCHAR(100) NOT NULL,
    CorreoElectronico VARCHAR(100) NOT NULL,
    Telefono VARCHAR(20) NOT NULL,
    Clave VARCHAR(50) NOT NULL
);
GO

-- TABLA TECNICOS
CREATE TABLE Tecnicos
(
    TecnicoID INT IDENTITY(1,1) PRIMARY KEY,
    Nombre VARCHAR(100) NOT NULL,
    Especialidad VARCHAR(100) NOT NULL
);
GO

-- TABLA EQUIPOS
CREATE TABLE Equipos
(
    EquipoID INT IDENTITY(1,1) PRIMARY KEY,
    TipoEquipo VARCHAR(100) NOT NULL,
    Modelo VARCHAR(100) NOT NULL,
    UsuarioID INT NOT NULL FOREIGN KEY REFERENCES Usuarios(UsuarioID)
);
GO

-- TABLA REPARACIONES
CREATE TABLE Reparaciones
(
    ReparacionID INT IDENTITY(1,1) PRIMARY KEY,
    EquipoID INT NOT NULL FOREIGN KEY REFERENCES Equipos(EquipoID),
    FechaSolicitud DATE NOT NULL,
    Estado VARCHAR(50) NOT NULL
);
GO

-- TABLA DETALLES DE REPARACION
-- Se conserva Descripcion porque aparece en el diagrama entregado.
CREATE TABLE DetallesReparacion
(
    DetalleID INT IDENTITY(1,1) PRIMARY KEY,
    ReparacionID INT NOT NULL FOREIGN KEY REFERENCES Reparaciones(ReparacionID),
    Descripcion VARCHAR(250) NOT NULL,
    FechaInicio DATE NOT NULL,
    FechaFin DATE
);
GO

-- TABLA ASIGNACIONES
CREATE TABLE Asignaciones
(
    AsignacionID INT IDENTITY(1,1) PRIMARY KEY,
    ReparacionID INT NOT NULL FOREIGN KEY REFERENCES Reparaciones(ReparacionID),
    TecnicoID INT NOT NULL FOREIGN KEY REFERENCES Tecnicos(TecnicoID),
    FechaAsignacion DATE NOT NULL
);
GO

/* ========================= CRUD USUARIOS ========================= */
CREATE PROCEDURE ListarUsuarios
AS
BEGIN
    SELECT UsuarioID, Nombre, CorreoElectronico, Telefono
    FROM Usuarios
    ORDER BY UsuarioID;
END;
GO

CREATE PROCEDURE IngresarUsuario
    @Nombre VARCHAR(100),
    @CorreoElectronico VARCHAR(100),
    @Telefono VARCHAR(20),
    @Clave VARCHAR(50)
AS
BEGIN
    INSERT INTO Usuarios (Nombre, CorreoElectronico, Telefono, Clave)
    VALUES (@Nombre, @CorreoElectronico, @Telefono, @Clave);
END;
GO

CREATE PROCEDURE ActualizarUsuario
    @UsuarioID INT,
    @Nombre VARCHAR(100),
    @CorreoElectronico VARCHAR(100),
    @Telefono VARCHAR(20),
    @Clave VARCHAR(50)
AS
BEGIN
    UPDATE Usuarios
    SET Nombre = @Nombre,
        CorreoElectronico = @CorreoElectronico,
        Telefono = @Telefono,
        Clave = @Clave
    WHERE UsuarioID = @UsuarioID;
END;
GO

CREATE PROCEDURE BorrarUsuario
    @UsuarioID INT
AS
BEGIN
    DELETE FROM Usuarios WHERE UsuarioID = @UsuarioID;
END;
GO

/* ========================= CRUD EQUIPOS ========================= */
CREATE PROCEDURE ListarEquipos
AS
BEGIN
    SELECT E.EquipoID, E.TipoEquipo, E.Modelo, E.UsuarioID,
           U.Nombre AS UsuarioNombre
    FROM Equipos E
    INNER JOIN Usuarios U ON E.UsuarioID = U.UsuarioID
    ORDER BY E.EquipoID;
END;
GO

CREATE PROCEDURE IngresarEquipo
    @TipoEquipo VARCHAR(100),
    @Modelo VARCHAR(100),
    @UsuarioID INT
AS
BEGIN
    INSERT INTO Equipos (TipoEquipo, Modelo, UsuarioID)
    VALUES (@TipoEquipo, @Modelo, @UsuarioID);
END;
GO

CREATE PROCEDURE ActualizarEquipo
    @EquipoID INT,
    @TipoEquipo VARCHAR(100),
    @Modelo VARCHAR(100),
    @UsuarioID INT
AS
BEGIN
    UPDATE Equipos
    SET TipoEquipo = @TipoEquipo,
        Modelo = @Modelo,
        UsuarioID = @UsuarioID
    WHERE EquipoID = @EquipoID;
END;
GO

CREATE PROCEDURE BorrarEquipo
    @EquipoID INT
AS
BEGIN
    DELETE FROM Equipos WHERE EquipoID = @EquipoID;
END;
GO

/* ========================= CRUD TECNICOS ========================= */
CREATE PROCEDURE ListarTecnicos
AS
BEGIN
    SELECT TecnicoID, Nombre, Especialidad
    FROM Tecnicos
    ORDER BY TecnicoID;
END;
GO

CREATE PROCEDURE IngresarTecnico
    @Nombre VARCHAR(100),
    @Especialidad VARCHAR(100)
AS
BEGIN
    INSERT INTO Tecnicos (Nombre, Especialidad)
    VALUES (@Nombre, @Especialidad);
END;
GO

CREATE PROCEDURE ActualizarTecnico
    @TecnicoID INT,
    @Nombre VARCHAR(100),
    @Especialidad VARCHAR(100)
AS
BEGIN
    UPDATE Tecnicos
    SET Nombre = @Nombre,
        Especialidad = @Especialidad
    WHERE TecnicoID = @TecnicoID;
END;
GO

CREATE PROCEDURE BorrarTecnico
    @TecnicoID INT
AS
BEGIN
    DELETE FROM Tecnicos WHERE TecnicoID = @TecnicoID;
END;
GO

/* ========================= CRUD REPARACIONES ========================= */
CREATE PROCEDURE ListarReparaciones
AS
BEGIN
    SELECT ReparacionID, EquipoID, FechaSolicitud, Estado
    FROM Reparaciones
    ORDER BY ReparacionID;
END;
GO

CREATE PROCEDURE IngresarReparacion
    @EquipoID INT,
    @FechaSolicitud DATE,
    @Estado VARCHAR(50)
AS
BEGIN
    INSERT INTO Reparaciones (EquipoID, FechaSolicitud, Estado)
    VALUES (@EquipoID, @FechaSolicitud, @Estado);
END;
GO

CREATE PROCEDURE ActualizarReparacion
    @ReparacionID INT,
    @EquipoID INT,
    @FechaSolicitud DATE,
    @Estado VARCHAR(50)
AS
BEGIN
    UPDATE Reparaciones
    SET EquipoID = @EquipoID,
        FechaSolicitud = @FechaSolicitud,
        Estado = @Estado
    WHERE ReparacionID = @ReparacionID;
END;
GO

CREATE PROCEDURE BorrarReparacion
    @ReparacionID INT
AS
BEGIN
    DELETE FROM Reparaciones WHERE ReparacionID = @ReparacionID;
END;
GO

/* ========================= CRUD DETALLES REPARACION ========================= */
CREATE PROCEDURE ListarDetallesReparacion
AS
BEGIN
    SELECT DetalleID, ReparacionID, Descripcion, FechaInicio, FechaFin
    FROM DetallesReparacion
    ORDER BY DetalleID;
END;
GO

CREATE PROCEDURE IngresarDetalleReparacion
    @ReparacionID INT,
    @Descripcion VARCHAR(250),
    @FechaInicio DATE,
    @FechaFin DATE = NULL
AS
BEGIN
    INSERT INTO DetallesReparacion (ReparacionID, Descripcion, FechaInicio, FechaFin)
    VALUES (@ReparacionID, @Descripcion, @FechaInicio, @FechaFin);
END;
GO

CREATE PROCEDURE ActualizarDetalleReparacion
    @DetalleID INT,
    @ReparacionID INT,
    @Descripcion VARCHAR(250),
    @FechaInicio DATE,
    @FechaFin DATE = NULL
AS
BEGIN
    UPDATE DetallesReparacion
    SET ReparacionID = @ReparacionID,
        Descripcion = @Descripcion,
        FechaInicio = @FechaInicio,
        FechaFin = @FechaFin
    WHERE DetalleID = @DetalleID;
END;
GO

CREATE PROCEDURE BorrarDetalleReparacion
    @DetalleID INT
AS
BEGIN
    DELETE FROM DetallesReparacion WHERE DetalleID = @DetalleID;
END;
GO

/* ========================= CRUD ASIGNACIONES ========================= */
CREATE PROCEDURE ListarAsignaciones
AS
BEGIN
    SELECT AsignacionID, ReparacionID, TecnicoID, FechaAsignacion
    FROM Asignaciones
    ORDER BY AsignacionID;
END;
GO

CREATE PROCEDURE IngresarAsignacion
    @ReparacionID INT,
    @TecnicoID INT,
    @FechaAsignacion DATE
AS
BEGIN
    INSERT INTO Asignaciones (ReparacionID, TecnicoID, FechaAsignacion)
    VALUES (@ReparacionID, @TecnicoID, @FechaAsignacion);
END;
GO

CREATE PROCEDURE ActualizarAsignacion
    @AsignacionID INT,
    @ReparacionID INT,
    @TecnicoID INT,
    @FechaAsignacion DATE
AS
BEGIN
    UPDATE Asignaciones
    SET ReparacionID = @ReparacionID,
        TecnicoID = @TecnicoID,
        FechaAsignacion = @FechaAsignacion
    WHERE AsignacionID = @AsignacionID;
END;
GO

CREATE PROCEDURE BorrarAsignacion
    @AsignacionID INT
AS
BEGIN
    DELETE FROM Asignaciones WHERE AsignacionID = @AsignacionID;
END;
GO

/* ========================= LOGIN ========================= */
CREATE PROCEDURE ValidarUsuario
    @CorreoElectronico VARCHAR(100),
    @Clave VARCHAR(50)
AS
BEGIN
    SELECT UsuarioID, Nombre, CorreoElectronico
    FROM Usuarios
    WHERE CorreoElectronico = @CorreoElectronico
      AND Clave = @Clave;
END;
GO

-- Usuario inicial para ingresar al sistema por primera vez.
INSERT INTO Usuarios (Nombre, CorreoElectronico, Telefono, Clave)
VALUES ('Administrador', 'admin@reparaciones.com', '8888-0000', 'admin123');
GO

-- Consultas para comprobar la creacion de las tablas.
SELECT * FROM Usuarios;
SELECT * FROM Equipos;
SELECT * FROM Reparaciones;
SELECT * FROM DetallesReparacion;
SELECT * FROM Tecnicos;
SELECT * FROM Asignaciones;
GO