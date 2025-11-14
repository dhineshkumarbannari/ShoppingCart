CREATE DATABASE ShoppingCartDb;
GO
USE ShoppingCartDb;
GO

CREATE TABLE Cat_Master (
    CatID INT IDENTITY PRIMARY KEY,
    CatName VARCHAR(100) NOT NULL,
    CatImage VARCHAR(500) NULL,
    CatDesc VARCHAR(1000) NULL
);

CREATE TABLE Prod_Master (
    ProdID INT IDENTITY PRIMARY KEY,
    CatID INT NOT NULL FOREIGN KEY REFERENCES Cat_Master(CatID),
    ProdName VARCHAR(100) NOT NULL,
    ProdImg VARCHAR(500) NULL,
    Price MONEY NOT NULL,
    ProdDesc VARCHAR(1000) NULL
);

INSERT INTO Cat_Master (CatName, CatImage, CatDesc)
VALUES
('Electronics', '/images/categories/electronics.jpg', 'Phones, laptops, accessories'),
('Books', '/images/categories/books.jpg', 'Fiction and non-fiction books'),
('Clothing', '/images/categories/clothing.jpg', 'Men and women apparels');

INSERT INTO Prod_Master (CatID, ProdName, ProdImg, Price, ProdDesc)
VALUES
(1,'Smartphone X','/images/products/phone1.jpg', 19999.00,'5.5" display, 4GB RAM'),
(1,'Wireless Headset','/images/products/headset.jpg', 2499.00,'Bluetooth headset'),
(2,'Clean Code','/images/products/cleancode.jpg', 899.00,'A handbook of agile software craftmanship'),
(3,'Casual Shirt','/images/products/shirt.jpg', 1299.00,'Cotton shirt, size M');

CREATE PROCEDURE sp_GetCategories
AS
BEGIN
    SET NOCOUNT ON;
    SELECT CatID, CatName, CatImage, CatDesc FROM Cat_Master ORDER BY CatName;
END
GO

CREATE PROCEDURE sp_GetProductsByCategory
    @CatID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ProdID, CatID, ProdName, ProdImg, Price, ProdDesc
    FROM Prod_Master
    WHERE CatID = @CatID
    ORDER BY ProdName;
END
GO

CREATE PROCEDURE sp_GetProductById
    @ProdID INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT ProdID, CatID, ProdName, ProdImg, Price, ProdDesc
    FROM Prod_Master
    WHERE ProdID = @ProdID;
END
GO
