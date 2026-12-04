USE FestivalDB;
GO

/*1. Common data: 6 people (2 per role)*/
INSERT INTO Person (Name, Telephone, Email, Role) VALUES
    (N'DJ Aurora',     '0901000001', 'aurora@festival.com',   'Performer'),
    (N'The Night Owls','0901000002', 'owls@festival.com',     'Performer'),
    (N'Minh Tran',     '0902000001', 'minh.tran@festival.com','Crew'),
    (N'Linh Nguyen',   '0902000002', 'linh.nguyen@festival.com','Crew'),
    (N'Hoa Pham',      '0903000001', 'hoa.pham@vendor.com',   'Vendor'),
    (N'Bao Le',        '0903000002', 'bao.le@vendor.com',     'Vendor');
GO

/*2. Performers: fee*/
-- PersonID is looked up by email, so we do not depend on the auto-number values
INSERT INTO Performer (PersonID, Fee)
SELECT PersonID, 5000.00 FROM Person WHERE Email = 'aurora@festival.com';

INSERT INTO Performer (PersonID, Fee)
SELECT PersonID, 3500.00 FROM Person WHERE Email = 'owls@festival.com';
GO

/*3. Genres + link table (2 genres per performer)*/
INSERT INTO Genre (GenreName) VALUES
    (N'Electronic'), (N'House'), (N'Rock'), (N'Indie');
GO

-- DJ Aurora: Electronic + House
INSERT INTO PerformerGenre (PersonID, GenreID)
SELECT p.PersonID, g.GenreID
FROM Person p, Genre g
WHERE p.Email = 'aurora@festival.com'
  AND g.GenreName IN (N'Electronic', N'House');

-- The Night Owls: Rock + Indie
INSERT INTO PerformerGenre (PersonID, GenreID)
SELECT p.PersonID, g.GenreID
FROM Person p, Genre g
WHERE p.Email = 'owls@festival.com'
  AND g.GenreName IN (N'Rock', N'Indie');
GO

/*4. Crew: one FullTime, one PartTime*/
INSERT INTO Crew (PersonID, HourlyRate, EmploymentType, WeeklyHours)
SELECT PersonID, 25.50, 'FullTime', 38 FROM Person WHERE Email = 'minh.tran@festival.com';

INSERT INTO Crew (PersonID, HourlyRate, EmploymentType, WeeklyHours)
SELECT PersonID, 18.00, 'PartTime', 16 FROM Person WHERE Email = 'linh.nguyen@festival.com';
GO

/*5. Vendors: business name*/
INSERT INTO Vendor (PersonID, BusinessName)
SELECT PersonID, N'Hoa''s Street Kitchen' FROM Person WHERE Email = 'hoa.pham@vendor.com';

INSERT INTO Vendor (PersonID, BusinessName)
SELECT PersonID, N'Festival Gear Store' FROM Person WHERE Email = 'bao.le@vendor.com';
GO

/*6. Product categories + link table (3 per vendor)*/
INSERT INTO ProductCategory (CategoryName) VALUES
    (N'Street Food'), (N'Beverages'), (N'Desserts'),
    (N'Merchandise'), (N'Clothing'), (N'Accessories');
GO

-- Hoa's Street Kitchen: Street Food + Beverages + Desserts
INSERT INTO VendorCategory (PersonID, CategoryID)
SELECT p.PersonID, c.CategoryID
FROM Person p, ProductCategory c
WHERE p.Email = 'hoa.pham@vendor.com'
  AND c.CategoryName IN (N'Street Food', N'Beverages', N'Desserts');

-- Festival Gear Store: Merchandise + Clothing + Accessories
INSERT INTO VendorCategory (PersonID, CategoryID)
SELECT p.PersonID, c.CategoryID
FROM Person p, ProductCategory c
WHERE p.Email = 'bao.le@vendor.com'
  AND c.CategoryName IN (N'Merchandise', N'Clothing', N'Accessories');
GO

/*7. Quick check: row count of each table*/
SELECT 'Person' AS TableName, COUNT(*) AS Total FROM Person
UNION ALL SELECT 'Performer',       COUNT(*) FROM Performer
UNION ALL SELECT 'PerformerGenre',  COUNT(*) FROM PerformerGenre
UNION ALL SELECT 'Crew',            COUNT(*) FROM Crew
UNION ALL SELECT 'Vendor',          COUNT(*) FROM Vendor
UNION ALL SELECT 'VendorCategory',  COUNT(*) FROM VendorCategory;
GO