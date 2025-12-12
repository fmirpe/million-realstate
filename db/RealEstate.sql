-- DROP SCHEMA dbo;

CREATE SCHEMA dbo;
-- RealEstateDb.dbo.Owner definition

-- Drop table

-- DROP TABLE RealEstateDb.dbo.Owner;

CREATE TABLE Owner (
	IdOwner int IDENTITY(1,1) NOT NULL,
	Name varchar(200) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	Address varchar(300) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
	Photo varchar(500) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
	Birthday date NULL,
	CONSTRAINT PK__Owner__D326181624364631 PRIMARY KEY (IdOwner)
);


-- RealEstateDb.dbo.Property definition

-- Drop table

-- DROP TABLE RealEstateDb.dbo.Property;

CREATE TABLE Property (
	IdProperty int IDENTITY(1,1) NOT NULL,
	Name varchar(200) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	Address varchar(300) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
	Price decimal(18,2) NOT NULL,
	CodeInternal varchar(100) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
	[Year] int NULL,
	IdOwner int NOT NULL,
	CONSTRAINT PK__Property__842B6AA7190978E8 PRIMARY KEY (IdProperty),
	CONSTRAINT FK_Property_Owner FOREIGN KEY (IdOwner) REFERENCES Owner(IdOwner)
);


-- RealEstateDb.dbo.PropertyImage definition

-- Drop table

-- DROP TABLE RealEstateDb.dbo.PropertyImage;

CREATE TABLE PropertyImage (
	IdPropertyImage int IDENTITY(1,1) NOT NULL,
	IdProperty int NOT NULL,
	[File] varchar(500) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	Enabled bit DEFAULT 1 NOT NULL,
	CONSTRAINT PK__Property__018BACD5E28ACAE6 PRIMARY KEY (IdPropertyImage),
	CONSTRAINT FK_PropertyImage_Property FOREIGN KEY (IdProperty) REFERENCES Property(IdProperty)
);


-- RealEstateDb.dbo.PropertyTrace definition

-- Drop table

-- DROP TABLE RealEstateDb.dbo.PropertyTrace;

CREATE TABLE PropertyTrace (
	IdPropertyTrace int IDENTITY(1,1) NOT NULL,
	IdProperty int NOT NULL,
	DateSale datetime NOT NULL,
	Name varchar(200) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	Value decimal(18,2) NOT NULL,
	Tax decimal(18,2) NOT NULL,
	CONSTRAINT PK__Property__373407C928A5B849 PRIMARY KEY (IdPropertyTrace),
	CONSTRAINT FK_PropertyTrace_Property FOREIGN KEY (IdProperty) REFERENCES Property(IdProperty)
);