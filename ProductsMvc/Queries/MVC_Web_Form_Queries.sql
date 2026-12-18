-- The MVC repository binds parameters to the web form values.
SELECT ProductID, ProductName, Brand, Price FROM tblProducts ORDER BY ProductID;
INSERT INTO tblProducts (ProductID, ProductName, Brand, Price)
VALUES (@id, @name, @brand, @price);
UPDATE tblProducts SET ProductName = @name, Brand = @brand, Price = @price
WHERE ProductID = @id;
DELETE FROM tblProducts WHERE ProductID = @id;
