CREATE TABLE Products (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Description NVARCHAR(255) NULL,
    Price DECIMAL(10,2) NOT NULL,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
);

INSERT INTO Products (Name, Description, Price)
VALUES 
('Laptop Dell Inspiron', 'Portátil 15 pulgadas con 8GB RAM y 256GB SSD', 2500.00),
('Mouse Logitech', 'Mouse inalámbrico óptico', 75.50),
('Teclado Mecánico Redragon', 'Teclado mecánico retroiluminado RGB', 180.00),
('Monitor Samsung 24"', 'Monitor LED Full HD 24 pulgadas', 720.00),
('Silla Gamer Cougar', 'Silla ergonómica con soporte lumbar', 1350.99),
('Audífonos HyperX Cloud', 'Auriculares con micrófono para gaming', 320.75),
('Disco Duro Externo 1TB', 'Almacenamiento portátil USB 3.0', 410.40),
('Impresora HP Deskjet', 'Impresora multifuncional tinta continua', 890.00),
('Smartphone Samsung A54', 'Celular Android con cámara 64MP', 2150.00),
('Tablet Lenovo 10"', 'Tablet 10 pulgadas con 4GB RAM y 64GB almacenamiento', 1450.20);

SELECT TOP (1000) [Id]
      ,[Name]
      ,[Description]
      ,[Price]
      ,[CreatedAt]
  FROM [product_management].[dbo].[Products]
