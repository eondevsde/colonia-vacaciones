/* =====================================================================
   Crea la base ColoniaVacaciones si no existe y ejecuta las migraciones.
   Idempotente: se puede ejecutar varias veces sin daño.

   Uso (desde master o sin -d):
     sqlcmd -S DIEGOHP -d master -E -C -i db-migraciones.sql
   ===================================================================== */

SET QUOTED_IDENTIFIER ON;
GO
SET ANSI_NULLS ON;
GO

IF DB_ID(N'ColoniaVacaciones') IS NULL
BEGIN
    CREATE DATABASE [ColoniaVacaciones];
END;
GO

USE [ColoniaVacaciones];
GO
IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119134852_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetRoles] (
        [Id] nvarchar(450) NOT NULL,
        [Name] nvarchar(256) NULL,
        [NormalizedName] nvarchar(256) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119134852_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUsers] (
        [Id] nvarchar(450) NOT NULL,
        [UserName] nvarchar(256) NULL,
        [NormalizedUserName] nvarchar(256) NULL,
        [Email] nvarchar(256) NULL,
        [NormalizedEmail] nvarchar(256) NULL,
        [EmailConfirmed] bit NOT NULL,
        [PasswordHash] nvarchar(max) NULL,
        [SecurityStamp] nvarchar(max) NULL,
        [ConcurrencyStamp] nvarchar(max) NULL,
        [PhoneNumber] nvarchar(max) NULL,
        [PhoneNumberConfirmed] bit NOT NULL,
        [TwoFactorEnabled] bit NOT NULL,
        [LockoutEnd] datetimeoffset NULL,
        [LockoutEnabled] bit NOT NULL,
        [AccessFailedCount] int NOT NULL,
        CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119134852_InitialCreate'
)
BEGIN
    CREATE TABLE [Barrios] (
        [Id] int NOT NULL IDENTITY,
        [Nombre] nvarchar(max) NOT NULL,
        [Zona] nvarchar(max) NULL,
        [Activo] bit NOT NULL,
        CONSTRAINT [PK_Barrios] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119134852_InitialCreate'
)
BEGIN
    CREATE TABLE [Enfermedades] (
        [Id] int NOT NULL IDENTITY,
        [Nombre] nvarchar(max) NOT NULL,
        [Descripcion] nvarchar(max) NULL,
        [Activo] bit NOT NULL,
        CONSTRAINT [PK_Enfermedades] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119134852_InitialCreate'
)
BEGIN
    CREATE TABLE [Eventos] (
        [Id] int NOT NULL IDENTITY,
        [Anio] int NOT NULL,
        [AceptaParticulares] bit NOT NULL,
        [CantidadContingentes] int NOT NULL,
        [FechaApertura] datetime2 NULL,
        [FechaCierre] datetime2 NULL,
        [Estado] int NOT NULL,
        [Observaciones] nvarchar(max) NULL,
        [CreadoEn] datetime2 NOT NULL,
        [ModificadoEn] datetime2 NULL,
        [ModificadoPor] nvarchar(max) NULL,
        CONSTRAINT [PK_Eventos] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119134852_InitialCreate'
)
BEGIN
    CREATE TABLE [PersonalTransporte] (
        [Id] int NOT NULL IDENTITY,
        [Rol] int NOT NULL,
        [Dni] nvarchar(max) NOT NULL,
        [Apellido] nvarchar(max) NOT NULL,
        [Nombre] nvarchar(max) NOT NULL,
        [TelefonoCelular] nvarchar(max) NOT NULL,
        [Activo] bit NOT NULL,
        CONSTRAINT [PK_PersonalTransporte] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119134852_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetRoleClaims] (
        [Id] int NOT NULL IDENTITY,
        [RoleId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119134852_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUserClaims] (
        [Id] int NOT NULL IDENTITY,
        [UserId] nvarchar(450) NOT NULL,
        [ClaimType] nvarchar(max) NULL,
        [ClaimValue] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119134852_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUserLogins] (
        [LoginProvider] nvarchar(450) NOT NULL,
        [ProviderKey] nvarchar(450) NOT NULL,
        [ProviderDisplayName] nvarchar(max) NULL,
        [UserId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
        CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119134852_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUserRoles] (
        [UserId] nvarchar(450) NOT NULL,
        [RoleId] nvarchar(450) NOT NULL,
        CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
        CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119134852_InitialCreate'
)
BEGIN
    CREATE TABLE [AspNetUserTokens] (
        [UserId] nvarchar(450) NOT NULL,
        [LoginProvider] nvarchar(450) NOT NULL,
        [Name] nvarchar(450) NOT NULL,
        [Value] nvarchar(max) NULL,
        CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
        CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119134852_InitialCreate'
)
BEGIN
    CREATE TABLE [Domicilios] (
        [Id] int NOT NULL IDENTITY,
        [BarrioId] int NOT NULL,
        [Calle] nvarchar(max) NOT NULL,
        [Numero] nvarchar(max) NULL,
        [Manzana] nvarchar(max) NULL,
        [Lote] nvarchar(max) NULL,
        [Piso] nvarchar(max) NULL,
        [Dpto] nvarchar(max) NULL,
        [Edificio] nvarchar(max) NULL,
        [Referencia] nvarchar(max) NULL,
        CONSTRAINT [PK_Domicilios] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Domicilios_Barrios_BarrioId] FOREIGN KEY ([BarrioId]) REFERENCES [Barrios] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119134852_InitialCreate'
)
BEGIN
    CREATE TABLE [Contingentes] (
        [Id] int NOT NULL IDENTITY,
        [EventoId] int NOT NULL,
        [Nombre] nvarchar(max) NOT NULL,
        [FechaInicio] datetime2 NOT NULL,
        [FechaFin] datetime2 NOT NULL,
        [CupoMaximo] int NOT NULL,
        [Estado] int NOT NULL,
        CONSTRAINT [PK_Contingentes] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Contingentes_Eventos_EventoId] FOREIGN KEY ([EventoId]) REFERENCES [Eventos] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119134852_InitialCreate'
)
BEGIN
    CREATE TABLE [Minibuses] (
        [Id] int NOT NULL IDENTITY,
        [Patente] nvarchar(max) NOT NULL,
        [Marca] nvarchar(max) NULL,
        [Modelo] nvarchar(max) NULL,
        [Capacidad] int NOT NULL,
        [ChoferId] int NULL,
        [AyudanteId] int NULL,
        [Observaciones] nvarchar(max) NULL,
        [Activo] bit NOT NULL,
        CONSTRAINT [PK_Minibuses] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Minibuses_PersonalTransporte_AyudanteId] FOREIGN KEY ([AyudanteId]) REFERENCES [PersonalTransporte] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Minibuses_PersonalTransporte_ChoferId] FOREIGN KEY ([ChoferId]) REFERENCES [PersonalTransporte] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119134852_InitialCreate'
)
BEGIN
    CREATE TABLE [Particulares] (
        [Id] int NOT NULL IDENTITY,
        [Apellido] nvarchar(max) NOT NULL,
        [Nombre] nvarchar(max) NOT NULL,
        [TipoDoc] nvarchar(max) NULL,
        [NumDoc] nvarchar(max) NULL,
        [FechaNacimiento] datetime2 NULL,
        [Sexo] nvarchar(max) NULL,
        [DomicilioId] int NULL,
        [TelefonoPadre] nvarchar(max) NULL,
        [TelefonoMadre] nvarchar(max) NULL,
        [TelefonoOtro] nvarchar(max) NULL,
        [NombreContactoOtro] nvarchar(max) NULL,
        [Email] nvarchar(max) NULL,
        [Observaciones] nvarchar(max) NULL,
        [Activo] bit NOT NULL,
        [CreadoEn] datetime2 NOT NULL,
        CONSTRAINT [PK_Particulares] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Particulares_Domicilios_DomicilioId] FOREIGN KEY ([DomicilioId]) REFERENCES [Domicilios] ([Id]) ON DELETE SET NULL
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119134852_InitialCreate'
)
BEGIN
    CREATE TABLE [ExcepcionesPrecio] (
        [Id] int NOT NULL IDENTITY,
        [EventoId] int NOT NULL,
        [TipoSujeto] int NOT NULL,
        [SocioCuil] nvarchar(max) NULL,
        [ParticularId] int NULL,
        [PorcentajeDescuento] decimal(5,2) NOT NULL,
        [Motivo] nvarchar(max) NULL,
        [Activo] bit NOT NULL,
        CONSTRAINT [PK_ExcepcionesPrecio] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ExcepcionesPrecio_Eventos_EventoId] FOREIGN KEY ([EventoId]) REFERENCES [Eventos] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_ExcepcionesPrecio_Particulares_ParticularId] FOREIGN KEY ([ParticularId]) REFERENCES [Particulares] ([Id]) ON DELETE SET NULL
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119134852_InitialCreate'
)
BEGIN
    CREATE TABLE [Ninos] (
        [Id] int NOT NULL IDENTITY,
        [Origen] int NOT NULL,
        [SocioCuil] nvarchar(max) NULL,
        [SocioCodFamiliar] bigint NULL,
        [ParticularId] int NULL,
        [Apellido] nvarchar(max) NOT NULL,
        [Nombre] nvarchar(max) NOT NULL,
        [TipoDoc] nvarchar(max) NULL,
        [NumDoc] nvarchar(max) NULL,
        [FechaNacimiento] datetime2 NULL,
        [Sexo] nvarchar(max) NULL,
        [Foto] varbinary(max) NULL,
        [NoSabeNadar] bit NOT NULL,
        [Alergias] nvarchar(max) NULL,
        [ObservacionesMedicas] nvarchar(max) NULL,
        [Activo] bit NOT NULL,
        [CreadoEn] datetime2 NOT NULL,
        CONSTRAINT [PK_Ninos] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Ninos_Particulares_ParticularId] FOREIGN KEY ([ParticularId]) REFERENCES [Particulares] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119134852_InitialCreate'
)
BEGIN
    CREATE TABLE [Inscripciones] (
        [Id] int NOT NULL IDENTITY,
        [ContingenteId] int NOT NULL,
        [NinoId] int NOT NULL,
        [EsSocio] bit NOT NULL,
        [PrecioFinal] decimal(18,2) NULL,
        [Estado] int NOT NULL,
        [FechaInscripcion] datetime2 NOT NULL,
        [EstaMedicado] bit NOT NULL,
        [MedicacionIndicaciones] nvarchar(max) NULL,
        [EstaLastimado] bit NOT NULL,
        [LastimadoDetalle] nvarchar(max) NULL,
        [Observaciones] nvarchar(max) NULL,
        [MinibusId] int NULL,
        [OrdenSubida] int NULL,
        [FechaAsignacionMinibus] datetime2 NULL,
        CONSTRAINT [PK_Inscripciones] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Inscripciones_Contingentes_ContingenteId] FOREIGN KEY ([ContingenteId]) REFERENCES [Contingentes] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_Inscripciones_Minibuses_MinibusId] FOREIGN KEY ([MinibusId]) REFERENCES [Minibuses] ([Id]) ON DELETE SET NULL,
        CONSTRAINT [FK_Inscripciones_Ninos_NinoId] FOREIGN KEY ([NinoId]) REFERENCES [Ninos] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119134852_InitialCreate'
)
BEGIN
    CREATE TABLE [NinoEnfermedades] (
        [NinoId] int NOT NULL,
        [EnfermedadId] int NOT NULL,
        [Observaciones] nvarchar(max) NULL,
        CONSTRAINT [PK_NinoEnfermedades] PRIMARY KEY ([NinoId], [EnfermedadId]),
        CONSTRAINT [FK_NinoEnfermedades_Enfermedades_EnfermedadId] FOREIGN KEY ([EnfermedadId]) REFERENCES [Enfermedades] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_NinoEnfermedades_Ninos_NinoId] FOREIGN KEY ([NinoId]) REFERENCES [Ninos] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119134852_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [AspNetRoleClaims] ([RoleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119134852_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119134852_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119134852_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins] ([UserId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119134852_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles] ([RoleId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119134852_InitialCreate'
)
BEGIN
    CREATE INDEX [EmailIndex] ON [AspNetUsers] ([NormalizedEmail]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119134852_InitialCreate'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [UserNameIndex] ON [AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119134852_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Contingentes_EventoId] ON [Contingentes] ([EventoId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119134852_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Domicilios_BarrioId] ON [Domicilios] ([BarrioId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119134852_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Eventos_Anio] ON [Eventos] ([Anio]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119134852_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ExcepcionesPrecio_EventoId] ON [ExcepcionesPrecio] ([EventoId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119134852_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_ExcepcionesPrecio_ParticularId] ON [ExcepcionesPrecio] ([ParticularId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119134852_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Inscripciones_ContingenteId] ON [Inscripciones] ([ContingenteId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119134852_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Inscripciones_MinibusId] ON [Inscripciones] ([MinibusId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119134852_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Inscripciones_NinoId] ON [Inscripciones] ([NinoId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119134852_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Minibuses_AyudanteId] ON [Minibuses] ([AyudanteId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119134852_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Minibuses_ChoferId] ON [Minibuses] ([ChoferId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119134852_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_NinoEnfermedades_EnfermedadId] ON [NinoEnfermedades] ([EnfermedadId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119134852_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Ninos_ParticularId] ON [Ninos] ([ParticularId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119134852_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Particulares_DomicilioId] ON [Particulares] ([DomicilioId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119134852_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261119134852_InitialCreate', N'8.0.31');
END;
GO

COMMIT;
GO


BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119141559_AddBarrioNino'
)
BEGIN
    ALTER TABLE [Ninos] ADD [Barrio] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119141559_AddBarrioNino'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261119141559_AddBarrioNino', N'8.0.31');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119144346_AddGrupoEdad'
)
BEGIN
    ALTER TABLE [Inscripciones] ADD [GrupoEdadId] int NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119144346_AddGrupoEdad'
)
BEGIN
    CREATE TABLE [GruposEdad] (
        [Id] int NOT NULL IDENTITY,
        [Nombre] nvarchar(max) NOT NULL,
        [EdadMin] int NOT NULL,
        [EdadMax] int NOT NULL,
        [Orden] int NOT NULL,
        [Activo] bit NOT NULL,
        CONSTRAINT [PK_GruposEdad] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119144346_AddGrupoEdad'
)
BEGIN
    CREATE INDEX [IX_Inscripciones_GrupoEdadId] ON [Inscripciones] ([GrupoEdadId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119144346_AddGrupoEdad'
)
BEGIN
    ALTER TABLE [Inscripciones] ADD CONSTRAINT [FK_Inscripciones_GruposEdad_GrupoEdadId] FOREIGN KEY ([GrupoEdadId]) REFERENCES [GruposEdad] ([Id]) ON DELETE SET NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261119144346_AddGrupoEdad'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261119144346_AddGrupoEdad', N'8.0.31');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127115215_AddFichaMedicaNino'
)
BEGIN
    ALTER TABLE [Ninos] ADD [CertificadoMedico] varbinary(max) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127115215_AddFichaMedicaNino'
)
BEGIN
    ALTER TABLE [Ninos] ADD [GrupoSanguineo] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127115215_AddFichaMedicaNino'
)
BEGIN
    ALTER TABLE [Ninos] ADD [ObraSocial] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127115215_AddFichaMedicaNino'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261127115215_AddFichaMedicaNino', N'8.0.31');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127131419_AddPrecioContingente'
)
BEGIN
    ALTER TABLE [Contingentes] ADD [Precio] decimal(18,2) NOT NULL DEFAULT 0.0;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127131419_AddPrecioContingente'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261127131419_AddPrecioContingente', N'8.0.31');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127153358_AddDomicilioTelefonosNino'
)
BEGIN
    ALTER TABLE [Ninos] ADD [Calle] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127153358_AddDomicilioTelefonosNino'
)
BEGIN
    ALTER TABLE [Ninos] ADD [Dpto] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127153358_AddDomicilioTelefonosNino'
)
BEGIN
    ALTER TABLE [Ninos] ADD [Edificio] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127153358_AddDomicilioTelefonosNino'
)
BEGIN
    ALTER TABLE [Ninos] ADD [Lote] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127153358_AddDomicilioTelefonosNino'
)
BEGIN
    ALTER TABLE [Ninos] ADD [Manzana] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127153358_AddDomicilioTelefonosNino'
)
BEGIN
    ALTER TABLE [Ninos] ADD [Numero] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127153358_AddDomicilioTelefonosNino'
)
BEGIN
    ALTER TABLE [Ninos] ADD [Piso] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127153358_AddDomicilioTelefonosNino'
)
BEGIN
    ALTER TABLE [Ninos] ADD [Referencia] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127153358_AddDomicilioTelefonosNino'
)
BEGIN
    ALTER TABLE [Ninos] ADD [TelefonoMadre] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127153358_AddDomicilioTelefonosNino'
)
BEGIN
    ALTER TABLE [Ninos] ADD [TelefonoPadre] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127153358_AddDomicilioTelefonosNino'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261127153358_AddDomicilioTelefonosNino', N'8.0.31');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127153435_AddFichaMedicaSiNoNino'
)
BEGIN
    ALTER TABLE [Ninos] ADD [EsAlergico] bit NOT NULL DEFAULT CAST(0 AS bit);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127153435_AddFichaMedicaSiNoNino'
)
BEGIN
    ALTER TABLE [Ninos] ADD [EsAsmatico] bit NOT NULL DEFAULT CAST(0 AS bit);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127153435_AddFichaMedicaSiNoNino'
)
BEGIN
    ALTER TABLE [Ninos] ADD [EsDiabetico] bit NOT NULL DEFAULT CAST(0 AS bit);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127153435_AddFichaMedicaSiNoNino'
)
BEGIN
    ALTER TABLE [Ninos] ADD [EstaMedicado] bit NOT NULL DEFAULT CAST(0 AS bit);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127153435_AddFichaMedicaSiNoNino'
)
BEGIN
    ALTER TABLE [Ninos] ADD [MedicacionDetalle] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127153435_AddFichaMedicaSiNoNino'
)
BEGIN
    ALTER TABLE [Ninos] ADD [OtraEnfermedadDetalle] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127153435_AddFichaMedicaSiNoNino'
)
BEGIN
    ALTER TABLE [Ninos] ADD [TieneOtraEnfermedad] bit NOT NULL DEFAULT CAST(0 AS bit);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127153435_AddFichaMedicaSiNoNino'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261127153435_AddFichaMedicaSiNoNino', N'8.0.31');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127164229_AddFirmaNino'
)
BEGIN
    ALTER TABLE [Ninos] ADD [Firma] varbinary(max) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127164229_AddFirmaNino'
)
BEGIN
    ALTER TABLE [Ninos] ADD [FirmadoEn] datetime2 NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127164229_AddFirmaNino'
)
BEGIN
    ALTER TABLE [Ninos] ADD [FirmadoPor] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261127164229_AddFirmaNino'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261127164229_AddFirmaNino', N'8.0.31');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261128000137_AddBarrioIdNino'
)
BEGIN
    ALTER TABLE [Ninos] ADD [BarrioId] int NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261128000137_AddBarrioIdNino'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261128000137_AddBarrioIdNino', N'8.0.31');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261130145520_AddCoordenadasNino'
)
BEGIN
    ALTER TABLE [Ninos] ADD [Latitud] float NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261130145520_AddCoordenadasNino'
)
BEGIN
    ALTER TABLE [Ninos] ADD [Longitud] float NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261130145520_AddCoordenadasNino'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261130145520_AddCoordenadasNino', N'8.0.31');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261130180720_AddLocalidadNino'
)
BEGIN
    ALTER TABLE [Ninos] ADD [Localidad] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261130180720_AddLocalidadNino'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261130180720_AddLocalidadNino', N'8.0.31');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261130211715_AddCaja'
)
BEGIN
    CREATE TABLE [Cajas] (
        [Id] int NOT NULL IDENTITY,
        [UsuarioId] nvarchar(450) NOT NULL,
        [UsuarioNombre] nvarchar(max) NOT NULL,
        [FechaApertura] datetime2 NOT NULL,
        [MontoInicial] decimal(18,2) NOT NULL,
        [FechaCierre] datetime2 NULL,
        [MontoFinal] decimal(18,2) NULL,
        [Estado] int NOT NULL,
        [Observaciones] nvarchar(max) NULL,
        CONSTRAINT [PK_Cajas] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261130211715_AddCaja'
)
BEGIN
    CREATE TABLE [MovimientosCaja] (
        [Id] int NOT NULL IDENTITY,
        [CajaId] int NOT NULL,
        [FechaHora] datetime2 NOT NULL,
        [NumeroRecibo] nvarchar(max) NOT NULL,
        [Concepto] nvarchar(max) NOT NULL,
        [Monto] decimal(18,2) NOT NULL,
        [TitularNombre] nvarchar(max) NULL,
        [NinoNombre] nvarchar(max) NULL,
        [InscripcionId] int NULL,
        CONSTRAINT [PK_MovimientosCaja] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_MovimientosCaja_Cajas_CajaId] FOREIGN KEY ([CajaId]) REFERENCES [Cajas] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261130211715_AddCaja'
)
BEGIN
    CREATE INDEX [IX_Cajas_UsuarioId_Estado] ON [Cajas] ([UsuarioId], [Estado]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261130211715_AddCaja'
)
BEGIN
    CREATE INDEX [IX_MovimientosCaja_CajaId] ON [MovimientosCaja] ([CajaId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261130211715_AddCaja'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261130211715_AddCaja', N'8.0.31');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201162554_AddFotoParticularTalla'
)
BEGIN
    ALTER TABLE [Particulares] ADD [Foto] varbinary(max) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201162554_AddFotoParticularTalla'
)
BEGIN
    ALTER TABLE [Ninos] ADD [TallaRemera] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201162554_AddFotoParticularTalla'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261201162554_AddFotoParticularTalla', N'8.0.31');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208042200_AddPrecioParticularContingente'
)
BEGIN
    ALTER TABLE [Contingentes] ADD [PrecioParticular] decimal(18,2) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261208042200_AddPrecioParticularContingente'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261208042200_AddPrecioParticularContingente', N'8.0.31');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209111337_AddFormaPagoMovimiento'
)
BEGIN
    ALTER TABLE [MovimientosCaja] ADD [FormaPago] int NOT NULL DEFAULT 0;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209111337_AddFormaPagoMovimiento'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261209111337_AddFormaPagoMovimiento', N'8.0.31');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209124149_AddEstadoPagoInscripcion'
)
BEGIN
    ALTER TABLE [Inscripciones] ADD [EstadoPago] int NOT NULL DEFAULT 0;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209124149_AddEstadoPagoInscripcion'
)
BEGIN
    ALTER TABLE [Inscripciones] ADD [FechaPago] datetime2 NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209124149_AddEstadoPagoInscripcion'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261209124149_AddEstadoPagoInscripcion', N'8.0.31');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209125813_AddExcepcionInscripcion'
)
BEGIN
    ALTER TABLE [Inscripciones] ADD [EsExcepcion] bit NOT NULL DEFAULT CAST(0 AS bit);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209125813_AddExcepcionInscripcion'
)
BEGIN
    ALTER TABLE [Inscripciones] ADD [MotivoExcepcion] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209125813_AddExcepcionInscripcion'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261209125813_AddExcepcionInscripcion', N'8.0.31');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209131026_AddTiposExcepcionYDiscapacidad'
)
BEGIN
    ALTER TABLE [Ninos] ADD [CertificadoDiscapacidad] bit NOT NULL DEFAULT CAST(0 AS bit);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209131026_AddTiposExcepcionYDiscapacidad'
)
BEGIN
    ALTER TABLE [Ninos] ADD [DiscapacidadDetalle] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209131026_AddTiposExcepcionYDiscapacidad'
)
BEGIN
    ALTER TABLE [Ninos] ADD [TieneDiscapacidad] bit NOT NULL DEFAULT CAST(0 AS bit);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209131026_AddTiposExcepcionYDiscapacidad'
)
BEGIN
    ALTER TABLE [Inscripciones] ADD [TipoExcepcionId] int NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209131026_AddTiposExcepcionYDiscapacidad'
)
BEGIN
    ALTER TABLE [ExcepcionesPrecio] ADD [TipoExcepcionId] int NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209131026_AddTiposExcepcionYDiscapacidad'
)
BEGIN
    CREATE TABLE [TiposExcepcion] (
        [Id] int NOT NULL IDENTITY,
        [Nombre] nvarchar(max) NOT NULL,
        [Categoria] int NOT NULL,
        [Activo] bit NOT NULL,
        CONSTRAINT [PK_TiposExcepcion] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209131026_AddTiposExcepcionYDiscapacidad'
)
BEGIN
    CREATE INDEX [IX_Inscripciones_TipoExcepcionId] ON [Inscripciones] ([TipoExcepcionId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209131026_AddTiposExcepcionYDiscapacidad'
)
BEGIN
    CREATE INDEX [IX_ExcepcionesPrecio_TipoExcepcionId] ON [ExcepcionesPrecio] ([TipoExcepcionId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209131026_AddTiposExcepcionYDiscapacidad'
)
BEGIN
    ALTER TABLE [ExcepcionesPrecio] ADD CONSTRAINT [FK_ExcepcionesPrecio_TiposExcepcion_TipoExcepcionId] FOREIGN KEY ([TipoExcepcionId]) REFERENCES [TiposExcepcion] ([Id]) ON DELETE SET NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209131026_AddTiposExcepcionYDiscapacidad'
)
BEGIN
    ALTER TABLE [Inscripciones] ADD CONSTRAINT [FK_Inscripciones_TiposExcepcion_TipoExcepcionId] FOREIGN KEY ([TipoExcepcionId]) REFERENCES [TiposExcepcion] ([Id]) ON DELETE SET NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209131026_AddTiposExcepcionYDiscapacidad'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261209131026_AddTiposExcepcionYDiscapacidad', N'8.0.31');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209143324_AddEventoContingenteMovimiento'
)
BEGIN
    ALTER TABLE [MovimientosCaja] ADD [ContingenteId] int NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209143324_AddEventoContingenteMovimiento'
)
BEGIN
    ALTER TABLE [MovimientosCaja] ADD [EventoId] int NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209143324_AddEventoContingenteMovimiento'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261209143324_AddEventoContingenteMovimiento', N'8.0.31');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209144457_AddDniNroSocioMovimiento'
)
BEGIN
    ALTER TABLE [MovimientosCaja] ADD [TitularDni] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209144457_AddDniNroSocioMovimiento'
)
BEGIN
    ALTER TABLE [MovimientosCaja] ADD [TitularNroSocio] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209144457_AddDniNroSocioMovimiento'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261209144457_AddDniNroSocioMovimiento', N'8.0.31');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209175134_AddComprobantePago'
)
BEGIN
    ALTER TABLE [Inscripciones] ADD [ComprobantePagoId] int NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209175134_AddComprobantePago'
)
BEGIN
    CREATE TABLE [ComprobantesPago] (
        [Id] int NOT NULL IDENTITY,
        [EventoId] int NOT NULL,
        [TitularNombre] nvarchar(max) NULL,
        [TitularDni] nvarchar(max) NULL,
        [ArchivoNombre] nvarchar(max) NULL,
        [ContentType] nvarchar(max) NULL,
        [Archivo] varbinary(max) NOT NULL,
        [SubidoEn] datetime2 NOT NULL,
        CONSTRAINT [PK_ComprobantesPago] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ComprobantesPago_Eventos_EventoId] FOREIGN KEY ([EventoId]) REFERENCES [Eventos] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209175134_AddComprobantePago'
)
BEGIN
    CREATE INDEX [IX_Inscripciones_ComprobantePagoId] ON [Inscripciones] ([ComprobantePagoId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209175134_AddComprobantePago'
)
BEGIN
    CREATE INDEX [IX_ComprobantesPago_EventoId] ON [ComprobantesPago] ([EventoId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209175134_AddComprobantePago'
)
BEGIN
    ALTER TABLE [Inscripciones] ADD CONSTRAINT [FK_Inscripciones_ComprobantesPago_ComprobantePagoId] FOREIGN KEY ([ComprobantePagoId]) REFERENCES [ComprobantesPago] ([Id]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261209175134_AddComprobantePago'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261209175134_AddComprobantePago', N'8.0.31');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211125004_MedicacionHorarioDosis'
)
BEGIN
    ALTER TABLE [Ninos] ADD [MedicacionDosis] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211125004_MedicacionHorarioDosis'
)
BEGIN
    ALTER TABLE [Ninos] ADD [MedicacionHorario] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211125004_MedicacionHorarioDosis'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261211125004_MedicacionHorarioDosis', N'8.0.31');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211125150_UsaAnteojos'
)
BEGIN
    ALTER TABLE [Ninos] ADD [UsaAnteojos] bit NOT NULL DEFAULT CAST(0 AS bit);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261211125150_UsaAnteojos'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261211125150_UsaAnteojos', N'8.0.31');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261214104403_MovimientoComprobantePago'
)
BEGIN
    ALTER TABLE [MovimientosCaja] ADD [ComprobantePagoId] int NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261214104403_MovimientoComprobantePago'
)
BEGIN
    CREATE INDEX [IX_MovimientosCaja_ComprobantePagoId] ON [MovimientosCaja] ([ComprobantePagoId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261214104403_MovimientoComprobantePago'
)
BEGIN
    ALTER TABLE [MovimientosCaja] ADD CONSTRAINT [FK_MovimientosCaja_ComprobantesPago_ComprobantePagoId] FOREIGN KEY ([ComprobantePagoId]) REFERENCES [ComprobantesPago] ([Id]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261214104403_MovimientoComprobantePago'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261214104403_MovimientoComprobantePago', N'8.0.31');
END;
GO

COMMIT;
GO


/* 20261216021843_AddParticularCuilNroSocioAnterior */
BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216021843_AddParticularCuilNroSocioAnterior'
)
BEGIN
    ALTER TABLE [Particulares] ALTER COLUMN [NumDoc] nvarchar(450) NULL;
    ALTER TABLE [Ninos] ALTER COLUMN [NumDoc] nvarchar(450) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216021843_AddParticularCuilNroSocioAnterior'
)
BEGIN
    IF COL_LENGTH('Particulares', 'Cuil') IS NULL
        ALTER TABLE [Particulares] ADD [Cuil] nvarchar(max) NULL;
    IF COL_LENGTH('Particulares', 'NroSocioAnterior') IS NULL
        ALTER TABLE [Particulares] ADD [NroSocioAnterior] nvarchar(max) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216021843_AddParticularCuilNroSocioAnterior'
)
BEGIN
    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Particulares_NumDoc' AND object_id = OBJECT_ID(N'Particulares'))
        CREATE INDEX [IX_Particulares_NumDoc] ON [Particulares] ([NumDoc]);
    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Ninos_NumDoc' AND object_id = OBJECT_ID(N'Ninos'))
        CREATE INDEX [IX_Ninos_NumDoc] ON [Ninos] ([NumDoc]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216021843_AddParticularCuilNroSocioAnterior'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261216021843_AddParticularCuilNroSocioAnterior', N'8.0.31');
END;
GO

COMMIT;
GO


/* 20261216112055_AddAutorizacionEdad */
BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216112055_AddAutorizacionEdad'
)
BEGIN
    IF COL_LENGTH('Inscripciones', 'AutorizacionEdadId') IS NULL
        ALTER TABLE [Inscripciones] ADD [AutorizacionEdadId] int NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216112055_AddAutorizacionEdad'
)
AND OBJECT_ID(N'AutorizacionesEdad') IS NULL
BEGIN
    CREATE TABLE [AutorizacionesEdad] (
        [Id] int IDENTITY(1,1) NOT NULL,
        [EventoId] int NOT NULL,
        [ContingenteId] int NOT NULL,
        [NinoId] int NULL,
        [NinoApellido] nvarchar(max) NOT NULL,
        [NinoNombre] nvarchar(max) NOT NULL,
        [NinoDni] nvarchar(max) NULL,
        [FechaNacimiento] datetime2 NULL,
        [EdadAlInicio] int NOT NULL,
        [Tipo] int NOT NULL,
        [Estado] int NOT NULL,
        [SolicitadoPorUserId] nvarchar(max) NOT NULL,
        [SolicitadoPorNombre] nvarchar(max) NOT NULL,
        [FechaSolicitud] datetime2 NOT NULL,
        [ResueltoPorUserId] nvarchar(max) NULL,
        [ResueltoPorNombre] nvarchar(max) NULL,
        [FechaResolucion] datetime2 NULL,
        [Observaciones] nvarchar(max) NULL,
        CONSTRAINT [PK_AutorizacionesEdad] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_AutorizacionesEdad_Contingentes_ContingenteId] FOREIGN KEY ([ContingenteId]) REFERENCES [Contingentes] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_AutorizacionesEdad_Eventos_EventoId] FOREIGN KEY ([EventoId]) REFERENCES [Eventos] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_AutorizacionesEdad_Ninos_NinoId] FOREIGN KEY ([NinoId]) REFERENCES [Ninos] ([Id]) ON DELETE SET NULL
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216112055_AddAutorizacionEdad'
)
BEGIN
    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Inscripciones_AutorizacionEdadId' AND object_id = OBJECT_ID(N'Inscripciones'))
        CREATE INDEX [IX_Inscripciones_AutorizacionEdadId] ON [Inscripciones] ([AutorizacionEdadId]);
    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_AutorizacionesEdad_ContingenteId' AND object_id = OBJECT_ID(N'AutorizacionesEdad'))
        CREATE INDEX [IX_AutorizacionesEdad_ContingenteId] ON [AutorizacionesEdad] ([ContingenteId]);
    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_AutorizacionesEdad_EventoId_ContingenteId_Estado' AND object_id = OBJECT_ID(N'AutorizacionesEdad'))
        CREATE INDEX [IX_AutorizacionesEdad_EventoId_ContingenteId_Estado] ON [AutorizacionesEdad] ([EventoId], [ContingenteId], [Estado]);
    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_AutorizacionesEdad_NinoId' AND object_id = OBJECT_ID(N'AutorizacionesEdad'))
        CREATE INDEX [IX_AutorizacionesEdad_NinoId] ON [AutorizacionesEdad] ([NinoId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216112055_AddAutorizacionEdad'
)
AND OBJECT_ID(N'FK_Inscripciones_AutorizacionesEdad_AutorizacionEdadId') IS NULL
BEGIN
    ALTER TABLE [Inscripciones] ADD CONSTRAINT [FK_Inscripciones_AutorizacionesEdad_AutorizacionEdadId] FOREIGN KEY ([AutorizacionEdadId]) REFERENCES [AutorizacionesEdad] ([Id]) ON DELETE SET NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216112055_AddAutorizacionEdad'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261216112055_AddAutorizacionEdad', N'8.0.31');
END;
GO

COMMIT;
GO


/* 20261216123627_AddAutorizacionEdadEsSocio */
BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216123627_AddAutorizacionEdadEsSocio'
)
AND COL_LENGTH('AutorizacionesEdad', 'EsSocio') IS NULL
BEGIN
    ALTER TABLE [AutorizacionesEdad] ADD [EsSocio] bit NOT NULL DEFAULT CAST(0 AS bit);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216123627_AddAutorizacionEdadEsSocio'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261216123627_AddAutorizacionEdadEsSocio', N'8.0.31');
END;
GO

COMMIT;
GO


/* 20261216134226_AddTutorSocioParticular */
BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216134226_AddTutorSocioParticular'
)
AND COL_LENGTH('Particulares', 'TutorEsSocio') IS NULL
BEGIN
    ALTER TABLE [Particulares] ADD [TutorEsSocio] bit NOT NULL DEFAULT CAST(0 AS bit);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216134226_AddTutorSocioParticular'
)
AND COL_LENGTH('AutorizacionesEdad', 'EsSocioTitular') IS NULL
BEGIN
    ALTER TABLE [AutorizacionesEdad] ADD [EsSocioTitular] bit NOT NULL DEFAULT CAST(0 AS bit);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216134226_AddTutorSocioParticular'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261216134226_AddTutorSocioParticular', N'8.0.31');
END;
GO

COMMIT;
GO

/* 20261221125443_AddExcepcionEconomicaInscripcion */
SET QUOTED_IDENTIFIER ON;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221125443_AddExcepcionEconomicaInscripcion'
)
BEGIN
    ALTER TABLE [MovimientosCaja] ADD [EsExcepcionEconomica] bit NOT NULL DEFAULT CAST(0 AS bit);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221125443_AddExcepcionEconomicaInscripcion'
)
BEGIN
    ALTER TABLE [MovimientosCaja] ADD [MontoBonificado] decimal(18,2) NOT NULL DEFAULT 0.0;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221125443_AddExcepcionEconomicaInscripcion'
)
BEGIN
    ALTER TABLE [MovimientosCaja] ADD [PrecioLista] decimal(18,2) NULL;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221125443_AddExcepcionEconomicaInscripcion'
)
BEGIN
    ALTER TABLE [AspNetUsers] ADD [ReflejarExcepcionesEnCaja] bit NOT NULL DEFAULT CAST(1 AS bit);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221125443_AddExcepcionEconomicaInscripcion'
)
BEGIN
    CREATE TABLE [ExcepcionesEconomicasInscripcion] (
        [Id] int NOT NULL IDENTITY,
        [InscripcionId] int NOT NULL,
        [PrecioLista] decimal(18,2) NOT NULL,
        [MontoAutorizado] decimal(18,2) NOT NULL,
        [MontoBonificado] decimal(18,2) NOT NULL,
        [Motivo] nvarchar(max) NOT NULL,
        [UsuarioAutorizanteId] nvarchar(max) NOT NULL,
        [NombreAutorizante] nvarchar(max) NOT NULL,
        [FechaAutorizacion] datetime2 NOT NULL,
        [Vigente] bit NOT NULL,
        [MontoCobrado] decimal(18,2) NULL,
        [FechaCobro] datetime2 NULL,
        [FormaPago] int NULL,
        [MovimientoCajaId] int NULL,
        [TipoExcepcionId] int NULL,
        CONSTRAINT [PK_ExcepcionesEconomicasInscripcion] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_ExcepcionesEconomicasInscripcion_Inscripciones_InscripcionId] FOREIGN KEY ([InscripcionId]) REFERENCES [Inscripciones] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_ExcepcionesEconomicasInscripcion_MovimientosCaja_MovimientoCajaId] FOREIGN KEY ([MovimientoCajaId]) REFERENCES [MovimientosCaja] ([Id]) ON DELETE SET NULL,
        CONSTRAINT [FK_ExcepcionesEconomicasInscripcion_TiposExcepcion_TipoExcepcionId] FOREIGN KEY ([TipoExcepcionId]) REFERENCES [TiposExcepcion] ([Id]) ON DELETE SET NULL
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221125443_AddExcepcionEconomicaInscripcion'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_ExcepcionesEconomicasInscripcion_InscripcionId] ON [ExcepcionesEconomicasInscripcion] ([InscripcionId]) WHERE [Vigente] = 1');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221125443_AddExcepcionEconomicaInscripcion'
)
BEGIN
    CREATE INDEX [IX_ExcepcionesEconomicasInscripcion_MovimientoCajaId] ON [ExcepcionesEconomicasInscripcion] ([MovimientoCajaId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221125443_AddExcepcionEconomicaInscripcion'
)
BEGIN
    CREATE INDEX [IX_ExcepcionesEconomicasInscripcion_TipoExcepcionId] ON [ExcepcionesEconomicasInscripcion] ([TipoExcepcionId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261221125443_AddExcepcionEconomicaInscripcion'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261221125443_AddExcepcionEconomicaInscripcion', N'8.0.31');
END;
GO

COMMIT;
GO

