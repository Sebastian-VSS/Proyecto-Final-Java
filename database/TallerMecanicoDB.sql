/* =====================================================================
   Sistema de Gestión para Taller Mecánico
   Script de creación de la base de datos, tablas, llaves foráneas,
   restricciones, índices y datos de prueba.

   Ejecución:  sqlcmd -S .\SQLEXPRESS -E -i TallerMecanicoDB.sql
   (o abrir en SSMS y presionar F5)

   ADVERTENCIA: si la base de datos ya existe se ELIMINA y se vuelve a crear.
   ===================================================================== */

-- Necesario para el índice filtrado de placas (sqlcmd los deja en OFF por defecto).
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

USE master;
GO

IF DB_ID(N'TallerMecanicoDB') IS NOT NULL
BEGIN
    ALTER DATABASE [TallerMecanicoDB] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [TallerMecanicoDB];
END
GO

CREATE DATABASE [TallerMecanicoDB];
GO

USE [TallerMecanicoDB];
GO

/* ---------------------------------------------------------------------
   Tabla: Customers (clientes / propietarios)
   --------------------------------------------------------------------- */
CREATE TABLE dbo.Customers
(
    CustomerId   INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Customers PRIMARY KEY,
    FullName     NVARCHAR(120)     NOT NULL,
    Phone        NVARCHAR(20)      NOT NULL,
    Email        NVARCHAR(120)     NULL,
    Address      NVARCHAR(200)     NULL,
    IsMember     BIT               NOT NULL CONSTRAINT DF_Customers_IsMember DEFAULT (0),
    IsActive     BIT               NOT NULL CONSTRAINT DF_Customers_IsActive DEFAULT (1),
    CreatedAt    DATETIME2(0)      NOT NULL CONSTRAINT DF_Customers_CreatedAt DEFAULT (SYSDATETIME()),
    CONSTRAINT CK_Customers_FullName CHECK (LEN(FullName) >= 3)
);
GO
CREATE INDEX IX_Customers_FullName ON dbo.Customers (FullName);
GO

/* ---------------------------------------------------------------------
   Tabla: Vehicles (sujetos de atención; N vehículos por cliente)
   --------------------------------------------------------------------- */
CREATE TABLE dbo.Vehicles
(
    VehicleId    INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Vehicles PRIMARY KEY,
    CustomerId   INT               NOT NULL,
    Plate        NVARCHAR(15)      NOT NULL,
    Make         NVARCHAR(50)      NOT NULL,
    Model        NVARCHAR(50)      NOT NULL,
    [Year]       SMALLINT          NOT NULL,
    Vin          NVARCHAR(17)      NULL,
    Color        NVARCHAR(30)      NULL,
    IsActive     BIT               NOT NULL CONSTRAINT DF_Vehicles_IsActive DEFAULT (1),
    CONSTRAINT FK_Vehicles_Customers FOREIGN KEY (CustomerId) REFERENCES dbo.Customers (CustomerId),
    CONSTRAINT CK_Vehicles_Year CHECK ([Year] BETWEEN 1950 AND 2100)
);
GO
-- Las placas son únicas solo entre vehículos activos (índice filtrado).
CREATE UNIQUE INDEX UX_Vehicles_Plate_Active ON dbo.Vehicles (Plate) WHERE IsActive = 1;
CREATE INDEX IX_Vehicles_CustomerId ON dbo.Vehicles (CustomerId);
GO

/* ---------------------------------------------------------------------
   Tabla: Technicians (técnicos / mecánicos)
   --------------------------------------------------------------------- */
CREATE TABLE dbo.Technicians
(
    TechnicianId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Technicians PRIMARY KEY,
    FullName     NVARCHAR(120)     NOT NULL,
    Phone        NVARCHAR(20)      NOT NULL,
    Specialty    NVARCHAR(60)      NOT NULL,
    IsActive     BIT               NOT NULL CONSTRAINT DF_Technicians_IsActive DEFAULT (1)
);
GO

/* ---------------------------------------------------------------------
   Tabla: CatalogItems (servicios de mano de obra y refacciones)
   ItemType: 1 = Mano de obra, 2 = Refacción
   --------------------------------------------------------------------- */
CREATE TABLE dbo.CatalogItems
(
    CatalogItemId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_CatalogItems PRIMARY KEY,
    Code          NVARCHAR(20)      NOT NULL CONSTRAINT UQ_CatalogItems_Code UNIQUE,
    Description   NVARCHAR(200)     NOT NULL,
    ItemType      TINYINT           NOT NULL,
    UnitPrice     DECIMAL(12,2)     NOT NULL,
    Stock         INT               NOT NULL CONSTRAINT DF_CatalogItems_Stock DEFAULT (0),
    IsActive      BIT               NOT NULL CONSTRAINT DF_CatalogItems_IsActive DEFAULT (1),
    UpdatedAt     DATETIME2(0)      NOT NULL CONSTRAINT DF_CatalogItems_UpdatedAt DEFAULT (SYSDATETIME()),
    CONSTRAINT CK_CatalogItems_ItemType CHECK (ItemType IN (1, 2)),
    CONSTRAINT CK_CatalogItems_UnitPrice CHECK (UnitPrice >= 0),
    CONSTRAINT CK_CatalogItems_Stock CHECK (Stock >= 0)
);
GO

/* ---------------------------------------------------------------------
   Tabla: ServiceOrders (órdenes de servicio / agenda)
   Status:      1 = Pendiente, 2 = En proceso, 3 = Finalizada, 4 = Cancelada
   ServiceType: 1 = Estándar, 2 = Express, 3 = Garantía
   --------------------------------------------------------------------- */
CREATE TABLE dbo.ServiceOrders
(
    ServiceOrderId  INT IDENTITY(1000,1) NOT NULL CONSTRAINT PK_ServiceOrders PRIMARY KEY,
    CustomerId      INT                  NOT NULL,
    VehicleId       INT                  NOT NULL,
    TechnicianId    INT                  NOT NULL,
    ScheduledStart  DATETIME2(0)         NOT NULL,
    ScheduledEnd    DATETIME2(0)         NOT NULL,
    Diagnosis       NVARCHAR(1000)       NOT NULL,
    ServiceType     TINYINT              NOT NULL CONSTRAINT DF_ServiceOrders_ServiceType DEFAULT (1),
    Status          TINYINT              NOT NULL CONSTRAINT DF_ServiceOrders_Status DEFAULT (1),
    Subtotal        DECIMAL(12,2)        NOT NULL CONSTRAINT DF_ServiceOrders_Subtotal DEFAULT (0),
    DiscountAmount  DECIMAL(12,2)        NOT NULL CONSTRAINT DF_ServiceOrders_Discount DEFAULT (0),
    SurchargeAmount DECIMAL(12,2)        NOT NULL CONSTRAINT DF_ServiceOrders_Surcharge DEFAULT (0),
    TaxAmount       DECIMAL(12,2)        NOT NULL CONSTRAINT DF_ServiceOrders_Tax DEFAULT (0),
    Total           DECIMAL(12,2)        NOT NULL CONSTRAINT DF_ServiceOrders_Total DEFAULT (0),
    CreatedAt       DATETIME2(0)         NOT NULL CONSTRAINT DF_ServiceOrders_CreatedAt DEFAULT (SYSDATETIME()),
    ClosedAt        DATETIME2(0)         NULL,
    CONSTRAINT FK_ServiceOrders_Customers   FOREIGN KEY (CustomerId)   REFERENCES dbo.Customers (CustomerId),
    CONSTRAINT FK_ServiceOrders_Vehicles    FOREIGN KEY (VehicleId)    REFERENCES dbo.Vehicles (VehicleId),
    CONSTRAINT FK_ServiceOrders_Technicians FOREIGN KEY (TechnicianId) REFERENCES dbo.Technicians (TechnicianId),
    CONSTRAINT CK_ServiceOrders_Schedule    CHECK (ScheduledEnd > ScheduledStart),
    CONSTRAINT CK_ServiceOrders_Status      CHECK (Status BETWEEN 1 AND 4),
    CONSTRAINT CK_ServiceOrders_ServiceType CHECK (ServiceType BETWEEN 1 AND 3)
);
GO
-- Índice que soporta la consulta del algoritmo de no-solapamiento (técnico + fecha).
CREATE INDEX IX_ServiceOrders_Technician_Start ON dbo.ServiceOrders (TechnicianId, ScheduledStart) INCLUDE (ScheduledEnd, Status);
CREATE INDEX IX_ServiceOrders_Status ON dbo.ServiceOrders (Status);
GO

/* ---------------------------------------------------------------------
   Tabla: ServiceOrderLines (servicios / refacciones aplicados a una orden)
   --------------------------------------------------------------------- */
CREATE TABLE dbo.ServiceOrderLines
(
    ServiceOrderLineId INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ServiceOrderLines PRIMARY KEY,
    ServiceOrderId     INT               NOT NULL,
    CatalogItemId      INT               NOT NULL,
    Description        NVARCHAR(200)     NOT NULL,
    ItemType           TINYINT           NOT NULL,
    Quantity           DECIMAL(10,2)     NOT NULL,
    UnitPrice          DECIMAL(12,2)     NOT NULL,
    CONSTRAINT FK_ServiceOrderLines_Orders  FOREIGN KEY (ServiceOrderId) REFERENCES dbo.ServiceOrders (ServiceOrderId) ON DELETE CASCADE,
    CONSTRAINT FK_ServiceOrderLines_Catalog FOREIGN KEY (CatalogItemId)  REFERENCES dbo.CatalogItems (CatalogItemId),
    CONSTRAINT CK_ServiceOrderLines_Quantity CHECK (Quantity > 0),
    CONSTRAINT CK_ServiceOrderLines_UnitPrice CHECK (UnitPrice >= 0)
);
GO
CREATE INDEX IX_ServiceOrderLines_Order ON dbo.ServiceOrderLines (ServiceOrderId);
GO

/* =====================================================================
   DATOS DE PRUEBA
   Las fechas de las órdenes son relativas al día de ejecución del script
   para que el tablero siempre muestre información en la demostración.
   ===================================================================== */

INSERT INTO dbo.Technicians (FullName, Phone, Specialty) VALUES
(N'Carlos Ramírez Soto',   N'5551002001', N'Motor y transmisión'),
(N'Lucía Hernández Ruiz',  N'5551002002', N'Sistema eléctrico'),
(N'Miguel Ángel Torres',   N'5551002003', N'Frenos y suspensión'),
(N'Fernanda Castillo Gil', N'5551002004', N'Diagnóstico por computadora');
GO

INSERT INTO dbo.Customers (FullName, Phone, Email, Address, IsMember) VALUES
(N'Juan Pérez López',        N'5550100001', N'juan.perez@correo.com',     N'Av. Reforma 120, Col. Centro',       1),
(N'María García Méndez',     N'5550100002', N'maria.garcia@correo.com',   N'Calle Pino 45, Col. Bosques',        0),
(N'Roberto Sánchez Díaz',    N'5550100003', N'roberto.sanchez@correo.com',N'Blvd. Juárez 890, Col. Industrial',  1),
(N'Ana Martínez Flores',     N'5550100004', N'ana.martinez@correo.com',   N'Privada Olmo 12, Col. Jardines',     0),
(N'Transportes del Norte SA',N'5550100005', N'flotilla@tnorte.com',       N'Carretera Norte km 12',              1),
(N'Luis Gómez Vargas',       N'5550100006', N'luis.gomez@correo.com',     N'Calle 5 de Mayo 33, Col. Centro',    0),
(N'Patricia Ortiz Reyes',    N'5550100007', NULL,                         N'Av. Universidad 1500',               0),
(N'Diego Morales Cruz',      N'5550100008', N'diego.morales@correo.com',  NULL,                                  0);
GO

INSERT INTO dbo.Vehicles (CustomerId, Plate, Make, Model, [Year], Vin, Color) VALUES
(1, N'ABC1234', N'Nissan',     N'Versa',    2019, N'3N1CN7AD5KL123456', N'Gris'),
(1, N'XYZ9876', N'Ford',       N'Ranger',   2021, NULL,                 N'Blanco'),
(2, N'MGM4521', N'Chevrolet',  N'Aveo',     2017, NULL,                 N'Rojo'),
(3, N'RSD7788', N'Toyota',     N'Corolla',  2020, N'5YFBURHE8LP012345', N'Negro'),
(4, N'AMF3030', N'Volkswagen', N'Jetta',    2018, NULL,                 N'Azul'),
(5, N'TDN0001', N'Isuzu',      N'ELF 400',  2022, NULL,                 N'Blanco'),
(5, N'TDN0002', N'Isuzu',      N'ELF 400',  2022, NULL,                 N'Blanco'),
(6, N'LGV5566', N'Mazda',      N'3',        2016, NULL,                 N'Plata'),
(7, N'POR2468', N'Honda',      N'CR-V',     2023, NULL,                 N'Verde'),
(8, N'DMC1357', N'Kia',        N'Rio',      2020, NULL,                 N'Blanco');
GO

INSERT INTO dbo.CatalogItems (Code, Description, ItemType, UnitPrice, Stock) VALUES
(N'MO-DIAG',  N'Diagnóstico por computadora (escáner)', 1,  450.00,  0),
(N'MO-AFIN',  N'Afinación mayor (mano de obra)',        1,  900.00,  0),
(N'MO-FREN',  N'Cambio de balatas por eje',             1,  550.00,  0),
(N'MO-ALIN',  N'Alineación y balanceo',                 1,  650.00,  0),
(N'MO-ACEI',  N'Cambio de aceite y filtro',             1,  250.00,  0),
(N'MO-SUSP',  N'Revisión de suspensión',                1,  400.00,  0),
(N'MO-ELEC',  N'Revisión de sistema eléctrico',         1,  500.00,  0),
(N'MO-CLUT',  N'Cambio de clutch',                      1, 2200.00,  0),
(N'REF-ACE5', N'Aceite sintético 5W-30 (litro)',        2,  185.00, 120),
(N'REF-FACE', N'Filtro de aceite',                      2,  140.00,  40),
(N'REF-FAIR', N'Filtro de aire',                        2,  260.00,  25),
(N'REF-BUJ',  N'Bujía de iridio',                       2,  210.00,  64),
(N'REF-BALD', N'Juego de balatas delanteras',           2,  980.00,  18),
(N'REF-BALT', N'Juego de balatas traseras',             2,  860.00,  12),
(N'REF-AMOR', N'Amortiguador delantero',                2, 1450.00,   8),
(N'REF-BAT',  N'Batería 12V 600 CCA',                   2, 2350.00,   6),
(N'REF-ANTI', N'Anticongelante (galón)',                2,  320.00,  30),
(N'REF-KCLU', N'Kit de clutch',                         2, 4800.00,   3),
(N'REF-BAND', N'Banda de distribución',                 2,  890.00,  10),
(N'REF-LFRE', N'Líquido de frenos DOT4 (500 ml)',       2,  150.00,  22);
GO

/* Órdenes de servicio relativas a hoy (@Today). */
DECLARE @Today DATETIME2(0) = CAST(CAST(SYSDATETIME() AS DATE) AS DATETIME2(0));

INSERT INTO dbo.ServiceOrders (CustomerId, VehicleId, TechnicianId, ScheduledStart, ScheduledEnd, Diagnosis, ServiceType, Status, CreatedAt, ClosedAt) VALUES
-- Ayer y antier: finalizadas (alimentan el corte de caja y el reporte de órdenes cerradas)
(1, 1, 1, DATEADD(HOUR,  9, DATEADD(DAY,-2,@Today)), DATEADD(HOUR, 11, DATEADD(DAY,-2,@Today)), N'Afinación mayor programada a 60,000 km.',              1, 3, DATEADD(DAY,-3,@Today), DATEADD(HOUR, 11, DATEADD(DAY,-2,@Today))),
(3, 4, 3, DATEADD(HOUR, 10, DATEADD(DAY,-1,@Today)), DATEADD(HOUR, 12, DATEADD(DAY,-1,@Today)), N'Rechinido al frenar, balatas delanteras gastadas.',     1, 3, DATEADD(DAY,-2,@Today), DATEADD(HOUR, 12, DATEADD(DAY,-1,@Today))),
(5, 6, 4, DATEADD(HOUR, 15, DATEADD(DAY,-1,@Today)), DATEADD(HOUR, 16, DATEADD(DAY,-1,@Today)), N'Testigo de motor encendido, unidad de reparto.',      2, 3, DATEADD(DAY,-1,@Today), DATEADD(HOUR, 16, DATEADD(DAY,-1,@Today))),
(2, 3, 2, DATEADD(HOUR, 12, DATEADD(DAY,-1,@Today)), DATEADD(HOUR, 13, DATEADD(DAY,-1,@Today)), N'Cliente no se presentó.',                              1, 4, DATEADD(DAY,-2,@Today), DATEADD(HOUR, 13, DATEADD(DAY,-1,@Today))),
-- Hoy: activas
(4, 5, 1, DATEADD(HOUR,  9, @Today), DATEADD(HOUR, 10, @Today), N'Cambio de aceite y revisión general.',                                     1, 2, DATEADD(DAY,-1,@Today), NULL),
(6, 8, 3, DATEADD(HOUR, 10, @Today), DATEADD(HOUR, 12, @Today), N'Vibración en volante a alta velocidad.',                                   1, 1, DATEADD(DAY,-1,@Today), NULL),
(5, 7, 4, DATEADD(HOUR, 11, @Today), DATEADD(HOUR, 12, @Today), N'Urgente: unidad de reparto no arranca.',                                   2, 1, @Today,                 NULL),
(7, 9, 2, DATEADD(HOUR, 13, @Today), DATEADD(HOUR, 15, @Today), N'Falla eléctrica intermitente; reparación anterior en garantía.',           3, 1, DATEADD(DAY,-4,@Today), NULL),
(1, 2, 1, DATEADD(HOUR, 16, @Today), DATEADD(HOUR, 18, @Today), N'Patina el clutch al acelerar.',                                            1, 1, @Today,                 NULL),
-- Mañana
(8,10, 3, DATEADD(HOUR,  9, DATEADD(DAY, 1,@Today)), DATEADD(HOUR, 10, DATEADD(DAY, 1,@Today)), N'Revisión de suspensión, ruido en topes.',           1, 1, @Today,                 NULL);
GO

INSERT INTO dbo.ServiceOrderLines (ServiceOrderId, CatalogItemId, Description, ItemType, Quantity, UnitPrice)
SELECT o.ServiceOrderId, c.CatalogItemId, c.Description, c.ItemType, l.Quantity, c.UnitPrice
FROM (VALUES
    (1000, N'MO-AFIN', 1), (1000, N'REF-BUJ', 4), (1000, N'REF-FAIR', 1), (1000, N'REF-ACE5', 5), (1000, N'REF-FACE', 1),
    (1001, N'MO-FREN', 1), (1001, N'REF-BALD', 1), (1001, N'REF-LFRE', 1),
    (1002, N'MO-DIAG', 1),
    (1003, N'MO-DIAG', 1),
    (1004, N'MO-ACEI', 1), (1004, N'REF-ACE5', 4), (1004, N'REF-FACE', 1),
    (1005, N'MO-ALIN', 1),
    (1006, N'MO-DIAG', 1), (1006, N'REF-BAT', 1),
    (1007, N'MO-ELEC', 1),
    (1008, N'MO-CLUT', 1), (1008, N'REF-KCLU', 1),
    (1009, N'MO-SUSP', 1)
) AS l (ServiceOrderId, Code, Quantity)
JOIN dbo.ServiceOrders o ON o.ServiceOrderId = l.ServiceOrderId
JOIN dbo.CatalogItems c ON c.Code = l.Code;
GO

/* Totales iniciales de los datos de prueba: subtotal + 16 % de IVA.
   (La aplicación recalcula con el motor polimórfico al editar cada orden.) */
UPDATE o
SET Subtotal  = t.Subtotal,
    TaxAmount = ROUND(t.Subtotal * 0.16, 2),
    Total     = t.Subtotal + ROUND(t.Subtotal * 0.16, 2)
FROM dbo.ServiceOrders o
JOIN (SELECT ServiceOrderId, SUM(ROUND(Quantity * UnitPrice, 2)) AS Subtotal
      FROM dbo.ServiceOrderLines GROUP BY ServiceOrderId) t ON t.ServiceOrderId = o.ServiceOrderId;
GO

PRINT N'Base de datos TallerMecanicoDB creada correctamente.';
GO
