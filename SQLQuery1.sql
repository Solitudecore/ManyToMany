CREATE DATABASE ManyToManyDb
GO
USE ManyToManyDb
GO

CREATE TABLE Cars
(
    Id INT PRIMARY KEY IDENTITY(1,1),
    Title NVARCHAR(100) NOT NULL
)
GO

CREATE TABLE Features
(
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL
)
GO

CREATE TABLE CarFeatures
(
    CarId INT NOT NULL,
    FeatureId INT NOT NULL,

    CONSTRAINT PK_CarFeatures PRIMARY KEY(CarId, FeatureId),

    CONSTRAINT FK_CarFeatures_Car
        FOREIGN KEY(CarId) REFERENCES Cars(Id),

    CONSTRAINT FK_CarFeatures_Feature
        FOREIGN KEY(FeatureId) REFERENCES Features(Id)
)
GO 
INSERT INTO Cars (Title)
VALUES
('BMW M5'),
('Toyota Camry'),
('Mercedes C200')
GO
INSERT INTO Features (Name)
VALUES
('Sunroof'),
('Leather seats'),
('Camera'),
('Navigation')
GO
INSERT INTO CarFeatures (CarId, FeatureId)
VALUES
(1,1),
(1,2),
(1,3),
(2,1),
(2,4),
(3,2)
GO