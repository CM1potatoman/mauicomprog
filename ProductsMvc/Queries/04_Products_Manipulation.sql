CREATE TABLE tblProducts (
    ProductID INT NOT NULL PRIMARY KEY,
    ProductName VARCHAR(50) NOT NULL,
    Brand VARCHAR(50) NULL,
    Price FLOAT NOT NULL
);

INSERT INTO tblProducts (ProductID, ProductName, Brand, Price) VALUES
    (1, 'Odin 2 Pro', 'AYN', 19500.00),
    (2, 'Mechanical Keyboard', 'Keychron', 4200.50),
    (3, 'Wireless Gaming Mouse', 'Logitech', 2850.00),
    (4, 'USB-C Braided Cable', NULL, 350.00),
    (5, 'Noise-Canceling Headset', 'Sony', 8999.99);

UPDATE tblProducts SET Price = 3999.00 WHERE ProductID = 2;
DELETE FROM tblProducts WHERE ProductID = 4;
SELECT * FROM tblProducts;
