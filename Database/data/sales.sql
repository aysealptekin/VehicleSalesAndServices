/* =====================================================================
   MODULE : Sales (Customers + Sales)
   FILE   : Database/data/sales.sql
   CONTENT: 20 customers + 10 sales (sample data)
   DEPENDS: Vehicles  (Database/data/vehicles.sql, Person 1)
            Employees (Database/data/service.sql,  Person 3)
   NOTE   : Run Database/triggers/sales.sql BEFORE the SALES part,
            otherwise trg_Sales_Insert does not mark vehicles as 'Sold'.
            Dates are written as 'YYYYMMDD' because that format is read
            the same way in every SQL Server language setting.
   ===================================================================== */

USE VehicleSalesAndServices;
GO


/* ---------------------------------------------------------------------
   CUSTOMERS (20 rows)
   IF NOT EXISTS: running the file twice does not create duplicates.
   N'...' prefix keeps Turkish characters (ş, ğ, ı, ö, ü, ç).
   --------------------------------------------------------------------- */
IF NOT EXISTS (SELECT 1 FROM dbo.Customers)
BEGIN
    INSERT INTO dbo.Customers (FirstName, LastName, Phone, Email, City, Address)
    VALUES
        (N'Ali',     N'Yıldız',   N'05321000001', N'ali.yildiz@example.com',     N'İstanbul', N'Kadıköy, Moda Cad. No:12'),
        (N'Zeynep',  N'Şahin',    N'05321000002', N'zeynep.sahin@example.com',   N'Ankara',   N'Çankaya, Tunalı Hilmi Cad. No:45'),
        (N'Mustafa', N'Öztürk',   N'05321000003', N'mustafa.ozturk@example.com', N'İzmir',    N'Karşıyaka, Cemal Gürsel Cad. No:8'),
        (N'Fatma',   N'Koç',      N'05321000004', N'fatma.koc@example.com',      N'Bursa',    N'Nilüfer, FSM Bulvarı No:21'),
        (N'Emre',    N'Aksoy',    N'05321000005', N'emre.aksoy@example.com',     N'Antalya',  N'Muratpaşa, Işıklar Cad. No:3'),
        (N'Selin',   N'Güneş',    N'05321000006', N'selin.gunes@example.com',    N'İstanbul', N'Beşiktaş, Barbaros Bulvarı No:60'),
        (N'Hakan',   N'Polat',    N'05321000007', N'hakan.polat@example.com',    N'Konya',    N'Selçuklu, Yeni İstanbul Cad. No:14'),
        (N'Merve',   N'Erdoğan',  N'05321000008', N'merve.erdogan@example.com',  N'Ankara',   N'Keçiören, Kızlarpınarı Cad. No:30'),
        (N'Oğuz',    N'Kılıç',    N'05321000009', N'oguz.kilic@example.com',     N'Eskişehir',N'Tepebaşı, İsmet İnönü Cad. No:5'),
        (N'Gizem',   N'Turan',    N'05321000010', N'gizem.turan@example.com',    N'İzmir',    N'Bornova, Ankara Cad. No:77'),
        (N'Serkan',  N'Doğan',    N'05321000011', N'serkan.dogan@example.com',   N'Kocaeli',  N'İzmit, Hürriyet Cad. No:19'),
        (N'Büşra',   N'Çetin',    N'05321000012', N'busra.cetin@example.com',    N'İstanbul', N'Üsküdar, Bağlarbaşı Cad. No:2'),
        (N'Kemal',   N'Yavuz',    N'05321000013', N'kemal.yavuz@example.com',    N'Adana',    N'Seyhan, Atatürk Cad. No:41'),
        (N'Ece',     N'Bulut',    N'05321000014', N'ece.bulut@example.com',      N'Muğla',    N'Bodrum, Neyzen Tevfik Cad. No:9'),
        (N'Tolga',   N'Kurt',     N'05321000015', N'tolga.kurt@example.com',     N'Kayseri',  N'Melikgazi, Sivas Cad. No:16'),
        (N'İrem',    N'Ateş',     N'05321000016', N'irem.ates@example.com',      N'Ankara',   N'Yenimahalle, İvedik Cad. No:88'),
        (N'Burak',   N'Özdemir',  N'05321000017', N'burak.ozdemir@example.com',  N'Samsun',   N'Atakum, Cumhuriyet Cad. No:23'),
        (N'Deniz',   N'Kaplan',   N'05321000018', N'deniz.kaplan@example.com',   N'Trabzon',  N'Ortahisar, Uzun Sok. No:7'),
        (N'Ceren',   N'Aslan',    N'05321000019', N'ceren.aslan@example.com',    N'İstanbul', N'Şişli, Halaskargazi Cad. No:110'),
        (N'Volkan',  N'Işık',     N'05321000020', N'volkan.isik@example.com',    N'Gaziantep',N'Şehitkamil, İpekyolu Cad. No:4');
END;
GO


/* ---------------------------------------------------------------------
   SALES (10 rows)
   The first 10 vehicles (Toyota, Volkswagen, Clio, Megane) are sold;
   the other 10 stay 'InStock'.
   Mustafa Öztürk bought two cars (1:N relationship example).
   Fatma, Hakan, Gizem and the last 8 customers have no sales: useful
   for the LEFT JOIN report and for the delete/archive test.
   Sellers are the 3 Sales staff in Person 3's data.
   SalePrice is equal to or a little below the vehicle's ListPrice
   in Person 1's data (a small discount), never above it.

   WHY NO IDs?
   IDENTITY numbers are not fixed: if a table is emptied and loaded
   again, the IDs continue from 21, 22, ... So each row stores values
   that never change instead: customer Email, vehicle VIN, employee
   Phone. INNER JOIN turns them into the real IDs.
   --------------------------------------------------------------------- */
IF NOT EXISTS (SELECT 1 FROM dbo.Sales)
BEGIN
    DECLARE @SaleData TABLE
    (
        CustomerEmail NVARCHAR(100),
        VIN           NVARCHAR(17),
        EmployeePhone NVARCHAR(20),
        SaleDate      DATETIME,
        SalePrice     DECIMAL(12,2),
        PaymentType   NVARCHAR(20)
    );

    INSERT INTO @SaleData (CustomerEmail, VIN, EmployeePhone, SaleDate, SalePrice, PaymentType)
    VALUES
        (N'ali.yildiz@example.com',     N'JTD01K4M7P2R5T8V1', N'05551110001', '20260115', 1150000.00, N'Cash'),        -- Corolla       (list 1,150,000)
        (N'zeynep.sahin@example.com',   N'JTD02K4M7P2R5T8V1', N'05551110002', '20260203',  850000.00, N'Loan'),        -- Yaris         (list   870,000)
        (N'mustafa.ozturk@example.com', N'JTD03K4M7P2R5T8V1', N'05551110003', '20260220', 1450000.00, N'CreditCard'),  -- C-HR          (list 1,480,000)
        (N'mustafa.ozturk@example.com', N'JTD04K4M7P2R5T8V1', N'05551110001', '20260312', 2000000.00, N'Loan'),        -- RAV4          (list 2,050,000)
        (N'emre.aksoy@example.com',     N'JTD05K4M7P2R5T8V1', N'05551110002', '20260408', 1390000.00, N'Cash'),        -- Corolla Cross (list 1,390,000)
        (N'selin.gunes@example.com',    N'WVW06K4M7P2R5T8V1', N'05551110003', '20260519', 1300000.00, N'Loan'),        -- Golf          (list 1,320,000)
        (N'merve.erdogan@example.com',  N'WVW07K4M7P2R5T8V1', N'05551110001', '20260611', 1720000.00, N'CreditCard'),  -- Passat        (list 1,750,000)
        (N'oguz.kilic@example.com',     N'WVW08K4M7P2R5T8V1', N'05551110002', '20260725', 2150000.00, N'Loan'),        -- Tiguan        (list 2,200,000)
        (N'serkan.dogan@example.com',   N'VF109K4M7P2R5T8V1', N'05551110001', '20260914',  920000.00, N'Cash'),        -- Clio          (list   920,000)
        (N'busra.cetin@example.com',    N'VF110K4M7P2R5T8V1', N'05551110003', '20261102', 1150000.00, N'CreditCard');  -- Megane        (list 1,180,000)

    -- INNER JOIN drops a row when its customer, vehicle or employee is
    -- missing. If fewer rows match than we have, insert nothing.
    IF (SELECT COUNT(*)
        FROM @SaleData        AS x
        JOIN dbo.Customers    AS c ON c.Email = x.CustomerEmail
        JOIN dbo.Vehicles     AS v ON v.VIN   = x.VIN
        JOIN dbo.Employees    AS e ON e.Phone = x.EmployeePhone)
       < (SELECT COUNT(*) FROM @SaleData)
    BEGIN
        PRINT N'Sales data skipped: vehicle or employee data is missing. Run their data files first.';
    END
    ELSE
    BEGIN
        INSERT INTO dbo.Sales (CustomerID, VehicleID, EmployeeID, SaleDate, SalePrice, PaymentType)
        SELECT c.CustomerID, v.VehicleID, e.EmployeeID, x.SaleDate, x.SalePrice, x.PaymentType
        FROM @SaleData        AS x
        JOIN dbo.Customers    AS c ON c.Email = x.CustomerEmail
        JOIN dbo.Vehicles     AS v ON v.VIN   = x.VIN
        JOIN dbo.Employees    AS e ON e.Phone = x.EmployeePhone;
    END
END;
GO
